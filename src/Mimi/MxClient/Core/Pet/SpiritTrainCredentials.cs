using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet;

public sealed class SpiritTrainCredentials : IEquatable<SpiritTrainCredentials>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope22_0
	{
		public Dictionary<string, string> idd0hMYvhtl;
	}

	[CompilerGenerated]
	private Type F1ryf07Qwhf
	{
		[CompilerGenerated]
		get
		{
			return typeof(SpiritTrainCredentials);
		}
	}

	public string AngelUin { get; init; }

	public string AngelKey { get; init; }

	public string Skey { get; init; }

	public string Unknown { get; init; }

	public bool IsComplete
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(AngelUin) && !string.IsNullOrWhiteSpace(AngelKey) && !string.IsNullOrWhiteSpace(Skey))
			{
				return !string.IsNullOrWhiteSpace(Unknown);
			}
			return false;
		}
	}

	public SpiritTrainCredentials(string AngelUin, string AngelKey, string Skey, string Unknown)
	{
		this.AngelUin = AngelUin;
		this.AngelKey = AngelKey;
		this.Skey = Skey;
		this.Unknown = Unknown;
	}

	public string Describe()
	{
		return "uin=" + AngelUin + " keyLen=" + AngelKey.Length + " skeyLen=" + Skey.Length + " unkLen=" + Unknown.Length;
	}

	public static SpiritTrainCredentials? ParseUrl(string? url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return null;
		}
		int num = url.IndexOf('?');
		string text;
		if (num >= 0)
		{
			int num2 = num + 1;
			text = url.Substring(num2, url.Length - num2);
		}
		else
		{
			text = url;
		}
		CallbackScope22_0 P_ = new CallbackScope22_0
		{
			idd0hMYvhtl = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		};
		string[] array = text.Split('&', StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			int num3 = text2.IndexOf('=');
			if (num3 > 0)
			{
				Dictionary<string, string> dictionary = P_.idd0hMYvhtl;
				string key = text2.Substring(0, num3);
				string text3 = text2;
				int num4 = num3 + 1;
				dictionary[key] = Uri.UnescapeDataString(text3.Substring(num4, text3.Length - num4));
			}
		}
		SpiritTrainCredentials spiritTrainCredentials = new SpiritTrainCredentials(XV8yfgo5Sqr(new string[2] { "angel_uin", "uin" }, ref P_), XV8yfgo5Sqr(new string[1] { "angel_key" }, ref P_), XV8yfgo5Sqr(new string[1] { "skey" }, ref P_), XV8yfgo5Sqr(new string[2] { "unkown", "unknown" }, ref P_));
		if (!spiritTrainCredentials.IsComplete)
		{
			return null;
		}
		return spiritTrainCredentials;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SpiritTrainCredentials");
		stringBuilder.Append(" { ");
		if (lNpyfyQfRSu(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool lNpyfyQfRSu(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("AngelUin = ");
		P_0.Append((object?)AngelUin);
		P_0.Append(", AngelKey = ");
		P_0.Append((object?)AngelKey);
		P_0.Append(", Skey = ");
		P_0.Append((object?)Skey);
		P_0.Append(", Unknown = ");
		P_0.Append((object?)Unknown);
		P_0.Append(", IsComplete = ");
		P_0.Append(IsComplete.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SpiritTrainCredentials? left, SpiritTrainCredentials? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SpiritTrainCredentials? left, SpiritTrainCredentials? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(F1ryf07Qwhf) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.AngelUin)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.AngelKey)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Skey)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Unknown);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SpiritTrainCredentials);
	}

	[CompilerGenerated]
	public bool Equals(SpiritTrainCredentials? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && F1ryf07Qwhf == other.F1ryf07Qwhf && EqualityComparer<string>.Default.Equals(this.AngelUin, other.AngelUin) && EqualityComparer<string>.Default.Equals(this.AngelKey, other.AngelKey) && EqualityComparer<string>.Default.Equals(this.Skey, other.Skey))
			{
				return EqualityComparer<string>.Default.Equals(this.Unknown, other.Unknown);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SpiritTrainCredentials(SpiritTrainCredentials original)
	{
		this.AngelUin = original.AngelUin;
		this.AngelKey = original.AngelKey;
		this.Skey = original.Skey;
		this.Unknown = original.Unknown;
	}

	[CompilerGenerated]
	public void Deconstruct(out string AngelUin, out string AngelKey, out string Skey, out string Unknown)
	{
		AngelUin = this.AngelUin;
		AngelKey = this.AngelKey;
		Skey = this.Skey;
		Unknown = this.Unknown;
	}

	[CompilerGenerated]
	internal static string XV8yfgo5Sqr(string[] P_0, ref CallbackScope22_0 P_1)
	{
		foreach (string key in P_0)
		{
			if (P_1.idd0hMYvhtl.TryGetValue(key, out var value))
			{
				return value;
			}
		}
		return "";
	}

	static SpiritTrainCredentials()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
