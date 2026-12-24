using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Update;

public sealed class AutoUpdatePackage : IEquatable<AutoUpdatePackage>
{

	[CompilerGenerated]
	private Type qpiyZ8sPTSy
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Update.AutoUpdatePackage).TypeHandle);
		}
	}

	public string Version { get; init; }

	public string FileName { get; init; }

	public string ManifestPath { get; init; }

	public string ManifestUrl { get; init; }

	public string Sha256 { get; init; }

	public long Size { get; init; }

	public string DownloadUrl { get; init; }

	public string Path { get; set; }

	public AutoUpdatePackage(string Version, string FileName, string ManifestPath, string ManifestUrl, string Sha256, long Size, string DownloadUrl, string Path)
	{
		this.Version = Version;
		this.FileName = FileName;
		this.ManifestPath = ManifestPath;
		this.ManifestUrl = ManifestUrl;
		this.Sha256 = Sha256;
		this.Size = Size;
		this.DownloadUrl = DownloadUrl;
		this.Path = Path;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AutoUpdatePackage");
		stringBuilder.Append(" { ");
		if (XKTyZ5exoWq(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool XKTyZ5exoWq(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Version = ");
		P_0.Append((object?)Version);
		P_0.Append(", FileName = ");
		P_0.Append((object?)FileName);
		P_0.Append(", ManifestPath = ");
		P_0.Append((object?)ManifestPath);
		P_0.Append(", ManifestUrl = ");
		P_0.Append((object?)ManifestUrl);
		P_0.Append(", Sha256 = ");
		P_0.Append((object?)Sha256);
		P_0.Append(", Size = ");
		P_0.Append(Size.ToString());
		P_0.Append(", DownloadUrl = ");
		P_0.Append((object?)DownloadUrl);
		P_0.Append(", Path = ");
		P_0.Append((object?)Path);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(AutoUpdatePackage? left, AutoUpdatePackage? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(AutoUpdatePackage? left, AutoUpdatePackage? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(qpiyZ8sPTSy) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.FileName)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.ManifestPath)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.ManifestUrl)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Sha256)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Size)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.DownloadUrl)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Path);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as AutoUpdatePackage);
	}

	[CompilerGenerated]
	public bool Equals(AutoUpdatePackage? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && qpiyZ8sPTSy == other.qpiyZ8sPTSy && EqualityComparer<string>.Default.Equals(this.Version, other.Version) && EqualityComparer<string>.Default.Equals(this.FileName, other.FileName) && EqualityComparer<string>.Default.Equals(this.ManifestPath, other.ManifestPath) && EqualityComparer<string>.Default.Equals(this.ManifestUrl, other.ManifestUrl) && EqualityComparer<string>.Default.Equals(this.Sha256, other.Sha256) && EqualityComparer<long>.Default.Equals(this.Size, other.Size) && EqualityComparer<string>.Default.Equals(this.DownloadUrl, other.DownloadUrl))
			{
				return EqualityComparer<string>.Default.Equals(this.Path, other.Path);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private AutoUpdatePackage(AutoUpdatePackage original)
	{
		this.Version = original.Version;
		this.FileName = original.FileName;
		this.ManifestPath = original.ManifestPath;
		this.ManifestUrl = original.ManifestUrl;
		this.Sha256 = original.Sha256;
		this.Size = original.Size;
		this.DownloadUrl = original.DownloadUrl;
		this.Path = original.Path;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Version, out string FileName, out string ManifestPath, out string ManifestUrl, out string Sha256, out long Size, out string DownloadUrl, out string Path)
	{
		Version = this.Version;
		FileName = this.FileName;
		ManifestPath = this.ManifestPath;
		ManifestUrl = this.ManifestUrl;
		Sha256 = this.Sha256;
		Size = this.Size;
		DownloadUrl = this.DownloadUrl;
		Path = this.Path;
	}

	static AutoUpdatePackage()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public AutoUpdatePackage Clone() => new AutoUpdatePackage(this);
}
