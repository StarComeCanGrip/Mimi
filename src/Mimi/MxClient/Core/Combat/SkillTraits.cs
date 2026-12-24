using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class SkillTraits
{
	public readonly struct Act : IEquatable<Act>
	{
		[CompilerGenerated]
		private readonly bool eDxulJECOS9;

		[CompilerGenerated]
		private readonly int nL9uld52MrG;

		[CompilerGenerated]
		private readonly uint uGJulYeM12u;

		public bool Mine
		{
			[CompilerGenerated]
			get
			{
				return eDxulJECOS9;
			}
			[CompilerGenerated]
			init
			{
				eDxulJECOS9 = value;
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return nL9uld52MrG;
			}
			[CompilerGenerated]
			init
			{
				nL9uld52MrG = value;
			}
		}

		public uint SkillId
		{
			[CompilerGenerated]
			get
			{
				return uGJulYeM12u;
			}
			[CompilerGenerated]
			init
			{
				uGJulYeM12u = value;
			}
		}

		public Act(bool Mine, int Index, uint SkillId)
		{
			eDxulJECOS9 = Mine;
			nL9uld52MrG = Index;
			uGJulYeM12u = SkillId;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Act");
			stringBuilder.Append(" { ");
			if (r8wulDYKBkO(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool r8wulDYKBkO(StringBuilder P_0)
		{
			P_0.Append("Mine = ");
			P_0.Append(Mine.ToString());
			P_0.Append(", Index = ");
			P_0.Append(Index.ToString());
			P_0.Append(", SkillId = ");
			P_0.Append(SkillId.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Act left, Act right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Act left, Act right)
		{
			return left.Equals(right);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<bool>.Default.GetHashCode(eDxulJECOS9) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(nL9uld52MrG)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(uGJulYeM12u);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is Act)
			{
				return Equals((Act)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Act other)
		{
			if (EqualityComparer<bool>.Default.Equals(eDxulJECOS9, other.eDxulJECOS9) && EqualityComparer<int>.Default.Equals(nL9uld52MrG, other.nL9uld52MrG))
			{
				return EqualityComparer<uint>.Default.Equals(uGJulYeM12u, other.uGJulYeM12u);
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out bool Mine, out int Index, out uint SkillId)
		{
			Mine = this.Mine;
			Index = this.Index;
			SkillId = this.SkillId;
		}

		static Act()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class TipControlHighlightsIterator : IEnumerable<(int Start, int Length)>, IEnumerable, IEnumerator<(int Start, int Length)>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private (int Start, int Length) _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string tip;

		public string _003C_003E3__tip;

		private IEnumerator _003C_003E7__wrap1;

		(int Start, int Length) IEnumerator<(int Start, int Length)>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public TipControlHighlightsIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num != -3 && num != 1)
			{
				return;
			}
			try
			{
			}
			finally
			{
				_003C_003Em__Finally1();
			}
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				case 0:
				{
					_003C_003E1__state = -1;
					int num = tip.IndexOf("\n描述: ", StringComparison.Ordinal);
					if (num < 0)
					{
						return false;
					}
					_003C_003E7__wrap1 = aHKH5l9FHNZ.Matches(tip, num + "\n描述: ".Length).GetEnumerator();
					_003C_003E1__state = -3;
					break;
				}
				case 1:
					_003C_003E1__state = -3;
					break;
				default:
					return false;
				}
				if (!_003C_003E7__wrap1.MoveNext())
				{
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					return false;
				}
				Match match = (Match)_003C_003E7__wrap1.Current;
				_003C_003E2__current = (Start: match.Index, Length: match.Length);
				_003C_003E1__state = 1;
				return true;
			}
			catch
			{
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<(int Start, int Length)> IEnumerable<(int Start, int Length)>.GetEnumerator()
		{
			TipControlHighlightsIterator tipControlHighlightsIterator;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				tipControlHighlightsIterator = this;
			}
			else
			{
				tipControlHighlightsIterator = new TipControlHighlightsIterator(0);
			}
			tipControlHighlightsIterator.tip = _003C_003E3__tip;
			return tipControlHighlightsIterator;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<(int, int)>)this).GetEnumerator();
		}

		static TipControlHighlightsIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Regex aHKH5l9FHNZ;

	private static readonly Regex tUQH5Ih386j;

	private static readonly HashSet<uint> NSoH5WPFG9S;

	private static readonly string[] ioGH5qf0LFc;

	public const uint DieZhang = 3016u;

	public const uint NanYan = 3352u;

	public const uint LiuZhi = 3454u;

	public const uint NianNian = 3419u;

	public static bool IsHardControl(uint skillId, string? description)
	{
		bool result;
		if (skillId != 2744 && skillId != 10012)
		{
			int num = (NSoH5WPFG9S.Contains(skillId) ? 1 : (IsHardControl(description) ? 1 : 0));
			result = (byte)num != 0;
		}
		else
		{
			result = false;
		}
		return result;
	}

	public static bool IsHardControl(string? description)
	{
		if (!string.IsNullOrEmpty(description))
		{
			return tUQH5Ih386j.IsMatch(description);
		}
		return false;
	}

	[IteratorStateMachine(typeof(TipControlHighlightsIterator))]
	public static IEnumerable<(int Start, int Length)> TipControlHighlights(string tip)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new TipControlHighlightsIterator(-2)
		{
			_003C_003E3__tip = tip
		};
	}

	public static string ElementName(int property)
	{
		if (property <= 0 || property >= ioGH5qf0LFc.Length)
		{
			return "";
		}
		return ioGH5qf0LFc[property];
	}

	public static string KindText(int property, int damageType)
	{
		string text = ElementName(property);
		string text2 = damageType switch
		{
			1 => "物理", 
			2 => "魔法", 
			3 => "变化", 
			_ => "", 
		};
		if (text.Length == 0)
		{
			return text2;
		}
		return text + "系" + text2;
	}

	public static void ApplyRound(IReadOnlyList<Act> acts, Func<bool, int, SpiritState?> find, Func<uint, bool> isPower)
	{
		int num = 19;
		SpiritState spiritState = null;
		Act act = default(Act);
		int num2 = 0;
		Act act2 = default(Act);
		Act act3 = default(Act);
		int num3 = 0;
		int num4 = 0;
		SpiritState spiritState2 = null;
		while (true)
		{
			int num5 = num;
			while (true)
			{
				switch (num5)
				{
				case 20:
					spiritState = find(act.Mine, act.Index);
					goto case 22;
				case 8:
					num2++;
					goto case 3;
				case 1:
					if (act2.SkillId == 0)
					{
						goto case 8;
					}
					goto case 14;
				case 0:
					if (act2.Mine == act.Mine)
					{
						goto case 8;
					}
					goto case 1;
				case 12:
					act3 = acts[num3];
					if (act3.Mine != act.Mine && act3.SkillId != 0)
					{
						goto case 6;
					}
					goto case 23;
				case 22:
					if (spiritState == null)
					{
						goto case 11;
					}
					goto case 16;
				case 2:
					act2 = acts[num2];
					goto case 0;
				case 11:
					if (act.SkillId == 3352)
					{
						goto end_IL_02a5;
					}
					goto default;
				case 18:
					if (num4 < acts.Count)
					{
						act = acts[num4];
						goto case 17;
					}
					return;
				case 14:
					spiritState2 = find(act2.Mine, act2.Index);
					if (spiritState2 == null)
					{
						goto default;
					}
					goto case 7;
				case 6:
					if (isPower(act3.SkillId))
					{
						spiritState.BlockedSkillId = act3.SkillId;
					}
					goto default;
				default:
					num4++;
					goto case 18;
				case 17:
					if (act.SkillId == 3016)
					{
						goto case 20;
					}
					goto case 11;
				case 13:
					if (num3 < acts.Count)
					{
						goto case 12;
					}
					goto default;
				case 30:
					num2 = 0;
					goto case 3;
				case 19:
					num4 = 0;
					goto case 18;
				case 16:
					spiritState.BlockedSkillId = 0u;
					num3 = num4 + 1;
					goto case 13;
				case 3:
				case 9:
					if (num2 < acts.Count)
					{
						goto case 2;
					}
					goto default;
				case 7:
					spiritState2.RecordedSkillId = act2.SkillId;
					goto default;
				case 23:
					num3++;
					goto case 13;
				case 1011:
					break;
				}
				continue;
				end_IL_02a5:
				break;
			}
			num = 30;
		}
	}

	public static (string Text, int? Boosted) PowerLine(uint skillId, int basePower, SpiritState? self, SpiritState? rivalActive, Func<uint, (string Name, int Power)?> lookup)
	{
		string text = ((basePower > 0) ? basePower.ToString() : "--");
		if (skillId == 3016 && self != null && self.BlockedSkillId != 0)
		{
			(string, int)? tuple = lookup(self.BlockedSkillId);
			if (tuple.HasValue)
			{
				(string, int) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item2 > 0)
				{
					return (Text: $"{text} → {valueOrDefault.Item2}（格挡了「{valueOrDefault.Item1}」）", Boosted: valueOrDefault.Item2);
				}
			}
		}
		if (skillId == 3454 && rivalActive != null && rivalActive.RecordedSkillId != 0)
		{
			(string, int)? tuple2 = lookup(rivalActive.RecordedSkillId);
			if (tuple2.HasValue)
			{
				(string, int) valueOrDefault2 = tuple2.GetValueOrDefault();
				return (Text: $"{text}（对手被记录「{valueOrDefault2.Item1}」威力 {((valueOrDefault2.Item2 > 0) ? valueOrDefault2.Item2.ToString() : "--")}，据此提升）", Boosted: null);
			}
		}
		if (skillId == 3419)
		{
			return (Text: text + "（随对手本回合技能威力提升）", Boosted: null);
		}
		return (Text: text, Boosted: null);
	}

	internal static string gSaH5VIpPuu(string P_0)
	{
		return P_0.Replace("威力增幅", "增威", StringComparison.Ordinal);
	}

	public static string Tip(string name, int ppMax, int speed, string powerLine, string kind, string? description, bool hardControl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('【').Append(name).Append('】');
		if (hardControl)
		{
			stringBuilder.Append("  强控");
		}
		stringBuilder.Append("\nPP: ").Append((ppMax > 0) ? ppMax.ToString() : "--");
		stringBuilder.Append("\n速度: ").Append(speed);
		stringBuilder.Append("\n威力: ").Append(powerLine);
		if (kind.Length > 0)
		{
			stringBuilder.Append("\n类型: ").Append(kind);
		}
		if (!string.IsNullOrWhiteSpace(description))
		{
			stringBuilder.Append("\n描述: ").Append(gSaH5VIpPuu(description.Trim()));
		}
		if (name == "含英游仙")
		{
			stringBuilder.Append("\n即使打空，对手剩余精力达到70%也会回复皓彩泽芳1PP；达到50%时，下次主动威力技能无视对手魔防正面强化。");
		}
		return stringBuilder.ToString();
	}

	static SkillTraits()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		aHKH5l9FHNZ = new Regex("睡眠|沉睡|麻醉|冰冻|混乱|恐惧|迷惑|魅惑|束缚|石化|眩晕", RegexOptions.Compiled);
		tUQH5Ih386j = new Regex("(?:(?<![免疫解除])(?:冰冻|睡眠|恐惧|沉睡|石化|眩晕)对手|[令使让]对手(?:陷入|进入)?(?:冰冻|睡眠|恐惧|沉睡|石化|眩晕)|[令使]对手.{0,8}无法行动|对手.{0,4}(?:陷入|进入)(?:冰冻|睡眠|恐惧|沉睡|石化|眩晕))", RegexOptions.Compiled);
		NSoH5WPFG9S = new HashSet<uint>
		{
			143u, 152u, 369u, 383u, 384u, 527u, 957u, 1093u, 1249u, 1254u,
			1274u, 1311u, 1359u, 1403u, 1423u, 1502u, 1559u, 1607u, 1664u, 1723u,
			1837u, 1848u, 1851u, 1880u, 2118u, 2120u, 2275u, 2278u, 2399u, 2404u,
			2591u, 2614u, 3068u, 3143u, 3228u, 3423u, 3569u, 3570u, 3581u, 3791u,
			3867u, 3873u, 3944u, 105u, 1239u, 1376u, 1390u, 1405u, 1419u, 1587u,
			1626u, 1639u, 1666u, 1680u, 1882u, 1928u, 1990u, 2106u, 2595u, 2792u,
			2879u, 3199u, 3304u, 3883u
		};
		ioGH5qf0LFc = new string[22]
		{
			"", "普通", "火", "水", "电", "草", "冰", "武", "毒", "土",
			"翼", "萌", "虫", "石", "幽灵", "龙", "恶魔", "机械", "光", "神火",
			"神草", "神水"
		};
	}
}
