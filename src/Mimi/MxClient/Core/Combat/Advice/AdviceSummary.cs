using System;
using System.Linq;
using System.Text;

namespace MxClient.Core.Combat;

internal enum AdviceKind { Info, Turn, Preview, Suggestion, Waiting, Warning, Clicked, Strategy, End }

internal sealed record AdviceNotice(AdviceKind Kind, string Text, string? Details = null)
{
	public string Time { get; init; } = DateTime.Now.ToString("HH:mm:ss");
}

internal static class AdviceSummary
{
	internal static AdviceNotice Turn(AdviceBoard board, bool preview)
	{
		var mine = board.Mine[0];
		var rival = board.Rival[0];
		string phase = !board.HasActions ? "无可用动作，跳过请求" :
			mine.Hp == 0 && mine.MaxHp > 0 ? (preview ? "阵亡补位，提前选宠中" : "阵亡补位，等待 AI") :
			preview ? "提前选招中" : "等待 AI 选招";
		var text = new StringBuilder($"第 {board.Round + 1} 回合  ·  {phase}");
		text.Append($"\n我方  {Health(mine)}    对方  {Health(rival)}");
		if (board.AllowedSlots.Length > 0)
			text.Append("\n技能  ").AppendJoin("   ", board.AllowedSlots.Select(slot =>
			{
				var move = At(mine, slot);
				return $"{Move(mine, slot, false)} PP {Pp(move)}";
			}));
		if (board.Forecast?.Control is { } risk && mine.Hp > 0 &&
			(risk.PriorityThreat != null || risk.AtRisk.Length > 0 || risk.RiskBeforeSwitch))
		{
			text.Append("\n注意  ").Append(risk.PriorityThreat ?? "对方可能先控");
			if (risk.AtRisk.Length > 0) text.Append($"  ·  第 {string.Join('、', risk.AtRisk)} 格可能被控");
			if (risk.GuardSlot > 0) text.Append($"  ·  第 {risk.GuardSlot} 格可尝试防控");
			if (risk.RiskBeforeSwitch && board.AllowedSwitches.Length > 0) text.Append("  ·  换宠前可能被控");
		}
		else if (board.Forecast?.InDanger == true && mine.Hp > 0)
			text.Append("\n注意  对方单招估伤可能击倒我方");
		else if (board.Forecast?.SpeedOrder is { Length: > 0 } order)
			text.Append("\n先手  ").Append(order);
		return new(AdviceKind.Turn, text.ToString(), Describe(board));
	}

	private static string Health(AdvicePet pet)
	{
		string hp = pet.MaxHp == 0 ? "血量未知" : pet.Hp == 0 ? "已阵亡" :
			$"{pet.Hp}/{pet.MaxHp} ({Math.Max(1, 100 * pet.Hp / pet.MaxHp)}%)";
		return $"{pet.SpeciesName ?? $"#{pet.Species}"}  {hp}" + (pet.Shield > 0 ? $"  盾 {pet.Shield}" : "");
	}

	internal static AdviceNotice Decision(AdviceBoard board, BattleAdvice answer, bool preview, TimeSpan elapsed)
	{
		string comparison = board.Local == null ? "" : board.Local.Slot == answer.Slot ? "  ·  与本地一致" :
			$"\n本地参考（未执行）  {ActionName(board, board.Local)}";
		string wait = preview ? "  ·  等待开栏" : "";
		return new(preview ? AdviceKind.Preview : AdviceKind.Suggestion,
			$"{ActionName(board, answer)}  ·  {elapsed.TotalSeconds:F2} 秒{wait}\n理由  {answer.Reason}{comparison}");
	}

	internal static string ActionName(AdviceBoard board, BattleAdvice advice)
	{
		if (advice.Slot > 0) return Move(board.Mine[0], advice.Slot, false);
		var target = Array.Find(board.Mine, pet => pet.Index == -advice.Slot);
		string verb = board.Mine[0].Hp == 0 && board.Mine[0].MaxHp > 0 ? "补位" : "换入";
		return $"{verb} {-advice.Slot} 号 {target?.SpeciesName ?? advice.SwitchName}".TrimEnd();
	}

	internal static string Describe(AdviceBoard board)
	{
		var mine = board.Mine[0];
		var rival = board.Rival[0];
		var text = new StringBuilder();
		text.AppendLine("我方阵容：" + string.Join("  ", board.Mine.Select(Roster)));
		text.AppendLine("对方阵容：" + string.Join("  ", board.Rival.Select(Roster)));
		text.AppendLine($"第 {board.Round + 1} 回合  {Pet(mine)}  对阵  {Pet(rival)}");
		text.AppendLine($"我方：{Status(mine)}  对方：{Status(rival)}");
		var known = rival.Moves().Select(move => Detail(move)).ToArray();
		text.AppendLine("对方已知技能：" + (known.Length == 0 ? "未知" : string.Join("、", known)));
		text.AppendLine(board.WeatherLeft > 0
			? $"场地（剩{board.WeatherLeft}回合）：{board.FieldEffect ?? $"#{board.Weather}"}" : "场地：无生效天气或环境");
		if (mine.Species == 3362)
		{
			string talent = (mine.TalentId, mine.TalentLevel) switch
			{
				(118, > 0) => "咏叹调（3段换歌）",
				(119, > 0) => "宣叙调（5段换歌）",
				_ => "未确认觉醒血脉"
			};
			text.AppendLine($"塞勒姆：{talent}  歌曲 {Count(mine.Chorus)}  旋律 {Count(mine.Melody)}  对手魅惑：{(rival.Charmed ? "有" : "未检测到")}");
		}
		if (!board.HasActions) return text.Append("暂无已知可用技能或换宠目标，跳过请求").ToString();
		if (board.AllowedSlots.Length > 0) text.AppendLine("可用技能：" + string.Join("  ", board.AllowedSlots.Select(slot => Move(mine, slot, true))));
		if (board.AllowedSwitches.Length > 0) text.AppendLine("可换宠物：" + string.Join("  ", board.Mine.Where(pet => board.AllowedSwitches.Contains(pet.Index)).Select(pet => $"[{pet.Index}]{Pet(pet)}")));
		if (board.Forecast is { } forecast)
		{
			if (forecast.SpeedOrder != null) text.AppendLine(forecast.SpeedOrder);
			if (forecast.Intent is { Likely: not null } intent)
				text.AppendLine("预计对方可能用" + intent.Basis + (intent.Alternatives.Length == 0 ? "" : "。另防" + intent.Alternatives));
			if (forecast.Orpheus is { } music) text.AppendLine(music.Focus + (music.Scales == null ? "" : "。" + music.Scales));
			if (forecast.Strategy is { } plan)
			{
				text.AppendLine("全队对位：" + plan.Teams);
				text.AppendLine("防控窗口：" + plan.Guards);
				if (plan.Trade != null) text.AppendLine("换子判断：" + plan.Trade);
			}
			text.AppendLine("保宠判断：" + forecast.Survival);
			if (forecast.Matchup != null) text.AppendLine("对位推演：" + forecast.Matchup);
			if (forecast.ControlRisk != null) text.AppendLine("控制预警：" + forecast.ControlRisk);
			if (forecast.Outgoing.Length > 0) text.AppendLine("我方单招估伤（含已计固伤）：" + forecast.Outgoing);
			if (forecast.Incoming.Length > 0) text.AppendLine("对方单招估伤（含已计固伤）：" + forecast.Incoming);
			if (forecast.Race.Length > 0) text.AppendLine("抢速判断：" + forecast.Race);
			if (forecast.SwitchRisk.Length > 0) text.AppendLine("换入单招估伤/精力含盾：" + forecast.SwitchRisk);
		}
		return text.Append("本地参考（未执行）：").Append(board.Local == null ? "暂无" : Choice(board, board.Local)).ToString();
	}

	internal static string Choice(AdviceBoard board, BattleAdvice advice) =>
		$"{ActionName(board, advice)} · {advice.Reason}";

	private static string Count(int value) => value < 0 ? "未知" : value.ToString();

	private static string Pet(AdvicePet pet) => $"{pet.SpeciesName ?? $"#{pet.Species}"} {pet.Hp}/{pet.MaxHp}";

	private static string Status(AdvicePet pet)
	{
		string[] names = ["物攻", "物防", "魔攻", "魔防", "速度", "命中", "闪避", "暴击"];
		var parts = pet.Stages.Split(',').Zip(names, (stage, name) => stage == "0" ? "" : name + (stage.StartsWith('-') ? "" : "+") + stage)
			.Where(value => value.Length > 0).ToList();
		if (pet.CrystalExcited is bool excited) parts.Add(excited ? "激发态" : "基态");
		if (pet.Shield > 0) parts.Add($"盾{pet.Shield}");
        if (pet.DeerMarker is >0) parts.Add($"灵气标记{pet.DeerMarker}");
		if (pet.Growth != null) parts.Add(pet.Growth);
		if (pet.Guards?.Length > 0) parts.Add("防控(技能:回合)" + pet.Guards);
		return parts.Count == 0 ? "暂无已知强化或标记" : string.Join(" ", parts);
	}

	private static string Pp(AdviceMove? move) =>
		move?.Pp?.ToString() ?? (move?.EstimatedPp is byte estimate ? $"估算{estimate}" : "未知");

	private static string Detail(AdviceMove move)
	{
		string type = move.DamageType switch { 1 => "物攻", 2 => "魔攻", 3 => "变化", _ => "" };
		return $"{move.Name ?? $"#{move.Id}"}({AttrChart.Name(move.Element ?? 0)}{type} {move.Speed?.ToString() ?? "?"}速 PP {Pp(move)})";
	}

	private static string Roster(AdvicePet pet)
	{
		string talent = pet.TalentId == 0 ? "血脉未知" : pet.TalentLevel == 0 ? "未确认觉醒" :
			Codex.TalentDesc(pet.TalentId)?.Name ?? $"血脉#{pet.TalentId}";
		string speed = pet.PanelSpeed is > 0 ? $" 速度{pet.PanelSpeed}" + (pet.PanelSpeed == pet.MaxSpeedEstimate ? "(满速)" : "") : "";
		return $"{pet.SpeciesName ?? $"#{pet.Species}"}（{talent}）{speed}";
	}

	private static AdviceMove? At(AdvicePet pet, int slot) =>
		slot switch { 1 => pet.Slot1, 2 => pet.Slot2, 3 => pet.Slot3, 4 => pet.Slot4, _ => null };

	private static string Move(AdvicePet pet, int slot, bool showPp)
	{
		var move = At(pet, slot);
		if (move == null) return $"第{slot}格";
		return $"[{slot}]" + (showPp ? Detail(move) : move.Name ?? $"#{move.Id}");
	}
}
