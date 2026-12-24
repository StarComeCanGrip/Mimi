using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Integrity;

public sealed class ScriptVerdict : IEquatable<ScriptVerdict>
{

	[CompilerGenerated]
	private Type hJ78lJQA1A
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Integrity.ScriptVerdict).TypeHandle);
		}
	}

	public ScriptStatus Status { get; init; }

	public string Path { get; init; }

	public string Detail { get; init; }

	public ScriptVerdict(ScriptStatus Status, string Path, string Detail)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = Status;
		this.Path = Path;
		this.Detail = Detail;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ScriptVerdict");
		stringBuilder.Append(" { ");
		if (FQs8Rqr6cU(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool FQs8Rqr6cU(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Status = ");
		P_0.Append(Status.ToString());
		P_0.Append(", Path = ");
		P_0.Append((object?)Path);
		P_0.Append(", Detail = ");
		P_0.Append((object?)Detail);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ScriptVerdict? left, ScriptVerdict? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ScriptVerdict? left, ScriptVerdict? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(hJ78lJQA1A) * -1521134295 + EqualityComparer<ScriptStatus>.Default.GetHashCode(this.Status)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Path)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ScriptVerdict);
	}

	[CompilerGenerated]
	public bool Equals(ScriptVerdict? other)
	{
		int num = 3;
		while ((object)this != other)
		{
			num = 10;
			while (true)
			{
				IL_004a:
				if ((object)other != null)
				{
					if (hJ78lJQA1A == other.hJ78lJQA1A)
					{
						goto IL_006a;
					}
					goto IL_009b;
				}
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 991:
						break;
					case 3:
						goto end_IL_0007;
					case 10:
						goto IL_004a;
					case 1:
						goto IL_006a;
					default:
						goto IL_0084;
					case 2:
						goto IL_009b;
					}
					continue;
					end_IL_0007:
					break;
				}
				break;
				IL_006a:
				if (EqualityComparer<ScriptStatus>.Default.Equals(this.Status, other.Status) && EqualityComparer<string>.Default.Equals(this.Path, other.Path))
				{
					goto IL_0084;
				}
				goto IL_009b;
				IL_0084:
				return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
				IL_009b:
				return false;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private ScriptVerdict(ScriptVerdict original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = original.Status;
		this.Path = original.Path;
		this.Detail = original.Detail;
	}

	[CompilerGenerated]
	public void Deconstruct(out ScriptStatus Status, out string Path, out string Detail)
	{
		Status = this.Status;
		Path = this.Path;
		Detail = this.Detail;
	}

	static ScriptVerdict()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
