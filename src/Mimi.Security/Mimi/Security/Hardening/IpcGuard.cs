using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Crypto;
using Mimi.Security.Diagnostics;

namespace Mimi.Security.Hardening;

public sealed class IpcGuard
{
	private static class IpcJsonSettings
	{
		public static readonly JsonSerializerOptions NJfKNQ0T3V;

		static IpcJsonSettings()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
			NJfKNQ0T3V = new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
				PropertyNameCaseInsensitive = true
			};
		}
	}

	private readonly byte[] pHHxfIPsjr;

	private readonly TimeSpan PhaxNRHW3K;

	private readonly int siMxWWlaPC;

	private readonly SecurityLog? th3xMuIB3W;

	private readonly object TrTxTdCns2;

	private readonly Dictionary<string, long> Q8UxditFEv;

	private readonly HashSet<string> shixOxIe41;

	private readonly Queue<string> c2BxiHGPex;

	public IpcGuard(byte[] key, TimeSpan? window = null, int nonceCapacity = 4096, SecurityLog? log = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		TrTxTdCns2 = new object();
		Q8UxditFEv = new Dictionary<string, long>(StringComparer.Ordinal);
		shixOxIe41 = new HashSet<string>(StringComparer.Ordinal);
		c2BxiHGPex = new Queue<string>();
		if (key.Length < 16)
		{
			throw new ArgumentException("IPC 密钥至少 16 字节", "key");
		}
		pHHxfIPsjr = key;
		PhaxNRHW3K = window ?? TimeSpan.FromSeconds(120.0);
		siMxWWlaPC = Math.Max(64, nonceCapacity);
		th3xMuIB3W = log;
	}

	public string Sign(string channel, long seq, ReadOnlySpan<byte> body, DateTimeOffset? now = null)
	{
		IpcEnvelope ipcEnvelope = new IpcEnvelope
		{
			Channel = channel,
			Seq = seq,
			Nonce = Base64Url.Encode(RandomNumberGenerator.GetBytes(16)),
			Ts = (now ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds(),
			Body = Base64Url.Encode(body)
		};
		ipcEnvelope.Mac = zyMxUMvNAH(ipcEnvelope, body);
		return JsonSerializer.Serialize(ipcEnvelope, IpcJsonSettings.NJfKNQ0T3V);
	}

	public IpcVerdict Verify(string? envelopeJson, string expectedChannel, DateTimeOffset? now = null)
	{
		if (string.IsNullOrWhiteSpace(envelopeJson))
		{
			return snDxvEAAO3(IpcStatus.BadFormat, "封套为空");
		}
		IpcEnvelope ipcEnvelope;
		IpcVerdict result;
		try
		{
			ipcEnvelope = JsonSerializer.Deserialize<IpcEnvelope>(envelopeJson, IpcJsonSettings.NJfKNQ0T3V);
		}
		catch (JsonException)
		{
			result = snDxvEAAO3(IpcStatus.BadFormat, "封套不是 JSON");
			goto IL_02d8;
		}
		if (ipcEnvelope == null || ipcEnvelope.V != 1 || string.IsNullOrWhiteSpace(ipcEnvelope.Mac))
		{
			return snDxvEAAO3(IpcStatus.BadFormat, "封套字段缺失");
		}
		if (!string.Equals(ipcEnvelope.Channel, expectedChannel, StringComparison.Ordinal))
		{
			return snDxvEAAO3(IpcStatus.ChannelMismatch, "channel=" + ipcEnvelope.Channel);
		}
		if (!Base64Url.TryDecode(ipcEnvelope.Body, out byte[] bytes))
		{
			return snDxvEAAO3(IpcStatus.BadFormat, "body 不是 base64url");
		}
		if (mobxVgSaOw(zyMxUMvNAH(ipcEnvelope, bytes), ipcEnvelope.Mac))
		{
			long num2 = (now ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds() - ipcEnvelope.Ts;
			if (num2 > (long)PhaxNRHW3K.TotalSeconds)
			{
				return snDxvEAAO3(IpcStatus.Stale, "时间戳过旧 " + num2 + "s");
			}
			if (num2 < -(long)PhaxNRHW3K.TotalSeconds)
			{
				return snDxvEAAO3(IpcStatus.FutureSkew, "时间戳来自未来 " + num2 + "s");
			}
			lock (TrTxTdCns2)
			{
				if (Q8UxditFEv.TryGetValue(ipcEnvelope.Channel, out var value) && ipcEnvelope.Seq <= value)
				{
					th3xMuIB3W?.Warn("ipc", "IPC_REPLAY_SEQ", ipcEnvelope.Channel + "#" + ipcEnvelope.Seq);
					result = snDxvEAAO3(IpcStatus.Replay, "序号回退 " + ipcEnvelope.Seq + " <= " + value);
					goto IL_02d8;
				}
				if (!shixOxIe41.Add(ipcEnvelope.Nonce))
				{
					th3xMuIB3W?.Warn("ipc", "IPC_REPLAY_NONCE", ipcEnvelope.Channel);
					result = snDxvEAAO3(IpcStatus.Replay, "nonce 重复");
					goto IL_02d8;
				}
				c2BxiHGPex.Enqueue(ipcEnvelope.Nonce);
				while (c2BxiHGPex.Count > siMxWWlaPC)
				{
					shixOxIe41.Remove(c2BxiHGPex.Dequeue());
				}
				Q8UxditFEv[ipcEnvelope.Channel] = ipcEnvelope.Seq;
			}
			return new IpcVerdict(IpcStatus.Ok, bytes, "");
		}
		SecurityLog? securityLog = th3xMuIB3W;
		if (securityLog == null)
		{
		}
		else
		{
			securityLog.Warn("ipc", "IPC_BAD_MAC", expectedChannel);
		}
		return snDxvEAAO3(IpcStatus.BadMac, "HMAC 不匹配");
		IL_02d8:
		return result;
	}

	private IpcVerdict snDxvEAAO3(IpcStatus P_0, string P_1)
	{
		return new IpcVerdict(P_0, Array.Empty<byte>(), P_1);
	}

	private string zyMxUMvNAH(IpcEnvelope P_0, ReadOnlySpan<byte> body)
	{
		string text = Convert.ToHexString(SHA256.HashData(body)).ToLowerInvariant();
		byte[] bytes = Encoding.UTF8.GetBytes(P_0.V + "|" + P_0.Channel + "|" + P_0.Seq + "|" + P_0.Nonce + "|" + P_0.Ts + "|" + text);
		return Base64Url.Encode(HMACSHA256.HashData(pHHxfIPsjr, bytes));
	}

	private static bool mobxVgSaOw(string P_0, string P_1)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(P_0);
		byte[] bytes2 = Encoding.ASCII.GetBytes(P_1);
		if (bytes.Length == bytes2.Length)
		{
			return CryptographicOperations.FixedTimeEquals(bytes, bytes2);
		}
		return false;
	}

	public static NamedPipeServerStream CreateServerPipe(string pipeName, int maxInstances = 1)
	{
		return new NamedPipeServerStream(pipeName, PipeDirection.InOut, maxInstances, PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
	}

	public static NamedPipeClientStream CreateClientPipe(string pipeName, int timeoutMs = 5000)
	{
		return new NamedPipeClientStream(".", pipeName, PipeDirection.InOut, PipeOptions.Asynchronous, TokenImpersonationLevel.Identification);
	}

	static IpcGuard()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
