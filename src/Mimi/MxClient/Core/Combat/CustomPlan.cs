using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class CustomPlan : IEquatable<CustomPlan>
{
	[CompilerGenerated]
	private sealed class CallbackScope40_0
	{
		public HashSet<uint> BPGEivUww3k;

		static CallbackScope40_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private Type YdDgXvoIX5J
	{
		[CompilerGenerated]
		get
		{
			return typeof(CustomPlan);
		}
	}

	public string Name { get; init; }

	public uint BossId { get; init; }

	public bool Enabled { get; init; }

	public bool RecordOps { get; init; }

	public bool RecordBag { get; init; }

	public string[]? Pets { get; init; }

	public PlanStep[]? Steps { get; init; }

	private static readonly JsonSerializerOptions MadgXCuAwS4;

	public static string Dir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji", "plans");

	public CustomPlan(string Name, uint BossId = 800501u, bool Enabled = true, bool RecordOps = true, bool RecordBag = true, string[]? Pets = null, PlanStep[]? Steps = null)
	{
		this.Name = Name;
		this.BossId = BossId;
		this.Enabled = Enabled;
		this.RecordOps = RecordOps;
		this.RecordBag = RecordBag;
		this.Pets = Pets;
		this.Steps = Steps;
	}

	internal bool c8igXlQ6Vqr()
	{
		bool flag = false;
		PlanStep[] array = Steps;
		if (array == null)
		{
			array = Array.Empty<PlanStep>();
		}
		PlanStep[] array2 = array;
		int num = 0;
		while (true)
		{
			if (num >= array2.Length)
			{
				return false;
			}
			PlanStep planStep = array2[num];
			if ((object)planStep != null)
			{
				PlanOp planOp = PlanOp.Read(planStep, BossId);
				if ((object)planOp != null && planOp.Action == PlanAction.Start)
				{
					flag = true;
				}
				if (flag && (object)planOp != null && planOp.Action == PlanAction.BagSkill && planOp.ExpectedSkill > 0 && planOp.ExpectedPp >= 0)
				{
					break;
				}
			}
			num++;
		}
		return true;
	}

	private static string WsPgXIcpk2G(string P_0)
	{
		if (!string.IsNullOrWhiteSpace(P_0) && P_0.Length <= 100 && !(P_0 != P_0.Trim()) && !P_0.EndsWith('.') && P_0.IndexOfAny(Path.GetInvalidFileNameChars()) < 0)
		{
			return Path.Combine(Dir, P_0 + ".json");
		}
		throw new ArgumentException("方案名不能包含路径或文件名中的保留字符");
	}

	public string Save()
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			return "方案名不能为空";
		}
		string text = null;
		try
		{
			string text2 = WsPgXIcpk2G(Name);
			Directory.CreateDirectory(Dir);
			text = text2 + "." + Guid.NewGuid().ToString("N") + ".tmp";
			File.WriteAllText(text, JsonSerializer.Serialize(this, MadgXCuAwS4));
			File.Move(text, text2, overwrite: true);
			return "";
		}
		catch (Exception ex)
		{
			return "保存失败：" + ex.Message;
		}
		finally
		{
			try
			{
				if (text != null)
				{
					File.Delete(text);
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	public static CustomPlan? Load(string name)
	{
		try
		{
			string path = WsPgXIcpk2G(name);
			return File.Exists(path) ? JsonSerializer.Deserialize<CustomPlan>(File.ReadAllText(path), MadgXCuAwS4) : null;
		}
		catch
		{
			return null;
		}
	}

	public static string[] List()
	{
		try
		{
			return Directory.Exists(Dir) ? (from n in Directory.GetFiles(Dir, "*.json").Select(Path.GetFileNameWithoutExtension)
				where !string.IsNullOrEmpty(n)
				orderby n
				select n).ToArray() : Array.Empty<string>();
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	public static string Delete(string name)
	{
		try
		{
			File.Delete(WsPgXIcpk2G(name));
			return "";
		}
		catch (Exception ex)
		{
			return "删除失败：" + ex.Message;
		}
	}

	public string Verify(IEnumerable<uint> teamSpecies)
	{
		CallbackScope40_0 CS_0024_003C_003E8__locals2 = new CallbackScope40_0();
		if (Pets == null || Pets.Length == 0)
		{
			return "";
		}
		CS_0024_003C_003E8__locals2.BPGEivUww3k = teamSpecies.ToHashSet();
		string[] array = Pets.Where((string s) => uint.TryParse(s, out var result) && !CS_0024_003C_003E8__locals2.BPGEivUww3k.Contains(result)).ToArray();
		if (array.Length != 0)
		{
			return "缺少宠物：" + string.Join("、", array);
		}
		return "";
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CustomPlan");
		stringBuilder.Append(" { ");
		if (uctgXWhjy5q(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool uctgXWhjy5q(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", BossId = ");
		P_0.Append(BossId.ToString());
		P_0.Append(", Enabled = ");
		P_0.Append(Enabled.ToString());
		P_0.Append(", RecordOps = ");
		P_0.Append(RecordOps.ToString());
		P_0.Append(", RecordBag = ");
		P_0.Append(RecordBag.ToString());
		P_0.Append(", Pets = ");
		P_0.Append(Pets);
		P_0.Append(", Steps = ");
		P_0.Append(Steps);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CustomPlan? left, CustomPlan? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CustomPlan? left, CustomPlan? right)
	{
		if ((object)left == right)
		{
			return true;
		}
		return left?.Equals(right) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((EqualityComparer<Type>.Default.GetHashCode(YdDgXvoIX5J) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.BossId)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Enabled)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.RecordOps)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.RecordBag)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(this.Pets)) * -1521134295 + EqualityComparer<PlanStep[]>.Default.GetHashCode(this.Steps);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as CustomPlan);
	}

	[CompilerGenerated]
	public bool Equals(CustomPlan? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && YdDgXvoIX5J == other.YdDgXvoIX5J && EqualityComparer<string>.Default.Equals(this.Name, other.Name) && EqualityComparer<uint>.Default.Equals(this.BossId, other.BossId) && EqualityComparer<bool>.Default.Equals(this.Enabled, other.Enabled) && EqualityComparer<bool>.Default.Equals(this.RecordOps, other.RecordOps) && EqualityComparer<bool>.Default.Equals(this.RecordBag, other.RecordBag) && EqualityComparer<string[]>.Default.Equals(this.Pets, other.Pets))
			{
				return EqualityComparer<PlanStep[]>.Default.Equals(this.Steps, other.Steps);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private CustomPlan(CustomPlan original)
	{
		this.Name = original.Name;
		this.BossId = original.BossId;
		this.Enabled = original.Enabled;
		this.RecordOps = original.RecordOps;
		this.RecordBag = original.RecordBag;
		this.Pets = original.Pets;
		this.Steps = original.Steps;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Name, out uint BossId, out bool Enabled, out bool RecordOps, out bool RecordBag, out string[]? Pets, out PlanStep[]? Steps)
	{
		Name = this.Name;
		BossId = this.BossId;
		Enabled = this.Enabled;
		RecordOps = this.RecordOps;
		RecordBag = this.RecordBag;
		Pets = this.Pets;
		Steps = this.Steps;
	}

	static CustomPlan()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		MadgXCuAwS4 = new JsonSerializerOptions
		{
			WriteIndented = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
		};
	}
}
