using System.Collections;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.Json;
using MxClient.Core.Combat;
using MxClient.Core.Replay;

internal static partial class Program
{
    private static void CheckBattleSelection()
    {
        const BindingFlags members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
        Assembly app = typeof(ReplayPlan).Assembly;
        var recordings = app.GetType("MxClient.Core.Replay.ReplayRecording", true)!;
        var native = app.GetType("MxClient.Core.Media.NativeReplayPlanBuilder", true)!;
        var pickerType = app.GetType("MxClient.UI.ReplayBattleSelectionForm", true)!;
        var panelType = app.GetType("MxClient.UI.Recovered.BattleRecordingPanel", true)!;
        var directory = Directory.CreateTempSubdirectory("Mimi-ReplaySelection-");
        try
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            string source = Path.Combine(directory.FullName, "three-battles.jsonl");
            string header1 = Meta("2020-01-01T00:00:00+00:00");
            string header2 = Meta("2020-01-02T00:00:00+00:00");
            string opening1 = Frame(100, ReplayPlan.CmdStart, Opening(801, "FixtureOne", 101));
            string opening2 = Frame(200, ReplayPlan.CmdStart, Opening(802, "FixtureTwo", 102));
            string opening3 = Frame(0, ReplayPlan.CmdStart, Opening(803, "FixtureThree", 103)).Replace("0x0B0001", "0xB0001");
            string result1 = Frame(150, ReplayPlan.CmdRound, Result(1, 1));
            string result2 = Frame(400, ReplayPlan.CmdRound, Result(4, 2));
            string result3 = Frame(0, ReplayPlan.CmdRound, Result(7, 1));
            string[] sameTimeFrames = Enumerable.Repeat(Frame(0, 720898, []), 20).ToArray();
            string betweenBattles = Frame(415, 720898, []);
            File.WriteAllLines(source, [header1, opening1, result1, opening2, result2, betweenBattles, header2, opening3, .. sameTimeFrames, result3]);
            string original = File.ReadAllText(source);
            object battles = Invoke(recordings, "ReadBattles", null, source)!;
            var recognized = ((IEnumerable)battles).Cast<object>().ToArray();
            Check(recognized.Length == 3, "The multi-battle file lists all three openings");

            string data = Path.Combine(directory.FullName, "data");
            Directory.CreateDirectory(data);
            File.WriteAllText(Path.Combine(data, "spirits.json"), JsonSerializer.Serialize(Enumerable.Range(100, 4)
                .Select(id => new { id, name = $"Pet {id}", src = $"{id}.swf", iconSrc = $"{id}.png", features = new[] { 1 } })));
            File.WriteAllText(Path.Combine(data, "spirit_skills.json"), """[{"id":42,"name":"Move","src":"move.swf"},{"id":17039362,"name":"Ball","src":"ball.swf"}]""");
            File.WriteAllText(Path.Combine(data, "items.json"), "[]");
            File.WriteAllText(Path.Combine(data, "weathers.json"), "[]");

            foreach (int index in new[] { 1, 2 })
            {
                using var picker = (Form)Activator.CreateInstance(pickerType, members, null, [battles], null)!;
                var list = (ListBox)pickerType.GetField("_battles", members)!.GetValue(picker)!;
                var confirm = (Button)picker.AcceptButton!;
                Check(list.Items.Count == 3 && list.SelectedIndex == -1 && !confirm.Enabled,
                    "The picker requires explicit selection for a multi-battle recording");
                Check(list.Items[index]!.ToString()!.Contains(index == 1 ? "FixtureTwo" : "FixtureThree"), "Opponent identifies the listed battle");
                list.SelectedIndex = index;
                Check(confirm.Enabled, "Selecting a match enables confirmation");
                Invoke(typeof(Button), "OnClick", confirm, EventArgs.Empty);
                object battle = pickerType.GetProperty("SelectedBattle", members)!.GetValue(picker)!;
                Check(ReferenceEquals(battle, recognized[index]), "The dialog returns the selected battle");

                uint opponent = (uint)(801 + index);
                var plan = (ReplayPlan)Invoke(typeof(ReplayPlan), "LoadBattle", null, battle, CancellationToken.None)!;
                Check(plan.FirstStart() == 0 && plan.Steps.Count(frame => frame.Cmd == ReplayPlan.CmdStart) == 1 &&
                    CombatCodec.DecodeStartResponse(plan.Steps[0].Body).RivalInfo.Id == opponent, "Playback starts with the selected opponent");

                string output = Path.Combine(directory.FullName, $"selected-{index}.jsonl");
                Invoke(recordings, "ExportBattle", null, battle, output);
                string[] expected = index == 1 ? [header1, opening2, result2] : [header2, opening3, .. sameTimeFrames, result3];
                Check(File.ReadAllLines(output).SequenceEqual(expected), "Raw export contains only the chosen battle and its session metadata");
                Check(((ICollection)Invoke(recordings, "ReadBattles", null, output)!).Count == 1, "Exported battle can be selected when imported");

                string json = (string)Invoke(native, "BuildBattle", null, battle, data, false, CancellationToken.None)!;
                using var video = JsonDocument.Parse(json);
                var result = video.RootElement;
                Check(result.GetProperty("uids")[1].GetUInt32() == opponent && result.GetProperty("rounds").GetInt32() == (index == 1 ? 4 : 7)
                    && result.GetProperty("duration").GetInt32() == (index == 1 ? 200 : 0), "MP4 plan uses the chosen opponent and round timings");
            }
            Check(File.ReadAllText(source) == original, "Export leaves the source intact");
            string existing = Path.Combine(directory.FullName, "already-exported.jsonl");
            File.WriteAllText(existing, "keep this output");
            File.AppendAllText(source, "{}\n");
            bool staleRejected = false;
            try { Invoke(recordings, "ExportBattle", null, recognized[1], existing); }
            catch (IOException) { staleRejected = true; }
            Check(staleRejected && File.ReadAllText(existing) == "keep this output" && !Directory.EnumerateFiles(directory.FullName, "*.part").Any(),
                "A changed source preserves existing export output and leaves no partial file");

            using var panel = (Control)Activator.CreateInstance(panelType, false, true, true, true, false, false, 1)!;
            var files = (ComboBox)panelType.GetField("_replayList", members)!.GetValue(panel)!;
            var rows = new List<(string, string)> { ("newest", "newest.jsonl"), ("middle", "middle.jsonl"), ("oldest", "oldest.jsonl") };
            Invoke(panelType, "SetFiles", panel, rows, null);
            Check(files.SelectedIndex == -1, "A refreshed file list starts without selecting the first file");
            files.SelectedIndex = 2;
            rows.Insert(0, ("newer", "newer.jsonl"));
            Invoke(panelType, "SetFiles", panel, rows, null);
            Check(files.SelectedIndex == 3 && (string?)panelType.GetProperty("SelectedFile")!.GetValue(panel) == "oldest.jsonl",
                "Refreshing a history list preserves the chosen file after newer recordings are added");
            Console.WriteLine("Replay selection checks passed (second and third battle, playback, JSONL, MP4 plan, refresh).");
        }
        finally { directory.Delete(recursive: true); }

        static string Meta(string at) => JsonSerializer.Serialize(new { t = "meta", at });
        static string Frame(int ts, uint command, byte[] body) => JsonSerializer.Serialize(new { ts, dir = "r", cmd = $"0x{command:X6}", uin = 800, hex = Convert.ToHexString(body) });
        static byte[] Result(uint round, byte result) => new CombatWriter().U32(round).U8(3).U8(0).U8(result).Bytes(new byte[56]).ToArray();
        static byte[] Opening(uint opponent, string name, uint opponentPet)
        {
            var writer = new CombatWriter().I32(0).Str("").U8(17).U8(1);
            WriteTeam(800, "FixtureSelf", 100);
            WriteTeam(opponent ^ 800, name, opponentPet);
            return writer.Bytes(new byte[168]).ToArray();

            void WriteTeam(uint account, string nickname, uint pet)
            {
                writer.U8(3).U32(account).Str(nickname).U8(1).U16(1);
                writer.U32(pet).U8(100).U8(0).U16(200).U16(200).U16(0).U16(4);
                for (int i = 0; i < 4; i++) writer.U16(42).U8(5).U8(5);
                writer.Bytes(new byte[34]);
            }
        }

        static void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        static object? Invoke(Type type, string method, object? target, params object?[] args)
        {
            try { return type.GetMethod(method, members)!.Invoke(target, args); }
            catch (TargetInvocationException ex) { ExceptionDispatchInfo.Capture(ex.InnerException!).Throw(); throw; }
        }
    }
}
