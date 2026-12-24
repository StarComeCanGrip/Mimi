using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using Mimi.Deobfuscation;

using Mimi.Huiying;


namespace MxClient.Core.Replay.Recovered;

internal static class LocalHuiyingArchiveStore
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public string nA70ZMOO90h;

		public uint lG80ZSStHhV;

		public CallbackScope2_0()
		{
		}

		static CallbackScope2_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly JsonSerializerOptions pMUypFPZyAa;

	private static readonly string[] qS9yp7pPTKj;

	internal static ArchiveSnapshot[] aatypY7eL2O(string P_0, uint P_1)
	{
		CallbackScope2_0 CS_0024_003C_003E8__locals4 = new CallbackScope2_0();
		CS_0024_003C_003E8__locals4.nA70ZMOO90h = P_0;
		CS_0024_003C_003E8__locals4.lG80ZSStHhV = P_1;
		return (from kind in qS9yp7pPTKj
			select EUeyp4a0N8Z(CS_0024_003C_003E8__locals4.nA70ZMOO90h, kind, CS_0024_003C_003E8__locals4.lG80ZSStHhV) into snapshot
			where (object)snapshot != null
			select snapshot).Cast<ArchiveSnapshot>().ToArray();
	}

	private static ArchiveSnapshot? EUeyp4a0N8Z(string P_0, string P_1, uint P_2)
	{
		string text = Path.Combine(P_0, P_1 + ".json");
		if (!File.Exists(text))
		{
			return null;
		}
		FileInfo fileInfo = new FileInfo(text);
		if (fileInfo.Length > 4194304 || (fileInfo.Attributes & FileAttributes.ReparsePoint) != FileAttributes.None)
		{
			throw new IOException("本机回影资料大小或路径异常，请保留文件并检查。");
		}
		ArchiveSnapshot archiveSnapshot = JsonSerializer.Deserialize<ArchiveSnapshot>(File.ReadAllBytes(text), pMUypFPZyAa);
		if ((object)archiveSnapshot == null || archiveSnapshot.Account != P_2 || archiveSnapshot.SchemaVersion != 1 || archiveSnapshot.Kind != P_1 || (object)archiveSnapshot.Battle != null || archiveSnapshot.Pets == null || archiveSnapshot.Species == null || archiveSnapshot.ObservedAt.Year < 2000 || archiveSnapshot.Pets.Length > 10000 || archiveSnapshot.Species.Length > 65535)
		{
			throw new IOException("本机回影资料与当前账号不匹配或格式无效。");
		}
		return archiveSnapshot with
		{
			CloudExpiresAt = null
		};
	}

	internal static ArchiveSnapshot[] AUUypeMhCs4(IEnumerable<ArchiveSnapshot> P_0, IEnumerable<ArchiveSnapshot> P_1)
	{
		Dictionary<string, ArchiveSnapshot> dictionary = new Dictionary<string, ArchiveSnapshot>();
		foreach (ArchiveSnapshot item in P_0.Concat(P_1))
		{
			if (!qS9yp7pPTKj.Contains(item.Kind))
			{
				continue;
			}
			if (!dictionary.TryGetValue(item.Kind, out var value))
			{
				dictionary[item.Kind] = item;
				continue;
			}
			if (value.Account != item.Account)
			{
				throw new IOException("不能合并不同账号的回影资料。");
			}
			if (item.Kind != "profile")
			{
				if (item.ObservedAt >= value.ObservedAt)
				{
					dictionary[item.Kind] = item;
				}
				continue;
			}
			ArchiveProfile profile = item.Profile;
			ArchiveProfile profile2 = value.Profile;
			ArchiveIdentity archiveIdentity = profile?.Identity;
			ArchiveIdentity identity = (((object)archiveIdentity != null && ((object)profile2?.Identity == null || archiveIdentity.ObservedAt >= profile2.Identity.ObservedAt)) ? archiveIdentity : profile2?.Identity);
			ArchiveLadder? ladder = ArchiveLadder.Merge(profile2?.Ladder, profile?.Ladder);
			ArchiveElementBest? elementBest = ArchiveElementBest.Merge(profile2?.ElementBest, profile?.ElementBest);
			ArchiveRoleDetails archiveRoleDetails = profile?.Details;
			ArchiveProfile archiveProfile = new ArchiveProfile(identity, ladder, elementBest, ((object)archiveRoleDetails != null && ((object)profile2?.Details == null || archiveRoleDetails.ObservedAt >= profile2.Details.ObservedAt)) ? archiveRoleDetails : profile2?.Details);
			DateTimeOffset? dateTimeOffset = new DateTimeOffset?[4]
			{
				archiveProfile.Identity?.ObservedAt,
				archiveProfile.Ladder?.ObservedAt,
				archiveProfile.ElementBest?.ObservedAt,
				archiveProfile.Details?.ObservedAt
			}.Where((DateTimeOffset? time) => time.HasValue).Max();
			string kind = item.Kind;
			ArchiveSnapshot obj = ((item.ObservedAt >= value.ObservedAt) ? item : value);
			dictionary[kind] = obj with
			{
				Profile = archiveProfile,
				ObservedAt = (dateTimeOffset ?? value.ObservedAt)
			};
		}
		return dictionary.Values.ToArray();
	}

	internal static void P2GypiDifVO(string P_0, uint P_1, IEnumerable<ArchiveSnapshot> P_2)
	{
		string name = "TianjiHuiyingCache-" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Path.GetFullPath(P_0)))).Substring(0, 24);
		using Mutex mutex = new Mutex(initiallyOwned: false, name);
		bool flag;
		try
		{
			flag = mutex.WaitOne(TimeSpan.FromSeconds(5.0));
		}
		catch (AbandonedMutexException)
		{
			flag = true;
		}
		if (!flag)
		{
			throw new IOException("本机回影备份正被另一个窗口使用，请稍后再试。");
		}
		try
		{
			Directory.CreateDirectory(P_0);
			using IEnumerator<ArchiveSnapshot> enumerator = P_2.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ArchiveSnapshot current = enumerator.Current;
				if (current.Account == P_1)
				{
					if (qS9yp7pPTKj.Contains(current.Kind) && current.SchemaVersion == 1 && (object)current.Battle == null)
					{
						ArchiveSnapshot archiveSnapshot = EUeyp4a0N8Z(P_0, current.Kind, P_1);
						IEnumerable<ArchiveSnapshot> enumerable2;
						if ((object)archiveSnapshot != null)
						{
							IEnumerable<ArchiveSnapshot> enumerable = new SingleItemListAdapter<ArchiveSnapshot>(archiveSnapshot);
							enumerable2 = enumerable;
						}
						else
						{
							IEnumerable<ArchiveSnapshot> enumerable = Array.Empty<ArchiveSnapshot>();
							enumerable2 = enumerable;
						}
						byte[] array = JsonSerializer.SerializeToUtf8Bytes(AUUypeMhCs4(enumerable2, new SingleItemListAdapter<ArchiveSnapshot>(current)).Single()with
						{
							CloudExpiresAt = null
						}, pMUypFPZyAa);
						if (array.Length > 4194304)
						{
							throw new IOException("本机回影单份资料超过4MiB，未覆盖原备份。");
						}
						string text = Path.Combine(P_0, current.Kind + ".json");
						string text2 = text + "." + Guid.NewGuid().ToString("N") + ".tmp";
						try
						{
							File.WriteAllBytes(text2, array);
							File.Move(text2, text, overwrite: true);
						}
						finally
						{
							if (File.Exists(text2))
							{
								File.Delete(text2);
							}
						}
						continue;
					}
				}
				throw new IOException("本机回影备份账号或类型无效。");
			}
		}
		finally
		{
			mutex.ReleaseMutex();
		}
	}

	static LocalHuiyingArchiveStore()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		pMUypFPZyAa = new JsonSerializerOptions(JsonSerializerDefaults.Web);
		qS9yp7pPTKj = new string[4] { "bag", "warehouse", "pokedex", "profile" };
	}
}
