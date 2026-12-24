using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public sealed class NativeNavigationHealthGate
{
	public const int InitialGraceMilliseconds = 15000;

	public const int RemountGraceMilliseconds = 5000;

	public const int IdleConfirmationMilliseconds = 1500;

	private readonly int CSKHvfwbA2A;

	private readonly int soxHvzvEuDQ;

	private readonly int rNTHBb1vDK4;

	private NativeNavigationIdentity EkPHByfad0Z;

	private bool W27HBgPqLja;

	private bool v69HBHK673O;

	private bool vwFHB0jFIwD;

	private long? XL5HBEBudbF;

	private long? xfZHBuLbvTH;

	public bool Attempted => vwFHB0jFIwD;

	public bool FaultConfirmed { get; private set; }

	public NativeNavigationHealthGate(int initialGraceMilliseconds = 15000, int remountGraceMilliseconds = 5000, int idleConfirmationMilliseconds = 1500)
	{
		CSKHvfwbA2A = Math.Max(0, initialGraceMilliseconds);
		soxHvzvEuDQ = Math.Max(0, remountGraceMilliseconds);
		rNTHBb1vDK4 = Math.Max(0, idleConfirmationMilliseconds);
	}

	public static bool CanRestoreScene(int scene, int version, int? loadedSceneCode)
	{
		if (scene == 144 && version == 1)
		{
			return loadedSceneCode == 144;
		}
		return false;
	}

	public bool Observe(NativeNavigationIdentity identity, NativeNavigationHealth? health, long now, bool idle)
	{
		if (!W27HBgPqLja || identity != EkPHByfad0Z)
		{
			bool flag = W27HBgPqLja && identity.LoadRequest == EkPHByfad0Z.LoadRequest && identity.Account == EkPHByfad0Z.Account;
			vwFHB0jFIwD = flag && vwFHB0jFIwD;
			EkPHByfad0Z = identity;
			W27HBgPqLja = true;
			v69HBHK673O = false;
			XL5HBEBudbF = (xfZHBuLbvTH = null);
			FaultConfirmed = false;
		}
		if (vwFHB0jFIwD)
		{
			return false;
		}
		if (health.HasValue)
		{
			NativeNavigationHealth valueOrDefault = health.GetValueOrDefault();
			if (valueOrDefault.World && !valueOrDefault.Battle)
			{
				if (!valueOrDefault.Ready)
				{
					XL5HBEBudbF.GetValueOrDefault();
					if (!XL5HBEBudbF.HasValue)
					{
						long value = now;
						XL5HBEBudbF = value;
					}
					if (!idle)
					{
						xfZHBuLbvTH = null;
					}
					else
					{
						xfZHBuLbvTH.GetValueOrDefault();
						if (!xfZHBuLbvTH.HasValue)
						{
							long value = now;
							xfZHBuLbvTH = value;
						}
					}
					int num = (v69HBHK673O ? soxHvzvEuDQ : CSKHvfwbA2A);
					FaultConfirmed = now - XL5HBEBudbF.Value >= num;
					if (FaultConfirmed)
					{
						long? num2 = xfZHBuLbvTH;
						if (num2.HasValue)
						{
							((long?)null).GetValueOrDefault();
							long num3 = 0L;
							return now - num3 >= rNTHBb1vDK4;
						}
					}
					return false;
				}
				v69HBHK673O = true;
				XL5HBEBudbF = (xfZHBuLbvTH = null);
				FaultConfirmed = false;
				return false;
			}
		}
		XL5HBEBudbF = (xfZHBuLbvTH = null);
		FaultConfirmed = false;
		return false;
	}

	public bool TryBeginRecovery(NativeNavigationIdentity identity, NativeNavigationHealth? health, long now, bool idle)
	{
		if (!Observe(identity, health, now, idle))
		{
			return false;
		}
		vwFHB0jFIwD = true;
		return true;
	}

	static NativeNavigationHealthGate()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
