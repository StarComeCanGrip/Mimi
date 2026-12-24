using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Licensing;

public sealed class TokenVerifyOptions : IEquatable<TokenVerifyOptions>
{

	[CompilerGenerated]
	private Type n90yk7XYgB
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Licensing.TokenVerifyOptions).TypeHandle);
		}
	}

	public string? ExpectedIssuer { get; init; }

	public string? ExpectedKeyId { get; init; }

	public string? ExpectedDevice { get; init; }

	public TokenVerifyOptions(string? ExpectedIssuer = null, string? ExpectedKeyId = null, string? ExpectedDevice = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.ExpectedIssuer = ExpectedIssuer;
		this.ExpectedKeyId = ExpectedKeyId;
		this.ExpectedDevice = ExpectedDevice;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TokenVerifyOptions");
		stringBuilder.Append(" { ");
		if (VDXypIbPhu(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool VDXypIbPhu(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("ExpectedIssuer = ");
		P_0.Append((object?)ExpectedIssuer);
		P_0.Append(", ExpectedKeyId = ");
		P_0.Append((object?)ExpectedKeyId);
		P_0.Append(", ExpectedDevice = ");
		P_0.Append((object?)ExpectedDevice);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TokenVerifyOptions? left, TokenVerifyOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TokenVerifyOptions? left, TokenVerifyOptions? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(n90yk7XYgB) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.ExpectedIssuer)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.ExpectedKeyId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.ExpectedDevice);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TokenVerifyOptions);
	}

	[CompilerGenerated]
	public bool Equals(TokenVerifyOptions? other)
	{
		int num = 1;
		while ((object)this != other)
		{
			while (true)
			{
				IL_006c:
				if ((object)other != null)
				{
					while (n90yk7XYgB == other.n90yk7XYgB)
					{
						while (true)
						{
							IL_0050:
							if (!EqualityComparer<string>.Default.Equals(this.ExpectedIssuer, other.ExpectedIssuer))
							{
								num = 11;
								while (true)
								{
									switch (num)
									{
									case 992:
										break;
									case 1:
										goto end_IL_0007;
									case 3:
										goto IL_0050;
									case 0:
										goto IL_006c;
									case 4:
									case 11:
										goto end_IL_008c;
									default:
										goto IL_008c;
									}
									continue;
									end_IL_0007:
									break;
								}
								break;
							}
							if (!EqualityComparer<string>.Default.Equals(this.ExpectedKeyId, other.ExpectedKeyId))
							{
								goto end_IL_008c;
							}
							return EqualityComparer<string>.Default.Equals(this.ExpectedDevice, other.ExpectedDevice);
						}
						goto end_IL_006c;
						end_IL_008c:
						break;
						IL_008c:;
					}
				}
				return false;
				end_IL_006c:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private TokenVerifyOptions(TokenVerifyOptions original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.ExpectedIssuer = original.ExpectedIssuer;
		this.ExpectedKeyId = original.ExpectedKeyId;
		this.ExpectedDevice = original.ExpectedDevice;
	}

	[CompilerGenerated]
	public void Deconstruct(out string? ExpectedIssuer, out string? ExpectedKeyId, out string? ExpectedDevice)
	{
		ExpectedIssuer = this.ExpectedIssuer;
		ExpectedKeyId = this.ExpectedKeyId;
		ExpectedDevice = this.ExpectedDevice;
	}

	static TokenVerifyOptions()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
