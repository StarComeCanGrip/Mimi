using System;
using System.Collections.Generic;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Privacy;
using MxClient.Core.Replay;

namespace MxClient.Core.Server.Recovered;

internal static class SharedDataConsentManager
{
	private static readonly object GkWyADYjAuZ;

	private static readonly Dictionary<(uint, SharedDataAccess), CancellationTokenSource> XgHyAJHUySP;

	public static SharedDataAcceptance? DYryAMEG4GR(AppConfig P_0, uint P_1, bool? P_2 = null)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return null;
		}
		lock (GkWyADYjAuZ)
		{
			object obj2;
			if (P_1 != 0)
			{
				object obj = P_0.SharedDataAcceptances?.GetValueOrDefault(P_1);
				SharedDataAcceptance sharedDataAcceptance = (SharedDataAcceptance)obj;
				if ((object)sharedDataAcceptance != null && sharedDataAcceptance.Version == 2 && (!sharedDataAcceptance.TestDefault || (P_2 ?? true)))
				{
					obj2 = sharedDataAcceptance;
					goto IL_009d;
				}
			}
			obj2 = null;
			goto IL_009d;
			IL_009d:
			return (SharedDataAcceptance)obj2;
		}
	}

	public static bool pnbyASLw2fS(AppConfig P_0, uint P_1, bool P_2, string? configPath = null)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return false;
		}
		if (!P_2 || P_1 == 0)
		{
			return false;
		}
		bool result = false;
		lock (GkWyADYjAuZ)
		{
			SharedDataAcceptance sharedDataAcceptance = null;
			while (true)
			{
				HashSet<uint> sharedDataDefaultsHandled = P_0.SharedDataDefaultsHandled;
				if (sharedDataDefaultsHandled == null || !sharedDataDefaultsHandled.Contains(P_1))
				{
					goto IL_0105;
				}
				int num = 14;
				goto IL_0090;
				IL_0079:
				SharedDataAcceptance sharedDataAcceptance2 = new SharedDataAcceptance(2, DateTimeOffset.UtcNow, ShareQueryData: true, UploadReplays: false, TestDefault: true);
				goto IL_014f;
				IL_0128:
				object obj = null;
				goto IL_012e;
				IL_0105:
				Dictionary<uint, SharedDataAcceptance> sharedDataAcceptances = P_0.SharedDataAcceptances;
				if (sharedDataAcceptances == null)
				{
					goto IL_0128;
				}
				obj = sharedDataAcceptances.GetValueOrDefault(P_1);
				goto IL_012e;
				IL_0090:
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 6:
						break;
					case 1:
						goto IL_0079;
					case 14:
						result = false;
						return result;
					case 4:
						result = false;
						return result;
					default:
						goto end_IL_004c;
					case 994:
						continue;
					case 3:
						goto IL_0105;
					case 0:
						goto IL_0128;
					}
					break;
				}
				continue;
				IL_012e:
				sharedDataAcceptance = (SharedDataAcceptance)obj;
				sharedDataAcceptance2 = sharedDataAcceptance;
				if ((object)sharedDataAcceptance2 == null)
				{
					goto IL_0079;
				}
				goto IL_014f;
				IL_014f:
				SharedDataAcceptance p_ = sharedDataAcceptance2;
				if (HcNyAOLcG5v(P_0, P_1, p_, P_3: true, configPath))
				{
					result = (object)sharedDataAcceptance == null;
					return result;
				}
				num = 4;
				goto IL_0090;
				end_IL_004c:
				break;
			}
		}
		return result;
	}

	public static bool Qo4yAxEFnkS(AppConfig P_0, uint P_1, string? configPath = null)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return true;
		}
		if (P_1 == 0)
		{
			return false;
		}
		lock (GkWyADYjAuZ)
		{
			Dictionary<uint, SharedDataAcceptance> sharedDataAcceptances = P_0.SharedDataAcceptances;
			HashSet<uint> sharedDataDefaultsHandled = P_0.SharedDataDefaultsHandled;
			Dictionary<uint, HuiyingAcceptance> huiyingAcceptances = P_0.HuiyingAcceptances;
			SharedDataAcceptance sharedDataAcceptance = sharedDataAcceptances?.GetValueOrDefault(P_1);
			SharedDataAcceptance sharedDataAcceptance2 = (((object)sharedDataAcceptance == null) ? new SharedDataAcceptance(2, DateTimeOffset.UtcNow, ShareQueryData: true, UploadReplays: true, TestDefault: false, ProductDefault: true) : ((sharedDataAcceptance.Version != 2 || sharedDataAcceptance.TestDefault) ? sharedDataAcceptance with
			{
				Version = 2,
				TestDefault = false,
				ProductDefault = true
			} : sharedDataAcceptance));
			HuiyingAcceptance huiyingAcceptance = huiyingAcceptances?.GetValueOrDefault(P_1);
			HuiyingAcceptance huiyingAcceptance2 = (((object)huiyingAcceptance == null) ? new HuiyingAcceptance(1, Enabled: true, Bag: true, Warehouse: true, Pokedex: true, Battles: true, Profile: false, FlashReplay: false, SyncPaused: false, ProductDefault: true) : huiyingAcceptance with
			{
				Version = 1,
				Enabled = true,
				SyncPaused = (huiyingAcceptance.SyncPaused || !huiyingAcceptance.Enabled),
				ProductDefault = (huiyingAcceptance.ProductDefault || !huiyingAcceptance.Enabled || huiyingAcceptance.Version != 1)
			});
			if (sharedDataAcceptance2 == sharedDataAcceptance && huiyingAcceptance2 == huiyingAcceptance)
			{
				return true;
			}
			P_0.SharedDataAcceptances = new Dictionary<uint, SharedDataAcceptance>(sharedDataAcceptances ?? new Dictionary<uint, SharedDataAcceptance>()) { [P_1] = sharedDataAcceptance2 };
			P_0.SharedDataDefaultsHandled = new HashSet<uint>(sharedDataDefaultsHandled ?? new HashSet<uint>()) { P_1 };
			P_0.HuiyingAcceptances = new Dictionary<uint, HuiyingAcceptance>(huiyingAcceptances ?? new Dictionary<uint, HuiyingAcceptance>()) { [P_1] = huiyingAcceptance2 };
			if (P_0.TrySave(configPath ?? AppConfig.FilePath))
			{
				return true;
			}
			P_0.SharedDataAcceptances = sharedDataAcceptances ?? new Dictionary<uint, SharedDataAcceptance>();
			P_0.SharedDataDefaultsHandled = sharedDataDefaultsHandled ?? new HashSet<uint>();
			P_0.HuiyingAcceptances = huiyingAcceptances ?? new Dictionary<uint, HuiyingAcceptance>();
			return false;
		}
	}

	public static SharedDataPermit? iDRyAcUN9Lu(AppConfig P_0, uint P_1, SharedDataAccess P_2)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return null;
		}
		SharedDataPermit result;
		lock (GkWyADYjAuZ)
		{
			SharedDataAcceptance sharedDataAcceptance = DYryAMEG4GR(P_0, P_1);
			if ((object)sharedDataAcceptance != null && (P_2 != SharedDataAccess.QueryUpload || sharedDataAcceptance.ShareQueryData) && (P_2 != SharedDataAccess.ReplayUpload || sharedDataAcceptance.UploadReplays))
			{
				(uint, SharedDataAccess) key = (P_1, P_2);
				if (!XgHyAJHUySP.TryGetValue(key, out var value))
				{
					CancellationTokenSource cancellationTokenSource = (XgHyAJHUySP[key] = new CancellationTokenSource());
					value = cancellationTokenSource;
				}
				result = new SharedDataPermit(P_1, P_2, value.Token);
			}
			else
			{
				result = null;
			}
		}
		return result;
	}

	public static bool FeOyAr12FOm(AppConfig P_0, uint P_1, string? configPath = null)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return false;
		}
		if (P_1 == 0)
		{
			return false;
		}
		lock (GkWyADYjAuZ)
		{
			SharedDataAcceptance sharedDataAcceptance = DYryAMEG4GR(P_0, P_1);
			return ((object)sharedDataAcceptance != null && !sharedDataAcceptance.TestDefault) || HcNyAOLcG5v(P_0, P_1, ((object)sharedDataAcceptance == null) ? new SharedDataAcceptance(2, DateTimeOffset.UtcNow, ShareQueryData: true) : sharedDataAcceptance with
			{
				TestDefault = false
			}, P_3: true, configPath);
		}
	}

	public static bool fWOyA5snpjw(AppConfig P_0, uint P_1, SharedDataAccess P_2, bool P_3, string? configPath = null)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return false;
		}
		CancellationTokenSource value = null;
		object gkWyADYjAuZ = GkWyADYjAuZ;
		bool result = false;
		bool lockTaken = false;
		bool result2;
		try
		{
			Monitor.Enter(gkWyADYjAuZ, ref lockTaken);
			SharedDataAcceptance sharedDataAcceptance = DYryAMEG4GR(P_0, P_1);
			if ((object)sharedDataAcceptance == null)
			{
				result2 = false;
				goto IL_0120;
			}
			SharedDataAcceptance sharedDataAcceptance2 = P_2 switch
			{
				SharedDataAccess.QueryUpload => sharedDataAcceptance with
				{
					ShareQueryData = P_3
				}, 
				SharedDataAccess.ReplayUpload => sharedDataAcceptance with
				{
					UploadReplays = P_3
				}, 
				_ => throw new ArgumentOutOfRangeException("access"), 
			};
			if (P_3 && sharedDataAcceptance2 == sharedDataAcceptance)
			{
				result2 = true;
				goto IL_0120;
			}
			if (!P_3)
			{
				XgHyAJHUySP.Remove((P_1, P_2), out value);
			}
			result = HcNyAOLcG5v(P_0, P_1, sharedDataAcceptance2, P_3, configPath);
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(gkWyADYjAuZ);
			}
		}
		value?.Cancel();
		return result;
		IL_0120:
		return result2;
	}

	public static bool kEnyALcUOR8(AppConfig P_0, uint P_1, string? configPath = null)
	{
		if (P_1 == 0)
		{
			return false;
		}
		bool result;
		lock (GkWyADYjAuZ)
		{
			result = HcNyAOLcG5v(P_0, P_1, null, P_3: false, configPath);
		}
		GJkyA88khv3(P_1);
		return result;
	}

	public static void GJkyA88khv3(uint P_0)
	{
		List<CancellationTokenSource> list = new List<CancellationTokenSource>();
		lock (GkWyADYjAuZ)
		{
			SharedDataAccess[] values = Enum.GetValues<SharedDataAccess>();
			SharedDataAccess[] array = values;
			foreach (SharedDataAccess item in array)
			{
				if (XgHyAJHUySP.Remove((P_0, item), out var value))
				{
					list.Add(value);
				}
			}
		}
		foreach (CancellationTokenSource item2 in list)
		{
			item2.Cancel();
		}
	}

	private static bool HcNyAOLcG5v(AppConfig config, uint P_1, SharedDataAcceptance? P_2, bool P_3, string? P_4 = null)
	{
		Dictionary<uint, SharedDataAcceptance> sharedDataAcceptances = config.SharedDataAcceptances;
		HashSet<uint> sharedDataDefaultsHandled = config.SharedDataDefaultsHandled;
		Dictionary<uint, SharedDataAcceptance> dictionary = ((sharedDataAcceptances == null) ? new Dictionary<uint, SharedDataAcceptance>() : new Dictionary<uint, SharedDataAcceptance>(sharedDataAcceptances));
		Dictionary<uint, SharedDataAcceptance> dictionary2 = dictionary;
		if ((object)P_2 == null)
		{
			dictionary2.Remove(P_1);
		}
		else
		{
			dictionary2[P_1] = P_2;
		}
		config.SharedDataAcceptances = dictionary2;
		config.SharedDataDefaultsHandled = new HashSet<uint>(sharedDataDefaultsHandled ?? new HashSet<uint>()) { P_1 };
		if (config.TrySave(P_4 ?? AppConfig.FilePath))
		{
			return true;
		}
		if (P_3)
		{
			config.SharedDataAcceptances = sharedDataAcceptances ?? new Dictionary<uint, SharedDataAcceptance>();
			config.SharedDataDefaultsHandled = sharedDataDefaultsHandled ?? new HashSet<uint>();
		}
		return false;
	}

	static SharedDataConsentManager()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		GkWyADYjAuZ = new object();
		XgHyAJHUySP = new Dictionary<(uint, SharedDataAccess), CancellationTokenSource>();
	}
}
