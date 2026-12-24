using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Data;

namespace MxClient.Core.Combat;

public static class Codex
{
	public sealed class SkillInfo : IEquatable<SkillInfo>
	{

		[CompilerGenerated]
		private Type wDTEKeUQavq
		{
			[CompilerGenerated]
			get
			{
				return typeof(SkillInfo);
			}
		}

		public string Name { get; init; }

		public string Desc { get; init; }

		public string Desc2 { get; init; }

		public SkillInfo(string Name, string Desc, string Desc2 = "")
		{
			this.Name = Name;
			this.Desc = Desc;
			this.Desc2 = Desc2;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SkillInfo");
			stringBuilder.Append(" { ");
			if (zL8EKYNpkIk(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool zL8EKYNpkIk(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Name = ");
			P_0.Append((object?)Name);
			P_0.Append(", Desc = ");
			P_0.Append((object?)Desc);
			P_0.Append(", Desc2 = ");
			P_0.Append((object?)Desc2);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(SkillInfo? left, SkillInfo? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(SkillInfo? left, SkillInfo? right)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(wDTEKeUQavq) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Desc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Desc2);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as SkillInfo);
		}

		[CompilerGenerated]
		public bool Equals(SkillInfo? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && wDTEKeUQavq == other.wDTEKeUQavq && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<string>.Default.Equals(this.Desc, other.Desc))
				{
					return EqualityComparer<string>.Default.Equals(this.Desc2, other.Desc2);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private SkillInfo(SkillInfo original)
		{
			this.Name = original.Name;
			this.Desc = original.Desc;
			this.Desc2 = original.Desc2;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Name, out string Desc, out string Desc2)
		{
			Name = this.Name;
			Desc = this.Desc;
			Desc2 = this.Desc2;
		}

		static SkillInfo()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public sealed class TalentInfo : IEquatable<TalentInfo>
	{

		[CompilerGenerated]
		private Type T0nEK39aBgN
		{
			[CompilerGenerated]
			get
			{
				return typeof(TalentInfo);
			}
		}

		public string Name { get; init; }

		public string Des { get; init; }

		public TalentInfo(string Name, string Des)
		{
			this.Name = Name;
			this.Des = Des;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TalentInfo");
			stringBuilder.Append(" { ");
			if (wPyEKnFK0bl(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool wPyEKnFK0bl(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Name = ");
			P_0.Append((object?)Name);
			P_0.Append(", Des = ");
			P_0.Append((object?)Des);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(TalentInfo? left, TalentInfo? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(TalentInfo? left, TalentInfo? right)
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
			return (EqualityComparer<Type>.Default.GetHashCode(T0nEK39aBgN) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Des);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as TalentInfo);
		}

		[CompilerGenerated]
		public bool Equals(TalentInfo? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && T0nEK39aBgN == other.T0nEK39aBgN && EqualityComparer<string>.Default.Equals(this.Name, other.Name))
				{
					return EqualityComparer<string>.Default.Equals(this.Des, other.Des);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private TalentInfo(TalentInfo original)
		{
			this.Name = original.Name;
			this.Des = original.Des;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Name, out string Des)
		{
			Name = this.Name;
			Des = this.Des;
		}

		static TalentInfo()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SkillDescriptionText
	{

		public string? name { get; set; }

		public string? desc { get; set; }

		public string? desc2 { get; set; }

		static SkillDescriptionText()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class TalentDescriptionText
	{

		public string? name { get; set; }

		public string? des { get; set; }

		static TalentDescriptionText()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static Dictionary<string, SkillInfo> Qwcg368vFni;

	private static Dictionary<string, TalentInfo> ApHg3ocwmGi;

	public static int SkillCount => Qwcg368vFni.Count;

	public static int TalentCount => ApHg3ocwmGi.Count;

	public static void Load(string dataDir)
	{
		var skills = GameDataFiles.Read<Dictionary<string, SkillDescriptionText>>(dataDir, "skill_desc.json")
			.ToDictionary(pair => pair.Key, pair => new SkillInfo(pair.Value.name ?? "", pair.Value.desc ?? "", pair.Value.desc2 ?? ""), StringComparer.Ordinal);
		var talents = GameDataFiles.Read<Dictionary<string, TalentDescriptionText>>(dataDir, "talents.json")
			.ToDictionary(pair => pair.Key, pair => new TalentInfo(pair.Value.name ?? "", pair.Value.des ?? ""), StringComparer.Ordinal);
		Qwcg368vFni = skills;
		ApHg3ocwmGi = talents;
	}

	internal static void FMfg3POWsqi(CombatTables P_0)
	{
		ArgumentNullException.ThrowIfNull(P_0, "tables");
		CN4g3G44xmn(P_0.SkillDescriptions, P_0.Talents);
	}

	internal static void CN4g3G44xmn(IReadOnlyList<CodexSkillRow> P_0, IReadOnlyList<CodexTalentRow> P_1)
	{
		ArgumentNullException.ThrowIfNull(P_0, "descriptions");
		ArgumentNullException.ThrowIfNull(P_1, "talents");
		Dictionary<string, SkillInfo> dictionary = new Dictionary<string, SkillInfo>(P_0.Count, StringComparer.Ordinal);
		foreach (CodexSkillRow item in P_0)
		{
			dictionary[item.Id.ToString(CultureInfo.InvariantCulture)] = new SkillInfo(item.Name, item.Description, item.Description2);
		}
		Dictionary<string, TalentInfo> dictionary2 = new Dictionary<string, TalentInfo>(P_1.Count, StringComparer.Ordinal);
		foreach (CodexTalentRow item2 in P_1)
		{
			dictionary2[item2.Id.ToString(CultureInfo.InvariantCulture)] = new TalentInfo(item2.Name, item2.Des);
		}
		Qwcg368vFni = dictionary;
		ApHg3ocwmGi = dictionary2;
	}

	public static SkillInfo? SkillDesc(uint id)
	{
		if (!Qwcg368vFni.TryGetValue(id.ToString(CultureInfo.InvariantCulture), out var value))
		{
			return null;
		}
		return value;
	}

	public static TalentInfo? TalentDesc(ushort id)
	{
		if (!ApHg3ocwmGi.TryGetValue(id.ToString(CultureInfo.InvariantCulture), out var value))
		{
			return null;
		}
		return value;
	}

	static Codex()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Qwcg368vFni = new Dictionary<string, SkillInfo>();
		ApHg3ocwmGi = new Dictionary<string, TalentInfo>();
	}
}
