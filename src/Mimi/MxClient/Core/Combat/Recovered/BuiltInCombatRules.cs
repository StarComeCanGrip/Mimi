using System.Collections.Generic;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;


namespace MxClient.Core.Combat.Recovered;

internal static class BuiltInCombatRules
{
	internal static readonly PassiveRule[] hLSH5afwdxx;

	internal static readonly SkillRule[] k45H53h0T2P;

	static BuiltInCombatRules()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
hLSH5afwdxx = new PassiveRule[11]
		{
			new PassiveRule(PassiveKind.Salem, SourceMark.Verified, "talent 118 咏叹调 / 119 宣叙调（对方血脉不下发，不能按物种猜）", new uint[0], new ushort[2] { 118, 119 }, new Dictionary<string, int>
			{
				{ "thresholdA", 3 },
				{ "thresholdB", 5 },
				{ "maxMelody", 6 },
				{ "maxChorus", 3 },
				{ "charmedRounds", 3 },
				{ "noWeatherTalent", 119 },
				{ "talentA", 118 }
			}),
			new PassiveRule(PassiveKind.LingYa, SourceMark.Verified, "species 3380（泷景）或 talent 123 灵芽", new uint[1] { 3380u }, new ushort[1] { 123 }, new Dictionary<string, int>
			{
				{ "maxLingLu", 3 },
				{ "maxLingNengCount", 4 }
			}),
			new PassiveRule(PassiveKind.KuangShi, SourceMark.Verified, "species 3159/12942/12966/12976/13027 或 talent 76 鏖斗", new uint[5] { 3159u, 12942u, 12966u, 12976u, 13027u }, new ushort[1] { 76 }, new Dictionary<string, int>
			{
				{ "maxDouQi", 100 },
				{ "douQiPerAdjacent", 10 },
				{ "maxBaiDuo", 5 }
			}),
			new PassiveRule(PassiveKind.WuSheng, SourceMark.Verified, "species 3316（乾坤武圣）", new uint[1] { 3316u }, new ushort[0], new Dictionary<string, int>()),
			new PassiveRule(PassiveKind.Dance, SourceMark.Verified, "species 3285（希柯莉）且技能栏有 3615 妙舞凝睇", new uint[1] { 3285u }, new ushort[0], new Dictionary<string, int>
			{
				{ "danceSkill", 3615 },
				{ "hits", 3 }
			}),
			new PassiveRule(PassiveKind.YinYang, SourceMark.Verified, "species 3374（拂影游侠）", new uint[1] { 3374u }, new ushort[0], new Dictionary<string, int>
			{
				{ "maxYang", 2 },
				{ "maxYin", 2 }
			}),
			new PassiveRule(PassiveKind.Demon, SourceMark.Verified, "species 3407（厄影潘多拉）", new uint[1] { 3407u }, new ushort[0], new Dictionary<string, int> { { "maxDemon", 4 } }),
			new PassiveRule(PassiveKind.Bud, SourceMark.Verified, "species 3262（弥迹辛西娅）", new uint[1] { 3262u }, new ushort[0], new Dictionary<string, int> { { "maxNourish", 3 } }),
			new PassiveRule(PassiveKind.GangQi, SourceMark.Verified, "species 3172（巴哈姆特）", new uint[1] { 3172u }, new ushort[0], new Dictionary<string, int>
			{
				{ "startA", 6 },
				{ "maxBTotal", 6 },
				{ "cap78", 2 },
				{ "cap79", 1 },
				{ "talent79", 79 }
			}),
			new PassiveRule(PassiveKind.Equation, SourceMark.Verified, "species 3124 或 talent 59（御械女帝·属性方程）", new uint[1] { 3124u }, new ushort[1] { 59 }, new Dictionary<string, int>()),
			new PassiveRule(PassiveKind.FrostSword, SourceMark.Verified, "species 3448（霜刺）", new uint[1] { 3448u }, new ushort[0], new Dictionary<string, int>())
		};
		k45H53h0T2P = new SkillRule[349]
		{
			new SkillRule(101u, "守护之力", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(185u, "神秘力量", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1097u, "光之守护", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1129u, "亡者复兴", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1136u, "守望之火", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1139u, "固守", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1169u, "自作聪明", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1172u, "兽性觉醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1199u, "H120维护", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1200u, "蛛后觉醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1212u, "梦想之力", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1265u, "剑意觉醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1270u, "唯我独尊", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1294u, "圣佑之体", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1304u, "冰晶魔镜", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1317u, "铁骑觉醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1335u, "黄金铁骑", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1337u, "恶魔之拥", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1338u, "暗影觉醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1373u, "支配死灵", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1374u, "猎手觉醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1379u, "神圣庇护", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1384u, "Vk30核心", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1391u, "光荣觉醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1404u, "龙之传承", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1411u, "约纵离横", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1443u, "神秘料理", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1477u, "国富论", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1484u, "严阵以待", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1488u, "励志", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1493u, "列王守护", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1495u, "暗之帷幕", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1507u, "桃园之誓", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1524u, "苍穹之光", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1526u, "流萤辉魄", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1533u, "幽凰剑体", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1538u, "星耀秘能", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1541u, "龙战于野", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1543u, "霸王英姿", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1550u, "铁索横江", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1553u, "闭月", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1557u, "人中吕布", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1567u, "飞天穿云", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1574u, "拂晓之翼", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1576u, "狂浪觉醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1583u, "凝霜", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1586u, "龙鳞战甲", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1592u, "49KL之光", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1603u, "星隐", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1604u, "太初觉醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1613u, "雷霆万钧", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1617u, "猎手", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1620u, "铁骑", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1622u, "暗影", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1625u, "吟风", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1629u, "青龙玉屏", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1641u, "阴阳言灵", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1643u, "化土为疆", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1648u, "黑翼虎跃", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1658u, "天罗乾坤", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1667u, "圣洁之光", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1679u, "圣耀星翼", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1684u, "四叶草", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1694u, "红桃魔萝", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1699u, "永夜幻境", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1710u, "春暖花开", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1719u, "飞鸿覆羽", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1723u, "天寒露凝", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1726u, "魂逝龙息", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1730u, "尬舞", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1741u, "白雪如絮", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1743u, "水月倒影", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1748u, "希望之光", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1756u, "森罗幻界", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1760u, "万毒鸩羽", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1767u, "积土成山", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1776u, "双姝并蒂", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1799u, "圣域龙阵", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1803u, "上善若水", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1805u, "舞火流风", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1811u, "玄冥", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1821u, "绝尘", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1827u, "圣灵滋养", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1836u, "龙息凝神", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1838u, "磐岩坚壁", SourceMark.Verified, "洛克宝典完整解析：免疫异常5回合；陨石天气6回合与防控分开，终止裂石摧坚效果", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1839u, "裂石摧坚", SourceMark.Verified, "洛克宝典完整解析：免疫异常与负面5回合；反伤2回合与防控分开，终止磐岩坚壁效果", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1845u, "天使光环", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1846u, "格挡招式", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1849u, "乐以道合", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1852u, "灵心慧念", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1855u, "水光幻镜", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1866u, "境领圣威", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1870u, "清歌润雨", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1873u, "尘虚剑意", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1877u, "自然之友", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1881u, "火靈助力", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1894u, "超凡醒悟", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1899u, "云深静立", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1902u, "海皇之佑", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1908u, "魔神现世", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1911u, "凝息深潜", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1917u, "棋巧稳著", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1920u, "疗愈柔弦", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1931u, "能量守护", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(1934u, "美味月饼", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1942u, "海草律动", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1944u, "碧海承风", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1946u, "铁甲扬波", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1956u, "林间伪装", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1959u, "水灵动", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1968u, "火护壁", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(1972u, "亚特体质", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1980u, "冷月血脉", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1983u, "潮逆", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(1988u, "覆海猛蛟", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(1996u, "极速之翼", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2004u, "魔尾焰", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2007u, "感恩舞曲", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2016u, "无限水雾", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(2019u, "极地冰封", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2022u, "拏云翻霄", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2025u, "主角光环", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2039u, "耀阳颂", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 2)
			}),
			new SkillRule(2061u, "辞旧迎新", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2064u, "祥瑞景炎", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2070u, "如意", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2079u, "循循善诱", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2087u, "主灵现", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2089u, "鼠进宝", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2107u, "群鸦风暴", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2111u, "气覆山河", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2115u, "炽热魔血", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2134u, "大品天仙决", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2154u, "咒怨附体", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2158u, "机械之躯", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2174u, "幽幽斗篷", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2179u, "狼魂附体", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2182u, "穷溟驾浪", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(2186u, "乌拉灵环", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2215u, "万物尘埃", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(2217u, "精灵神佑", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2220u, "心随乐动", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(2227u, "怀霜临云", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2228u, "燕侠高志", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2232u, "风雨欲来", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2238u, "冰莲原力", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2241u, "十年同游", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2243u, "墨色极寒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2277u, "筮象", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2327u, "尾巴甩甩", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2331u, "华景长明", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2355u, "四翼守护", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2358u, "神龙现首", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 7)
			}),
			new SkillRule(2360u, "游龙归海", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2375u, "液态化身", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2382u, "时空回溯", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2397u, "无形铠甲", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2412u, "戕钺御体", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2426u, "萌生爱意", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2434u, "析界成微", SourceMark.Verified, "技能详解：首段净化后免疫异常3回合", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2483u, "", SourceMark.Verified, "层岚风切：命中叠层", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Layer, 0, 0, EffectTarget.EnemyTarget)
			}),
			new SkillRule(2489u, "金石水泽", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2505u, "风铃光羽", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2509u, "七彩王冠", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2518u, "七月之力", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2534u, "谕灵王冕", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2538u, "寒冰巨盾", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2548u, "王牌投手", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2560u, "炎体加持", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2564u, "鸾凤舞镜", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2576u, "红袖", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2581u, "文武略懂", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2587u, "无双意志", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(2596u, "黑桃零域", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2619u, "王者之姿", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2647u, "怅语别吟", SourceMark.Verified, "技能详解：净化后3回合内免疫异常", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2650u, "启明", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 7)
			}),
			new SkillRule(2653u, "星瀚", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2659u, "尊贵", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 1)
			}),
			new SkillRule(2668u, "风烟尘晚", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 8)
			}),
			new SkillRule(2672u, "覆云摇岳", SourceMark.Verified, "完整解析明确自身免疫异常6回合并每回合净化负面，不等于免疫负面，不由暴晒天气时长推断", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2676u, "圣兵阵", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2682u, "乾明四至", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2694u, "春意盎然", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2701u, "地牢法则", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2710u, "寂愁不寐", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2732u, "青霄松风", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 8)
			}),
			new SkillRule(2745u, "花楹冠", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2769u, "迪莫抱抱", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2790u, "气迫沧溟", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(2796u, "幽冥终章", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2804u, "月寒空阶", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2806u, "翡翠衣裳", SourceMark.Verified, "完整解析独立明确自身免疫异常5回合，不由疾风天气时长推断", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2812u, "电能激荡", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2839u, "心如止水", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 7)
			}),
			new SkillRule(2842u, "吟秋结露", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2864u, "执明", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2866u, "胃口大开", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2870u, "浩瀚无边", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2886u, "清醒静音", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2887u, "波澜不惊", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2888u, "从谏如流", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2891u, "南陆祺光", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2919u, "轻翼成舞", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2926u, "怒目赤瞳", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2929u, "童话梦境", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2933u, "如花沐蕊", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2936u, "储能机甲", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2952u, "夜昏灯灭", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2959u, "善恶罚则", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 2)
			}),
			new SkillRule(2969u, "化险为夷", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2976u, "剑气横秋", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2983u, "蓄能脉冲", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2986u, "凌寒椛身", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2990u, "霜铠", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(2996u, "展诗会舞", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(2997u, "鸣钟蔽日", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(3001u, "紫萝之花", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(3005u, "呱想事成", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3009u, "跃龙门", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3023u, "智圆行方", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3037u, "勇气之盾", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3053u, "灵魂指引", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3056u, "神圣天平", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3074u, "电火行空", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3075u, "完美防御", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3100u, "神圣祝福", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3103u, "源远流长", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3112u, "钢铁守护", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3117u, "断狱", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3121u, "电磁感应", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(3124u, "朔月", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3126u, "怒火蓄焰", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3129u, "龙炎护盾", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3133u, "动合无形", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3142u, "绽镰追击", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3146u, "屏障缔造", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3147u, "力场庇护", SourceMark.Verified, "洛克宝典完整解析：免疫异常与负面5回合；首回合免疫后手固伤不作为防控时长", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3153u, "源古水环", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3157u, "源古水袖", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3162u, "云起雪飞", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 2)
			}),
			new SkillRule(3165u, "沧海遗珠", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3169u, "厉毒躯体", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3176u, "赫然圣德", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3177u, "震泽霜月", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 2)
			}),
			new SkillRule(3180u, "净水有生", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3183u, "灯引日换", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3184u, "叶密", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3191u, "积水成渊", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3195u, "幸运药剂", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3196u, "回复药剂", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3200u, "净化之星", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3208u, "焚血庇佑", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3212u, "圆之光环", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3219u, "雷磁盾体", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3222u, "神工意匠", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3225u, "", SourceMark.Verified, "砾尊狂狮：絷药援反", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.KuangShiBaiDuoHalf)
			}),
			new SkillRule(3226u, "", SourceMark.Verified, "砾尊狂狮：连云覆日（连续第 3 次）", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.KuangShiLianYun)
			}),
			new SkillRule(3228u, "", SourceMark.Verified, "砾尊狂狮：胁天怼灵（白堕 5 层）", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.KuangShiSeal, 0, 2, EffectTarget.EnemyTarget)
			}),
			new SkillRule(3229u, "", SourceMark.Verified, "砾尊狂狮：披甲错戈", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.KuangShiAdjacent)
			}),
			new SkillRule(3230u, "", SourceMark.Verified, "砾尊狂狮：凌阵躐敌（击杀）", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.KuangShiBonus, 0, 20)
			}),
			new SkillRule(3231u, "夯土砌山", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3233u, "侠兔守则", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3240u, "虚实", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 7)
			}),
			new SkillRule(3241u, "奇正", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 7)
			}),
			new SkillRule(3245u, "我来请客", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3248u, "猎影秘术", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3251u, "炮弹装载", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3256u, "莎乐美", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3259u, "号令回响", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3267u, "山止川行", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3268u, "气蕴沧溟", SourceMark.Verified, "技能详解：首段免疫异常4回合", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3286u, "守护秩序", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3292u, "蚀骨", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3295u, "腾焰飞芒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 2)
			}),
			new SkillRule(3296u, "威重令行", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3299u, "福气满载", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3303u, "导体感应", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(3316u, "缘梦初醒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 2)
			}),
			new SkillRule(3322u, "雾雨空濛", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3327u, "多姿多彩", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 7)
			}),
			new SkillRule(3328u, "垂丝海棠", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3332u, "对戒化形", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3335u, "镀锡铁皮", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3338u, "灵火引身", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3341u, "余烬庇护", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 8)
			}),
			new SkillRule(3346u, "脂肪御体", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3361u, "蝴蝶效应", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3363u, "无敌甲胄", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3369u, "琉云璃彩", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3370u, "马踏飞燕", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3374u, "千钧破", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3383u, "", SourceMark.Verified, "震引明光：基础免疫异常5回合（PP 空时 9 回合的延长暂不自动判，避免 PP 状态不准时误导）", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3387u, "星河逐电", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3391u, "负气含灵", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3398u, "煌荧灼天", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3402u, "瀚海重波", SourceMark.Verified, "安麦伦：免疫异常与负面强化持续6回合；固伤减免单独持续1回合", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3414u, "天界之蕾", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3430u, "振荡共鸣", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3438u, "纳火斩勘", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3442u, "英勇无畏", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3445u, "赤诚之心", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3447u, "飒爽英姿", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3449u, "花影迷踪", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3457u, "怪力乱神", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 3)
			}),
			new SkillRule(3467u, "和平使者", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3472u, "修檀", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3480u, "玄林曦照", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3484u, "萌态可掬", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 1)
			}),
			new SkillRule(3485u, "吸星大法", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3489u, "瑰姿沐兰", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3490u, "", SourceMark.Verified, "辛西娅生息：星临苏物", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.BudStar, 0, 0, EffectTarget.EnemyActive)
			}),
			new SkillRule(3491u, "", SourceMark.Verified, "辛西娅生息：翠芽扶疏（连续第 3 回合）", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.BudSprout, 0, 0, EffectTarget.EnemyActive)
			}),
			new SkillRule(3495u, "飞龙激濑", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3507u, "风起云涌", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3525u, "紫光万道", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3541u, "踏雪寻梅", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3555u, "九九归一", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3584u, "招魂引", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3586u, "奇幻雪界", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3589u, "阵前舞", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3592u, "一见喜", SourceMark.Verified, "完整解析明确自身免疫异常与负面6回合", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3598u, "永夜生", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3603u, "豹纹守护", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3612u, "枯荣轮回", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3623u, "幽闭之地", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3627u, "汲寒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3634u, "腾雾游空", SourceMark.Verified, "完整解析独立明确自身免疫异常与负面6回合，不由阴雨天气时长推断", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3643u, "隐刺", SourceMark.Verified, "完整解析独立明确自身免疫异常6回合，不由曙光天气时长推断", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3673u, "振晷缓时", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3678u, "啸月呼星", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3694u, "涤尘净心", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3704u, "裂地壁垒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 1)
			}),
			new SkillRule(3708u, "鹿焰图腾", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3711u, "炽热冰炎", SourceMark.Verified, "完整解析明确自身免疫异常与负面5回合，天气分支不改变固定防控时长", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3742u, "暮野金环", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 5)
			}),
			new SkillRule(3754u, "鸣音瑞禾", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3775u, "星珠并蒂", SourceMark.Verified, "完整解析明确自身免疫异常与负面6回合，天气环境选择不改变固定防控时长", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3807u, "济寿散蚨", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3829u, "驴踏云", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 2)
			}),
			new SkillRule(3846u, "云腴显露", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3850u, "月华眷顾", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3879u, "莓果绽放", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 4)
			}),
			new SkillRule(3882u, "莓好旅途", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3901u, "柴华横溢", SourceMark.Verified, "完整解析独立明确自身免疫异常6回合，不由乐园环境时长推断", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3907u, "贪吃本性", SourceMark.Verified, "完整解析独立明确自身免疫异常6回合，不由减疗或血月天气时长推断", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3920u, "量子壁垒", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3923u, "玫瑰誓约", SourceMark.Verified, "完整解析明确自身免疫异常与负面6回合", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			}),
			new SkillRule(3991u, "谜画犬笑", SourceMark.Inferred, "描述含 免疫控制/防控/不会被控制/免疫异常，且不含 若/如果/则/几率/时，/时,", new SkillEffect[1]
			{
				new SkillEffect(SkillEffectKind.Guard, 6)
			})
		};
	}
}
