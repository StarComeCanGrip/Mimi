using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Update;

public sealed class AutoUpdateApplyArguments : IEquatable<AutoUpdateApplyArguments>
{

	[CompilerGenerated]
	private Type YgWyZQhw6Hi
	{
		[CompilerGenerated]
		get
		{
			return typeof(AutoUpdateApplyArguments);
		}
	}

	public string NewFile { get; init; }

	public string Target { get; init; }

	public int Pid { get; init; }

	public string Sha256 { get; init; }

	public string DownloadUrl { get; init; }

	public bool Legacy { get; init; }

	public bool Quiet { get; init; }

	public bool NoLaunch { get; init; }

	public AutoUpdateApplyArguments(string NewFile, string Target, int Pid, string Sha256, string DownloadUrl, bool Legacy, bool Quiet, bool NoLaunch)
	{
		this.NewFile = NewFile;
		this.Target = Target;
		this.Pid = Pid;
		this.Sha256 = Sha256;
		this.DownloadUrl = DownloadUrl;
		this.Legacy = Legacy;
		this.Quiet = Quiet;
		this.NoLaunch = NoLaunch;
	}

	public static AutoUpdateApplyArguments? TryParse(string[] args)
	{
		if (args.Length < 3 || !string.Equals(args[0], "--apply-update", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		HashSet<string> hashSet = (from a in args.Skip(1)
			where a.StartsWith("--", StringComparison.Ordinal)
			select a.ToLowerInvariant()).ToHashSet<string>(StringComparer.Ordinal);
		string[] array = (from a in args.Skip(1)
			where !a.StartsWith("--", StringComparison.Ordinal)
			select a).ToArray();
		bool legacy = false;
		string text;
		string text2;
		int pid;
		if (array.Length == 2 && int.TryParse(array[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0)
		{
			text = AutoUpdate.CurrentExePath();
			text2 = array[1];
			pid = result;
			legacy = true;
		}
		else
		{
			if (array.Length < 3 || !int.TryParse(array[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) || result2 < 0)
			{
				return null;
			}
			text = array[0];
			text2 = array[1];
			pid = result2;
		}
		if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
		{
			return null;
		}
		string text3 = "";
		string text4 = "";
		foreach (string item in array.Skip(3))
		{
			if (text3.Length == 0 && AutoUpdate.IsSha256(item))
			{
				text3 = item.ToLowerInvariant();
			}
			else if (text4.Length == 0 && (item.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || item.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
			{
				text4 = item;
			}
		}
		return new AutoUpdateApplyArguments(text, text2, pid, text3, text4, legacy, hashSet.Contains("--quiet"), hashSet.Contains("--no-launch"));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AutoUpdateApplyArguments");
		stringBuilder.Append(" { ");
		if (LLqyZXO52MX(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool LLqyZXO52MX(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("NewFile = ");
		P_0.Append((object?)NewFile);
		P_0.Append(", Target = ");
		P_0.Append((object?)Target);
		P_0.Append(", Pid = ");
		P_0.Append(Pid.ToString());
		P_0.Append(", Sha256 = ");
		P_0.Append((object?)Sha256);
		P_0.Append(", DownloadUrl = ");
		P_0.Append((object?)DownloadUrl);
		P_0.Append(", Legacy = ");
		P_0.Append(Legacy.ToString());
		P_0.Append(", Quiet = ");
		P_0.Append(Quiet.ToString());
		P_0.Append(", NoLaunch = ");
		P_0.Append(NoLaunch.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AutoUpdateApplyArguments? left, AutoUpdateApplyArguments? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AutoUpdateApplyArguments? left, AutoUpdateApplyArguments? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(YgWyZQhw6Hi) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.NewFile)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Pid)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Sha256)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.DownloadUrl)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Legacy)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Quiet)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.NoLaunch);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AutoUpdateApplyArguments);
	}

	[CompilerGenerated]
	public bool Equals(AutoUpdateApplyArguments? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && YgWyZQhw6Hi == other.YgWyZQhw6Hi && EqualityComparer<string>.Default.Equals(this.NewFile, other.NewFile) && EqualityComparer<string>.Default.Equals(this.Target, other.Target) && EqualityComparer<int>.Default.Equals(this.Pid, other.Pid) && EqualityComparer<string>.Default.Equals(this.Sha256, other.Sha256) && EqualityComparer<string>.Default.Equals(this.DownloadUrl, other.DownloadUrl) && EqualityComparer<bool>.Default.Equals(this.Legacy, other.Legacy) && EqualityComparer<bool>.Default.Equals(this.Quiet, other.Quiet))
			{
				return EqualityComparer<bool>.Default.Equals(this.NoLaunch, other.NoLaunch);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AutoUpdateApplyArguments(AutoUpdateApplyArguments original)
	{
		this.NewFile = original.NewFile;
		this.Target = original.Target;
		this.Pid = original.Pid;
		this.Sha256 = original.Sha256;
		this.DownloadUrl = original.DownloadUrl;
		this.Legacy = original.Legacy;
		this.Quiet = original.Quiet;
		this.NoLaunch = original.NoLaunch;
	}

	[CompilerGenerated]
	public void Deconstruct(out string NewFile, out string Target, out int Pid, out string Sha256, out string DownloadUrl, out bool Legacy, out bool Quiet, out bool NoLaunch)
	{
		NewFile = this.NewFile;
		Target = this.Target;
		Pid = this.Pid;
		Sha256 = this.Sha256;
		DownloadUrl = this.DownloadUrl;
		Legacy = this.Legacy;
		Quiet = this.Quiet;
		NoLaunch = this.NoLaunch;
	}

	static AutoUpdateApplyArguments()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
