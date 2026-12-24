using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Licensing;

public sealed class TokenVerdict : IEquatable<TokenVerdict>
{

	[CompilerGenerated]
	private Type DmxyL2bsdx
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Licensing.TokenVerdict).TypeHandle);
		}
	}

	public TokenStatus Status { get; init; }

	public TokenClaims? Claims { get; init; }

	public string Detail { get; init; }

	public bool IsSignatureValid
	{
		get
		{
			int num = 3;
			bool flag = default(bool);
			while (true)
			{
				TokenStatus status = Status;
				while (true)
				{
					IL_003e:
					if ((uint)(status - 3) > 3u)
					{
						if (status != TokenStatus.MalformedClaims)
						{
							flag = false;
							goto IL_0030;
						}
						num = 10;
						while (true)
						{
							switch (num)
							{
							case 991:
								break;
							case 10:
								goto end_IL_0007;
							default:
								goto IL_0030;
							case 3:
								goto end_IL_003e;
							case 2:
								goto IL_003e;
							}
							continue;
							end_IL_0007:
							break;
						}
					}
					flag = true;
					goto IL_0030;
					IL_0030:
					return !flag;
					end_IL_003e:
					break;
				}
			}
		}
	}

	public TokenVerdict(TokenStatus Status, TokenClaims? Claims, string Detail)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = Status;
		this.Claims = Claims;
		this.Detail = Detail;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TokenVerdict");
		stringBuilder.Append(" { ");
		if (FxpyaCBLXO(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool FxpyaCBLXO(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Status = ");
		P_0.Append(Status.ToString());
		P_0.Append(", Claims = ");
		P_0.Append(Claims);
		P_0.Append(", Detail = ");
		P_0.Append((object?)Detail);
		P_0.Append(", IsSignatureValid = ");
		P_0.Append(IsSignatureValid.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TokenVerdict? left, TokenVerdict? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TokenVerdict? left, TokenVerdict? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(DmxyL2bsdx) * -1521134295 + EqualityComparer<TokenStatus>.Default.GetHashCode(this.Status)) * -1521134295 + EqualityComparer<TokenClaims>.Default.GetHashCode(this.Claims)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TokenVerdict);
	}

	[CompilerGenerated]
	public bool Equals(TokenVerdict? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && DmxyL2bsdx == other.DmxyL2bsdx && EqualityComparer<TokenStatus>.Default.Equals(this.Status, other.Status) && EqualityComparer<TokenClaims>.Default.Equals(this.Claims, other.Claims))
			{
				return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private TokenVerdict(TokenVerdict original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = original.Status;
		this.Claims = original.Claims;
		this.Detail = original.Detail;
	}

	[CompilerGenerated]
	public void Deconstruct(out TokenStatus Status, out TokenClaims? Claims, out string Detail)
	{
		Status = this.Status;
		Claims = this.Claims;
		Detail = this.Detail;
	}

	static TokenVerdict()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
