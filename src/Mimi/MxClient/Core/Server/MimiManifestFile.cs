using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

public sealed class MimiManifestFile : IEquatable<MimiManifestFile>
{

	[CompilerGenerated]
	private Type Hj1ykJIWATq
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.MimiManifestFile).TypeHandle);
		}
	}

	public string Path { get; init; }

	public string Sha256 { get; init; }

	public long Size { get; init; }

	public string Url { get; init; }

	public string? ContentType { get; init; }

	public MimiManifestFile(string Path, string Sha256, long Size, string Url, string? ContentType)
	{
		this.Path = Path;
		this.Sha256 = Sha256;
		this.Size = Size;
		this.Url = Url;
		this.ContentType = ContentType;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TianjiManifestFile");
		stringBuilder.Append(" { ");
		if (OSSykOscNlO(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool OSSykOscNlO(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Path = ");
		P_0.Append((object?)Path);
		P_0.Append(", Sha256 = ");
		P_0.Append((object?)Sha256);
		P_0.Append(", Size = ");
		P_0.Append(Size.ToString());
		P_0.Append(", Url = ");
		P_0.Append((object?)Url);
		P_0.Append(", ContentType = ");
		P_0.Append((object?)ContentType);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MimiManifestFile? left, MimiManifestFile? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MimiManifestFile? left, MimiManifestFile? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(Hj1ykJIWATq) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Path)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Sha256)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Size)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Url)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.ContentType);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MimiManifestFile);
	}

	[CompilerGenerated]
	public bool Equals(MimiManifestFile? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && Hj1ykJIWATq == other.Hj1ykJIWATq && EqualityComparer<string>.Default.Equals(this.Path, other.Path) && EqualityComparer<string>.Default.Equals(this.Sha256, other.Sha256) && EqualityComparer<long>.Default.Equals(this.Size, other.Size))
			{
				if (EqualityComparer<string>.Default.Equals(this.Url, other.Url))
				{
					return EqualityComparer<string>.Default.Equals(this.ContentType, other.ContentType);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MimiManifestFile(MimiManifestFile original)
	{
		this.Path = original.Path;
		this.Sha256 = original.Sha256;
		this.Size = original.Size;
		this.Url = original.Url;
		this.ContentType = original.ContentType;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Path, out string Sha256, out long Size, out string Url, out string? ContentType)
	{
		Path = this.Path;
		Sha256 = this.Sha256;
		Size = this.Size;
		Url = this.Url;
		ContentType = this.ContentType;
	}

	static MimiManifestFile()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
