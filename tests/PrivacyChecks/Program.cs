using System.Collections;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Nodes;

internal static class Program
{
    private static Assembly app = null!;
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static readonly List<string> checks = new();
    private static Type T(string name) => app.GetType(name, throwOnError: true)!;
    private static object? Call(Type type, string method, object? target, params object?[] args)
        => type.GetMethods(All).Single(m => m.Name == method && m.GetParameters().Length == args.Length).Invoke(target, args);
    private static object? Get(Type type, string property, object? target = null) => type.GetProperty(property, All)!.GetValue(target);
    private static void Check(bool value, string name)
    {
        if (!value) throw new InvalidOperationException("FAILED: " + name);
        checks.Add(name);
    }
    private static async Task<object?> Result(object task)
    {
        await ((Task)task).WaitAsync(TimeSpan.FromSeconds(5));
        return task.GetType().GetProperty("Result")?.GetValue(task);
    }

    [STAThread]
    private static int Main(string[] args)
    {
        string output = Path.GetFullPath(args[0]);
        string report = Path.GetFullPath(args[1]);
        string temporary = Path.Combine(Path.GetTempPath(), "tianji-privacy-check-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporary);
        try
        {
            AssemblyLoadContext.Default.Resolving += (_, name) =>
            {
                string file = Path.Combine(output, name.Name + ".dll");
                return File.Exists(file) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(file) : null;
            };
            app = Assembly.LoadFrom(Path.Combine(output, "Mimi.dll"));
            VerifyHiddenModelUi();
            // Control creation installs a UI context; these headless async checks have no message loop.
            SynchronizationContext.SetSynchronizationContext(null);
            Run(output, temporary).GetAwaiter().GetResult();
            string json = JsonSerializer.Serialize(new { passed = true, output = Path.GetRelativePath(Directory.GetCurrentDirectory(), output), checks = checks.Count, details = checks }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(report, json);
            Console.WriteLine(json);
            return 0;
        }
        catch (Exception ex)
        {
            string json = JsonSerializer.Serialize(new { passed = false, output = Path.GetRelativePath(Directory.GetCurrentDirectory(), output), checks = checks.Count, details = checks, error = ex.ToString() }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(report, json);
            Console.WriteLine(json);
            return 1;
        }
        finally { Directory.Delete(temporary, recursive: true); }
    }

    private static void VerifyHiddenModelUi()
    {
        var tabs = ((IEnumerable)Call(T("MxClient.UI.GameForm"), "AvailableAssistantTabs", null)!).Cast<object>()
            .Select(tab => (string)tab.GetType().GetField("TabName", All)!.GetValue(tab)!).ToArray();
        Check(!tabs.Contains("改模助手") && tabs.Contains("对战助手") && tabs.Contains("宠物助手"),
            "model replacement tab hidden while battle and pet tabs remain");
        Check(tabs.Count(text => text == "学习声明") == 1,
            "learning disclaimer has one permanent navigation entry");
        using var help = (System.Windows.Forms.Form)Activator.CreateInstance(T("MxClient.UI.Recovered.HelpForm"))!;
        string helpText = help.Controls.OfType<System.Windows.Forms.TextBox>().Single().Text;
        Check(help.Text.Contains("免责声明") && helpText.IndexOf("学习用途与免责声明", StringComparison.Ordinal) < helpText.IndexOf("当前版本", StringComparison.Ordinal)
            && helpText.Contains("不以本项目盈利") && helpText.Contains("不销售本软件") && helpText.Contains("不排除依法应承担的责任"),
            "first-run help separates maintainer purpose from recipient rights and responsibility");
        Check(help.Controls.OfType<System.Windows.Forms.Button>().Any(button => button.Text == "MIT 许可与来源"),
            "help exposes offline MIT license and source notice");
        using var mitReader = new StreamReader(app.GetManifestResourceStream("Mimi.MitLicense")!);
        string mit = mitReader.ReadToEnd();
        Check(mit.Contains("Permission is hereby granted, free of charge") && mit.Contains("sublicense, and/or sell")
            && mit.Contains("THE SOFTWARE IS PROVIDED \"AS IS\"") && mit.Contains("copies or substantial portions of the Software"),
            "embedded MIT includes grant, distribution notice condition, and warranty disclaimer");
        using var scopeReader = new StreamReader(app.GetManifestResourceStream("Mimi.LicenseNotice")!);
        string scope = scopeReader.ReadToEnd();
        Check(scope.Contains("MIT License") && scope.Contains("原授权及再分发条件待核实")
            && scope.Contains("闭源发布") && scope.Contains("第三方修改版不代表维护者")
            && helpText.Contains("不限制他人的用途或商业模式"),
            "MIT scope allows commercial and closed-source uses while preserving third-party rights and version responsibility");
        using var panel = (System.Windows.Forms.Control)Activator.CreateInstance(T("MxClient.UI.Recovered.CommonActionsPanel"),
            new object?[] { null, new Action<string>(_ => { }), new Action(() => { }) })!;
        var labels = new List<string>();
        void Visit(System.Windows.Forms.Control control)
        {
            labels.Add(control.Text);
            foreach (System.Windows.Forms.Control child in control.Controls) Visit(child);
        }
        Visit(panel);
        Check(!labels.Any(text => text.Contains("改模")) && labels.Contains("修复白屏"),
            "model replacement shortcut hidden while other shortcuts remain");
    }

    private static async Task Run(string output, string temporary)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        string endpoint = $"http://127.0.0.1:{port}";
        // Positive control: no firewall is used for these transport checks.
        using (var probe = new TcpClient())
        {
            await probe.ConnectAsync(IPAddress.Loopback, port);
            using var accepted = await listener.AcceptTcpClientAsync();
            Check(accepted.Connected, "loopback listener accepts real connections");
        }
        Environment.SetEnvironmentVariable("TIANJI_LICENSE_URL", endpoint);
        Environment.SetEnvironmentVariable("TIANJI_UPDATE_URL", endpoint);
        Environment.SetEnvironmentVariable("TIANJI_HTTP_PROXY", endpoint);
        string cache = Path.Combine(temporary, "cached-license.json");
        File.WriteAllText(cache, "{\"token\":\"synthetic-test-token\",\"policyEnforced\":true,\"minClient\":\"9999.0\"}");
        Environment.SetEnvironmentVariable("TIANJI_LICENSE_CACHE", cache);

        var policy = T("MxClient.Core.Privacy.LocalTestPrivacy");
        Check((bool)Get(policy, "OperatorServicesDisabled")!, "privacy policy enabled");
        var configType = T("MxClient.Core.Server.MimiServerConfig");
        configType.GetProperty("RuntimePreferredBaseUrl")!.SetValue(null, endpoint);
        configType.GetProperty("RuntimePreferredUpdateBaseUrl")!.SetValue(null, endpoint);
        var settingsType = T("MxClient.Core.AppConfig");
        var settings = Activator.CreateInstance(settingsType)!;
        var remodelType = T("MxClient.Core.Combat.RemodelConfig");
        object legacyRemodel = Call(remodelType, "FromJson", null,
            "{\"Enabled\":true,\"MineLook\":1,\"RivalLook\":1,\"Rules\":[{\"From\":123,\"To\":456}],\"Looks\":[{\"Pet\":456,\"Skin\":2}]}")!;
        Check(!(bool)Get(remodelType, "Active", legacyRemodel)! && (bool)Get(remodelType, "Enabled", legacyRemodel)!,
            "saved model rules remain readable but inactive in Mimi");
        byte[] modelPacket = new byte[29];
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(modelPacket.AsSpan(0), 38183);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(modelPacket.AsSpan(4), 720927);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16BigEndian(modelPacket.AsSpan(18), 9);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(modelPacket.AsSpan(25), 123);
        byte[] expectedPacket = (byte[])modelPacket.Clone();
        var remodelWire = T("MxClient.Core.Combat.RemodelWire");
        Check((int)Call(remodelWire, "RewriteBuffer", null, modelPacket, legacyRemodel)! == 0 && modelPacket.SequenceEqual(expectedPacket),
            "normal packet entry leaves model bytes unchanged despite enabled legacy rules");
        Check((int)Call(remodelWire, "RewriteUpgrade", null, expectedPacket, 20, 9, legacyRemodel)! == 1 &&
              System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(expectedPacket.AsSpan(25)) == 456,
            "original model implementation retained for source developers and test positive control");
        var community = T("MxClient.Core.CommunityLinks");
        string defaultInvitation = (string)Call(community, "ResolveInvitation", null, settings)!;
        Check(defaultInvitation.Contains("uin=1084767128&") &&
              (string)Get(settingsType, "QqGroup", settings)! == "1084767128", "fresh configuration invites the new QQ group");
        const BindingFlags privateStatic = BindingFlags.NonPublic | BindingFlags.Static;
        Type[] profileSignature = [typeof(string)];
        var parseProfile = settingsType.GetMethod("ParseProfile", privateStatic, null, profileSignature, null)
            ?? settingsType.GetMethod("a9vyIvU9bh1", privateStatic, null, profileSignature, null)
            ?? throw new MissingMethodException(settingsType.FullName, "ParseProfile");
        foreach (string oldLink in new[] { "https://qm.qq.com/q/UvdB0sNTyK", "https://qm.qq.com/q/IicIrycziU" })
        {
            string oldJson = JsonSerializer.Serialize(new { config = new { QqGroup = "1125266802", QqGroupUrl = oldLink, QqGroupKey = "old-key" } });
            object migrated = parseProfile.Invoke(null, new object[] { oldJson })!;
            Check((string)Call(community, "ResolveInvitation", null, migrated)! == defaultInvitation,
                "legacy QQ invitation migrates: " + oldLink);
        }
        object customCommunity = parseProfile.Invoke(null, new object[]
        {
            "{\"config\":{\"QqGroup\":\"123456789\",\"QqGroupUrl\":\"https://example.invalid/community\"}}"
        })!;
        Check((string)Call(community, "ResolveInvitation", null, customCommunity)! == "https://example.invalid/community",
            "custom community link remains configurable for forks");
        settingsType.GetProperty("QqGroupUrl")!.SetValue(customCommunity, "");
        Check(((string)Call(community, "ResolveInvitation", null, customCommunity)!).Contains("uin=123456789&"),
            "custom numeric QQ group is reachable without a URL");
        settingsType.GetProperty("QqGroupKey")!.SetValue(customCommunity, "test key");
        Check((string)Call(community, "ResolveInvitation", null, customCommunity)! == "https://qm.qq.com/cgi-bin/qm/qr?k=test%20key",
            "custom QQ invitation key is encoded");
        foreach (string removedType in new[] { "MxClient.Startup.FlashPrintGuardHost", "MxClient.Interop.FlashPrintMenuGuard", "MxClient.Interop.GameClientProcessMatcher" })
            Check(app.GetType(removedType) is null, "removed cross-process print component: " + removedType);
        Check(app.GetName().Version == new Version(78, 91, 0, 0) &&
              app.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion == "78.91",
            "assembly and display versions match the versioned executable");
        var legacySettings = JsonSerializer.Deserialize("{\"TianjiChatEnabled\":true,\"TianjiChatDefaultApplied\":true,\"TianjiChatOptInMigrated\":true,\"TianjiCounterDisplayOrder\":[\"test\"]}", settingsType)!;
        Check((bool)Get(settingsType, "MimiChatEnabled", legacySettings)! &&
              (bool)Get(settingsType, "MimiChatDefaultApplied", legacySettings)! &&
              (bool)Get(settingsType, "MimiChatOptInMigrated", legacySettings)! &&
              ((IEnumerable)Get(settingsType, "MimiCounterDisplayOrder", legacySettings)!).Cast<object>().Single().Equals("test"),
              "renamed settings load legacy JSON keys");
        using (var serializedSettings = JsonDocument.Parse(JsonSerializer.Serialize(legacySettings, settingsType)))
            Check(serializedSettings.RootElement.GetProperty("TianjiChatEnabled").GetBoolean() &&
                  !serializedSettings.RootElement.TryGetProperty("MimiChatEnabled", out _),
                  "renamed settings preserve the existing configuration format");
        settingsType.GetProperty("PreferredLicenseBaseUrl")!.SetValue(settings, endpoint);
        settingsType.GetProperty("PreferredLicenseBaseUrlAt")!.SetValue(settings, DateTimeOffset.UtcNow);
        Check(Get(configType, "LicenseBaseUrl") is null && Get(configType, "UpdateBaseUrl") is null, "environment and runtime endpoint overrides remain disabled");
        Check(!((IEnumerable)Call(configType, "LicenseBaseUrlCandidates", null, settings)!).Cast<object>().Any(), "cached and backup license endpoints disabled");
        Check(!((IEnumerable)Call(configType, "UpdateBaseUrls", null)!).Cast<object>().Any(), "update endpoint list empty");

        var transport = T("MxClient.Core.Privacy.OperatorServiceHttpClient");
        using (var client = (HttpClient)Activator.CreateInstance(transport)!)
        {
            bool blocked = false;
            try { await client.GetAsync(endpoint); } catch (HttpRequestException ex) { blocked = ex.Message.Contains("本地测试"); }
            Check(blocked, "async request blocked with privacy reason");
            blocked = false;
            try { using var response = client.Send(new HttpRequestMessage(HttpMethod.Get, endpoint)); } catch (HttpRequestException ex) { blocked = ex.Message.Contains("本地测试"); }
            Check(blocked, "synchronous request blocked with privacy reason");
        }
        int serviceClientCount = 0;
        foreach (string name in new[] {
            "MxClient.Core.Server.MimiNotesClient", "MxClient.Core.Server.MimiUpdateClient", "MxClient.Core.Server.MimiUpdatePrompt",
            "MxClient.Core.Server.Recovered.ChatApiClient", "MxClient.Core.Server.Recovered.GroupVerificationClient",
            "MxClient.Core.Server.Recovered.HuiyingApiClient", "MxClient.Core.Server.Recovered.QueryAssistantClient",
            "MxClient.Core.Diag.ReplayUploader", "MxClient.Core.Update.SelfUpdate" })
        {
            Type type = T(name);
            RuntimeHelpers.RunClassConstructor(type.TypeHandle);
            foreach (var field in type.GetFields(All).Where(f => f.IsStatic && typeof(HttpClient).IsAssignableFrom(f.FieldType)))
            {
                if (field.GetValue(null) is not HttpClient client) continue;
                Check(client.GetType() == transport, name + "." + field.Name + " uses blocked transport");
                bool blocked = false;
                try { await client.GetAsync(endpoint); } catch (HttpRequestException ex) { blocked = ex.Message.Contains("本地测试"); }
                Check(blocked, name + " rejects actual send");
                serviceClientCount++;
            }
        }
        var license = T("MxClient.Core.Server.MimiServerLicense");
        var licenseClient = (HttpClient)Call(license, "GSdykb3vUkT", null)!;
        Check(licenseClient.GetType() == transport, "license factory uses blocked transport");
        Check(serviceClientCount >= 9, "operator service static clients covered");
        Check(!(bool)Get(license, "Enabled")! && Get(license, "Current") is null && Call(license, "Load", null) is null, "license and cached token remain inactive");
        Check((bool)Call(license, "IsClientSupported", null, "0.0.0")!, "cached minimum-version directive does not gate local test");
        foreach (string name in new[] { "OpenAsync", "EnsureOpenAsync", "VerifyAsync", "HeartbeatAsync" })
            await Result(Call(license, name, null, "0.0.0", CancellationToken.None)!);
        Check(true, "license calls return promptly while disabled");

        var consent = T("MxClient.Core.Server.Recovered.SharedDataConsentManager");
        var acceptance = Activator.CreateInstance(T("MxClient.Core.Replay.SharedDataAcceptance"), 2, DateTimeOffset.UtcNow, true, true, false, true)!;
        var dictionary = (IDictionary)Get(settingsType, "SharedDataAcceptances", settings)!;
        dictionary[(uint)12345678] = acceptance;
        Check(Call(consent, "DYryAMEG4GR", null, settings, (uint)12345678, null) is null, "old upload consent is ignored");
        foreach (object access in Enum.GetValues(T("MxClient.Core.Server.Recovered.SharedDataAccess")))
            Check(Call(consent, "iDRyAcUN9Lu", null, settings, (uint)12345678, access) is null, "no shared-data permit for " + access);
        string settingsPath = Path.Combine(temporary, "settings.json");
        File.WriteAllText(settingsPath, "do-not-change");
        Call(consent, "Qo4yAxEFnkS", null, settings, (uint)87654321, settingsPath);
        Call(consent, "pnbyASLw2fS", null, settings, (uint)87654321, true, settingsPath);
        Check(File.ReadAllText(settingsPath) == "do-not-change" && !dictionary.Contains((uint)87654321), "defaults do not create upload consent or write config");
        Check((bool)(await Result(Call(T("MxClient.Core.Diag.ReplayUploader"), "uKygrvL4VfF", null, "unused", null)!))! == false, "replay upload disabled before reading file");

        var presence = T("MxClient.Core.Server.MimiPresence");
        bool terminateEvent = false;
        Action<string> handler = _ => terminateEvent = true;
        presence.GetEvent("TerminateRequested")!.AddEventHandler(null, handler);
        Call(presence, "Start", null);
        Call(presence, "BeatNow", null);
        Check((string)Call(presence, "bhcy2iCfBgH", null)! == "", "public IP lookup disabled");
        await Result(Call(presence, "Jwwy2dEUWLd", null)!);
        await Result(Call(presence, "iZ5y2eEcwJg", null)!);
        Call(presence, "i0Fy24Hinw9", null, "synthetic remote termination");
        Check(!terminateEvent, "remote termination does not raise shutdown event");
        presence.GetEvent("TerminateRequested")!.RemoveEventHandler(null, handler);
        Call(presence, "i0Fy24Hinw9", null, "synthetic remote termination without subscribers");
        Call(T("MxClient.Startup.ApplicationStartup"), "zMEGUQmaeu", null, "synthetic remote termination");
        Check(true, "remote exit paths return without terminating process");
        // These disabled entrypoints must return before accessing any UI or account state.
        var formType = T("MxClient.UI.GameForm");
        var dormantForm = RuntimeHelpers.GetUninitializedObject(formType);
        Call(formType, "bpnnzkHUkh", dormantForm, (uint)12345678, "87654321");
        Check(true, "stale operator QQ mismatch cannot terminate local test");
        Check(Call(formType, "lBrlUFLaWE", dormantForm, (uint)12345678) is null, "cached Huiying consent is ignored");
        Call(formType, "MPqlw9vZtN", dormantForm, new object?[] { null });
        Check(true, "cloud profile collector does not attach to battle watcher");
        Check(presence.GetField("U7ey2q2f3bH", All)!.GetValue(null) is null, "heartbeat timer not started");
        Check(!((Lazy<Task>)presence.GetField("O3ky2VIIR7s", All)!.GetValue(null)!).IsValueCreated, "public IP lazy task not started");

        var updates = T("MxClient.Core.Data.Update.UpdateService");
        var updateService = Get(updates, "Default")!;
        Call(updates, "StartBackground", updateService, true);
        var outcome = await Result(Call(updates, "RunAsync", updateService, CancellationToken.None)!);
        Check(Get(outcome!.GetType(), "Phase", outcome)!.ToString() == "Disabled", "data updates disabled even when forced");
        var selfUpdate = T("MxClient.Core.Update.SelfUpdate");
        Check(await Result(Call(selfUpdate, "CheckAsync", null, "0", "stable", CancellationToken.None)!) is null, "self-update check disabled");
        Check(await Result(Call(selfUpdate, "DownloadAsync", null, "stable", null, CancellationToken.None)!) is null, "self-update download disabled");
        Check(!(bool)Call(selfUpdate, "ApplyAndRestart", null, new object?[] { null })!, "cached self-update cannot execute");
        var autoUpdate = T("MxClient.Core.Update.AutoUpdate");
        object?[] applyArguments = { null, Path.Combine(temporary, "unused.exe"), 0, null };
        Check(!(bool)Call(autoUpdate, "ApplyAndRestart", null, applyArguments)! && ((string)applyArguments[3]!).Contains("本地测试"), "auto-update apply rejected with reason");
        Check((int)Call(autoUpdate, "ApplyFromCommandLine", null, new string[] { "--apply-update" }, null)! != 0, "command-line updater disabled");
        foreach (var invocation in new[] { ("FetchAsync", new object?[] { "0", "stable", CancellationToken.None }), ("DownloadAsync", new object?[] { null, null, CancellationToken.None }) })
        {
            bool disabled = false;
            try { await Result(Call(autoUpdate, invocation.Item1, null, invocation.Item2)!); }
            catch (Exception ex) when (ex.GetType().Name == "AutoUpdateException") { disabled = ex.Message.Contains("本地测试"); }
            Check(disabled, "auto-update " + invocation.Item1 + " disabled");
        }

        string data = Path.Combine(output, "data");
        var gameData = T("MxClient.Core.GameData");
        string defaultData = (string)Get(gameData, "DefaultDataDirectory")!;
        Check(!Directory.Exists(defaultData), "test host starts without an external database");
        Check((bool)Call(gameData, "Initialize", null, null, true, null)!, "default startup loads embedded database");
        Check(!Directory.Exists(defaultData) && ((string)Get(gameData, "StatusText")!).Contains("内置数据库"),
            "embedded startup does not extract files and reports its source");
        var codex = T("MxClient.Core.Combat.Codex");
        Check((int)Get(codex, "SkillCount")! > 4000 && (int)Get(codex, "TalentCount")! > 100,
            "embedded skill descriptions and talents load");
        Check((bool)Call(gameData, "Initialize", null, data, true, null)!, "local game data initializes");
        object catalog = Get(gameData, "Current")!;
        Check((int)Get(catalog.GetType(), "SkillCount", catalog)! > 4000 && (int)Get(catalog.GetType(), "SpiritCount", catalog)! > 6000, "external skill and pet tables loaded");
        string editableData = Path.Combine(temporary, "data");
        Directory.CreateDirectory(editableData);
        foreach (string file in Directory.GetFiles(data, "*.json")) File.Copy(file, Path.Combine(editableData, Path.GetFileName(file)));
        string skillsFile = Path.Combine(editableData, "spirit_skills.json");
        string spiritsFile = Path.Combine(editableData, "spirits.json");
        var skills = JsonNode.Parse(File.ReadAllText(skillsFile))!.AsArray();
        var spirits = JsonNode.Parse(File.ReadAllText(spiritsFile))!.AsArray();
        uint skillId = skills[0]!["id"]!.GetValue<uint>();
        uint spiritId = spirits[0]!["id"]!.GetValue<uint>();
        skills[0]!["name"] = "External skill test";
        skills[0]!["ppMax"] = 37;
        spirits[0]!["name"] = "External pet test";
        File.WriteAllText(skillsFile, skills.ToJsonString());
        File.WriteAllText(spiritsFile, spirits.ToJsonString());
        Check((bool)Call(gameData, "Initialize", null, editableData, true, null)!, "edited external JSON loads without recompilation");
        catalog = Get(gameData, "Current")!;
        object editedSkill = Call(catalog.GetType(), "Skill", catalog, skillId)!;
        object editedSpirit = Call(catalog.GetType(), "Spirit", catalog, spiritId)!;
        Check((string)Get(editedSkill.GetType(), "Name", editedSkill)! == "External skill test" && (int)Get(editedSkill.GetType(), "PpMax", editedSkill)! == 37, "external skill name and PP changes take effect");
        Check((string)Get(editedSpirit.GetType(), "Name", editedSpirit)! == "External pet test", "external pet changes take effect");
        Check((string)Get(gameData, "SourceDir")! == editableData, "actual loaded data directory reported");
        File.WriteAllText(skillsFile, "{invalid json");
        Check(!(bool)Call(gameData, "Initialize", null, editableData, true, null)!
            && ReferenceEquals(Get(gameData, "Current"), catalog)
            && (string)Get(gameData, "SourceDir")! == editableData
            && ((string)Get(gameData, "StatusText")!).Contains("spirit_skills.json")
            && ((string)Get(gameData, "UpdateNote")!).Contains("沿用原资料"),
            "invalid skill reload identifies the file and retains the last complete catalog");
        File.Delete(skillsFile);
        Check((bool)Call(gameData, "Initialize", null, editableData, true, null)!, "missing external table uses embedded data");
        catalog = Get(gameData, "Current")!;
        editedSkill = Call(catalog.GetType(), "Skill", catalog, skillId)!;
        editedSpirit = Call(catalog.GetType(), "Spirit", catalog, spiritId)!;
        Check((string)Get(editedSkill.GetType(), "Name", editedSkill)! != "External skill test"
            && (string)Get(editedSpirit.GetType(), "Name", editedSpirit)! == "External pet test"
            && !File.Exists(skillsFile), "per-table fallback retains external pet edits without creating missing files");
        File.Copy(Path.Combine(data, "spirit_skills.json"), skillsFile);
        Check((bool)Call(gameData, "Initialize", null, editableData, true, null)!, "restoring external file restores loading");

        string partialData = Path.Combine(temporary, "partial-data");
        Directory.CreateDirectory(partialData);
        File.Copy(spiritsFile, Path.Combine(partialData, "spirits.json"));
        var descriptions = JsonNode.Parse(File.ReadAllText(Path.Combine(data, "skill_desc.json")))!.AsObject();
        var talents = JsonNode.Parse(File.ReadAllText(Path.Combine(data, "talents.json")))!.AsObject();
        string descriptionId = descriptions.First().Key, talentId = talents.First().Key;
        descriptions[descriptionId]!["name"] = "External description test";
        descriptions[descriptionId]!["desc"] = "Edited description";
        talents[talentId]!["name"] = "External talent test";
        talents[talentId]!["des"] = "Edited talent";
        File.WriteAllText(Path.Combine(partialData, "skill_desc.json"), descriptions.ToJsonString());
        File.WriteAllText(Path.Combine(partialData, "talents.json"), talents.ToJsonString());
        Check((bool)Call(gameData, "Initialize", null, partialData, true, null)!, "partial external database loads");
        object description = Call(codex, "SkillDesc", null, uint.Parse(descriptionId))!;
        object talent = Call(codex, "TalentDesc", null, ushort.Parse(talentId))!;
        Check((string)Get(description.GetType(), "Name", description)! == "External description test"
            && (string)Get(description.GetType(), "Desc", description)! == "Edited description"
            && (string)Get(talent.GetType(), "Name", talent)! == "External talent test"
            && (string)Get(talent.GetType(), "Des", talent)! == "Edited talent",
            "forced reload applies edited skill descriptions and talents");
        string[] externalFiles = Directory.GetFiles(partialData).Order().ToArray();
        byte[][] externalContents = externalFiles.Select(File.ReadAllBytes).ToArray();
        Check((bool)Call(gameData, "Initialize", null, partialData, true, null)!
            && Directory.GetFiles(partialData).Order().SequenceEqual(externalFiles)
            && externalFiles.Select((file, i) => File.ReadAllBytes(file).SequenceEqual(externalContents[i])).All(equal => equal),
            "loading neither overwrites overrides nor materializes missing tables");
        catalog = Get(gameData, "Current")!;
        description = Call(codex, "SkillDesc", null, uint.Parse(descriptionId))!;
        talent = Call(codex, "TalentDesc", null, ushort.Parse(talentId))!;
        File.WriteAllText(Path.Combine(partialData, "talents.json"), "{broken");
        Check(!(bool)Call(gameData, "Initialize", null, partialData, true, null)!
            && ReferenceEquals(Get(gameData, "Current"), catalog)
            && ReferenceEquals(Call(codex, "SkillDesc", null, uint.Parse(descriptionId)), description)
            && ReferenceEquals(Call(codex, "TalentDesc", null, ushort.Parse(talentId)), talent)
            && ((string)Get(gameData, "StatusText")!).Contains("talents.json"),
            "malformed talent reload identifies the file without replacing any part of the active generation");
        string absentData = Path.Combine(temporary, "no-data");
        Check((bool)Call(gameData, "Initialize", null, absentData, true, null)! && !Directory.Exists(absentData),
            "missing override directory loads embedded data without disk writes");
        description = Call(codex, "SkillDesc", null, uint.Parse(descriptionId))!;
        talent = Call(codex, "TalentDesc", null, ushort.Parse(talentId))!;
        Check((string)Get(description.GetType(), "Name", description)! != "External description test"
            && (string)Get(talent.GetType(), "Name", talent)! != "External talent test",
            "switching back to embedded data clears old codex overrides");
        var spiritType = T("MxClient.Core.Combat.SpiritState");
        var spirit = Activator.CreateInstance(spiritType)!;
        Check(Call(spiritType, "KnownPpAt", spirit, 0) is null, "unknown PP stays unknown");
        Call(spiritType, "SetKnownPp", spirit, 0, (byte)10);
        Check((byte)Call(spiritType, "KnownPpAt", spirit, 0)! == 10, "packet-known PP stored locally");
        Call(spiritType, "PreviewSkillUse", spirit, 0);
        Check((byte)Call(spiritType, "DisplayPpAt", spirit, 0)! == 9, "local one-use PP prediction preserved");
        Call(spiritType, "SetKnownPp", spirit, 0, (byte)7);
        Check((byte)Call(spiritType, "DisplayPpAt", spirit, 0)! == 7, "new packet PP corrects prediction");
        Call(spiritType, "SetKnownPp", spirit, 0, (byte)0);
        Call(spiritType, "PreviewSkillUse", spirit, 0);
        Check((byte)Call(spiritType, "DisplayPpAt", spirit, 0)! == 0, "PP prediction never drops below zero");
        Check(!listener.Pending(), "zero operator TCP connections after all request attempts");
    }
}
