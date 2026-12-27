using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: WindowStartupChecks <path-to-Mimi.dll>");
    return 2;
}

try
{
    using var stream = File.OpenRead(args[0]);
    using var pe = new PEReader(stream);
    var checks = new StartupChecks(pe);
    return checks.Run() ? 0 : 1;
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                           BadImageFormatException or InvalidOperationException or ArgumentException)
{
    Console.Error.WriteLine($"ERROR {ex.Message}");
    return 2;
}

sealed class StartupChecks(PEReader pe)
{
    private const int MaxHelperDepth = 4;
    private const string WatcherStart = "BattleWatcher.Start";
    private const string SnapshotSubscription = "BattleWatcher.add_SnapshotChanged";
    private const string NetworkAdd = "NetworkChange.add_NetworkAvailabilityChanged";
    private const string NetworkRemove = "NetworkChange.remove_NetworkAvailabilityChanged";
    private const string NetworkHandler = "GameForm.jbrnUTY7N1";
    private const string Unsubscribe = "GameForm.UnsubscribeFromNetworkAvailability";

    // Other GameForm methods are startup actions or unrelated implementation details.
    private static readonly HashSet<string> StartupHelpers = new(StringComparer.Ordinal)
    {
        "ConfigureWindowChrome", "ApplyInitialWindowScale", "StartRecoveryTimer",
        "InitializeWindowResources", "ConfigurePrefetch", "BindAppearanceSettings", "BindTeamManagement",
        "InitializeWindowRuntime", "SubscribeToNetworkAvailability", "InitializeBattleWatcher",
        "ConfigureBattleWatcher", "LoadNonDeletableData", "BindBattleWatcherEvents",
        "StartWatcherDiagnostics", "InitializeBattleReader", "AttachFlashHost",
    };

    private static readonly (string Target, int Count)[] StartupCalls =
    [
        ("GameForm.InitializeGameViewport", 1),
        ("GameForm.CreateMergeWindowButton", 1),
        ("ClientAppearanceSettings.Apply", 1),
        ("CombatCountdownPatch.InstallInBackground", 1),
        ("LegacyLadderUiCleanup.StartInBackground", 1),
        ("LocalCacheProxy..ctor", 1),
        ("SceneCatalog.Load", 1),
        ("BattleWatcher..ctor", 1),
        ("BattleWatcher.SetCombatMode", 1),
        (WatcherStart, 1),
        (SnapshotSubscription, 1),
        ("BattleWatcher.add_SceneRequested", 1),
        ("BattleWatcher.add_SceneChanged", 1),
        ("NetworkChange.add_NetworkAvailabilityChanged", 1),
        ("GameForm.UpdateBattleRefreshRate", 1),
    ];

    private static readonly (string Target, int Count)[] DeferredTargets =
    [
        ("GameForm.LoadGame", 1),
        ("GameForm.OnBattleRefreshTick", 1),
        ("GameForm.OnMaintenanceTick", 1),
    ];

    private static readonly Dictionary<ushort, OpCode> Opcodes = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.FieldType == typeof(OpCode))
        .Select(field => (OpCode)field.GetValue(null)!)
        .ToDictionary(opcode => unchecked((ushort)opcode.Value));

    private readonly MetadataReader metadata = pe.GetMetadataReader();
    private readonly Dictionary<string, int> calls = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> deferred = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> bindings = new(StringComparer.Ordinal);
    private readonly HashSet<MethodDefinitionHandle> active = [];
    private readonly Dictionary<MethodDefinitionHandle, Dictionary<int, Instruction>> bodies = [];
    private bool startReached;
    private bool startBeforeSubscription;
    private TypeDefinitionHandle gameForm;

    public bool Run()
    {
        gameForm = metadata.TypeDefinitions.Single(handle =>
        {
            var type = metadata.GetTypeDefinition(handle);
            return metadata.StringComparer.Equals(type.Namespace, "MxClient.UI") &&
                   metadata.StringComparer.Equals(type.Name, "GameForm");
        });
        var methods = metadata.GetTypeDefinition(gameForm).GetMethods();
        bool hasSplitStartup = methods.Any(handle => IsStartupHelper(handle));
        var constructor = methods.Single(handle =>
        {
            var method = metadata.GetMethodDefinition(handle);
            if (!metadata.StringComparer.Equals(method.Name, ".ctor"))
                return false;
            var signature = metadata.GetBlobReader(method.Signature);
            return signature.ReadSignatureHeader().IsInstance && signature.ReadCompressedInteger() == 3;
        });

        VisitStartup(constructor, 0);
        Console.WriteLine("Scope: static call sites, delegate targets and normal-control-flow precedence. Mode reachability is outside this check.");
        var startupPass = Report("startup", StartupCalls, calls);
        var deferredPass = Report("deferred", DeferredTargets, deferred);
        FollowNormalFlow(constructor, subscribed: false, depth: 0);
        var orderPass = startReached && !startBeforeSubscription;
        string order = $"{SnapshotSubscription} before {WatcherStart}";
        if (orderPass)
            Console.WriteLine($"PASS order {order}");
        else if (hasSplitStartup)
            Console.WriteLine($"FAIL order {order}");
        else
            Console.WriteLine($"SKIP order {order} (legacy switch; static counts only)");
        bool lifecyclePass = CheckWindowLifecycle(methods, hasSplitStartup);
        return startupPass && deferredPass && lifecyclePass && (orderPass || !hasSplitStartup);
    }

    private bool CheckWindowLifecycle(MethodDefinitionHandleCollection methods, bool splitStartup)
    {
        bool pass = Report("startup", [("GameForm.LoadGame", 0), (NetworkRemove, 0)], calls);
        pass &= Report("startup binding",
        [
            ($"{NetworkAdd} -> {NetworkHandler}", 1),
            ($"{SnapshotSubscription} -> GameForm.QueueBattleRefresh", 1),
            ("Timer.add_Tick -> GameForm.OnBattleRefreshTick", 1),
            ("Timer.add_Tick -> GameForm.OnMaintenanceTick", 1),
            ("Form.add_Load -> GameForm.LoadGame", 1),
            ($"AppearanceSettingsPanel.add_l486f9Wh4E -> GameForm.{(splitStartup ? "RefreshWindowScale" : "iCXvS8L8fu")}", 1),
        ], bindings);

        var closed = FindMethod("OnFormClosed");
        pass &= ReportMethodCalls(closed, [("Form.OnFormClosed", 1)]);
        if (!splitStartup)
            return pass & CheckNetworkRemoval(closed);

        pass &= Report("startup",
        [
            ("GameForm.ApplyInitialWindowScale", 1),
            ("GameForm.RefreshWindowScale", 0),
            ("GameForm.ReleaseWindowCallbacks", 0),
            (Unsubscribe, 0),
            ("ResPrefetch.set_Busy", 1),
            ("MimiPresence.set_StateProvider", 1),
        ], calls);
        pass &= Report("startup binding", [("Component.add_Disposed -> GameForm.ReleaseWindowCallbacks", 1)], bindings);
        pass &= ReportMethodCalls(closed, [(Unsubscribe, 1), (NetworkRemove, 0)]);
        pass &= ReportMethodCalls(FindMethod("ReleaseWindowCallbacks"),
        [
            (Unsubscribe, 1),
            (NetworkRemove, 0),
            ("GameForm.TryReleaseWindowResource", 2),
            ("ResPrefetch.set_Busy", 1),
            ("MimiPresence.set_StateProvider", 1),
        ]);
        return pass & CheckNetworkRemoval(FindMethod("UnsubscribeFromNetworkAvailability"));

        MethodDefinitionHandle FindMethod(string name) =>
            methods.SingleOrDefault(handle => metadata.StringComparer.Equals(metadata.GetMethodDefinition(handle).Name, name));
    }

    private bool CheckNetworkRemoval(MethodDefinitionHandle method)
    {
        var removalBindings = new Dictionary<string, int>(StringComparer.Ordinal);
        if (!method.IsNil)
            CountBindings(method, removalBindings);
        bool pass = Report("release binding", [($"{NetworkRemove} -> {NetworkHandler}", 1)], removalBindings);
        return pass & ReportMethodCalls(method, [(NetworkRemove, 1)]);
    }

    private bool ReportMethodCalls(MethodDefinitionHandle method, (string Target, int Count)[] expected)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        if (!method.IsNil)
            foreach (var (opcode, target) in ReadMethodReferences(method))
                if (opcode == OpCodes.Call || opcode == OpCodes.Callvirt)
                    Increment(counts, MemberName(target));

        return Report(method.IsNil ? "missing method" : metadata.GetString(metadata.GetMethodDefinition(method).Name), expected, counts);
    }

    private void CountBindings(MethodDefinitionHandle method, Dictionary<string, int> counts)
    {
        var body = ReadBody(method);
        foreach (var pointer in body.Values)
        {
            // A method-group or capturing delegate is constructed immediately before the accessor.
            if (pointer.Opcode != OpCodes.Ldftn && pointer.Opcode != OpCodes.Ldvirtftn)
                continue;
            if (!body.TryGetValue(pointer.Next, out var creation) || creation.Opcode != OpCodes.Newobj ||
                !body.TryGetValue(creation.Next, out var accessor) ||
                (accessor.Opcode != OpCodes.Call && accessor.Opcode != OpCodes.Callvirt))
                continue;

            string name = MemberName(accessor.Target);
            if (!name.Contains(".add_", StringComparison.Ordinal) && !name.Contains(".remove_", StringComparison.Ordinal))
                continue;

            Increment(counts, $"{name} -> {MemberName(pointer.Target)}");
            if (name == "Form.add_Load" && pointer.Target.Kind == HandleKind.MethodDefinition)
                foreach (var (opcode, target) in ReadMethodReferences((MethodDefinitionHandle)pointer.Target))
                    if ((opcode == OpCodes.Call || opcode == OpCodes.Callvirt) && MemberName(target) == "GameForm.LoadGame")
                        Increment(counts, $"{name} -> GameForm.LoadGame");
        }
    }

    private void VisitStartup(MethodDefinitionHandle method, int depth)
    {
        if (depth > MaxHelperDepth || !active.Add(method))
            throw new InvalidOperationException("Startup helper recursion or depth limit exceeded.");

        CountBindings(method, bindings);
        foreach (var (opcode, target) in ReadMethodReferences(method))
        {
            if (opcode == OpCodes.Ldftn || opcode == OpCodes.Ldvirtftn)
            {
                VisitDelegate(target);
                continue;
            }

            var name = MemberName(target);
            Increment(calls, name);
            if (IsStartupHelper(target))
            {
                VisitStartup((MethodDefinitionHandle)target, depth + 1);
            }
        }

        active.Remove(method);
    }

    private bool IsStartupHelper(EntityHandle target)
    {
        if (target.Kind != HandleKind.MethodDefinition)
            return false;

        var method = metadata.GetMethodDefinition((MethodDefinitionHandle)target);
        return method.GetDeclaringType() == gameForm &&
               (method.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Private &&
               StartupHelpers.Contains(metadata.GetString(method.Name));
    }

    private HashSet<bool> FollowNormalFlow(MethodDefinitionHandle method, bool subscribed, int depth)
    {
        if (depth > MaxHelperDepth)
            throw new InvalidOperationException("Startup control-flow depth limit exceeded.");

        var body = ReadBody(method);
        var pending = new Queue<(int Offset, bool Subscribed)>();
        var seen = new HashSet<(int Offset, bool Subscribed)>();
        var returns = new HashSet<bool>();
        pending.Enqueue((0, subscribed));
        while (pending.TryDequeue(out var state))
        {
            if (!seen.Add(state))
                continue;
            if (!body.TryGetValue(state.Offset, out var instruction))
                throw new BadImageFormatException("Invalid IL branch target.");
            if (instruction.Opcode == OpCodes.Ret)
            {
                returns.Add(state.Subscribed);
                continue;
            }

            if (instruction.Opcode == OpCodes.Call || instruction.Opcode == OpCodes.Callvirt)
            {
                string name = MemberName(instruction.Target);
                if (name == WatcherStart)
                {
                    startReached = true;
                    startBeforeSubscription |= !state.Subscribed;
                }
                if (IsStartupHelper(instruction.Target))
                {
                    foreach (bool result in FollowNormalFlow((MethodDefinitionHandle)instruction.Target, state.Subscribed, depth + 1))
                        pending.Enqueue((instruction.Next, result));
                    continue;
                }
                if (name == SnapshotSubscription)
                    state.Subscribed = true;
            }

            var flow = instruction.Opcode.FlowControl;
            foreach (int target in instruction.Branches)
                pending.Enqueue((target, state.Subscribed));
            if (flow is not (FlowControl.Branch or FlowControl.Return or FlowControl.Throw))
                pending.Enqueue((instruction.Next, state.Subscribed));
        }
        return returns;
    }

    private void VisitDelegate(EntityHandle target)
    {
        var name = MemberName(target);
        if (DeferredTargets.Any(check => check.Target == name))
        {
            Increment(deferred, name);
            return;
        }

        if (target.Kind != HandleKind.MethodDefinition)
            return;

        var method = metadata.GetMethodDefinition((MethodDefinitionHandle)target);
        var owner = method.GetDeclaringType();
        while (!owner.IsNil && owner != gameForm)
            owner = metadata.GetTypeDefinition(owner).GetDeclaringType();
        if (owner != gameForm || method.RelativeVirtualAddress == 0)
            return;

        // A forwarding handler can wrap a method group in a lambda or a named method.
        foreach (var (opcode, called) in ReadMethodReferences((MethodDefinitionHandle)target))
        {
            if (opcode == OpCodes.Call || opcode == OpCodes.Callvirt)
                Increment(deferred, MemberName(called));
        }
    }

    private IEnumerable<(OpCode Opcode, EntityHandle Target)> ReadMethodReferences(MethodDefinitionHandle handle) =>
        ReadBody(handle).Values.Where(instruction => !instruction.Target.IsNil)
            .Select(instruction => (instruction.Opcode, instruction.Target));

    private Dictionary<int, Instruction> ReadBody(MethodDefinitionHandle handle)
    {
        if (bodies.TryGetValue(handle, out var cached))
            return cached;

        var method = metadata.GetMethodDefinition(handle);
        var il = pe.GetMethodBody(method.RelativeVirtualAddress).GetILReader();
        var instructions = new Dictionary<int, Instruction>();
        while (il.RemainingBytes > 0)
        {
            int offset = il.Offset;
            ushort key = il.ReadByte();
            if (key == 0xfe)
                key = (ushort)(0xfe00 | il.ReadByte());
            if (!Opcodes.TryGetValue(key, out var opcode))
                throw new BadImageFormatException($"Unknown IL opcode 0x{key:x4}.");

            if (opcode == OpCodes.Call || opcode == OpCodes.Callvirt || opcode == OpCodes.Newobj ||
                opcode == OpCodes.Ldftn || opcode == OpCodes.Ldvirtftn)
            {
                var target = MetadataTokens.EntityHandle(il.ReadInt32());
                if (target.Kind == HandleKind.MethodSpecification)
                    target = metadata.GetMethodSpecification((MethodSpecificationHandle)target).Method;
                instructions.Add(offset, new Instruction(opcode, il.Offset, target, []));
                continue;
            }

            if (opcode.OperandType is OperandType.ShortInlineBrTarget or OperandType.InlineBrTarget)
            {
                int delta = opcode.OperandType == OperandType.ShortInlineBrTarget ? il.ReadSByte() : il.ReadInt32();
                instructions.Add(offset, new Instruction(opcode, il.Offset, default, [il.Offset + delta]));
                continue;
            }
            if (opcode == OpCodes.Switch)
            {
                int tableSize = ReadSwitchSize(ref il);
                int next = il.Offset + tableSize;
                var targets = new int[tableSize / sizeof(int)];
                for (int index = 0; index < targets.Length; index++)
                    targets[index] = next + il.ReadInt32();
                instructions.Add(offset, new Instruction(opcode, next, default, targets));
                continue;
            }

            int size = opcode.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineField or OperandType.InlineI or
                    OperandType.InlineMethod or OperandType.InlineSig or OperandType.InlineString or
                    OperandType.InlineTok or OperandType.InlineType or OperandType.ShortInlineR => 4,
                _ => throw new BadImageFormatException($"Unknown operand for {opcode.Name}."),
            };
            if (size > il.RemainingBytes)
                throw new BadImageFormatException($"Truncated operand for {opcode.Name}.");
            il.Offset += size;
            instructions.Add(offset, new Instruction(opcode, il.Offset, default, []));
        }

        bodies.Add(handle, instructions);
        return instructions;
    }

    private sealed record Instruction(OpCode Opcode, int Next, EntityHandle Target, int[] Branches);

    private static int ReadSwitchSize(ref BlobReader il)
    {
        int count = il.ReadInt32();
        if (count < 0 || count > il.RemainingBytes / sizeof(int))
            throw new BadImageFormatException("Invalid IL switch table.");
        return count * sizeof(int);
    }

    private string MemberName(EntityHandle target)
    {
        if (target.Kind == HandleKind.MethodDefinition)
        {
            var method = metadata.GetMethodDefinition((MethodDefinitionHandle)target);
            return $"{TypeName(method.GetDeclaringType())}.{metadata.GetString(method.Name)}";
        }
        if (target.Kind == HandleKind.MemberReference)
        {
            var member = metadata.GetMemberReference((MemberReferenceHandle)target);
            return $"{TypeName(member.Parent)}.{metadata.GetString(member.Name)}";
        }
        throw new BadImageFormatException("Invalid IL method reference.");
    }

    private string TypeName(EntityHandle handle) => handle.Kind switch
    {
        HandleKind.TypeDefinition => metadata.GetString(metadata.GetTypeDefinition((TypeDefinitionHandle)handle).Name),
        HandleKind.TypeReference => metadata.GetString(metadata.GetTypeReference((TypeReferenceHandle)handle).Name),
        _ => "",
    };

    private static void Increment(Dictionary<string, int> counts, string name) =>
        counts[name] = counts.GetValueOrDefault(name) + 1;

    private static bool Report(string scope, (string Target, int Count)[] expected, Dictionary<string, int> actual)
    {
        bool pass = true;
        foreach (var (target, count) in expected)
        {
            int observed = actual.GetValueOrDefault(target);
            bool matches = observed == count;
            Console.WriteLine($"{(matches ? "PASS" : "FAIL")} {scope} {target} expected={count} actual={observed}");
            pass &= matches;
        }
        return pass;
    }
}
