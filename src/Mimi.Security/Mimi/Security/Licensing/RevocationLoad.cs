using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Licensing;

public sealed class RevocationLoad : IEquatable<RevocationLoad>
{

	[CompilerGenerated]
	private Type L4ry1QiMpo
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Licensing.RevocationLoad).TypeHandle);
		}
	}

	public RevocationStatus Status { get; init; }

	public VerifiedRevocationList? List { get; init; }

	public string Detail { get; init; }

	public bool IsUsable
	{
		get
		{
			RevocationStatus status = Status;
			bool flag;
			if ((uint)(status - 1) > 1u)
			{
				flag = false;
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				return (object)List != null;
			}
			return false;
		}
	}

	public RevocationLoad(RevocationStatus Status, VerifiedRevocationList? List, string Detail)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = Status;
		this.List = List;
		this.Detail = Detail;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RevocationLoad");
		stringBuilder.Append(" { ");
		if (UbjyKvBBlp(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool UbjyKvBBlp(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Status = ");
		P_0.Append(Status.ToString());
		P_0.Append(", List = ");
		P_0.Append(List);
		P_0.Append(", Detail = ");
		P_0.Append((object?)Detail);
		P_0.Append(", IsUsable = ");
		P_0.Append(IsUsable.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RevocationLoad? left, RevocationLoad? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RevocationLoad? left, RevocationLoad? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(L4ry1QiMpo) * -1521134295 + EqualityComparer<RevocationStatus>.Default.GetHashCode(this.Status)) * -1521134295 + EqualityComparer<VerifiedRevocationList>.Default.GetHashCode(this.List)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as RevocationLoad);
	}

	[CompilerGenerated]
	public bool Equals(RevocationLoad? other)
	{
		int num = 2;
		while ((object)this != other)
		{
			while (true)
			{
				IL_0032:
				if ((object)other != null && L4ry1QiMpo == other.L4ry1QiMpo)
				{
					while (true)
					{
						IL_0037:
						if (!EqualityComparer<RevocationStatus>.Default.Equals(this.Status, other.Status))
						{
							num = 10;
							while (true)
							{
								switch (num)
								{
								case 991:
									break;
								default:
									goto end_IL_0007;
								case 1:
									goto IL_0032;
								case 3:
									goto IL_0037;
								case 0:
									goto IL_0053;
								case 10:
									goto IL_006a;
								}
								continue;
								end_IL_0007:
								break;
							}
							break;
						}
						if (EqualityComparer<VerifiedRevocationList>.Default.Equals(this.List, other.List))
						{
							goto IL_0053;
						}
						goto IL_006a;
						IL_0053:
						return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
					}
					break;
				}
				goto IL_006a;
				IL_006a:
				return false;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private RevocationLoad(RevocationLoad original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = original.Status;
		this.List = original.List;
		this.Detail = original.Detail;
	}

	[CompilerGenerated]
	public void Deconstruct(out RevocationStatus Status, out VerifiedRevocationList? List, out string Detail)
	{
		Status = this.Status;
		List = this.List;
		Detail = this.Detail;
	}

	static RevocationLoad()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
