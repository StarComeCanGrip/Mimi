using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Behavior;

public static class RecordPolicy
{
	public enum PvpKind
	{
		Unknown,
		Ladder,
		Element,
		Free
	}

	public static bool IsPlayer(byte combatType, uint rival)
	{
		if (!RecoveryPolicy.IsWildBattle(combatType, rival))
		{
			return rival >= 10000000;
		}
		return false;
	}

	public static PvpKind PvpKindOf(byte combatType)
	{
		if (combatType == 17)
		{
			return PvpKind.Ladder;
		}
		return PvpKind.Unknown;
	}

	public static bool IsWildRecording(byte combatType, uint rival)
	{
		bool flag = !IsPlayer(combatType, rival);
		if (flag)
		{
			flag = (uint)(combatType - 1) <= 1u || RecoveryPolicy.IsWildBattle(combatType, rival);
		}
		return flag;
	}

	public static bool ShouldRecord(byte combatType, uint rival, bool ladder, bool element, bool free, bool wild = false)
	{
		if (IsPlayer(combatType, rival))
		{
			return PvpKindOf(combatType) switch
			{
				PvpKind.Ladder => ladder, 
				PvpKind.Free => free, 
				PvpKind.Element => element, 
				_ => ladder || element || free, 
			};
		}
		if (wild)
		{
			return IsWildRecording(combatType, rival);
		}
		return false;
	}

	public static bool KeepRecording(IEnumerable<string> lines)
	{
		using (IEnumerator<string> enumerator = lines.Take(80).GetEnumerator())
		{
			byte[] body = null;
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (!current.Contains("0x0B0001", StringComparison.Ordinal))
				{
					continue;
				}
				try
				{
					using JsonDocument jsonDocument = JsonDocument.Parse(current);
					JsonElement rootElement = jsonDocument.RootElement;
					if (rootElement.GetProperty("dir").GetString() != "r")
					{
						continue;
					}
					body = Convert.FromHexString(rootElement.GetProperty("hex").GetString() ?? "");
					goto IL_0043;
				}
				catch
				{
				}
				continue;
				IL_0043:
				bool result;
				try
				{
					StartResponse startResponse = CombatCodec.DecodeStartResponse(body);
					result = startResponse.Code.Code == 0 && !startResponse.IsEmptySuccess && (IsPlayer(startResponse.CombatType, startResponse.RivalInfo.Id) || IsWildRecording(startResponse.CombatType, startResponse.RivalInfo.Id));
				}
				catch
				{
					result = true;
				}
				return result;
			}
		}
		return false;
	}

	public static int Prune(string root, DateTime now)
	{
		int num = 3;
		int num2 = 0;
		List<string>.Enumerator enumerator = default(List<string>.Enumerator);
		while (true)
		{
			int num3 = num;
			while (true)
			{
				switch (num3)
				{
				case 3:
					num2 = 0;
					goto case 2;
				case 1:
					try
					{
						while (enumerator.MoveNext())
						{
							string current2 = enumerator.Current;
							try
							{
								if (!Directory.EnumerateFileSystemEntries(current2).Any())
								{
									Directory.Delete(current2);
								}
							}
							catch
							{
							}
						}
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					break;
				case 2:
					if (!Directory.Exists(root))
					{
						goto IL_01c3;
					}
					goto default;
				default:
					if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) == 0)
					{
						goto end_IL_01d1;
					}
					goto IL_01c3;
				case 11:
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							try
							{
								if (!(now - File.GetLastWriteTime(current) < TimeSpan.FromMinutes(3.0)))
								{
									bool flag;
									using (StreamReader p_ = new StreamReader(current))
									{
										flag = aJxHBq3A0QX(p_);
									}
									if (!flag)
									{
										File.Delete(current);
										num2++;
									}
								}
							}
							catch
							{
							}
						}
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					enumerator = Directory.EnumerateDirectories(root, "*", new EnumerationOptions
					{
						AttributesToSkip = FileAttributes.ReparsePoint
					}).ToList().GetEnumerator();
					goto case 1;
				case 4:
					break;
				case 992:
					continue;
					IL_01c3:
					return 0;
				}
				return num2;
				end_IL_01d1:
				break;
			}
			EnumerationOptions enumerationOptions = new EnumerationOptions
			{
				RecurseSubdirectories = true,
				AttributesToSkip = FileAttributes.ReparsePoint
			};
			enumerator = Directory.EnumerateFiles(root, "*.jsonl", enumerationOptions).ToList().GetEnumerator();
			num = 11;
		}
	}

	internal static bool aJxHBq3A0QX(StreamReader P_0)
	{
		return KeepRecording(LYiHBv0DJWO(P_0));
	}

	private static IEnumerable<string> LYiHBv0DJWO(StreamReader P_0)
	{
		int num2 = 0;
		string text = default(string);
		while (true)
		{
			int num3 = num2;
			int num4;
			if (num3 == 0 || num3 == 1)
			{
				string text2;
				text = (text2 = P_0.ReadLine());
				num4 = ((text2 == null) ? 1 : 0);
			}
			else
			{
				num4 = 1;
			}
			if (num4 != 0)
			{
				break;
			}
			yield return text;
			text = null;
		}
	}

	static RecordPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
