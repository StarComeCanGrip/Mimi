using System.Security.Cryptography;
using System.Text.Json;
using dnlib.DotNet;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Writer;

if (args is ["--inspect", var inspectInput, var methodName, var inspectReport])
{
    using var inspected = ModuleDefMD.Load(inspectInput);
    var method = inspected.GetTypes().SelectMany(type => type.Methods).Single(method => method.FullName.Contains(methodName));
    method.Body.SimplifyMacros(method.Parameters);
    method.Body.SimplifyBranches();
    var flow = new ConstantFlow(method);
    flow.FindConstantBranches();
    File.WriteAllText(inspectReport, JsonSerializer.Serialize(flow.DescribeSwitchInputs(), new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine("Wrote read-only switch-input diagnostics: " + inspectReport);
    return;
}

if (args.Length != 3)
    throw new ArgumentException("Usage: SourceRecovery <input.dll> <analysis-copy.dll> <report.json>");
string input = Path.GetFullPath(args[0]);
string output = Path.GetFullPath(args[1]);
if (input.Equals(output, StringComparison.OrdinalIgnoreCase))
    throw new ArgumentException("Recovery must write a separate analysis copy.");

using var module = ModuleDefMD.Load(input);
var reports = new List<object>();
var methods = module.GetTypes().SelectMany(type => type.Methods).Where(method => method.HasBody).ToArray();
int totalBranches = 0;
int totalDispatchEdges = 0;
var redundantInitializers = new List<string>();
for (int index = 0; index < methods.Length; index++)
{
    var method = methods[index];
    method.Body.SimplifyMacros(method.Parameters);
    method.Body.SimplifyBranches();
    // Recompiled decompiler wrappers explicitly zero a fresh state-machine local.
    // InitLocals already guarantees that value at method entry. Keeping the extra
    // initobj prevents ILSpy from recognizing otherwise standard async wrappers.
    var bodyInstructions = method.Body.Instructions;
    if (method.Body.InitLocals && method.Body.ExceptionHandlers.Count == 0
        && method.CustomAttributes.Any(attribute => attribute.TypeFullName == "System.Runtime.CompilerServices.AsyncStateMachineAttribute")
        && bodyInstructions.Count >= 2 && bodyInstructions[0].OpCode == OpCodes.Ldloca
        && bodyInstructions[1].OpCode == OpCodes.Initobj
        && ((Local)bodyInstructions[0].Operand).Type.FullName == ((ITypeDefOrRef)bodyInstructions[1].Operand).FullName
        && !bodyInstructions.Any(instruction => instruction.Operand is Instruction target
            && (target == bodyInstructions[0] || target == bodyInstructions[1])
            || instruction.Operand is IList<Instruction> targets && targets.Any(target => target == bodyInstructions[0] || target == bodyInstructions[1])))
    {
        bodyInstructions.RemoveAt(1);
        bodyInstructions.RemoveAt(0);
        redundantInitializers.Add(method.FullName);
    }
    int instructionsBefore = method.Body.Instructions.Count;
    // Each original edge is specialized at most once. Newly inserted edges are
    // not candidates: otherwise a pure business loop could be unrolled forever.
    var dispatchSources = method.Body.Instructions.Where(instruction => instruction.OpCode == OpCodes.Br).ToHashSet();
    var decisions = new List<BranchDecision>();
    var dispatchEdges = new List<object>();
    while (true)
    {
        var analysis = new ConstantFlow(method);
        var pass = analysis.FindConstantBranches();
        var edges = analysis.FindKnownDispatchEdges(dispatchSources);
        if (pass.Count == 0 && edges.Count == 0)
            break;
        foreach (var edge in edges)
        {
            dispatchEdges.Add(new { from = method.Body.Instructions.IndexOf(edge.Source),
                originalTarget = method.Body.Instructions.IndexOf((Instruction)edge.Source.Operand),
                target = method.Body.Instructions.IndexOf(edge.Destination),
                stores = edge.Stores.Select(store => new { local = store.Local.Index, store.Value }).ToArray() });
            dispatchSources.Remove(edge.Source);
            if (edge.Stores.Count == 0) edge.Source.Operand = edge.Destination;
            else
            {
                // Keep the source instruction's identity, including any EH or
                // incoming branch boundaries. All writes stay in its region.
                int position = method.Body.Instructions.IndexOf(edge.Source);
                var first = edge.Stores[0];
                edge.Source.OpCode = OpCodes.Ldc_I4;
                edge.Source.Operand = first.Value;
                method.Body.Instructions.Insert(++position, Instruction.Create(OpCodes.Stloc, first.Local));
                foreach (var store in edge.Stores.Skip(1))
                {
                    method.Body.Instructions.Insert(++position, Instruction.CreateLdcI4(store.Value));
                    method.Body.Instructions.Insert(++position, Instruction.Create(OpCodes.Stloc, store.Local));
                }
                method.Body.Instructions.Insert(++position, Instruction.Create(OpCodes.Br, edge.Destination));
            }
        }
        decisions.AddRange(pass.Select(item => item.Decision));
        foreach (var replacement in pass.OrderByDescending(item => method.Body.Instructions.IndexOf(item.Branch)))
        {
            var instructions = method.Body.Instructions;
            int position = instructions.IndexOf(replacement.Branch);
            replacement.Branch.OpCode = OpCodes.Pop;
            replacement.Branch.Operand = null;
            if (replacement.PoppedValues == 2)
                instructions.Insert(++position, Instruction.Create(OpCodes.Pop));
            if (replacement.Destination != null)
                instructions.Insert(++position, Instruction.Create(OpCodes.Br, replacement.Destination));
        }
        CilCleanup.Prune(method.Body);
        CilCleanup.CompactNops(method.Body);
    }
    method.Body.MaxStack = checked((ushort)CilCleanup.VerifyStack(method));
    method.Body.KeepOldMaxStack = true;
    method.Body.OptimizeMacros();
    method.Body.OptimizeBranches();
    if (decisions.Count != 0 || dispatchEdges.Count != 0)
    {
        totalBranches += decisions.Count;
        totalDispatchEdges += dispatchEdges.Count;
        reports.Add(new { method = method.FullName, token = method.MDToken.Raw, instructionsBefore,
            instructionsAfter = method.Body.Instructions.Count, branches = decisions, dispatchEdges });
    }
    if ((index + 1) % 1000 == 0)
        Console.WriteLine($"Analyzed {index + 1}/{methods.Length} methods; resolved {totalBranches} constant branches.");
}
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
var options = new ModuleWriterOptions(module);
options.MetadataOptions.Flags |= MetadataFlags.PreserveAll;
module.Write(output, options);
using var written = ModuleDefMD.Load(output);
if (written.GetTypes().Sum(type => type.Methods.Count) != module.GetTypes().Sum(type => type.Methods.Count))
    throw new InvalidOperationException("Method inventory changed.");
var report = new { input, output, inputSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(input))),
    outputSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(output))),
    analyzedMethods = methods.Length, changedMethods = reports.Count, resolvedBranches = totalBranches,
    resolvedDispatchEdges = totalDispatchEdges, allMethodsStackVerified = true, redundantAsyncInitializers = redundantInitializers, methodReports = reports };
File.WriteAllText(args[2], JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Complete: {reports.Count} methods, {totalBranches} resolved branches, {totalDispatchEdges} specialized dispatch edges. Original file preserved.");

internal sealed record BranchDecision(int InstructionIndex, string Opcode, int?[] Operands, int? SelectedTargetIndex);
internal sealed record BranchReplacement(Instruction Branch, int PoppedValues, Instruction? Destination, BranchDecision Decision);
internal sealed record LocalStore(Local Local, int Value);
internal sealed record DispatchEdge(Instruction Source, Instruction Destination, IReadOnlyList<LocalStore> Stores);

internal sealed class ConstantFlow
{
    private readonly MethodDef method;
    private readonly IList<Instruction> instructions;
    private readonly Dictionary<Instruction, int> positions;
    private readonly bool[] trackedLocals;
    private readonly State?[] incoming;
    private readonly Queue<int> pending = new();
    private readonly bool[] queued;

    internal ConstantFlow(MethodDef method)
    {
        this.method = method;
        instructions = method.Body.Instructions;
        positions = instructions.Select((instruction, index) => (instruction, index))
            .ToDictionary(item => item.instruction, item => item.index);
        var addressed = instructions.Where(instruction => instruction.OpCode == OpCodes.Ldloca)
            .Select(instruction => (Local)instruction.Operand).ToHashSet();
        trackedLocals = method.Body.Variables.Select(local => !addressed.Contains(local)
            && local.Type.RemovePinnedAndModifiers().ElementType is ElementType.I4 or ElementType.U4 or ElementType.Boolean).ToArray();
        incoming = new State?[instructions.Count];
        queued = new bool[instructions.Count];
    }

    internal object DescribeSwitchInputs() => new
    {
        method = method.FullName,
        instructions = instructions.Count,
        locals = method.Body.Variables.Select(local => new { index = local.Index, type = local.Type.FullName, tracked = trackedLocals[local.Index] }),
        switches = instructions.Select((instruction, index) => (instruction, index)).Where(item => item.instruction.OpCode == OpCodes.Switch)
            .Select(item => new
            {
                item.index,
                incoming = incoming[item.index]?.Stack,
                knownLocals = incoming[item.index]?.Locals.Select((value, index) => new { index, value }).Where(item => item.value.HasValue).ToArray(),
                previous = instructions.Skip(Math.Max(0, item.index - 12)).Take(Math.Min(12, item.index)).Select(instruction => instruction.ToString()).ToArray()
            }).ToArray()
    };

    internal List<BranchReplacement> FindConstantBranches()
    {
        if (instructions.Count == 0)
            return new();
        Merge(0, new State(trackedLocals.Length));
        // Exceptions can arrive after arbitrary instructions in a protected region.
        // Start each handler with unknown locals, never with a guessed normal-path value.
        foreach (var handler in method.Body.ExceptionHandlers)
        {
            var handlerState = new State(trackedLocals.Length);
            if (handler.HandlerType is ExceptionHandlerType.Catch or ExceptionHandlerType.Filter)
                handlerState.Stack.Add(null);
            Merge(positions[handler.HandlerStart], handlerState);
            if (handler.FilterStart != null)
            {
                var filterState = new State(trackedLocals.Length);
                filterState.Stack.Add(null);
                Merge(positions[handler.FilterStart], filterState);
            }
        }
        while (pending.TryDequeue(out int index))
        {
            queued[index] = false;
            Transfer(index, incoming[index]!.Copy());
        }

        var replacements = new List<BranchReplacement>();
        for (int index = 0; index < instructions.Count; index++)
        {
            var state = incoming[index];
            if (state == null || instructions[index].OpCode.FlowControl != FlowControl.Cond_Branch)
                continue;
            var branch = instructions[index];
            int count = branch.OpCode == OpCodes.Switch || branch.OpCode == OpCodes.Brtrue || branch.OpCode == OpCodes.Brfalse ? 1 : 2;
            if (state.Stack.Count < count)
                throw new InvalidOperationException("Conditional stack underflow: " + method.FullName);
            int?[] operands = state.Stack.TakeLast(count).ToArray();
            if (!TrySelect(branch, operands, out Instruction? destination))
                continue;
            replacements.Add(new(branch, count, destination,
                new(index, branch.OpCode.Name, operands, destination == null ? null : positions[destination])));
        }
        return replacements;
    }

    internal List<DispatchEdge> FindKnownDispatchEdges(ISet<Instruction> allowedSources)
    {
        var result = new List<DispatchEdge>();
        for (int index = 0; index < instructions.Count; index++)
        {
            var source = instructions[index];
            if (source.OpCode != OpCodes.Br || incoming[index] == null || !allowedSources.Contains(source)) continue;
            var state = incoming[index]!.Copy();
            int stackFloor = state.Stack.Count;
            int cursor = positions[(Instruction)source.Operand];
            string region = Region(index);
            var visited = new HashSet<int>();
            bool selectedConstantBranch = false;
            Instruction? destination = null;
            var stores = new List<LocalStore>();
            int destinationStoreCount = 0;
            while (visited.Add(cursor) && Region(cursor) == region && !IsHandlerBoundary(instructions[cursor]))
            {
                var current = instructions[cursor];
                if (selectedConstantBranch && state.Stack.Count == stackFloor)
                {
                    destination = current;
                    destinationStoreCount = stores.Count;
                }
                int next = cursor + 1;
                if (current.OpCode == OpCodes.Br) next = positions[(Instruction)current.Operand];
                else if (current.OpCode == OpCodes.Nop) { }
                else if (current.IsLdcI4()) state.Stack.Add(current.GetLdcI4Value());
                else if (current.OpCode == OpCodes.Ldloc)
                {
                    int local = ((Local)current.Operand).Index;
                    state.Stack.Add(trackedLocals[local] ? state.Locals[local] : null);
                }
                else if (current.OpCode == OpCodes.Stloc)
                {
                    var local = (Local)current.Operand;
                    // Address-taken locals may be visible to aliases. Preserve
                    // those operations in place instead of moving their writes.
                    if (!trackedLocals[local.Index] || state.Stack.Count <= stackFloor || !state.Stack[^1].HasValue) break;
                    if (!StoredValue(local, state.Stack[^1]).HasValue) break;
                    int value = state.Pop(1)[0]!.Value;
                    state.Locals[local.Index] = value;
                    stores.Add(new(local, value));
                }
                else if (current.OpCode == OpCodes.Dup && state.Stack.Count > stackFloor)
                    state.Stack.Add(state.Stack[^1]);
                else if (current.OpCode.Code is Code.Neg or Code.Not && state.Stack.Count > stackFloor)
                {
                    int? value = state.Pop(1)[0];
                    state.Stack.Add(value.HasValue ? current.OpCode.Code == Code.Neg ? unchecked(-value.Value) : ~value.Value : null);
                }
                else if (current.OpCode.Code is Code.Add or Code.Sub or Code.Mul or Code.Xor or Code.And or Code.Or
                    or Code.Shl or Code.Shr or Code.Shr_Un or Code.Ceq or Code.Cgt or Code.Clt or Code.Cgt_Un or Code.Clt_Un)
                {
                    if (state.Stack.Count - stackFloor < 2) break;
                    int?[] values = state.Pop(2);
                    state.Stack.Add(values[0].HasValue && values[1].HasValue ? Evaluate(current.OpCode.Code, values[0]!.Value, values[1]!.Value) : null);
                }
                else if (current.OpCode.FlowControl == FlowControl.Cond_Branch)
                {
                    int count = current.OpCode == OpCodes.Switch || current.OpCode == OpCodes.Brtrue || current.OpCode == OpCodes.Brfalse ? 1 : 2;
                    if (state.Stack.Count - stackFloor < count || !TrySelect(current, state.Pop(count), out Instruction? target)) break;
                    if (target != null) next = positions[target];
                    selectedConstantBranch = true;
                }
                else break;
                if (next >= instructions.Count) break;
                cursor = next;
            }
            if (destination != null && destination != source.Operand && destination != source)
                result.Add(new(source, destination, stores.Take(destinationStoreCount)
                    .GroupBy(store => store.Local).Select(group => group.Last()).ToArray()));
        }
        return result;
    }

    private bool IsHandlerBoundary(Instruction instruction) => method.Body.ExceptionHandlers.Any(handler =>
        handler.TryStart == instruction || handler.HandlerStart == instruction || handler.FilterStart == instruction);

    private static int? StoredValue(Local local, int? value) =>
        local.Type.RemovePinnedAndModifiers().ElementType == ElementType.Boolean && value is not (0 or 1) ? null : value;

    private string Region(int index)
    {
        var regions = new List<string>();
        for (int number = 0; number < method.Body.ExceptionHandlers.Count; number++)
        {
            var handler = method.Body.ExceptionHandlers[number];
            if (index >= positions[handler.TryStart] && index < (handler.TryEnd == null ? instructions.Count : positions[handler.TryEnd])) regions.Add("t" + number);
            if (index >= positions[handler.HandlerStart] && index < (handler.HandlerEnd == null ? instructions.Count : positions[handler.HandlerEnd])) regions.Add("h" + number);
            if (handler.FilterStart != null && index >= positions[handler.FilterStart] && index < positions[handler.HandlerStart]) regions.Add("f" + number);
        }
        return string.Join(',', regions);
    }

    private void Merge(int index, State state)
    {
        bool changed = false;
        if (incoming[index] is not State existing)
        {
            incoming[index] = state.Copy();
            changed = true;
        }
        else
        {
            if (existing.Stack.Count != state.Stack.Count)
                throw new InvalidOperationException($"Stack-height conflict in {method.FullName}, instruction {index}.");
            for (int local = 0; local < existing.Locals.Length; local++)
                if (existing.Locals[local].HasValue && existing.Locals[local] != state.Locals[local])
                { existing.Locals[local] = null; changed = true; }
            for (int item = 0; item < existing.Stack.Count; item++)
                if (existing.Stack[item].HasValue && existing.Stack[item] != state.Stack[item])
                { existing.Stack[item] = null; changed = true; }
        }
        if (changed && !queued[index])
        { queued[index] = true; pending.Enqueue(index); }
    }

    private void Transfer(int index, State state)
    {
        var instruction = instructions[index];
        if (instruction.OpCode == OpCodes.Leave)
        {
            // Preserve constants across cleanup only when no exited finally can
            // write them. Address-taken locals are already excluded from tracking.
            int destination = positions[(Instruction)instruction.Operand];
            state.Stack.Clear();
            foreach (var handler in method.Body.ExceptionHandlers)
            {
                if (handler.HandlerType != ExceptionHandlerType.Finally) continue;
                int start = positions[handler.TryStart];
                int end = handler.TryEnd == null ? instructions.Count : positions[handler.TryEnd];
                if (index < start || index >= end || destination >= start && destination < end) continue;
                int cleanupEnd = handler.HandlerEnd == null ? instructions.Count : positions[handler.HandlerEnd];
                for (int cleanup = positions[handler.HandlerStart]; cleanup < cleanupEnd; cleanup++)
                    if (instructions[cleanup].OpCode == OpCodes.Stloc)
                        state.Locals[((Local)instructions[cleanup].Operand).Index] = null;
            }
            Merge(destination, state);
            return;
        }
        if (instruction.OpCode == OpCodes.Br)
        { Merge(positions[(Instruction)instruction.Operand], state); return; }
        if (instruction.OpCode.FlowControl == FlowControl.Cond_Branch)
        {
            int count = instruction.OpCode == OpCodes.Switch || instruction.OpCode == OpCodes.Brtrue || instruction.OpCode == OpCodes.Brfalse ? 1 : 2;
            int?[] operands = state.Pop(count);
            if (TrySelect(instruction, operands, out Instruction? selected))
            {
                if (selected != null) Merge(positions[selected], state);
                else if (index + 1 < instructions.Count) Merge(index + 1, state);
                return;
            }
            if (instruction.Operand is Instruction target) Merge(positions[target], state);
            if (instruction.Operand is IList<Instruction> targets)
                foreach (var item in targets) Merge(positions[item], state);
            if (index + 1 < instructions.Count) Merge(index + 1, state);
            return;
        }

        if (instruction.IsLdcI4()) state.Stack.Add(instruction.GetLdcI4Value());
        else if (instruction.OpCode == OpCodes.Ldloc)
        {
            int local = ((Local)instruction.Operand).Index;
            state.Stack.Add(trackedLocals[local] ? state.Locals[local] : null);
        }
        else if (instruction.OpCode == OpCodes.Stloc)
        {
            int local = ((Local)instruction.Operand).Index;
            int? value = state.Pop(1)[0];
            state.Locals[local] = trackedLocals[local] ? StoredValue((Local)instruction.Operand, value) : null;
        }
        else if (instruction.OpCode == OpCodes.Dup) state.Stack.Add(state.Stack[^1]);
        else if (instruction.OpCode.Code is Code.Neg or Code.Not)
        {
            int? value = state.Pop(1)[0];
            state.Stack.Add(value.HasValue ? instruction.OpCode.Code == Code.Neg ? unchecked(-value.Value) : ~value.Value : null);
        }
        else if (instruction.OpCode.Code is Code.Add or Code.Sub or Code.Mul or Code.Xor or Code.And or Code.Or
            or Code.Shl or Code.Shr or Code.Shr_Un or Code.Ceq or Code.Cgt or Code.Clt or Code.Cgt_Un or Code.Clt_Un)
        {
            int?[] values = state.Pop(2);
            state.Stack.Add(values[0].HasValue && values[1].HasValue ? Evaluate(instruction.OpCode.Code, values[0]!.Value, values[1]!.Value) : null);
        }
        else
        {
            instruction.CalculateStackUsage(method.ReturnType.RemovePinnedAndModifiers().ElementType != ElementType.Void, out int pushes, out int pops);
            if (pops == -1) state.Stack.Clear();
            else state.Pop(pops);
            for (int item = 0; item < pushes; item++) state.Stack.Add(null);
        }
        if (instruction.OpCode.FlowControl is FlowControl.Return or FlowControl.Throw || instruction.OpCode == OpCodes.Jmp)
            return;
        if (index + 1 < instructions.Count) Merge(index + 1, state);
    }

    private static int Evaluate(Code code, int x, int y) => code switch
    {
        Code.Add => unchecked(x + y), Code.Sub => unchecked(x - y), Code.Mul => unchecked(x * y),
        Code.Xor => x ^ y, Code.And => x & y, Code.Or => x | y,
        Code.Shl => x << (y & 31), Code.Shr => x >> (y & 31), Code.Shr_Un => (int)((uint)x >> (y & 31)),
        Code.Ceq => x == y ? 1 : 0, Code.Cgt => x > y ? 1 : 0, Code.Clt => x < y ? 1 : 0,
        Code.Cgt_Un => (uint)x > (uint)y ? 1 : 0, Code.Clt_Un => (uint)x < (uint)y ? 1 : 0,
        _ => throw new ArgumentOutOfRangeException(nameof(code))
    };

    private static bool TrySelect(Instruction branch, int?[] values, out Instruction? destination)
    {
        destination = null;
        if (values.Any(value => !value.HasValue)) return false;
        int x = values[0]!.Value;
        if (branch.OpCode == OpCodes.Switch)
        {
            var targets = (IList<Instruction>)branch.Operand;
            if ((uint)x < targets.Count) destination = targets[x];
            return true;
        }
        int y = values.Length == 2 ? values[1]!.Value : 0;
        bool? take = branch.OpCode.Code switch
        {
            Code.Brtrue => x != 0, Code.Brfalse => x == 0,
            Code.Beq => x == y, Code.Bne_Un => x != y,
            Code.Bge => x >= y, Code.Bgt => x > y, Code.Ble => x <= y, Code.Blt => x < y,
            Code.Bge_Un => (uint)x >= (uint)y, Code.Bgt_Un => (uint)x > (uint)y,
            Code.Ble_Un => (uint)x <= (uint)y, Code.Blt_Un => (uint)x < (uint)y,
            _ => null
        };
        if (!take.HasValue) return false;
        if (take.Value) destination = (Instruction)branch.Operand;
        return true;
    }

    private sealed class State
    {
        internal int?[] Locals;
        internal List<int?> Stack = new();
        internal State(int localCount) => Locals = new int?[localCount];
        internal State Copy() => new(0) { Locals = (int?[])Locals.Clone(), Stack = new(Stack) };
        internal int?[] Pop(int count)
        {
            if (count > Stack.Count) throw new InvalidOperationException("Abstract stack underflow.");
            var values = Stack.GetRange(Stack.Count - count, count).ToArray();
            Stack.RemoveRange(Stack.Count - count, count);
            return values;
        }
    }
}
