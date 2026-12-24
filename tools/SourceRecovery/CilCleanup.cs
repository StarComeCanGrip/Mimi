using dnlib.DotNet;
using dnlib.DotNet.Emit;

internal static class CilCleanup
{
    private static void Nop(Instruction instruction) { instruction.OpCode = OpCodes.Nop; instruction.Operand = null; }
    internal static int VerifyStack(MethodDef method)
    {
        var b = method.Body; var list = b.Instructions;
        var index = list.Select((x, i) => (x, i)).ToDictionary(p => p.x, p => p.i);
        var heights = new Dictionary<Instruction, int>(); var todo = new Queue<(Instruction, int)>(); int max = 0;
        void Add(Instruction? x, int height) { if (x != null) todo.Enqueue((x, height)); }
        Add(list[0], 0);
        foreach (var e in b.ExceptionHandlers) { Add(e.TryStart, 0); Add(e.HandlerStart, e.HandlerType == ExceptionHandlerType.Catch || e.HandlerType == ExceptionHandlerType.Filter ? 1 : 0); Add(e.FilterStart, 1); }
        while (todo.TryDequeue(out var item))
        {
            var (i, height) = item;
            if (heights.TryGetValue(i, out int old)) { if (old != height) throw new Exception($"Stack merge {old}/{height}: {method.FullName} [{index[i]}] {i}"); continue; }
            heights[i] = height; max = Math.Max(max, height);
            i.CalculateStackUsage(method.ReturnType.RemovePinnedAndModifiers().ElementType != ElementType.Void, out int pushes, out int pops);
            if (pops > height) throw new Exception($"Stack underflow {height}-{pops}: {method.FullName} [{index[i]}] {i}");
            height = (pops == -1 ? 0 : height - pops) + pushes; max = Math.Max(max, height);
            if ((i.OpCode == OpCodes.Ret || i.OpCode == OpCodes.Endfilter || i.OpCode == OpCodes.Endfinally) && height != 0) throw new Exception("Nonempty return stack: " + method.FullName);
            if (i.Operand is Instruction target) Add(target, height);
            if (i.Operand is IList<Instruction> targets) foreach (var t in targets) Add(t, height);
            var flow = i.OpCode.FlowControl;
            if (flow != FlowControl.Branch && flow != FlowControl.Return && flow != FlowControl.Throw && i.OpCode != OpCodes.Jmp && index[i] + 1 < list.Count) Add(list[index[i] + 1], height);
        }
        return max;
    }
    internal static bool Prune(CilBody b)
    {
        var list = b.Instructions;
        if (list.Count == 0) return false;
        var index = list.Select((x, i) => (x, i)).ToDictionary(p => p.x, p => p.i);
        var live = new HashSet<Instruction>(); var todo = new Stack<Instruction>(); todo.Push(list[0]);
        // Seed exception entries; do not infer that an exception cannot happen.
        foreach (var e in b.ExceptionHandlers) foreach (var x in new[] { e.TryStart, e.HandlerStart, e.FilterStart }) if (x != null) todo.Push(x);
        while (todo.TryPop(out var i))
        {
            if (!live.Add(i)) continue;
            if (i.Operand is Instruction t) todo.Push(t);
            if (i.Operand is IList<Instruction> ts) foreach (var x in ts) todo.Push(x);
            var f = i.OpCode.FlowControl;
            if (f == FlowControl.Branch || f == FlowControl.Return || f == FlowControl.Throw || i.OpCode == OpCodes.Jmp) continue;
            int n = index[i] + 1; if (n < list.Count) todo.Push(list[n]);
        }
        var boundaries = new HashSet<Instruction>();
        foreach (var e in b.ExceptionHandlers) foreach (var x in new[] { e.TryStart, e.TryEnd, e.HandlerStart, e.HandlerEnd, e.FilterStart }) if (x != null) boundaries.Add(x);
        bool changed = false;
        for (int n = list.Count - 1; n >= 0; n--) if (!live.Contains(list[n]))
        {
            if (boundaries.Contains(list[n])) { if (list[n].OpCode != OpCodes.Nop) { Nop(list[n]); changed = true; } }
            else { list.RemoveAt(n); changed = true; }
        }
        return changed;
    }
    internal static void CompactNops(CilBody b)
    {
        var map = new Dictionary<Instruction, Instruction>(); Instruction? next = null;
        for (int n = b.Instructions.Count - 1; n >= 0; n--)
        {
            var i = b.Instructions[n]; if (i.OpCode == OpCodes.Nop && next != null) map[i] = next; else next = i;
        }
        if (map.Count == 0) return;
        Instruction? M(Instruction? x) => x != null && map.TryGetValue(x, out var y) ? y : x;
        foreach (var i in b.Instructions)
        {
            if (i.Operand is Instruction t) i.Operand = M(t);
            else if (i.Operand is IList<Instruction> ts) for (int n = 0; n < ts.Count; n++) ts[n] = M(ts[n])!;
        }
        foreach (var e in b.ExceptionHandlers) { e.TryStart = M(e.TryStart); e.TryEnd = M(e.TryEnd); e.HandlerStart = M(e.HandlerStart); e.HandlerEnd = M(e.HandlerEnd); e.FilterStart = M(e.FilterStart); }
        for (int n = b.Instructions.Count - 1; n >= 0; n--) if (map.ContainsKey(b.Instructions[n])) b.Instructions.RemoveAt(n);
    }
}
