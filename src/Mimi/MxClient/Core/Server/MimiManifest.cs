using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server;

public sealed class MimiManifest : IEquatable<MimiManifest>
{

	[CompilerGenerated]
	private Type uKhyknTcrTX
	{
		[CompilerGenerated]
		get
		{
			return typeof(MimiManifest);
		}
	}

	public string Version { get; init; }

	public string Channel { get; init; }

	public int SchemaVersion { get; init; }

	public string MinClient { get; init; }

	public string CreatedAt { get; init; }

	public IReadOnlyList<MimiManifestFile> Files { get; init; }

	public string Signature { get; init; }

	public string Alg { get; init; }

	public string KeyId { get; init; }

	public MimiManifest(string Version, string Channel, int SchemaVersion, string MinClient, string CreatedAt, IReadOnlyList<MimiManifestFile> Files, string Signature, string Alg, string KeyId)
	{
		this.Version = Version;
		this.Channel = Channel;
		this.SchemaVersion = SchemaVersion;
		this.MinClient = MinClient;
		this.CreatedAt = CreatedAt;
		this.Files = Files;
		this.Signature = Signature;
		this.Alg = Alg;
		this.KeyId = KeyId;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TianjiManifest");
		stringBuilder.Append(" { ");
		if (CXGykFN81Di(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool CXGykFN81Di(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Version = ");
		P_0.Append((object?)Version);
		P_0.Append(", Channel = ");
		P_0.Append((object?)Channel);
		P_0.Append(", SchemaVersion = ");
		P_0.Append(SchemaVersion.ToString());
		P_0.Append(", MinClient = ");
		P_0.Append((object?)MinClient);
		P_0.Append(", CreatedAt = ");
		P_0.Append((object?)CreatedAt);
		P_0.Append(", Files = ");
		P_0.Append(Files);
		P_0.Append(", Signature = ");
		P_0.Append((object?)Signature);
		P_0.Append(", Alg = ");
		P_0.Append((object?)Alg);
		P_0.Append(", KeyId = ");
		P_0.Append((object?)KeyId);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MimiManifest? left, MimiManifest? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MimiManifest? left, MimiManifest? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(uKhyknTcrTX) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Channel)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.SchemaVersion)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.MinClient)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.CreatedAt)) * -1521134295 + EqualityComparer<IReadOnlyList<MimiManifestFile>>.Default.GetHashCode(this.Files)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Signature)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Alg)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.KeyId);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MimiManifest);
	}

	[CompilerGenerated]
	public bool Equals(MimiManifest? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && uKhyknTcrTX == other.uKhyknTcrTX && EqualityComparer<string>.Default.Equals(this.Version, other.Version) && EqualityComparer<string>.Default.Equals(this.Channel, other.Channel) && EqualityComparer<int>.Default.Equals(this.SchemaVersion, other.SchemaVersion) && EqualityComparer<string>.Default.Equals(this.MinClient, other.MinClient) && EqualityComparer<string>.Default.Equals(this.CreatedAt, other.CreatedAt) && EqualityComparer<IReadOnlyList<MimiManifestFile>>.Default.Equals(this.Files, other.Files) && EqualityComparer<string>.Default.Equals(this.Signature, other.Signature) && EqualityComparer<string>.Default.Equals(this.Alg, other.Alg))
			{
				return EqualityComparer<string>.Default.Equals(this.KeyId, other.KeyId);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MimiManifest(MimiManifest original)
	{
		this.Version = original.Version;
		this.Channel = original.Channel;
		this.SchemaVersion = original.SchemaVersion;
		this.MinClient = original.MinClient;
		this.CreatedAt = original.CreatedAt;
		this.Files = original.Files;
		this.Signature = original.Signature;
		this.Alg = original.Alg;
		this.KeyId = original.KeyId;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Version, out string Channel, out int SchemaVersion, out string MinClient, out string CreatedAt, out IReadOnlyList<MimiManifestFile> Files, out string Signature, out string Alg, out string KeyId)
	{
		Version = this.Version;
		Channel = this.Channel;
		SchemaVersion = this.SchemaVersion;
		MinClient = this.MinClient;
		CreatedAt = this.CreatedAt;
		Files = this.Files;
		Signature = this.Signature;
		Alg = this.Alg;
		KeyId = this.KeyId;
	}

	static MimiManifest()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
