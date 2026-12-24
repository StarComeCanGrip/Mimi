using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Crypto;


namespace Mimi.Security.Modules;

public static class ModuleGrantVerifier
{
	public enum GrantStatus
	{
		Ok,
		BadFormat,
		BadSignature,
		AlgNotAllowed,
		DeviceMismatch,
		NotYetValid,
		Expired,
		EditionMismatch
	}

	public sealed class Result : IEquatable<Result>
	{

		[CompilerGenerated]
		private Type vaaeU8jYJW
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Modules.ModuleGrantVerifier.Result).TypeHandle);
			}
		}

		public GrantStatus Status { get; init; }

		public ModuleGrant? Grant { get; init; }

		public string Detail { get; init; }

		public bool Ok => Status == GrantStatus.Ok;

		public Result(GrantStatus Status, ModuleGrant? Grant, string Detail)
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
			this.Status = Status;
			this.Grant = Grant;
			this.Detail = Detail;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Result");
			stringBuilder.Append(" { ");
			if (kYie78Hw0h(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool kYie78Hw0h(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Status = ");
			P_0.Append(Status.ToString());
			P_0.Append(", Grant = ");
			P_0.Append(Grant);
			P_0.Append(", Detail = ");
			P_0.Append((object?)Detail);
			P_0.Append(", Ok = ");
			P_0.Append(Ok.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Result? left, Result? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Result? left, Result? right)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(vaaeU8jYJW) * -1521134295 + EqualityComparer<GrantStatus>.Default.GetHashCode(this.Status)) * -1521134295 + EqualityComparer<ModuleGrant>.Default.GetHashCode(this.Grant)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Result);
		}

		[CompilerGenerated]
		public bool Equals(Result? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && vaaeU8jYJW == other.vaaeU8jYJW && EqualityComparer<GrantStatus>.Default.Equals(this.Status, other.Status) && EqualityComparer<ModuleGrant>.Default.Equals(this.Grant, other.Grant))
				{
					return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Result(Result original)
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
			this.Status = original.Status;
			this.Grant = original.Grant;
			this.Detail = original.Detail;
		}

		[CompilerGenerated]
		public void Deconstruct(out GrantStatus Status, out ModuleGrant? Grant, out string Detail)
		{
			Status = this.Status;
			Grant = this.Grant;
			Detail = this.Detail;
		}

		static Result()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
		}
	}

	public static Result Verify(string? json, string? publicKeyB64, string expectedDevice, string expectedEdition, long nowUnix)
	{
		if (!string.IsNullOrWhiteSpace(json))
		{
			if (string.IsNullOrWhiteSpace(publicKeyB64))
			{
				return new Result(GrantStatus.BadFormat, null, "没有内置授权公钥");
			}
			try
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(json);
				JsonElement rootElement = jsonDocument.RootElement;
				string text = hoSX23e0VJ(rootElement, "alg");
				if (!string.Equals(text, "ES256", StringComparison.Ordinal))
				{
					return new Result(GrantStatus.AlgNotAllowed, null, "alg 只允许 ES256");
				}
				ModuleGrant moduleGrant = new ModuleGrant(hoSX23e0VJ(rootElement, "module") ?? "", hoSX23e0VJ(rootElement, "version") ?? "", (hoSX23e0VJ(rootElement, "sha256") ?? "").ToLowerInvariant(), hoSX23e0VJ(rootElement, "edition") ?? "", hoSX23e0VJ(rootElement, "plan") ?? "", hoSX23e0VJ(rootElement, "license") ?? "", hoSX23e0VJ(rootElement, "device") ?? "", x9xXuoHr8E(rootElement, "notBefore"), x9xXuoHr8E(rootElement, "notAfter"), hoSX23e0VJ(rootElement, "jti") ?? "", text, hoSX23e0VJ(rootElement, "keyId") ?? "", hoSX23e0VJ(rootElement, "signature") ?? "");
				string s = ModuleGrantCanonical.Build(moduleGrant.Module, moduleGrant.Version, moduleGrant.Sha256, moduleGrant.Edition, moduleGrant.Plan, moduleGrant.License, moduleGrant.Device, moduleGrant.NotBefore, moduleGrant.NotAfter, moduleGrant.Jti);
				if (Es256.Verify(publicKeyB64, Encoding.UTF8.GetBytes(s), moduleGrant.Signature))
				{
					if (string.Equals(moduleGrant.Device, expectedDevice, StringComparison.Ordinal))
					{
						if (moduleGrant.NotBefore > nowUnix)
						{
							return new Result(GrantStatus.NotYetValid, moduleGrant, "模块授权还没生效");
						}
						if (moduleGrant.NotAfter <= nowUnix)
						{
							return new Result(GrantStatus.Expired, moduleGrant, "模块授权已过期");
						}
						if (!string.Equals(moduleGrant.Edition, expectedEdition, StringComparison.OrdinalIgnoreCase))
						{
							return new Result(GrantStatus.EditionMismatch, moduleGrant, "模块授权 edition 不匹配");
						}
						return new Result(GrantStatus.Ok, moduleGrant, "");
					}
					return new Result(GrantStatus.DeviceMismatch, moduleGrant, "模块授权绑定的设备不是本机");
				}
				return new Result(GrantStatus.BadSignature, moduleGrant, "模块授权签名不匹配");
			}
			catch (Exception ex)
			{
				return new Result(GrantStatus.BadFormat, null, ex.GetType().Name + ": " + ex.Message);
			}
		}
		return new Result(GrantStatus.BadFormat, null, "授权为空");
	}

	private static string? hoSX23e0VJ(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static long x9xXuoHr8E(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value))
		{
			return 0L;
		}
		JsonValueKind valueKind = value.ValueKind;
		switch (valueKind)
		{
		case JsonValueKind.String:
		{
			if (long.TryParse(value.GetString(), out var result))
			{
				return result;
			}
			break;
		}
		case JsonValueKind.Number:
		{
			if (value.TryGetInt64(out var value2))
			{
				return value2;
			}
			break;
		}
		}
		return 0L;
	}

	static ModuleGrantVerifier()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
