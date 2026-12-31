using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;
using MxClient.Core.Combat;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        try { RunChecks(args); }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            Environment.ExitCode = 1;
        }
    }

    private static void RunChecks(string[] args)
    {
        if (args[0] == "--terminal-test")
        {
            DualAdviceChecks.Terminal(args[1]);
            return;
        }
        string directory = Path.GetFullPath(args[0]);
        AssemblyLoadContext.Default.Resolving += (_, name) =>
        {
            string path = Path.Combine(directory, name.Name + ".dll");
            return File.Exists(path) ? AssemblyLoadContext.Default.LoadFromAssemblyPath(path) : null;
        };
        AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory, "Mimi.dll"));
        Dispatch(args,directory);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Dispatch(string[] args,string directory)
    {
        if (args[1] == "--advice-replay")
        {
            AdviceReplay.Run(directory, args.ElementAtOrDefault(2));
            return;
        }
        if (args[1] == "--advice-codex-replay")
        {
            string path = args.ElementAtOrDefault(2) ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Mimi", "BattleExperience");
            int recent = args.Length > 3 ? int.Parse(args[3]) : 3;
            int interval = args.Length > 4 ? int.Parse(args[4]) : 15;
            AdviceReplay.RunCodexAsync(directory, path, recent, interval, args.Contains("--with-plan")).GetAwaiter().GetResult();
            return;
        }
        if (args[1] == "--advice-codex-position")
        {
            AdviceReplay.RunCodexPositionAsync(directory, args[2], int.Parse(args[3])).GetAwaiter().GetResult();
            return;
        }
        if (args[1] == "--advice-cli-position")
        {
            AdviceReplay.RunCliPositionAsync(directory, args[2], int.Parse(args[3])).GetAwaiter().GetResult();
            return;
        }
        if (args[1] == "--deepseek-smoke")
        {
            BattleAdviceChecks.CheckDeepSeekSmoke(directory).GetAwaiter().GetResult();
            return;
        }
        if (args[1] == "--simulate")
        {
            BattleLab.Run(directory, args[2..]);
            return;
        }
        if (args[1] == "--luna")
        {
            LunaMirror.Run(directory);
            return;
        }
        if (args[1] == "--dis")
        {
            DisMirror.Run(directory, args[2..]);
            return;
        }
        if (args[1] == "--veil")
        {
            VeilMirror.Run(directory,args[2..]);
            return;
        }
        if (args[1] == "--troll")
        {
            TrollMirror.Run(directory, args[2..]);
            return;
        }
        if (args[1] == "--duel")
        {
            PetDuel.Run(directory, args[2..]);
            return;
        }
        if (args[1] == "--advice-live-synthetic")
        {
            BattleAdviceChecks.CheckLiveSynthetic(directory, args.Contains("--turn"));
            return;
        }
        if (args[1] == "--experience")
        {
            BattleExperienceChecks.Run();
            return;
        }
        if (args[1] == "--advice-trades")
        {
            BattleAdviceChecks.CheckRecordedTrades(directory, args[2]);
            return;
        }
        if (args[1] == "--advice-position")
        {
            BattleAdviceChecks.PrintRecordedPosition(directory, args[2], int.Parse(args[3]));
            return;
        }
        if (args[1] == "--advice-replacements")
        {
            BattleAdviceChecks.CheckRecordedReplacements(directory, args[2]);
            return;
        }
        if (args[1] == "--advice")
        {
            BattleAdviceChecks.Run(directory);
            return;
        }
        var computation = Task.Run(CheckComputationRound);
        if (!computation.Wait(TimeSpan.FromSeconds(5)))
        {
            Console.Error.WriteLine("泷景对阵艾克斯菲特：数据演算回合结算超时。");
            Environment.ExitCode = 1;
            return;
        }
        if (args[1] == "--computation") return;
        if (args[1] == "--marks")
        {
            BattleMarkChecks.Run();
            return;
        }
        CheckDragonLoopAndClothing();
        if (args[1] == "--dragon-loop") return;
        CheckBattleSkillOverlay(args.Length > 2 ? args[2] : null, Path.ChangeExtension(args[1], "png"));
        Run(args[1]);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CheckComputationRound()
    {
        var model = new CombatModel();
        model.State.MyUin = 1001;
        model.State.RivalUin = 2002;
        model.State.MyActiveIndex = model.State.RivalActiveIndex = 1;
        model.MySpirits.Add(new SpiritState { Id = 3380, Index = 1, Hp = 400, MaxHp = 500, TalentId = 123, TalentLevel = 1 });
        var rival = new SpiritState { Id = DataComputationMechanics.Species, Index = 1, Hp = 400, MaxHp = 500,
            TalentId = DataComputationMechanics.Talent, TalentLevel = 1 };
        model.RivalSpirits.Add(rival);
        var computation = new DataComputationMechanics(model);
        computation.Begin();
        void Observe(uint round, uint skill, string expected)
        {
            var result = new FightResult { Round = round, Spirit0Uid = model.MyUin, Spirit1Uid = model.RivalUin };
            var cast = new AttackResInfo { OffenseId = model.RivalUin, DefenseId = model.MyUin, OffenseIndex = 1,
                DefenseIndex = 1, SkillType = 1, SkillId = skill };
            cast.AttackAffects.Add(new AttackAffect { Id = model.MyUin, Index = 1, HpVar = new HpVar(1, -10, 390) });
            result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, cast));
            computation.ObserveRound(result, null);
            computation.ObserveRound(result, null);
            string? summary = rival.TalentDisplayMarks["computation/self"].Summary;
            if (summary != $"演算 {expected}/3") throw new InvalidOperationException($"第{round}回合预期演算{expected}，实际{summary}");
        }
        Observe(1, DataComputationMechanics.Thought, "0");
        Observe(2, DataComputationMechanics.Load, "0–1");
        Observe(3, DataComputationMechanics.Iterate, "1");
        Observe(4, 101, "1–2");
        Console.WriteLine("数据演算结算、重复回包和未知技能候选检查通过");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CheckDragonLoopAndClothing()
    {
        var model = new CombatModel();
        var start = new StartResponse { CombatType = 1, CanCombat = 1 };
        start.MyInfo.Id = 10000001;
        start.RivalInfo.Id = 10000002;
        start.MyInfo.CIndex = start.RivalInfo.CIndex = 1;
        var lead = new SpiritInfo { Id = 3447, Index = 1, Level = 100, CurHp = 400, MaxHp = 500 };
        foreach (ushort skill in new ushort[] { 3998, 4000, 3997, 3999 })
            lead.Skills.Add(new SpiritSkillInfo(skill, 5, 0));
        start.MyInfo.Spirits.Add(lead);
        start.MyInfo.Spirits.Add(new SpiritInfo { Id = 3431, Index = 2, CurHp = 400, MaxHp = 500 });
        start.RivalInfo.Spirits.Add(new SpiritInfo { Id = 1, Index = 1, CurHp = 400, MaxHp = 500 });
        start.RivalInfo.Spirits.Add(new SpiritInfo { Id = 2, Index = 2, CurHp = 400, MaxHp = 500 });
        model.ApplyStart(start);
        var dragon = model.MyActive!;
        var hint = typeof(CombatModel).Assembly.GetType("MxClient.UI.BattleAssistant.FrostDragonSkillDisplay", true)!
            .GetMethod("LoopHint", BindingFlags.Static | BindingFlags.NonPublic)!;
        string Hint(bool active) => (string)hint.Invoke(null, [dragon, active])!;
        var displayPp = typeof(SpiritState).GetMethod("DisplayPpAt", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int Pp(int slot) => (byte)displayPp.Invoke(dragon, [slot])!;
        void Require(bool valid, string expected)
        {
            if (!valid) throw new InvalidOperationException($"{model.Round}: {expected}，实际霜契{dragon.FrostPact}，冰霜{dragon.FrostDragonIceFrost}，提示{Hint(true)}");
        }
        FightResult Cast(uint skill, bool second = false, bool miss = false, byte[]? pp = null)
        {
            var result = new FightResult { Round = model.Round + 1, Spirit0Uid = model.MyUin, Spirit1Uid = model.RivalUin };
            if (second) result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, new AttackResInfo
            {
                OffenseId = model.RivalUin, OffenseIndex = (byte)model.RivalActiveIndex, DefenseId = model.MyUin,
                DefenseIndex = (byte)model.MyActiveIndex, SkillType = 1, SkillId = 101
            }));
            var attack = new AttackResInfo { OffenseId = model.MyUin, OffenseIndex = (byte)model.MyActiveIndex,
                DefenseId = model.RivalUin, DefenseIndex = (byte)model.RivalActiveIndex, SkillType = 1, SkillId = skill, IsMiss = miss };
            if (pp != null) attack.AttackAffects.Add(new AttackAffect { Id = model.MyUin, Index = 1, IsPp = true, PpVar = pp });
            result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, attack));
            model.State.WeatherId = 1;
            model.ApplyRound(result);
            return result;
        }
        void Switch(uint owner, byte from, byte to) => model.ApplyReplaceSpirit(new ReplaceSpirit { Id = owner, OldIndex = from, NewIndex = to, CanCombat = 1 });
        Require(dragon.FrostDragonEntryTier == 6 && dragon.FrostPact == 0, "首发6层当次结算");
        dragon.FrostPact = 12;
        model.NoteSkillSent(3998, 1);
        model.NoteActionAck(1, 1, 1, 4);
        Cast(3998);
        Require(dragon.FrostDragonIceFrost && dragon.FrostPact == 12 && Hint(true).Contains("8→10") && Hint(false) == "", "第一次只获得冰霜，当前可循环");
        model.NoteSkillSent(3998, 1);
        model.NoteActionAck(1, 1, 1, 3);
        var repeated = Cast(3998);
        model.ApplyRound(repeated);
        Require(dragon.FrostDragonIceFrost && dragon.FrostPact == 13 && Hint(false).Contains("8→10"), "重复回包不能重复加层");
        Require(Pp(0) == 3 && Pp(1) == 7, "8速用首格PP，首格被动补10速PP");
        model.NoteSkillSent(4000, 1);
        model.NoteActionAck(1, 1, 2, 6);
        Cast(4000);
        Require(dragon.FrostDragonIceFrost && dragon.FrostPact == 12 && Pp(0) == 4 && Pp(1) == 6, "10速回首格1PP并保留12层");
        Cast(3998);
        Require(dragon.FrostPact == 13 && dragon.FrostDragonIceFrost, "已有冰霜再次回到13层");
        dragon.FrostPact = 15;
        Cast(4000, pp: [4, 3, 2, 1]);
        Require(dragon.FrostPact == 12 && Pp(0) == 4, "溢出3层也只结算一次，以回包为准");
        Cast(3998);
        Switch(model.MyUin, 1, 2);
        Require(dragon.FrostDragonIceFrost && dragon.FrostPact == 13, "换下不丢冰霜");
        var target = model.RivalActive!;
        Cast(3984);
        Switch(model.RivalUin, 1, 2);
        Cast(3984);
        Require(target.XiaoyuHat && !model.RivalActive!.XiaoyuHat, "帽子只在首回合赋予当时的目标");
        Switch(model.RivalUin, 2, 1);
        Cast(3985);
        Cast(3986);
        Cast(3986, second: true, miss: true);
        Require(target.XiaoyuClothes && !target.XiaoyuShoes, "先手或未命中不穿鞋");
        Cast(3986, second: true);
        Require(target.Copy() is { XiaoyuHat: true, XiaoyuClothes: true, XiaoyuShoes: true }, "服饰随目标复制");
        Switch(model.MyUin, 2, 1);
        Require(!dragon.FrostDragonIceFrost && dragon.FrostPact == 13 && dragon.FrostDragonEntryTier == 12, "登场只消耗冰霜，保留霜契并计算档位");
        Cast(3998);
        Require(dragon.FrostDragonIceFrost && dragon.FrostPact == 13, "再次登场第一次8速不额外加1");
        dragon.SkillIds[0] = 3997;
        Require(Hint(true) == "", "首格不是8速不能标为循环");
        Console.WriteLine("8→10循环、PP、换宠和小玉服饰检查通过");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void CheckBattleSkillOverlay(string? framePath, string previewPath)
    {
        using var surface = new Form { Bounds = new Rectangle(60, 60, 980, 620), ShowInTaskbar = false };
        using var host = new PictureBox { Bounds = new Rectangle(0, 30, 960, 560), SizeMode = PictureBoxSizeMode.StretchImage };
        surface.Controls.Add(host);
        surface.Show();
        Application.DoEvents();
        var overlayType = typeof(CombatModel).Assembly.GetType("MxClient.UI.Controls.BattleSkillEffectOverlay", true)!;
        var overlay = Activator.CreateInstance(overlayType, BindingFlags.Instance | BindingFlags.NonPublic, null, [host], null)!;
        var update = overlayType.GetMethod("UpdateSkills", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var state = new BattleState { MyActiveIndex = 1, RivalActiveIndex = 1 };
        var pet = new SpiritState { Id = 3448, Index = 1, FrostSwordIntent = 2, FrostSwordQi = 1, FrostSwordEntrySkillId = 4002 };
        var rival = new SpiritState { Id = 3448, Index = 1, FrostSwordQi = 3, FrostSwordIntent = 4 };
        var qiGain = typeof(CombatModel).GetMethod("FrostSwordQiGain", BindingFlags.Static | BindingFlags.NonPublic)!;
        var cappedTarget = new SpiritState { Index = 1, FrostSwordQi = 5, Hp = 100 };
        var cappedBench = new SpiritState { Index = 2, FrostSwordQi = 1, Hp = 100 };
        var cappedTeam = new List<SpiritState> { cappedTarget, cappedBench };
        int movableQi = (int)qiGain.Invoke(null, [cappedTeam, cappedTarget, 2, true])!;
        if (movableQi != 1 || cappedTarget.FrostSwordQi != 5 || cappedBench.FrostSwordQi != 0)
            throw new InvalidOperationException("剑气转移超过全局6层上限或丢失层数。");
        cappedTarget.FrostSwordQi = 6;
        cappedBench.FrostSwordQi = 1;
        movableQi = (int)qiGain.Invoke(null, [cappedTeam, cappedTarget, 1, true])!;
        if (movableQi != 0 || cappedBench.FrostSwordQi != 1)
            throw new InvalidOperationException("剑气目标已满时仍扣除了来源层数。");
        state.MySpirits.Add(pet);
        state.RivalSpirits.Add(rival);
        state.RivalSpirits.Add(new SpiritState { Index = 2, MaxHp = 500, Hp = 0, FrostSwordQi = 2 });
        new ushort[] { 4004, 4002, 4005, 4003 }.CopyTo(pet.SkillIds, 0);
        var labelsField = overlayType.GetField("_skillLabels", BindingFlags.Instance | BindingFlags.NonPublic)!;
        string[] labels = [];
        void RefreshOverlay()
        {
            update.Invoke(overlay, [state, true, true, true]);
            labels = (string[])labelsField.GetValue(overlay)!;
        }
        RefreshOverlay();
        var overlayForm = (Form)overlay;
        var myMarksField = overlayType.GetField("_myMarks", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var rivalMarksField = overlayType.GetField("_rivalMarks", BindingFlags.Instance | BindingFlags.NonPublic)!;
        string[] expected = ["必中 · 强制清强", "不转换", "清除场上环境", "转2层 · 追加140固伤"];
        if (!RuleBook.Is(pet, PassiveKind.FrostSword) || host.Parent != surface || surface.Controls.Count != 1 || !overlayForm.Visible || overlayForm.Owner != surface)
            throw new InvalidOperationException("独立提示意外修改 Flash 控件树或没有显示。");
        var createParams = overlayType.GetProperty("CreateParams", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(overlay)!;
        int exStyle = (int)createParams.GetType().GetProperty("ExStyle")!.GetValue(createParams)!;
        if ((exStyle & 0x08000020) != 0x08000020)
            throw new InvalidOperationException("战斗提示缺少鼠标穿透或不激活样式。");
        var hitTest = Message.Create(overlayForm.Handle, 0x84, 0, 0);
        object[] parameters = [hitTest];
        overlayType.GetMethod("WndProc", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(overlay, parameters);
        if (((Message)parameters[0]).Result != -1) throw new InvalidOperationException("提示窗口拦截了鼠标命中测试。");
        host.Hide();
        if (overlayForm.Visible) throw new InvalidOperationException("宿主隐藏后仍显示提示。");
        host.Show();
        if (!overlayForm.Visible) throw new InvalidOperationException("宿主重新显示时提示未恢复。");
        foreach (double scale in new[] { 0.8, 1.25, 1.5, 1.0 })
        {
            host.Bounds = new Rectangle(7, 30, (int)(959 * scale), (int)(559 * scale));
            Application.DoEvents();
            if (overlayForm.Bounds != host.RectangleToScreen(host.ClientRectangle) || surface.Controls.Count != 1)
                throw new InvalidOperationException("独立提示未贴合 Flash，或改变了 Flash 控件树。");
            if (!((string)myMarksField.GetValue(overlay)!).Contains("剑气1/6  剑意2/6") ||
                !((string)rivalMarksField.GetValue(overlay)!).Contains("剑气3/6  剑意4/6"))
                throw new InvalidOperationException("双方脚下标记位置或归属错误。");
            for (int slot = 0; slot < labels.Length; slot++)
                if (!labels[slot].Contains(expected[slot]))
                    throw new InvalidOperationException($"技能槽 {slot} 联动提示错误。");
        }
        if (framePath != null)
        {
            using var frame = Image.FromFile(framePath);
            host.Image = frame;
            using var preview = new Bitmap(host.Width, host.Height);
            host.DrawToBitmap(preview, new Rectangle(Point.Empty, host.ClientSize));
            using var layer = new Bitmap(host.Width, host.Height);
            overlayForm.DrawToBitmap(layer, overlayForm.ClientRectangle);
            if (layer.GetPixel(10, 10).ToArgb() != overlayForm.TransparencyKey.ToArgb())
                throw new InvalidOperationException("透明区域被覆盖。");
            for (int slot = 0; slot < 4; slot++)
            {
                int center = 272 + 148 * slot;
                if (layer.GetPixel(center, 454) == Color.FromArgb(255, 0, 255) || layer.GetPixel(center, 470).ToArgb() != overlayForm.TransparencyKey.ToArgb())
                    throw new InvalidOperationException($"技能槽 {slot} 提示未画在按钮上方。");
            }
            layer.MakeTransparent(overlayForm.TransparencyKey);
            using (var graphics = Graphics.FromImage(preview)) graphics.DrawImageUnscaled(layer, 0, 0);
            preview.Save(previewPath, System.Drawing.Imaging.ImageFormat.Png);
            host.Image = null;
        }
        int invalidations = 0;
        overlayForm.Invalidated += (_, _) => invalidations++;
        for (int repeat = 0; repeat < 100; repeat++) RefreshOverlay();
        if (invalidations != 0) throw new InvalidOperationException("重复快照触发了额外重绘。");
        state.RivalSpirits.RemoveAt(1);
        rival.FrostSwordQi = 0;
        RefreshOverlay();
        if (!labels[0].StartsWith("必中 · 强制清强") || !labels[1].Contains("剑意转气") ||
            !labels[2].Contains("闪避1回合") || !labels[3].Contains("负强减半 · 无减疗"))
            throw new InvalidOperationException("有剑意无敌方剑气时的联动不正确。");
        pet.FrostSwordIntent = 0;
        rival.FrostSwordQi = 6;
        RefreshOverlay();
        if (!labels[0].StartsWith("非必中 · 不清强") || !labels[0].Contains("固伤150") ||
            !labels[1].Contains("剑气转意") || !labels[2].Contains("无额外群删") || !labels[3].Contains("减疗80"))
            throw new InvalidOperationException("无剑意有敌方剑气时的联动不正确。");
        pet.FrostSwordEntrySkillId = 0;
        rival.FrostSwordQi = 0;
        RefreshOverlay();
        if (!labels[0].Contains("首招敌气+1") || !labels[1].Contains("首招剑意+1"))
            throw new InvalidOperationException("无正面强化时首招基础层数不是1。");
        rival.Stages[0] = 2;
        RefreshOverlay();
        if (!labels[0].StartsWith("血脉优先结算") || !labels[0].Contains("首招敌气+3") || !labels[0].Contains("非必中 · 不清强") || !labels[1].Contains("首招剑意+3") ||
            !labels[1].Contains("剑意转气") || !labels[3].StartsWith("血脉优先结算") || !labels[3].Contains("首招剑意+3") || !labels[3].Contains("负强减半") ||
            pet.FrostSwordIntent != 0 || rival.FrostSwordQi != 0)
            throw new InvalidOperationException("登场首招预览和实际层数混淆。");
        pet.FrostSwordEntrySkillId = 4002;
        pet.FrostSwordIntent = 2;
        pet.SkillIds[1] = 1;
        rival.FrostSwordQi = 1;
        RefreshOverlay();
        if (labels[1].Length != 0 || !labels[2].Contains("闪避1回合") || !labels[3].Contains("减疗30"))
            throw new InvalidOperationException("技能槽或剑气更新后标签错误。");
        state.MySpirits.Add(new SpiritState { Index = 2, Id = 1 });
        state.MyActiveIndex = 2;
        RefreshOverlay();
        if (labels.Any(label => label.Length != 0) || (string)rivalMarksField.GetValue(overlay)! == "" ||
            (string)myMarksField.GetValue(overlay)! != "")
            throw new InvalidOperationException("换下我方霜刺后仍显示技能或丢失对方标记。");
        var dragon = state.MyActive!;
        dragon.Id = 3447;
        dragon.Hp = dragon.MaxHp = 400;
        dragon.FrostDragonIceFrost = true;
        dragon.FrostPact = 12;
        new ushort[] { 3998, 4000, 3997, 3999 }.CopyTo(dragon.SkillIds, 0);
        rival.XiaoyuHat = rival.XiaoyuClothes = rival.XiaoyuShoes = true;
        RefreshOverlay();
        if (!((string)myMarksField.GetValue(overlay)!).Contains("当前8→10永动") ||
            !labels[0].Contains("8→10永动") || !labels[1].Contains("8→10永动") || labels[2].Contains("永动") ||
            !((string)rivalMarksField.GetValue(overlay)!).Contains("帽子✓ 衣裳✓ 鞋子✓"))
            throw new InvalidOperationException("冰龙循环或对方服饰未显示在对应位置。");
        update.Invoke(overlay, [state, false, true, true]);
        if (((string)rivalMarksField.GetValue(overlay)!).Contains("帽子"))
            throw new InvalidOperationException("关闭小玉标记后仍显示服饰。");
        var rowsField = overlayType.GetField("_skillRows", BindingFlags.Instance | BindingFlags.NonPublic)!;
        void SaveSkillPreview(string name)
        {
            using var layer = new Bitmap(overlayForm.Width, overlayForm.Height);
            overlayForm.DrawToBitmap(layer, overlayForm.ClientRectangle);
            layer.MakeTransparent(overlayForm.TransparencyKey);
            using var preview = layer.Clone(new Rectangle(198, 184, 590, 280), layer.PixelFormat);
            preview.Save(Path.ChangeExtension(previewPath, name + ".png"), System.Drawing.Imaging.ImageFormat.Png);
        }
        void CheckColor(int slot, string fragment, bool met)
        {
            var rows = (Array)((Array)rowsField.GetValue(overlay)!).GetValue(slot)!;
            var row = rows.Cast<object>().Single(item => ((string)item.GetType().GetProperty("Text")!.GetValue(item)!).Contains(fragment));
            var color = (Color)row.GetType().GetProperty("Color")!.GetValue(row)!;
            if (color.IsEmpty || (color.G > color.R && color.G > color.B) != met)
                throw new InvalidOperationException($"技能{slot}条件颜色错误：{fragment}");
        }
        RefreshOverlay();
        CheckColor(1, "首格回1PP", false);
        CheckColor(1, "固伤150", true);
        dragon.FrostPact = 13;
        RefreshOverlay();
        CheckColor(1, "霜契13→12", true);
        CheckColor(1, "额外单删本回合1PP", true);
        CheckColor(1, "首格回1PP", true);
        SaveSkillPreview("dragon");
        dragon.FrostPact = 5;
        RefreshOverlay();
        CheckColor(1, "追加固伤", false);
        dragon.FrostPact = 6;
        RefreshOverlay();
        CheckColor(1, "固伤90", true);
        dragon.Id = 3431;
        dragon.FrostPact = 0;
        dragon.FrostDragonIceFrost = false;
        new ushort[] { 3983, 3984, 3985, 3986 }.CopyTo(dragon.SkillIds, 0);
        rival.XiaoyuShoes = false;
        RefreshOverlay();
        CheckColor(0, "帽子：", true);
        CheckColor(0, "衣裳：", true);
        CheckColor(0, "鞋子：", false);
        CheckColor(1, "末回齐3件", false);
        CheckColor(2, "穿衣后1只", false);
        CheckColor(3, "精力≤50%", false);
        CheckColor(3, "负强额外群删", false);
        SaveSkillPreview("xiaoyu");
        rival.XiaoyuShoes = true;
        rival.Stages[2] = -1;
        dragon.Hp = 200;
        state.RivalSpirits.Add(new SpiritState { Index = 2, XiaoyuClothes = true });
        RefreshOverlay();
        CheckColor(0, "鞋子：", true);
        CheckColor(1, "末回齐3件", true);
        CheckColor(2, "穿衣后2只", true);
        CheckColor(3, "齐3件", true);
        CheckColor(3, "精力≤50%", true);
        CheckColor(3, "负强额外群删", true);
        CheckColor(3, "回复80点", true);
        var tea = state.MyActive!;
        tea.Id = 3380;
        tea.TalentId = 123;
        tea.TalentLevel = 1;
        tea.Shield = 60;
        tea.LingNeng = 3;
        tea.LingNengCount = 3;
        state.RivalLingYa = state.MyLingYaGiven = true;
        rival.LingLu = 2;
        rival.Id = 1;
        rival.FrostSwordQi = rival.FrostSwordIntent = 0;
        rival.XiaoyuHat = rival.XiaoyuClothes = rival.XiaoyuShoes = false;
        new ushort[] { 3846, 3847, 3848, 3849 }.CopyTo(tea.SkillIds, 0);
        new byte[] { 3, 4, 5, 6 }.CopyTo(tea.Pps, 0);
        tea.PpKnown = true;
        RefreshOverlay();
        if (!labels.All(label => label.Contains("血脉全技能+2PP")) || !labels[3].Contains("其他技能合计+3PP") ||
            !labels[1].Contains("单删最近3PP") || !labels[2].Contains("单删本回合2PP") || !labels[3].Contains("群删1PP") ||
            !((string)myMarksField.GetValue(overlay)!).Contains("强化3/4") || !((string)rivalMarksField.GetValue(overlay)!).Contains("灵露2/3"))
            throw new InvalidOperationException("泷景血脉、删PP目标或8速回PP预告错误。");
        CheckColor(1, "灵能未耗尽", false);
        SaveSkillPreview("longjing");
        tea.LingNeng = tea.LingNengCount = 0;
        state.Round++;
        tea.Pps[0] += 2;
        RefreshOverlay();
        RefreshOverlay();
        if (!labels[0].Contains("实回+2PP") || labels[1].Contains("★ 实回+") || !labels[1].Contains("清露回其他+1PP") ||
            !labels[1].Contains("群删2PP") || labels[3].Contains("其他技能+1PP"))
            throw new InvalidOperationException("泷景实回提示或清露条件错误。");
        CheckColor(1, "可踢人", true);
        SaveSkillPreview("longjing-expel");
        rival.ImmuneExpel = true;
        RefreshOverlay();
        CheckColor(1, "对手免驱逐", false);
        if (labels[1].Contains("可踢人") || !labels[1].Contains("群删2PP") || !labels[1].Contains("清露回其他+1PP"))
            throw new InvalidOperationException("泷景免驱逐目标提示错误。");
        rival.ImmuneExpel = false;
        rival.LingLu = 0;
        RefreshOverlay();
        CheckColor(1, "对手无灵露", false);
        rival.LingLu = 2;
        tea.DaiShanExpelUsed = true;
        state.Round++;
        RefreshOverlay();
        CheckColor(1, "驱逐已用", false);
        if (labels.Any(label => label.Contains("★ 实回+")) || labels[1].Contains("清露回其他+1PP") || !labels[1].Contains("灵能+2"))
            throw new InvalidOperationException("泷景回PP提示未随回合和驱逐状态更新。");
        update.Invoke(overlay, [state, true, false, false]);
        if (labels.Any(label => label.Length > 0) || overlayForm.Visible)
            throw new InvalidOperationException("关闭灵芽、灵露后仍显示泷景提示。");
        update.Invoke(overlay, [null, true, true, true]);
        if (overlayForm.Visible) throw new InvalidOperationException("战斗结束后仍显示覆盖窗口。");
        host.Dispose();
        if (!overlayForm.IsDisposed) throw new InvalidOperationException("战斗窗口释放后仍保留覆盖窗口。");
        using var presentation = new Form { FormBorderStyle = FormBorderStyle.None, Bounds = new Rectangle(100, 80, 960, 560) };
        presentation.Show(surface);
        var mirrored = Activator.CreateInstance(overlayType, BindingFlags.Instance | BindingFlags.NonPublic, null, [presentation], null)!;
        state.MyActiveIndex = 1;
        update.Invoke(mirrored, [state, true, true, true]);
        presentation.ClientSize = new Size(1200, 700);
        if (!((Form)mirrored).Visible || ((Form)mirrored).Bounds != presentation.RectangleToScreen(presentation.ClientRectangle) || presentation.Controls.Count != 0)
            throw new InvalidOperationException("补帧窗口的技能标签未按客户区对齐。");
        presentation.Dispose();
        if (!((Form)mirrored).IsDisposed) throw new InvalidOperationException("补帧窗口关闭后仍保留覆盖窗口。");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Run(string report)
    {
        if (MarkIcons.PathOf("frost_sword_qi") != MarkIcons.PathOf("frost_sword_intent")
            || MarkIcons.ResourceNameOfPath(MarkIcons.PathOf("frost_sword_qi")) == null)
            throw new InvalidOperationException("霜刺剑气/剑意共享图标资源未正确索引。");

        var observations = new List<object>();
        var random = new Random(7891);
        ushort[] skills = [101, 185, 521, 878, 1091, 1400, 1654, 2150, 2151, 2152, 2379, 2891, 3188, 3189, 3457, 3694];
        uint[] species = [1, 144, 446, 1500, 2000, 2544, 2962, 3500];
        for (int scenario = 0; scenario < 40; scenario++)
        {
            var model = new CombatModel();
            var start = new StartResponse { CombatType = (byte)(scenario % 4 + 1), CanCombat = 1 };
            start.MyInfo.Id = 10000001;
            start.RivalInfo.Id = 10000002;
            start.MyInfo.NickName = "fixture-my";
            start.RivalInfo.NickName = "fixture-rival";
            start.MyInfo.CIndex = start.RivalInfo.CIndex = 1;
            foreach (var team in new[] { start.MyInfo, start.RivalInfo })
            for (int slot = 1; slot <= 6; slot++)
            {
                var pet = new SpiritInfo { Index = slot, Id = species[(scenario + slot) % species.Length], Level = 100,
                    CurHp = (ushort)(slot == 6 ? 0 : 200 + slot * 10), MaxHp = 500 };
                for (int skill = 0; skill < 4; skill++) pet.Skills.Add(new SpiritSkillInfo(skills[(scenario + slot + skill) % skills.Length], (byte)(skill == 3 ? 0 : 10), 0));
                team.Spirits.Add(pet);
            }
            model.ApplyStart(start);
            Capture("start", null);
            for (uint round = 1; round <= 20; round++)
            {
                ushort selected = skills[(scenario + round) % skills.Length];
                model.NoteSkillSent(selected, 1);
                bool acknowledged = model.NoteActionAck(1, 1, (byte)(round % 4), (byte)(round % 11));
                Capture("request", acknowledged);
                var result = new FightResult { Round = round, Spirit0Uid = start.MyInfo.Id, Spirit1Uid = start.RivalInfo.Id };
                foreach (bool mine in new[] { true, false })
                {
                    var attack = new AttackResInfo { OffenseId = mine ? start.MyInfo.Id : start.RivalInfo.Id,
                        DefenseId = mine ? start.RivalInfo.Id : start.MyInfo.Id, OffenseIndex = 1, DefenseIndex = 1,
                        SkillType = 1, SkillId = selected, IsMiss = round % 7 == 0, Weather = (byte)(round % 4),
                        MyImbuff = (ushort)(round % 2), OtherImdebuff = (byte)(round % 2), MyUsePp = 1 };
                    attack.AttackAffects.Add(new AttackAffect { Id = attack.DefenseId, Index = 1,
                        HpVar = new HpVar(1, (short)-random.Next(0, 100), (ushort)random.Next(0, 501)),
                        IsPp = true, PpVar = [(byte)random.Next(0, 11), (byte)random.Next(0, 11), 0, 10] });
                    result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, attack));
                }
                model.ApplyRound(result);
                Capture("round", null);
                Capture("decision", model.BeginDecision(round + 1));
                Capture("duplicate-decision", model.BeginDecision(round + 1));
                if (round % 4 == 0) Capture("heal-one", model.NotePetHealed((int)start.MyInfo.Spirits[0].Id, 1));
                if (round % 10 == 0) Capture("heal-all", model.NoteAllHealed());
            }
            model.ApplyStart(start);
            Capture("restart", null);

            void Capture(string step, object? result)
            {
                // StartedAt is wall-clock metadata. Every other public scalar,
                // array and list on the model's state and pet state is observed.
                observations.Add(new { scenario, step, result, state = Snapshot(model.State, 0),
                    mine = model.MySpirits.Select(pet => Snapshot(pet, 0)).ToArray(),
                    rival = model.RivalSpirits.Select(pet => Snapshot(pet, 0)).ToArray() });
            }
        }
        File.WriteAllText(report, JsonSerializer.Serialize(new { observations = observations.Count, scenarios = 40, rounds = 800,
            coverage = "synthetic protocol-derived model state; no live account or complete species-mechanic coverage", results = observations }));
        Console.WriteLine($"Recorded {observations.Count} state snapshots over 40 starts and 800 synthetic combat rounds.");
    }

    private static object? Snapshot(object? value, int depth)
    {
        if (value == null) return null;
        var type = value.GetType();
        if (type.IsEnum) return Convert.ToInt64(value);
        if (type.IsPrimitive || value is string or decimal) return value;
        if (value is DateTime) return "wall-clock";
        if (depth > 3) return type.FullName;
        if (value is IDictionary dictionary)
        {
            var items = new SortedDictionary<string, object?>();
            foreach (DictionaryEntry entry in dictionary) items[entry.Key.ToString()!] = Snapshot(entry.Value, depth + 1);
            return items;
        }
        if (value is IEnumerable sequence) return sequence.Cast<object?>().Select(item => Snapshot(item, depth + 1)).ToArray();
        var properties = new SortedDictionary<string, object?>();
        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(property => property.GetIndexParameters().Length == 0))
        {
            if (property.Name == "StartedAt") continue;
            properties[property.Name] = Snapshot(property.GetValue(value), depth + 1);
        }
        return properties;
    }
}
