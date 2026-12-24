using System.Text.Json;
using dnlib.DotNet;
using dnlib.DotNet.Emit;

if (args.Length != 3) throw new ArgumentException("Usage: DispatchRecoveryFixtures <fixture-assembly> <generated-assembly> <expectations.json>");
using var module = ModuleDefMD.Load(args[0]);
var fixture = module.Types.Single(type => type.Name == "FlowFixture");
var trace = fixture.Fields.Single(field => field.Name == "Trace");
var concat = module.Import(typeof(string).GetMethod(nameof(string.Concat), [typeof(string), typeof(string)])!);
var errorConstructor = module.Import(typeof(InvalidOperationException).GetConstructor([typeof(string)])!);
var expectations = new List<object>();

foreach (var mode in new[] { "Direct", "CopiesState", "ArithmeticStore", "OverflowStore", "MultipleStores", "PendingStore", "StackFloor", "TryFinally",
    "SideEffect", "AddressTaken", "UnknownBranch" })
{
    var method = new MethodDefUser("Synthetic" + mode, MethodSig.CreateStatic(module.CorLibTypes.Int32, module.CorLibTypes.Int32),
        MethodImplAttributes.IL | MethodImplAttributes.Managed, MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig)
    { Body = new CilBody { InitLocals = true } };
    fixture.Methods.Add(method);
    var body = method.Body;
    var instructions = body.Instructions;
    var seed = new Local(module.CorLibTypes.Int32);
    var state = new Local(module.CorLibTypes.Int32);
    body.Variables.Add(seed);
    body.Variables.Add(state);
    void Add(params Instruction[] items) { foreach (var item in items) instructions.Add(item); }
    void Trace(string value) => Add(Instruction.Create(OpCodes.Ldsfld, trace), Instruction.Create(OpCodes.Ldstr, value),
        Instruction.Create(OpCodes.Call, concat), Instruction.Create(OpCodes.Stsfld, trace));
    var nonpositive = Instruction.Create(OpCodes.Nop);
    var dispatch = Instruction.Create(OpCodes.Nop);
    var firstCase = Instruction.Create(OpCodes.Nop);
    var secondCase = Instruction.Create(OpCodes.Nop);
    var exit = Instruction.Create(OpCodes.Nop);
    var throwing = Instruction.Create(OpCodes.Ldstr, "fixture exception");
    if (mode == "AddressTaken") Add(Instruction.Create(OpCodes.Ldloca, state), Instruction.Create(OpCodes.Pop));
    if (mode == "StackFloor") Add(Instruction.Create(OpCodes.Ldarg_0));
    Add(Instruction.Create(OpCodes.Ldarg_0), Instruction.CreateLdcI4(0), Instruction.Create(OpCodes.Ble, nonpositive),
        Instruction.CreateLdcI4(mode == "OverflowStore" ? int.MaxValue : 1), Instruction.Create(OpCodes.Stloc, seed), Instruction.Create(OpCodes.Br, dispatch),
        nonpositive, Instruction.CreateLdcI4(mode == "OverflowStore" ? int.MinValue : 2), Instruction.Create(OpCodes.Stloc, seed), Instruction.Create(OpCodes.Br, dispatch), dispatch);
    if (mode == "SideEffect") Trace("dispatch;");
    Local tested = seed;
    if (mode != "Direct")
    {
        Add(Instruction.Create(OpCodes.Ldloc, seed));
        if (mode == "ArithmeticStore") Add(Instruction.CreateLdcI4(3), Instruction.Create(OpCodes.Mul), Instruction.CreateLdcI4(1), Instruction.Create(OpCodes.Add));
        if (mode == "OverflowStore") Add(Instruction.CreateLdcI4(1), Instruction.Create(OpCodes.Add));
        Add(Instruction.Create(OpCodes.Stloc, state));
        tested = state;
        if (mode == "MultipleStores")
            Add(Instruction.Create(OpCodes.Ldloc, seed), Instruction.CreateLdcI4(3), Instruction.Create(OpCodes.Mul),
                Instruction.CreateLdcI4(1), Instruction.Create(OpCodes.Add), Instruction.Create(OpCodes.Stloc, seed));
    }
    if (mode == "UnknownBranch") Add(Instruction.Create(OpCodes.Ldarg_0), Instruction.CreateLdcI4(4), Instruction.Create(OpCodes.Bgt, firstCase));
    else Add(Instruction.Create(OpCodes.Ldloc, tested), Instruction.CreateLdcI4(mode == "ArithmeticStore" ? 4 : mode == "OverflowStore" ? int.MinValue : 1), Instruction.Create(OpCodes.Beq, firstCase));
    Add(Instruction.Create(OpCodes.Br, secondCase));
    foreach (var (label, text) in new[] { (firstCase, "first;"), (secondCase, "second;") })
    {
        Add(label);
        if (mode != "PendingStore") Trace(text);
        if (mode == "TryFinally")
            Add(Instruction.Create(OpCodes.Ldarg_0), Instruction.CreateLdcI4(-7), Instruction.Create(OpCodes.Beq, throwing), Instruction.Create(OpCodes.Leave, exit));
        else
        {
            Add(Instruction.Create(OpCodes.Ldloc, tested));
            if (mode == "PendingStore")
                Add(Instruction.CreateLdcI4(label == firstCase ? 20 : 30), Instruction.Create(OpCodes.Stloc, state));
            if (mode == "MultipleStores") Add(Instruction.Create(OpCodes.Ldloc, seed), Instruction.Create(OpCodes.Add));
            if (mode != "StackFloor") Add(Instruction.Create(OpCodes.Ldarg_0));
            Add(Instruction.Create(OpCodes.Add));
            if (mode == "PendingStore") Add(Instruction.Create(OpCodes.Ldloc, state), Instruction.Create(OpCodes.Add));
            Add(Instruction.Create(OpCodes.Ret));
        }
    }
    if (mode == "TryFinally")
    {
        Add(throwing, Instruction.Create(OpCodes.Newobj, errorConstructor), Instruction.Create(OpCodes.Throw));
        var handler = Instruction.Create(OpCodes.Nop);
        Add(handler);
        Trace("finally;");
        Add(Instruction.Create(OpCodes.Ldloc, state), Instruction.CreateLdcI4(100), Instruction.Create(OpCodes.Add), Instruction.Create(OpCodes.Stloc, state),
            Instruction.Create(OpCodes.Endfinally), exit, Instruction.Create(OpCodes.Ldloc, state), Instruction.Create(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Add), Instruction.Create(OpCodes.Ret));
        body.ExceptionHandlers.Add(new ExceptionHandler(ExceptionHandlerType.Finally)
        { TryStart = instructions[0], TryEnd = handler, HandlerStart = handler, HandlerEnd = exit });
    }
    bool transforms = mode is not ("SideEffect" or "AddressTaken" or "UnknownBranch");
    expectations.Add(new { method = method.Name.String, mustSpecialize = transforms, mustPreserveStores = transforms && mode != "Direct" });
}

// This finite business loop used to permit repeated edge specialization. It must
// remain finite both in the transformation tool and when the result executes.
var loop = new MethodDefUser("SyntheticFiniteLoop", MethodSig.CreateStatic(module.CorLibTypes.Int32, module.CorLibTypes.Int32),
    MethodImplAttributes.IL | MethodImplAttributes.Managed, MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig)
{ Body = new CilBody { InitLocals = true } };
fixture.Methods.Add(loop);
var counter = new Local(module.CorLibTypes.Int32);
loop.Body.Variables.Add(counter);
var test = Instruction.Create(OpCodes.Ldloc, counter);
var increment = Instruction.Create(OpCodes.Ldloc, counter);
foreach (var item in new[] {
    Instruction.CreateLdcI4(0), Instruction.Create(OpCodes.Stloc, counter), Instruction.Create(OpCodes.Br, test),
    increment, Instruction.CreateLdcI4(1), Instruction.Create(OpCodes.Add), Instruction.Create(OpCodes.Stloc, counter), Instruction.Create(OpCodes.Br, test),
    test, Instruction.CreateLdcI4(1000), Instruction.Create(OpCodes.Blt, increment),
    Instruction.Create(OpCodes.Ldloc, counter), Instruction.Create(OpCodes.Ldarg_0), Instruction.Create(OpCodes.Add), Instruction.Create(OpCodes.Ret)
}) loop.Body.Instructions.Add(item);
expectations.Add(new { method = loop.Name.String, mustSpecialize = true, mustPreserveStores = true });

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[1]))!);
module.Write(args[1]);
File.WriteAllText(args[2], JsonSerializer.Serialize(expectations, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"Generated {expectations.Count} IL fixtures that exercise actual dispatch edges.");
