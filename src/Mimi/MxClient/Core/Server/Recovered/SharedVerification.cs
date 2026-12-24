using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server.Recovered;

internal sealed class SharedVerification : IEquatable<SharedVerification>
{

	[CompilerGenerated]
	private Type GCeyNjZqPTE
	{
		[CompilerGenerated]
		get
		{
			return typeof(SharedVerification);
		}
	}

	public DateTimeOffset Until { get; init; }

	public uint Qq { get; init; }

	public string Device { get; init; }

	public SharedVerification(DateTimeOffset P_0, uint P_1, string P_2)
	{
		this.Until = P_0;
		this.Qq = P_1;
		this.Device = P_2;
	}

	internal string? ftPyNV94drV(DateTimeOffset P_0, uint P_1, string P_2)
	{
		if (Until <= P_0)
		{
			return "expired";
		}
		if (!string.Equals(Device, P_2, StringComparison.Ordinal))
		{
			return "device_mismatch";
		}
		if (P_1 == 0 || Qq == P_1)
		{
			return null;
		}
		return "qq_mismatch";
	}

	internal static SharedVerification? UKhyNlAhOwQ(string P_0)
	{
		SharedVerification result;
		using (JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(P_0)))
		{
			JsonElement rootElement = jsonDocument.RootElement;
			if (rootElement.ValueKind != JsonValueKind.Object || !rootElement.TryGetProperty("Until", out var value) || value.ValueKind != JsonValueKind.String || !value.TryGetDateTimeOffset(out var value2) || !rootElement.TryGetProperty("Qq", out var value3) || value3.ValueKind != JsonValueKind.Number || !value3.TryGetUInt32(out var value4) || value4 == 0 || !rootElement.TryGetProperty("Device", out var value5) || value5.ValueKind != JsonValueKind.String)
			{
				goto IL_00e7;
			}
			string text = value5.GetString();
			if (text == null || text.Length <= 0)
			{
				goto IL_00e7;
			}
			result = new SharedVerification(value2, value4, text);
			goto end_IL_0016;
			IL_00e7:
			result = null;
			end_IL_0016:;
		}
		return result;
	}

	internal void BqfyNIe7YJO(string P_0)
	{
		JsonObject jsonObject = new JsonObject
		{
			["Until"] = Until.ToString("O"),
			["Qq"] = Qq,
			["Device"] = Device
		};
		Directory.CreateDirectory(Path.GetDirectoryName(P_0));
		string text = P_0 + ".tmp-" + Guid.NewGuid().ToString("N");
		try
		{
			File.WriteAllText(text, jsonObject.ToJsonString());
			File.Move(text, P_0, overwrite: true);
		}
		finally
		{
			try
			{
				File.Delete(text);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SharedVerification");
		stringBuilder.Append(" { ");
		if (BPfyNWhjRds(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool BPfyNWhjRds(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Until = ");
		P_0.Append(Until.ToString());
		P_0.Append(", Qq = ");
		P_0.Append(Qq.ToString());
		P_0.Append(", Device = ");
		P_0.Append((object?)Device);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SharedVerification? P_0, SharedVerification? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(SharedVerification? P_0, SharedVerification? P_1)
	{
		if ((object)P_0 == P_1)
		{
			return true;
		}
		return P_0?.Equals(P_1) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Type>.Default.GetHashCode(GCeyNjZqPTE) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.Until)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Qq)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Device);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as SharedVerification);
	}

	[CompilerGenerated]
	public bool Equals(SharedVerification? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && GCeyNjZqPTE == P_0.GCeyNjZqPTE && EqualityComparer<DateTimeOffset>.Default.Equals(this.Until, P_0.Until) && EqualityComparer<uint>.Default.Equals(this.Qq, P_0.Qq))
			{
				return EqualityComparer<string>.Default.Equals(this.Device, P_0.Device);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public SharedVerification Jj2yNqXwchA()
	{
		return new SharedVerification(this);
	}

	[CompilerGenerated]
	private SharedVerification(SharedVerification P_0)
	{
		this.Until = P_0.Until;
		this.Qq = P_0.Qq;
		this.Device = P_0.Device;
	}

	[CompilerGenerated]
	public void CQPyNvHU6sg(out DateTimeOffset P_0, out uint P_1, out string P_2)
	{
		P_0 = Until;
		P_1 = Qq;
		P_2 = Device;
	}

	static SharedVerification()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
