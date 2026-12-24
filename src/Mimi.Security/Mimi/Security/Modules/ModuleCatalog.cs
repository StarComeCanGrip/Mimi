using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Modules;

public sealed class ModuleCatalog : IEquatable<ModuleCatalog>
{
	[CompilerGenerated]
	private sealed class CallbackScope35_0
	{
		public string D1UeKZ86pA;

		public CallbackScope35_0()
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
		}

		static CallbackScope35_0()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
		}
	}

	[CompilerGenerated]
	private Type TbhXdlgksb
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Modules.ModuleCatalog).TypeHandle);
		}
	}

	public int V { get; init; }

	public string Edition { get; init; }

	public long IssuedAt { get; init; }

	public long ExpiresAt { get; init; }

	public IReadOnlyList<ModuleEntry> Modules { get; init; }

	public string Alg { get; init; }

	public string KeyId { get; init; }

	public string Signature { get; init; }

	public ModuleCatalog(int V, string Edition, long IssuedAt, long ExpiresAt, IReadOnlyList<ModuleEntry> Modules, string Alg, string KeyId, string Signature)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.V = V;
		this.Edition = Edition;
		this.IssuedAt = IssuedAt;
		this.ExpiresAt = ExpiresAt;
		this.Modules = Modules;
		this.Alg = Alg;
		this.KeyId = KeyId;
		this.Signature = Signature;
	}

	public ModuleEntry? Find(string id)
	{
		CallbackScope35_0 CS_0024_003C_003E8__locals2 = new CallbackScope35_0();
		CS_0024_003C_003E8__locals2.D1UeKZ86pA = id;
		return Modules.FirstOrDefault((ModuleEntry m) => string.Equals(m.Id, CS_0024_003C_003E8__locals2.D1UeKZ86pA, StringComparison.OrdinalIgnoreCase));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModuleCatalog");
		stringBuilder.Append(" { ");
		if (G1dXMMy6hl(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool G1dXMMy6hl(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("V = ");
		P_0.Append(V.ToString());
		P_0.Append(", Edition = ");
		P_0.Append((object?)Edition);
		P_0.Append(", IssuedAt = ");
		P_0.Append(IssuedAt.ToString());
		P_0.Append(", ExpiresAt = ");
		P_0.Append(ExpiresAt.ToString());
		P_0.Append(", Modules = ");
		P_0.Append(Modules);
		P_0.Append(", Alg = ");
		P_0.Append((object?)Alg);
		P_0.Append(", KeyId = ");
		P_0.Append((object?)KeyId);
		P_0.Append(", Signature = ");
		P_0.Append((object?)Signature);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ModuleCatalog? left, ModuleCatalog? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ModuleCatalog? left, ModuleCatalog? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(TbhXdlgksb) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.V)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Edition)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.IssuedAt)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.ExpiresAt)) * -1521134295 + EqualityComparer<IReadOnlyList<ModuleEntry>>.Default.GetHashCode(this.Modules)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Alg)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.KeyId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Signature);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ModuleCatalog);
	}

	[CompilerGenerated]
	public bool Equals(ModuleCatalog? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && TbhXdlgksb == other.TbhXdlgksb && EqualityComparer<int>.Default.Equals(this.V, other.V) && EqualityComparer<string>.Default.Equals(this.Edition, other.Edition) && EqualityComparer<long>.Default.Equals(this.IssuedAt, other.IssuedAt) && EqualityComparer<long>.Default.Equals(this.ExpiresAt, other.ExpiresAt))
			{
				if (EqualityComparer<IReadOnlyList<ModuleEntry>>.Default.Equals(this.Modules, other.Modules) && EqualityComparer<string>.Default.Equals(this.Alg, other.Alg) && EqualityComparer<string>.Default.Equals(this.KeyId, other.KeyId))
				{
					return EqualityComparer<string>.Default.Equals(this.Signature, other.Signature);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ModuleCatalog(ModuleCatalog original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.V = original.V;
		this.Edition = original.Edition;
		this.IssuedAt = original.IssuedAt;
		this.ExpiresAt = original.ExpiresAt;
		this.Modules = original.Modules;
		this.Alg = original.Alg;
		this.KeyId = original.KeyId;
		this.Signature = original.Signature;
	}

	[CompilerGenerated]
	public void Deconstruct(out int V, out string Edition, out long IssuedAt, out long ExpiresAt, out IReadOnlyList<ModuleEntry> Modules, out string Alg, out string KeyId, out string Signature)
	{
		V = this.V;
		Edition = this.Edition;
		IssuedAt = this.IssuedAt;
		ExpiresAt = this.ExpiresAt;
		Modules = this.Modules;
		Alg = this.Alg;
		KeyId = this.KeyId;
		Signature = this.Signature;
	}

	static ModuleCatalog()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
