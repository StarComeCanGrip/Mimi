using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class MarkIcons
{
	public sealed class Spec : IEquatable<Spec>
	{

		[CompilerGenerated]
		private Type FS2EsBm4cIv
		{
			[CompilerGenerated]
			get
			{
				return typeof(Spec);
			}
		}

		public string Key { get; init; }

		public string FileName { get; init; }

		public string Name { get; init; }

		public string Source { get; init; }

		public Spec(string Key, string FileName, string Name, string Source)
		{
			this.Key = Key;
			this.FileName = FileName;
			this.Name = Name;
			this.Source = Source;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Spec");
			stringBuilder.Append(" { ");
			if (S0tEsqAmAW9(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool S0tEsqAmAW9(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Key = ");
			P_0.Append((object?)Key);
			P_0.Append(", FileName = ");
			P_0.Append((object?)FileName);
			P_0.Append(", Name = ");
			P_0.Append((object?)Name);
			P_0.Append(", Source = ");
			P_0.Append((object?)Source);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Spec? left, Spec? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Spec? left, Spec? right)
		{
			if ((object)left != right)
			{
				return left?.Equals(right) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(FS2EsBm4cIv) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Key)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.FileName)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Source);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Spec);
		}

		[CompilerGenerated]
		public bool Equals(Spec? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && FS2EsBm4cIv == other.FS2EsBm4cIv && EqualityComparer<string>.Default.Equals(this.Key, other.Key) && EqualityComparer<string>.Default.Equals(this.FileName, other.FileName) && EqualityComparer<string>.Default.Equals(this.Name, other.Name))
				{
					return EqualityComparer<string>.Default.Equals(this.Source, other.Source);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Spec(Spec original)
		{
			this.Key = original.Key;
			this.FileName = original.FileName;
			this.Name = original.Name;
			this.Source = original.Source;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Key, out string FileName, out string Name, out string Source)
		{
			Key = this.Key;
			FileName = this.FileName;
			Name = this.Name;
			Source = this.Source;
		}

		static Spec()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public sealed class ToggleSpec : IEquatable<ToggleSpec>
	{

		[CompilerGenerated]
		private Type JnTEsCsx6Db
		{
			[CompilerGenerated]
			get
			{
				return typeof(ToggleSpec);
			}
		}

		public string Name { get; init; }

		public string[] Keys { get; init; }

		public ToggleSpec(string Name, string[] Keys)
		{
			this.Name = Name;
			this.Keys = Keys;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ToggleSpec");
			stringBuilder.Append(" { ");
			if (A8JEstyXuWX(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool A8JEstyXuWX(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Name = ");
			P_0.Append((object?)Name);
			P_0.Append(", Keys = ");
			P_0.Append(Keys);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(ToggleSpec? left, ToggleSpec? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(ToggleSpec? left, ToggleSpec? right)
		{
			if ((object)left != right)
			{
				return left?.Equals(right) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Type>.Default.GetHashCode(JnTEsCsx6Db) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(this.Keys);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as ToggleSpec);
		}

		[CompilerGenerated]
		public bool Equals(ToggleSpec? other)
		{
			if ((object)this != other)
			{
				if ((object)other == null || !(JnTEsCsx6Db == other.JnTEsCsx6Db) || !EqualityComparer<string>.Default.Equals(this.Name, other.Name))
				{
					return false;
				}
				return EqualityComparer<string[]>.Default.Equals(this.Keys, other.Keys);
			}
			return true;
		}

		[CompilerGenerated]
		private ToggleSpec(ToggleSpec original)
		{
			this.Name = original.Name;
			this.Keys = original.Keys;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Name, out string[] Keys)
		{
			Name = this.Name;
			Keys = this.Keys;
		}

		static ToggleSpec()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string AssetDir = "assets/combat/marks";

	public const int SourceSize = 24;

	public const int DrawSize = 16;

	public const int WorldMapIconSize = 40;

	private static readonly Spec[] W93HbgkX9f3;

	private static readonly Dictionary<string, Spec> lWZHbH3d5Eo;

	private static readonly Dictionary<string, Spec> SAfHb0tRt90;

	public static readonly IReadOnlyList<ToggleSpec> Toggles;

	public static IReadOnlyList<Spec> List => W93HbgkX9f3;

	public static IReadOnlyDictionary<string, Spec> All => lWZHbH3d5Eo;

	public static string? PathOf(string key)
	{
		if (!lWZHbH3d5Eo.TryGetValue(key, out var value))
		{
			return null;
		}
		return "assets/combat/marks/" + value.FileName;
	}

	public static string? ResourceNameOfPath(string? path)
	{
		if (path == null || !SAfHb0tRt90.TryGetValue(path.Replace('\\', '/'), out var value))
		{
			return null;
		}
		return "Tianji.Combat.Marks." + value.FileName;
	}

	public static Stream? OpenBundled(string? path)
	{
		string text = ResourceNameOfPath(path);
		if (text == null)
		{
			return null;
		}
		return typeof(MarkIcons).Assembly.GetManifestResourceStream(text);
	}

	public static string? PathOf(string key, Func<string, bool> exists)
	{
		string text = PathOf(key);
		if (text == null || !exists(text))
		{
			return null;
		}
		return text;
	}

	public static string NameOf(string key)
	{
		if (!lWZHbH3d5Eo.TryGetValue(key, out var value))
		{
			return "";
		}
		return value.Name;
	}

	public static string SourceOf(string key)
	{
		if (!lWZHbH3d5Eo.TryGetValue(key, out var value))
		{
			return "";
		}
		return value.Source;
	}

	public static bool IsKnown(string key)
	{
		return lWZHbH3d5Eo.ContainsKey(key);
	}

	public static string FallbackText(string? label)
	{
		if (!string.IsNullOrWhiteSpace(label))
		{
			using (StringRuneEnumerator stringRuneEnumerator = label.Trim().EnumerateRunes().GetEnumerator())
			{
				if (stringRuneEnumerator.MoveNext())
				{
					return stringRuneEnumerator.Current.ToString();
				}
			}
			return "?";
		}
		return "?";
	}

	public static string? CountFromLabel(string? label)
	{
		if (string.IsNullOrEmpty(label))
		{
			return null;
		}
		int i;
		for (i = 0; i < label.Length && (label[i] < '0' || label[i] > '9'); i++)
		{
		}
		int num = i;
		for (; i < label.Length && label[i] >= '0' && label[i] <= '9'; i++)
		{
		}
		if (i <= num)
		{
			return null;
		}
		int num2 = num;
		return label.Substring(num2, i - num2);
	}

	static MarkIcons()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		W93HbgkX9f3 = new Spec[103]
		{
			new Spec("equation", "equation.png", "属性方程", "talent:59"),
			new Spec("gangqi", "gangqi.png", "罡气·彻甲", "talent:78"),
			new Spec("gangqi_cunjin", "gangqi_cunjin.png", "罡气·寸劲", "talent:79"),
			new Spec("bud", "bud.png", "花蕾·滋养", "Mingxi:U+2618"),
			new Spec("bud_2", "bud_2.png", "花蕾·滋养2次", "Mingxi:U+1F340"),
			new Spec("bud_3", "bud_3.png", "花蕾·滋养3次", "Mingxi:U+1F339"),
			new Spec("bud_done", "bud_done.png", "花蕾·已采", "Mingxi:U+1F940"),
			new Spec("status_sleep", "status_sleep.png", "睡眠", "EffectPluginLib.swf:ICON_101"),
			new Spec("status_paralysis", "status_paralysis.png", "麻醉", "EffectPluginLib.swf:ICON_102"),
			new Spec("status_burn", "status_burn.png", "烧伤", "EffectPluginLib.swf:ICON_103"),
			new Spec("status_freeze", "status_freeze.png", "冰冻", "EffectPluginLib.swf:ICON_104"),
			new Spec("status_poison", "status_poison.png", "中毒", "EffectPluginLib.swf:ICON_105"),
			new Spec("status_toxic", "status_toxic.png", "剧毒", "EffectPluginLib.swf:ICON_106"),
			new Spec("status_confusion", "status_confusion.png", "混乱", "EffectPluginLib.swf:ICON_107"),
			new Spec("status_fear", "status_fear.png", "恐惧", "EffectPluginLib.swf:ICON_108"),
			new Spec("status_parasite", "status_parasite.png", "寄生", "EffectPluginLib.swf:ICON_109"),
			new Spec("status_curse", "status_curse.png", "诅咒", "EffectPluginLib.swf:ICON_110"),
			new Spec("status_charm", "status_charm.png", "迷惑", "EffectPluginLib.swf:ICON_111"),
			new Spec("status_nightmare", "status_nightmare.png", "恶梦", "EffectPluginLib.swf:ICON_112"),
			new Spec("status_bind", "status_bind.png", "束缚", "EffectPluginLib.swf:ICON_113"),
			new Spec("status_shield", "status_shield.png", "护盾", "EffectPluginLib.swf:ICON_114"),
			new Spec("status_immune", "status_immune.png", "免疫异常", "EffectPluginLib.swf:ICON_117"),
			new Spec("status_immune_debuff", "status_immune_debuff.png", "免疫负面强化", "EffectPluginLib.swf:ICON_118"),
			new Spec("status_extra_pp", "status_extra_pp.png", "额外耗 PP", "EffectPluginLib.swf:ICON_119"),
			new Spec("status_immune_expel", "status_immune_expel.png", "免疫驱逐", "EffectPluginLib.swf:ICON_120"),
			new Spec("demon", "demon.png", "魔障", "self"),
			new Spec("charm", "charm.png", "魅惑", "self"),
			new Spec("stat_atk", "stat_atk.png", "攻击", "Mingxi:WorldMap/00032.png"),
			new Spec("stat_def", "stat_def.png", "防御", "Mingxi:WorldMap/00033.png"),
			new Spec("stat_spa", "stat_spa.png", "魔攻", "Mingxi:WorldMap/00034.png"),
			new Spec("stat_spd", "stat_spd.png", "魔防", "Mingxi:WorldMap/00035.png"),
			new Spec("stat_spe", "stat_spe.png", "速度", "Mingxi:WorldMap/00036.png"),
			new Spec("stat_hp", "stat_hp.png", "精力", "stats:hp.png"),
			new Spec("stat_hit", "stat_hit.png", "命中", "EffectPluginLib.swf:ICON_194"),
			new Spec("stat_eva", "stat_eva.png", "闪避", "EffectPluginLib.swf:ICON_193"),
			new Spec("stat_crit", "stat_crit.png", "暴击", "EffectPluginLib.swf:ICON_192"),
			new Spec("dance", "dance.png", "舞伴", "self"),
			new Spec("caihong", "caihong.png", "裁虹之姿", "self"),
			new Spec("jinyu", "jinyu.png", "烬羽之姿", "self"),
			new Spec("yinyang", "yinyang.png", "阴阳", "self"),
			new Spec("douqi", "douqi.png", "斗气", "self"),
			new Spec("linglu", "linglu.png", "灵露", "self"),
			new Spec("layer", "layer.png", "层岚", "self"),
			new Spec("salem", "salem.png", "塞勒姆·歌曲", "self"),
			new Spec("xuanlv", "xuanlv.png", "塞勒姆·旋律", "self"),
			new Spec("zhanye", "zhanye.png", "斩业之力", "self"),
			new Spec("milk", "milk.png", "奶位", "self"),
			new Spec("baiduo", "baiduo.png", "白堕", "self"),
			new Spec("seal", "seal.png", "禁锢", "self"),
			new Spec("lingneng", "lingneng.png", "灵能", "self"),
			new Spec("lingneng_count", "lingneng_count.png", "剩余强化次数", "self"),
			new Spec("lingya", "lingya.png", "灵芽", "self"),
			new Spec("demon_energy", "demon_energy.png", "魔能", "self"),
			new Spec("heaven_fire", "heaven_fire.png", "天火印记", "self"),
			new Spec("medea", "medea.png", "遗音印记", "self"),
			new Spec("morpheus_color", "morpheus_color.png", "着色", "talent:114"),
			new Spec("morpheus_sketch", "morpheus_sketch.png", "写生", "talent:114"),
			new Spec("shiyuan", "shiyuan.png", "噬元械龙", "self"),
			new Spec("chongneng", "chongneng.png", "充能机甲", "self"),
			new Spec("qingfu", "qingfu.png", "青蚨", "self"),
			new Spec("gangqi_b", "gangqi_b.png", "被打入的罡气", "Mingxi:U+2460 #0066FF"),
			new Spec("gangqi_b_2", "gangqi_b_2.png", "被打入的罡气2层", "Mingxi:U+2461 #0066AA"),
			new Spec("qiyun", "qiyun.png", "气蕴沧溟", "self"),
			new Spec("youhun", "youhun.png", "游魂", "self"),
			new Spec("suoqiang", "suoqiang.png", "锁强", "EffectPluginLib.swf:ICON_116"),
			new Spec("yinjie", "yinjie.png", "音阶", "self"),
			new Spec("xiezou", "xiezou.png", "协奏", "self"),
			new Spec("orpheus_scale", "orpheus_scale.png", "音阶·俄尔普斯", "self"),
			new Spec("orpheus_concerto", "orpheus_concerto.png", "协奏·俄尔普斯", "self"),
			new Spec("yidiao", "yidiao.png", "移调", "self"),
			new Spec("zhuandiao", "zhuandiao.png", "转调", "self"),
			new Spec("healing_down", "healing_down.png", "定额减疗", "self:talent-target-svg"),
			new Spec("healing_rate_down", "healing_rate_down.png", "减疗", "self:healing-plus-svg"),
			new Spec("healing_rate_up", "healing_rate_up.png", "增疗", "self:healing-plus-svg"),
			new Spec("healing_block", "healing_block.png", "禁疗", "self:healing-block-svg"),
			new Spec("crane_hunt", "crane_hunt.png", "狩猎印记", "self:talent-target-svg"),
			new Spec("ice_mark", "ice_mark.png", "冰雪标记", "self:talent-target-svg"),
			new Spec("rewound", "rewound.png", "已被回溯", "self:talent-target-svg"),
			new Spec("bright_light", "bright_light.png", "明光标记", "self:talent-target-svg"),
			new Spec("time_weather", "time_weather.png", "天气回合压缩", "self:talent-target-svg"),
			new Spec("time_departure", "time_departure.png", "易伤", "self:talent-target-svg"),
			new Spec("spirit_lure", "spirit_lure.png", "灵引", "self:talent-target-svg"),
			new Spec("soul_ghost", "soul_ghost.png", "魂链·幽魂", "self:soul-chain-svg"),
			new Spec("healing_invert", "healing_invert.png", "回血倒置", "self:soul-chain-svg"),
			new Spec("ileana_lock", "ileana_lock.png", "锁定·本局", "self:permanent-target-svg"),
			new Spec("slaughter_shadow", "slaughter_shadow.png", "戮影·本局", "self:permanent-target-svg"),
			new Spec("xuanwu_reversal", "xuanwu_reversal.png", "逆转", "self:xuanwu-reversal"),
			new Spec("frost_sword_qi", "frost_sword_qi.png", "剑气", "self:talent-target-svg"),
			new Spec("frost_sword_intent", "frost_sword_qi.png", "剑意", "self:talent-target-svg"),
			new Spec("pandora_shadow", "pandora_shadow.png", "厄影", "self:talent-target-svg"),
			new Spec("purple_dust", "purple_dust.png", "幽鳞紫尘", "self:imagegen"),
			new Spec("firelight_target", "firelight_target.png", "火光印记", "self:legacy-target"),
			new Spec("guardian_target", "guardian_target.png", "守护印记", "self:legacy-target"),
			new Spec("milk_confusion", "milk_confusion.png", "柴影奶光印记", "self:legacy-target"),
			new Spec("fire_dance", "fire_dance.png", "火舞", "self:fire-dance-vector"),
			new Spec("fuying", "fuying.png", "浮映", "self:fuying-vector"),
			new Spec("reincarnation_circle", "reincarnation_circle.png", "轮回法阵", "self:reincarnation-circle"),
			new Spec("war_illusion", "war_illusion.png", "虚幻", "self:war_illusion"),
			new Spec("earth_hatred", "earth_hatred.png", "仇恨", "self:earth_hatred"),
			new Spec("garbled_code", "garbled_code.png", "乱码", "self:pixel-code"),
			new Spec("crystal_electron", "crystal_electron.png", "电子", "self:crystal-electron"),
			new Spec("frost_pact", "frost_pact.png", "霜契", "self:frost-dragon"),
			new Spec("frost_armor", "ice_mark.png", "冰霜", "self:frost-dragon")
		};
		lWZHbH3d5Eo = W93HbgkX9f3.ToDictionary<Spec, string>((Spec s) => s.Key, StringComparer.Ordinal);
		SAfHb0tRt90 = W93HbgkX9f3
			.GroupBy((Spec s) => "assets/combat/marks/" + s.FileName, StringComparer.OrdinalIgnoreCase)
			.ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);
		Toggles = new ToggleSpec[24]
		{
			new ToggleSpec("舞伴", new string[3] { "dance", "caihong", "jinyu" }),
			new ToggleSpec("阴阳", new string[1] { "yinyang" }),
			new ToggleSpec("魔障", new string[3] { "demon", "demon_energy", "pandora_shadow" }),
			new ToggleSpec("斗气", new string[5] { "douqi", "baiduo", "seal", "youhun", "suoqiang" }),
			new ToggleSpec("灵露", new string[4] { "linglu", "lingneng", "lingneng_count", "lingya" }),
			new ToggleSpec("魅惑", new string[3] { "salem", "xuanlv", "charm" }),
			new ToggleSpec("斩业", new string[1] { "zhanye" }),
			new ToggleSpec("强化", new string[8] { "stat_atk", "stat_def", "stat_spa", "stat_spd", "stat_spe", "stat_hit", "stat_eva", "stat_crit" }),
			new ToggleSpec("异常", new string[18]
			{
				"status_sleep", "status_paralysis", "status_burn", "status_freeze", "status_poison", "status_toxic", "status_confusion", "status_fear", "status_parasite", "status_curse",
				"status_charm", "status_nightmare", "status_bind", "status_shield", "status_immune", "status_immune_debuff", "status_extra_pp", "status_immune_expel"
			}),
			new ToggleSpec("奶位高亮", new string[1] { "milk" }),
			new ToggleSpec("属性方程", new string[1] { "equation" }),
			new ToggleSpec("花蕾滋养", new string[4] { "bud", "bud_2", "bud_3", "bud_done" }),
			new ToggleSpec("层岚标记", new string[1] { "layer" }),
			new ToggleSpec("罡气标记", new string[2] { "gangqi_b", "gangqi_b_2" }),
			new ToggleSpec("气蕴沧溟", new string[1] { "qiyun" }),
			new ToggleSpec("噬元械龙", new string[1] { "shiyuan" }),
			new ToggleSpec("充能机甲", new string[1] { "chongneng" }),
			new ToggleSpec("青蚨标记", new string[1] { "qingfu" }),
			new ToggleSpec("天火印记", new string[1] { "heaven_fire" }),
			new ToggleSpec("遗音印记", new string[1] { "medea" }),
			new ToggleSpec("俄尔普斯", new string[4] { "orpheus_scale", "orpheus_concerto", "yidiao", "zhuandiao" }),
			new ToggleSpec("血脉资源", new string[23]
			{
				"healing_down", "healing_rate_down", "healing_rate_up", "crane_hunt", "ice_mark", "rewound", "bright_light", "time_weather", "time_departure", "spirit_lure",
				"morpheus_color", "morpheus_sketch", "soul_ghost", "healing_invert", "ileana_lock", "slaughter_shadow", "frost_sword_qi", "frost_sword_intent", "fire_dance", "fuying", "reincarnation_circle",
				"earth_hatred", "war_illusion"
			}),
			new ToggleSpec("禁疗标记", new string[1] { "healing_block" }),
			new ToggleSpec("逆转标记", new string[1] { "xuanwu_reversal" })
		};
	}
}
