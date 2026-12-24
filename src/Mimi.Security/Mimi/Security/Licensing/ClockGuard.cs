using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Crypto;
using Mimi.Security.Diagnostics;

namespace Mimi.Security.Licensing;

public sealed class ClockGuard
{
	private readonly ISecretProtector kuK0abgJSS;

	private readonly string jXJ09TVSqk;

	private readonly byte[] fAE0LoXrcE;

	private readonly TimeSpan YZO0ZhCJgP;

	private readonly TimeSpan hUt0C0OGFI;

	private readonly SecurityLog? QPo0DG6oUJ;

	private readonly object vPF0tJNMdo;

	private ClockState? F9c0RLqcpN;

	public bool HasState
	{
		get
		{
			lock (vPF0tJNMdo)
			{
				return F9c0RLqcpN != null || File.Exists(jXJ09TVSqk);
			}
		}
	}

	public ClockGuard(ISecretProtector protector, string path, string deviceTag, TimeSpan tolerance, TimeSpan jumpThreshold, SecurityLog? log = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		vPF0tJNMdo = new object();
		kuK0abgJSS = protector;
		jXJ09TVSqk = path;
		fAE0LoXrcE = DpapiSecretProtector.Entropy(deviceTag, "clock");
		YZO0ZhCJgP = tolerance;
		hUt0C0OGFI = jumpThreshold;
		QPo0DG6oUJ = log;
	}

	public ClockObservation Observe(DateTimeOffset now)
	{
		ClockObservation result;
		lock (vPF0tJNMdo)
		{
			long num = now.ToUnixTimeSeconds();
			string text;
			ClockState clockState = cnM0j8VySo(out text);
			bool flag = clockState == null;
			if (!kuK0abgJSS.IsAvailable)
			{
				ClockState state = new ClockState
				{
					LastTrustedUnix = num,
					HighWaterUnix = num,
					Mono = 1L,
					LastSeenUnix = num
				};
				result = new ClockObservation(ClockVerdict.Unavailable, state, "本地加密不可用，时钟只能按系统值", num, 0L);
			}
			else if (clockState != null || F9c0RLqcpN != null || !(text != "missing") || !File.Exists(jXJ09TVSqk))
			{
				ClockState clockState2 = clockState ?? new ClockState
				{
					LastTrustedUnix = num,
					HighWaterUnix = num,
					Mono = 1L,
					LastSeenUnix = num
				};
				long num3 = num - clockState2.LastTrustedUnix;
				ClockVerdict clockVerdict = ClockVerdict.Ok;
				string detail = "";
				long effectiveNowUnix = num;
				if (!flag)
				{
					if (num3 < -(long)YZO0ZhCJgP.TotalSeconds)
					{
						clockVerdict = ClockVerdict.Rollback;
						clockState2.RollbackFlag = true;
						effectiveNowUnix = Math.Min(num, clockState2.LastTrustedUnix + (long)YZO0ZhCJgP.TotalSeconds);
						detail = $"检测到时钟回拨 {-num3} 秒（容差 {(long)YZO0ZhCJgP.TotalSeconds} 秒）";
						SecurityLog? qPo0DG6oUJ = QPo0DG6oUJ;
						if (qPo0DG6oUJ == null)
						{
						}
						else
						{
							qPo0DG6oUJ.Warn("clock", "CLOCK_ROLLBACK", detail);
						}
					}
					else if (num3 > (long)hUt0C0OGFI.TotalSeconds)
					{
						clockVerdict = ClockVerdict.ForwardJump;
						clockState2.LastTrustedUnix = num;
						detail = $"系统时间向前跳变 {num3} 秒（只提示，不阻断）";
						QPo0DG6oUJ?.Info("clock", "CLOCK_FORWARD_JUMP", detail);
					}
					else if (num3 > 0)
					{
						clockState2.LastTrustedUnix = num;
					}
				}
				else
				{
					clockVerdict = ClockVerdict.Fresh;
				}
				if (((uint)clockVerdict <= 1u || clockVerdict == ClockVerdict.ForwardJump) ? true : false)
				{
					clockState2.LastTrustedUnix = Math.Max(clockState2.LastTrustedUnix, num);
				}
				clockState2.HighWaterUnix = Math.Max(clockState2.HighWaterUnix, clockState2.LastTrustedUnix);
				clockState2.Mono++;
				clockState2.LastSeenUnix = num;
				TCN0n1cEoX(clockState2);
				result = new ClockObservation(clockVerdict, mvj0hfQl7U(clockState2), detail, effectiveNowUnix, num3);
			}
			else
			{
				QPo0DG6oUJ?.Warn("clock", "CLOCK_STATE_CORRUPT", text);
				ClockState clockState3 = new ClockState
				{
					LastTrustedUnix = num,
					HighWaterUnix = num,
					Mono = 1L,
					LastSeenUnix = num
				};
				TCN0n1cEoX(clockState3);
				result = new ClockObservation(ClockVerdict.StateReset, clockState3, "时钟状态损坏：" + text, num, 0L);
			}
		}
		return result;
	}

	public void AcceptServerTime(long serverUnix, DateTimeOffset now)
	{
		lock (vPF0tJNMdo)
		{
			string text;
			ClockState clockState = cnM0j8VySo(out text) ?? new ClockState();
			clockState.LastTrustedUnix = serverUnix;
			clockState.HighWaterUnix = Math.Max(clockState.HighWaterUnix, clockState.LastTrustedUnix);
			clockState.RollbackFlag = false;
			clockState.LastSeenUnix = now.ToUnixTimeSeconds();
			clockState.Mono++;
			TCN0n1cEoX(clockState);
			SecurityLog? qPo0DG6oUJ = QPo0DG6oUJ;
			if (qPo0DG6oUJ == null)
			{
			}
			else
			{
				qPo0DG6oUJ.Info("clock", "CLOCK_SERVER_ANCHOR", "已用服务端时间校准，水位 " + clockState.HighWaterUnix);
			}
		}
	}

	public ClockState? Peek()
	{
		lock (vPF0tJNMdo)
		{
			string text;
			return cnM0j8VySo(out text) ?? F9c0RLqcpN;
		}
	}

	private ClockState? cnM0j8VySo(out string P_0)
	{
		P_0 = "";
		if (F9c0RLqcpN != null)
		{
			return F9c0RLqcpN;
		}
		if (File.Exists(jXJ09TVSqk))
		{
			ClockState result;
			try
			{
				byte[] array = File.ReadAllBytes(jXJ09TVSqk);
				if (!kuK0abgJSS.TryUnprotect(array, fAE0LoXrcE, out byte[] plaintext, out string error))
				{
					P_0 = "解封失败: " + error;
					result = null;
				}
				else
				{
					ClockState clockState = JsonSerializer.Deserialize<ClockState>(Encoding.UTF8.GetString(plaintext));
					if (clockState != null && clockState.V == 1)
					{
						F9c0RLqcpN = clockState;
						result = clockState;
					}
					else
					{
						P_0 = "版本或内容不对";
						result = null;
					}
				}
			}
			catch (Exception ex)
			{
				P_0 = ex.GetType().Name + ": " + ex.Message;
				result = null;
			}
			return result;
		}
		P_0 = "missing";
		return null;
	}

	private static ClockState mvj0hfQl7U(ClockState P_0)
	{
		return new ClockState
		{
			V = P_0.V,
			LastTrustedUnix = P_0.LastTrustedUnix,
			HighWaterUnix = P_0.HighWaterUnix,
			Mono = P_0.Mono,
			LastSeenUnix = P_0.LastSeenUnix,
			RollbackFlag = P_0.RollbackFlag
		};
	}

	private void TCN0n1cEoX(ClockState P_0)
	{
		F9c0RLqcpN = P_0;
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(jXJ09TVSqk));
			string s = JsonSerializer.Serialize(P_0);
			if (kuK0abgJSS.TryProtect(Encoding.UTF8.GetBytes(s), fAE0LoXrcE, out byte[] blob, out string error))
			{
				string text = jXJ09TVSqk + ".tmp";
				File.WriteAllBytes(text, blob);
				File.Move(text, jXJ09TVSqk, overwrite: true);
			}
			else
			{
				QPo0DG6oUJ?.Warn("clock", "CLOCK_PERSIST_FAILED", error);
			}
		}
		catch (Exception ex)
		{
			QPo0DG6oUJ?.Warn("clock", "CLOCK_PERSIST_FAILED", ex.Message);
		}
	}

	static ClockGuard()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
