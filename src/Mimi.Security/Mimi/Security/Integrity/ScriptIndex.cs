using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Integrity;

public sealed class ScriptIndex : IEquatable<ScriptIndex>
{

	[CompilerGenerated]
	private Type jFT8Z7ttWf
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Integrity.ScriptIndex).TypeHandle);
		}
	}

	public int V { get; init; }

	public string CreatedAt { get; init; }

	public IReadOnlyList<ScriptEntry> Entries { get; init; }

	public ScriptIndex(int V, string CreatedAt, IReadOnlyList<ScriptEntry> Entries)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.V = V;
		this.CreatedAt = CreatedAt;
		this.Entries = Entries;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ScriptIndex");
		stringBuilder.Append(" { ");
		if (LLE89xvgaB(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool LLE89xvgaB(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("V = ");
		P_0.Append(V.ToString());
		P_0.Append(", CreatedAt = ");
		P_0.Append((object?)CreatedAt);
		P_0.Append(", Entries = ");
		P_0.Append(Entries);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ScriptIndex? left, ScriptIndex? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ScriptIndex? left, ScriptIndex? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(jFT8Z7ttWf) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.V)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.CreatedAt)) * -1521134295 + EqualityComparer<IReadOnlyList<ScriptEntry>>.Default.GetHashCode(this.Entries);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ScriptIndex);
	}

	[CompilerGenerated]
	public bool Equals(ScriptIndex? other)
	{
		if ((object)this == other)
		{
			return true;
		}
		if ((object)other != null)
		{
			if (!(jFT8Z7ttWf == other.jFT8Z7ttWf))
			{
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 990:
						break;
					case 0:
						goto end_IL_0003;
					default:
						goto IL_0058;
					case 1:
						goto IL_0061;
					}
					continue;
					end_IL_0003:
					break;
				}
				goto IL_0041;
			}
			goto IL_0061;
		}
		goto IL_0058;
		IL_0041:
		return EqualityComparer<IReadOnlyList<ScriptEntry>>.Default.Equals(this.Entries, other.Entries);
		IL_0058:
		return false;
		IL_0061:
		if (EqualityComparer<int>.Default.Equals(this.V, other.V) && EqualityComparer<string>.Default.Equals(this.CreatedAt, other.CreatedAt))
		{
			goto IL_0041;
		}
		goto IL_0058;
	}

	[CompilerGenerated]
	private ScriptIndex(ScriptIndex original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.V = original.V;
		this.CreatedAt = original.CreatedAt;
		this.Entries = original.Entries;
	}

	[CompilerGenerated]
	public void Deconstruct(out int V, out string CreatedAt, out IReadOnlyList<ScriptEntry> Entries)
	{
		V = this.V;
		CreatedAt = this.CreatedAt;
		Entries = this.Entries;
	}

	static ScriptIndex()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
