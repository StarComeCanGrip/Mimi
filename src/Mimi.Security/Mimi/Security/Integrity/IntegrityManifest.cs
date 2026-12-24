using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Integrity;

public sealed class IntegrityManifest : IEquatable<IntegrityManifest>
{

	[CompilerGenerated]
	private Type nY9yrtrTxu
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Integrity.IntegrityManifest).TypeHandle);
		}
	}

	public int V { get; init; }

	public string Product { get; init; }

	public string Version { get; init; }

	public string CreatedAt { get; init; }

	public string Alg { get; init; }

	public string KeyId { get; init; }

	public IReadOnlyList<IntegrityFile> Files { get; init; }

	public string Signature { get; init; }

	public IntegrityManifest(int V, string Product, string Version, string CreatedAt, string Alg, string KeyId, IReadOnlyList<IntegrityFile> Files, string Signature)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.V = V;
		this.Product = Product;
		this.Version = Version;
		this.CreatedAt = CreatedAt;
		this.Alg = Alg;
		this.KeyId = KeyId;
		this.Files = Files;
		this.Signature = Signature;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("IntegrityManifest");
		stringBuilder.Append(" { ");
		if (CP6yugIQ4v(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool CP6yugIQ4v(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("V = ");
		P_0.Append(V.ToString());
		P_0.Append(", Product = ");
		P_0.Append((object?)Product);
		P_0.Append(", Version = ");
		P_0.Append((object?)Version);
		P_0.Append(", CreatedAt = ");
		P_0.Append((object?)CreatedAt);
		P_0.Append(", Alg = ");
		P_0.Append((object?)Alg);
		P_0.Append(", KeyId = ");
		P_0.Append((object?)KeyId);
		P_0.Append(", Files = ");
		P_0.Append(Files);
		P_0.Append(", Signature = ");
		P_0.Append((object?)Signature);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(IntegrityManifest? left, IntegrityManifest? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(IntegrityManifest? left, IntegrityManifest? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(nY9yrtrTxu) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.V)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Product)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.CreatedAt)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Alg)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.KeyId)) * -1521134295 + EqualityComparer<IReadOnlyList<IntegrityFile>>.Default.GetHashCode(this.Files)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Signature);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as IntegrityManifest);
	}

	[CompilerGenerated]
	public bool Equals(IntegrityManifest? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && nY9yrtrTxu == other.nY9yrtrTxu && EqualityComparer<int>.Default.Equals(this.V, other.V) && EqualityComparer<string>.Default.Equals(this.Product, other.Product) && EqualityComparer<string>.Default.Equals(this.Version, other.Version) && EqualityComparer<string>.Default.Equals(this.CreatedAt, other.CreatedAt) && EqualityComparer<string>.Default.Equals(this.Alg, other.Alg))
			{
				if (EqualityComparer<string>.Default.Equals(this.KeyId, other.KeyId) && EqualityComparer<IReadOnlyList<IntegrityFile>>.Default.Equals(this.Files, other.Files))
				{
					return EqualityComparer<string>.Default.Equals(this.Signature, other.Signature);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private IntegrityManifest(IntegrityManifest original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.V = original.V;
		this.Product = original.Product;
		this.Version = original.Version;
		this.CreatedAt = original.CreatedAt;
		this.Alg = original.Alg;
		this.KeyId = original.KeyId;
		this.Files = original.Files;
		this.Signature = original.Signature;
	}

	[CompilerGenerated]
	public void Deconstruct(out int V, out string Product, out string Version, out string CreatedAt, out string Alg, out string KeyId, out IReadOnlyList<IntegrityFile> Files, out string Signature)
	{
		V = this.V;
		Product = this.Product;
		Version = this.Version;
		CreatedAt = this.CreatedAt;
		Alg = this.Alg;
		KeyId = this.KeyId;
		Files = this.Files;
		Signature = this.Signature;
	}

	static IntegrityManifest()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
