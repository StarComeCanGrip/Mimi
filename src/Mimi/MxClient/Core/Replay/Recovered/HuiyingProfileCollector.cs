using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;
using MxClient.Core;
using MxClient.Core.Combat;

using Mimi.Huiying;
using MxClient.Core.Net.Recovered;

namespace MxClient.Core.Replay.Recovered;

internal sealed class HuiyingProfileCollector
{
	[CompilerGenerated]
	private sealed class CallbackScope20_0
	{
		public CombatCatalog e8l0ZY5pUXd;

		public CallbackScope20_0()
		{
		}

		static CallbackScope20_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		public uint sNV0ZiN4rQJ;

		public CallbackScope21_0()
		{
		}

		static CallbackScope21_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope26_0
	{
		public HashSet<(uint, uint)> C1i0Z7aJNey;

		public CallbackScope26_0()
		{
		}

		static CallbackScope26_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly object ygTyph1AsKm;

	private uint RT0ypXcuGie;

	private ArchiveProfile HDcypRhWXUr;

	private uint XuSypQtuGoi;

	private long wmQypNUhdsW;

	private readonly HashSet<uint> IVXyp2K3ZNk;

	private bool cxAyp9CGLEF;

	private bool KEMypkuxn2r;

	private bool o6gyppBEUKA;

	private int cZJyps1lt0y;

	private int fVnypTaVnwQ;

	private int UJ3ypAUu1I7;

	private long EHCyp1pGAGI;

	private ArchivePet[]? kBAypfu57HR;

	private readonly List<ArchivePet> u6pypz8reZf;

	private readonly Dictionary<string, ArchiveSnapshot> rmfysbHSQMg;

	internal void Whsyp3cqMBt(uint P_0)
	{
		lock (ygTyph1AsKm)
		{
			RT0ypXcuGie = P_0;
			HDcypRhWXUr = new ArchiveProfile();
			XuSypQtuGoi = 0u;
			wmQypNUhdsW = 0L;
			IVXyp2K3ZNk.Clear();
			QlhypBjbcQV();
			rmfysbHSQMg.Clear();
		}
	}

	internal void LUQypVNioVx(uint P_0, uint P_1, byte[] P_2, uint P_3 = 0u)
	{
		switch (P_1)
		{
		case 720999u:
			if (P_2.Length != 4)
			{
				break;
			}
			if (BinaryPrimitives.ReadUInt32BigEndian(P_2) != 0)
			{
				break;
			}
			lock (ygTyph1AsKm)
			{
				if (P_0 == 0)
				{
					break;
				}
				if (P_0 != RT0ypXcuGie)
				{
					break;
				}
				if (!cxAyp9CGLEF)
				{
					if (!KEMypkuxn2r)
					{
						QlhypBjbcQV();
						cxAyp9CGLEF = true;
						cZJyps1lt0y = 1;
						fVnypTaVnwQ = 1;
						break;
					}
				}
				cZJyps1lt0y++;
				fVnypTaVnwQ++;
				HuMypj2yZPK();
				break;
			}
		case 722481u:
			lock (ygTyph1AsKm)
			{
				if (P_0 != 0 && P_0 == RT0ypXcuGie)
				{
					XuSypQtuGoi = 0u;
					wmQypNUhdsW = 0L;
					if (P_3 != 0 && IVXyp2K3ZNk.Add(P_3) && GameDirectoryClient.ReadRankQueryTarget(P_2) == P_0)
					{
						XuSypQtuGoi = P_3;
						wmQypNUhdsW = Environment.TickCount64 + 20000;
					}
				}
				break;
			}
		}
	}

	internal bool pIHypln1WtY(uint P_0, out long P_1)
	{
		bool result;
		lock (ygTyph1AsKm)
		{
			P_1 = 0L;
			if (P_0 != 0 && P_0 == RT0ypXcuGie && !cxAyp9CGLEF && !KEMypkuxn2r && !o6gyppBEUKA)
			{
				QlhypBjbcQV();
				cxAyp9CGLEF = true;
				cZJyps1lt0y = (fVnypTaVnwQ = 1);
				P_1 = EHCyp1pGAGI;
				result = true;
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	internal void i9AypINnZVt(uint P_0, long P_1, ArchiveSnapshot? P_2)
	{
		lock (ygTyph1AsKm)
		{
			if (P_1 == 0L || P_1 != EHCyp1pGAGI || P_0 != RT0ypXcuGie)
			{
				return;
			}
			if ((object)rmfysbHSQMg.GetValueOrDefault("warehouse") == P_2)
			{
				if (cxAyp9CGLEF || KEMypkuxn2r)
				{
					HuMypj2yZPK();
					O13ypZ2ZaEb();
				}
			}
			else
			{
			}
		}
	}

	internal void qErypWUiIvf(uint P_0, uint P_1, byte[] P_2, CombatCatalog? catalog, bool P_4 = false, uint P_5 = 0u)
	{
		int num = 1;
		while (true)
		{
			CallbackScope20_0 CS_0024_003C_003E8__locals6 = new CallbackScope20_0();
			num = 9;
			while (true)
			{
				IL_03ed:
				CS_0024_003C_003E8__locals6.e8l0ZY5pUXd = catalog;
				object obj = ygTyph1AsKm;
				while (true)
				{
					bool lockTaken = false;
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 990:
							break;
						case 0:
							goto end_IL_000a;
						case 2:
							try
							{
								Monitor.Enter(obj, ref lockTaken);
								int num2 = 2;
								while (P_0 != 0)
								{
									while (true)
									{
										IL_0073:
										if (P_0 != RT0ypXcuGie)
										{
											return;
										}
										num2 = 3;
										while (true)
										{
											switch (num2)
											{
											case 991:
												continue;
											case 2:
												goto end_IL_004e;
											case 1:
												goto IL_0073;
											case 0:
												return;
											}
											try
											{
												yS6ypqBJIJs(P_0, P_1, P_5, P_2);
												if (P_1 == 722458 || (P_1 == 720916 && P_2.Length > 9) || (P_1 == 720908 && !P_4))
												{
													List<TeamPet> list = TeamSnapshotCodec.Parse(P_2);
													if (list.Count == 0 && !TeamSnapshotCodec.IsEmptySnapshot(P_2))
													{
														return;
													}
													ArchivePet[] pets = list.Select((TeamPet pet) => new ArchivePet((uint)pet.Species, Name(CS_0024_003C_003E8__locals6.e8l0ZY5pUXd, (uint)pet.Species), pet.Level, pet.Slot, (pet.CatchTime == 0) ? ((uint?)null) : new uint?(pet.CatchTime), pet.BagHp, pet.BagMaxHp, pet.Skills.Select((TeamSkill skill) => new ArchiveSkill(skill.Id, CS_0024_003C_003E8__locals6.e8l0ZY5pUXd?.Skill(skill.Id)?.Name ?? $"#{skill.Id}", skill.Pp)).ToArray())).ToArray();
													rmfysbHSQMg["bag"] = Snapshot(P_0, "bag", pets, "游戏背包快照 0x0B061A");
													return;
												}
												if (P_1 == 720929)
												{
													byte[] array = aLoypwLe3Hd(P_2, P_0);
													if (array != null)
													{
														ArchiveDexEntry[] array2 = array.Select((byte state, int index) => new ArchiveDexEntry((uint)(index + 1), Name(CS_0024_003C_003E8__locals6.e8l0ZY5pUXd, (uint)(index + 1)), state)).ToArray();
														rmfysbHSQMg["pokedex"] = new ArchiveSnapshot(P_0, "pokedex", DateTimeOffset.UtcNow, Complete: true, "官方图鉴返回的编号范围", Array.Empty<ArchivePet>(), (from entry in array2
															where entry.State != 0
															select entry.Species).ToArray(), null, 1, array2);
													}
													return;
												}
												if (!cxAyp9CGLEF)
												{
													if (!KEMypkuxn2r)
													{
														goto IL_00b3;
													}
												}
												if (P_1 == 720999)
												{
													Y1TypvrTY9t(P_0, P_2, CS_0024_003C_003E8__locals6.e8l0ZY5pUXd);
													return;
												}
												goto IL_00b3;
												IL_00b3:
												if ((!cxAyp9CGLEF && !KEMypkuxn2r) || P_1 != 722194)
												{
													return;
												}
												(ArchivePet[], bool)? tuple = aMxypCXyMYf(P_2, CS_0024_003C_003E8__locals6.e8l0ZY5pUXd);
												if (!tuple.HasValue)
												{
													HuMypj2yZPK();
													return;
												}
												if (tuple.Value.Item2)
												{
													UJ3ypAUu1I7++;
												}
												if (UJ3ypAUu1I7 > fVnypTaVnwQ)
												{
													o6gyppBEUKA = true;
													HuMypj2yZPK();
												}
												if (KEMypkuxn2r)
												{
													O13ypZ2ZaEb();
												}
												else if (u6pypz8reZf.Count + tuple.Value.Item1.Length > 10000)
												{
													HuMypj2yZPK();
													O13ypZ2ZaEb();
												}
												else
												{
													u6pypz8reZf.AddRange(tuple.Value.Item1);
													FG6ypU8T3wf(P_0);
												}
												return;
											}
											catch (CombatDecodeException)
											{
												bool flag;
												if (P_1 == 720999 || P_1 == 722194)
												{
													flag = true;
												}
												else
												{
													flag = false;
												}
												if (flag)
												{
													HuMypj2yZPK();
												}
												return;
											}
											end_IL_004e:
											break;
										}
										break;
									}
								}
								return;
							}
							finally
							{
								if (lockTaken)
								{
									Monitor.Exit(obj);
								}
							}
						default:
							goto end_IL_003b;
						case 9:
							goto IL_03ed;
						}
						continue;
						end_IL_000a:
						break;
					}
					continue;
					end_IL_003b:
					break;
				}
				break;
			}
		}
	}

	private void yS6ypqBJIJs(uint P_0, uint P_1, uint P_2, byte[] P_3)
	{
		CallbackScope21_0 CS_0024_003C_003E8__locals5 = new CallbackScope21_0();
		CS_0024_003C_003E8__locals5.sNV0ZiN4rQJ = P_0;
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		QueryStar? maxStar = default(QueryStar?);
		QueryRank valueOrDefault = default(QueryRank);
		QueryStar valueOrDefault2 = default(QueryStar);
		bool flag = default(bool);
		LadderProfile? ladderProfile = default(LadderProfile?);
		LadderProfile valueOrDefault3 = default(LadderProfile);
		int rankLevel = default(int);
		QueryRank? queryRank = default(QueryRank?);
		while (true)
		{
			PlayerProfile playerProfile = null;
			while (true)
			{
				if (P_1 != 196611 || P_3.Length < 10 || BinaryPrimitives.ReadUInt32BigEndian(P_3) != 0 || BinaryPrimitives.ReadUInt16BigEndian(P_3.AsSpan(4)) != 0)
				{
					goto IL_0483;
				}
				goto IL_0219;
				IL_0187:
				if (!maxStar.HasValue)
				{
					HDcypRhWXUr = HDcypRhWXUr with
					{
						ElementBest = new ArchiveElementBest(0, 0, 0, utcNow, "本人资料卡 0x0B0631", valueOrDefault.WinNums, valueOrDefault.FightTimes, HasRank: false)
					};
				}
				goto IL_0531;
				IL_0175:
				maxStar = valueOrDefault.MaxStar;
				goto IL_0159;
				IL_0159:
				if (maxStar.HasValue)
				{
					valueOrDefault2 = maxStar.GetValueOrDefault();
					goto IL_0253;
				}
				goto IL_0388;
				IL_0483:
				int num;
				while (true)
				{
					IL_0483_2:
					if (P_1 == 196621)
					{
						while (P_3.Length == 181)
						{
							while (true)
							{
								IL_01e6:
								playerProfile = PlayerMarkCodec.DecodeRoleData(P_3);
								num = 27;
								while (true)
								{
									switch (num)
									{
									case 1031:
										break;
									case 7:
										goto end_IL_0007;
									case 43:
										goto IL_00e5;
									case 9:
										goto IL_00f5;
									case 19:
										goto IL_0159;
									case 32:
										goto IL_016a;
									default:
										goto IL_0175;
									case 36:
										goto end_IL_00d8;
									case 40:
										goto IL_0187;
									case 2:
										goto IL_01e6;
									case 14:
										return;
									case 25:
										goto IL_0219;
									case 28:
										goto IL_0242;
									case 29:
										goto IL_0246;
									case 10:
										goto IL_0253;
									case 35:
										goto IL_0264;
									case 18:
										goto IL_0274;
									case 6:
										goto IL_02c2;
									case 41:
										goto IL_02d0;
									case 16:
										goto IL_02de;
									case 42:
										goto IL_02f3;
									case 1:
										goto IL_02fe;
									case 11:
									case 23:
										goto IL_0319;
									case 34:
										goto IL_0324;
									case 20:
										goto IL_033d;
									case 33:
										goto IL_034f;
									case 51:
										goto IL_0365;
									case 30:
										goto IL_0461;
									case 4:
										goto IL_0476;
									case 26:
										goto IL_0483_2;
									case 12:
										goto IL_049e;
									case 8:
										goto IL_04bf;
									case 27:
									case 31:
										goto IL_052a;
									case 13:
									case 15:
									case 37:
										goto IL_0531;
									case 0:
										goto end_IL_0274;
									case 38:
										goto IL_0545;
									case 21:
										goto IL_0555;
									case 24:
										goto IL_0563;
									case 39:
										goto IL_05d2;
									case 22:
										goto IL_05f8;
									}
									continue;
									end_IL_0007:
									break;
								}
								break;
							}
							goto end_IL_0483;
							end_IL_0274:
							break;
							IL_0274:;
						}
					}
					if (P_1 == 196629)
					{
						playerProfile = PlayerMarkCodec.DecodeUserDetail(P_3);
					}
					goto IL_052a;
					end_IL_0483:
					break;
				}
				continue;
				IL_0219:
				if (P_3.Length != 10 + 181 * BinaryPrimitives.ReadUInt16BigEndian(P_3.AsSpan(8)))
				{
					goto IL_0483;
				}
				goto IL_04bf;
				IL_04bf:
				playerProfile = PlayerMarkCodec.DecodeRoleList(P_3).FirstOrDefault((PlayerProfile item) => item.Uin == CS_0024_003C_003E8__locals5.sNV0ZiN4rQJ);
				goto IL_052a;
				IL_052a:
				flag = false;
				goto IL_016a;
				IL_016a:
				if (playerProfile == null)
				{
					goto IL_0246;
				}
				goto IL_049e;
				IL_049e:
				if (playerProfile.Uin != CS_0024_003C_003E8__locals5.sNV0ZiN4rQJ)
				{
					goto IL_0246;
				}
				goto IL_034f;
				IL_034f:
				if (playerProfile.Level > 1000)
				{
					goto IL_0246;
				}
				num = 20;
				goto IL_033d;
				IL_0319:
				if (flag)
				{
					rmfysbHSQMg["profile"] = new ArchiveSnapshot(CS_0024_003C_003E8__locals5.sNV0ZiN4rQJ, "profile", utcNow, Complete: false, "本人正常读取的资料卡", Array.Empty<ArchivePet>(), Array.Empty<uint>(), null, 1, null, HDcypRhWXUr);
				}
				return;
				IL_033d:
				if (playerProfile.GuardianPetId > 100000)
				{
					goto IL_0246;
				}
				goto IL_02de;
				IL_02de:
				if (playerProfile.GuardianPetLevel > 1000)
				{
					goto IL_0246;
				}
				goto IL_0563;
				IL_0563:
				HDcypRhWXUr = HDcypRhWXUr with
				{
					Identity = new ArchiveIdentity(playerProfile.Nickname, playerProfile.Level, playerProfile.TrainerLevel, playerProfile.TrainerExp, playerProfile.GuardianPetId, playerProfile.GuardianPetLevel, utcNow, $"本人资料 0x{P_1:X6}")
				};
				PlayerRoleDetails details = playerProfile.Details;
				if ((object)details != null)
				{
					HDcypRhWXUr = HDcypRhWXUr with
					{
						Details = new ArchiveRoleDetails(details.BirthTime, details.Stamina, details.Wisdom, details.Charm, details.TitleId, details.TitleLevel, utcNow, "本人完整资料 0x030015")
					};
				}
				goto IL_0242;
				IL_0253:
				if (!valueOrDefault2.IsValid())
				{
					goto IL_0388;
				}
				HDcypRhWXUr = HDcypRhWXUr with
				{
					ElementBest = new ArchiveElementBest(valueOrDefault2.Rank, valueOrDefault2.SmallRank, valueOrDefault2.Star, utcNow, "本人资料卡 0x0B0631", valueOrDefault.WinNums, valueOrDefault.FightTimes)
				};
				goto IL_0531;
				IL_0242:
				flag = true;
				goto IL_0246;
				IL_0246:
				if (P_1 != 722196)
				{
					goto IL_00e5;
				}
				goto IL_0264;
				IL_0264:
				ladderProfile = GameDirectoryClient.lEVyjeXq66i(P_3);
				if (!ladderProfile.HasValue)
				{
					goto IL_00e5;
				}
				goto IL_0555;
				IL_0555:
				valueOrDefault3 = ladderProfile.GetValueOrDefault();
				goto IL_02d0;
				IL_02d0:
				rankLevel = valueOrDefault3.RankLevel;
				goto IL_0476;
				IL_0476:
				if (rankLevel < 0 || rankLevel > 25)
				{
					goto IL_00e5;
				}
				goto IL_05f8;
				IL_0531:
				flag = true;
				goto IL_0319;
				IL_05f8:
				HDcypRhWXUr = HDcypRhWXUr with
				{
					Ladder = ArchiveLadder.Merge(HDcypRhWXUr.Ladder, new ArchiveLadder(valueOrDefault3.RankLevel, utcNow, "本人天梯资料 0x0B0514"))
				};
				goto IL_02f3;
				IL_02f3:
				flag = true;
				num = 43;
				goto IL_00e5;
				IL_00e5:
				if (P_1 != 722481)
				{
					goto IL_0319;
				}
				goto IL_0545;
				IL_0545:
				if (XuSypQtuGoi == 0)
				{
					goto IL_0319;
				}
				goto IL_0461;
				IL_0461:
				if (P_2 != XuSypQtuGoi)
				{
					goto IL_0319;
				}
				num = 51;
				goto IL_0365;
				IL_0388:
				maxStar = valueOrDefault.MaxStar;
				num = 40;
				goto IL_0187;
				IL_0365:
				bool num2 = Environment.TickCount64 <= wmQypNUhdsW;
				XuSypQtuGoi = 0u;
				wmQypNUhdsW = 0L;
				if (!num2)
				{
					goto IL_0319;
				}
				goto IL_0324;
				IL_0324:
				queryRank = GameDirectoryClient.ParseRankReply(CS_0024_003C_003E8__locals5.sNV0ZiN4rQJ, P_3);
				if (queryRank.HasValue)
				{
					goto IL_02c2;
				}
				goto IL_0319;
				IL_02c2:
				valueOrDefault = queryRank.GetValueOrDefault();
				goto IL_05d2;
				IL_05d2:
				rankLevel = valueOrDefault.RankLevel;
				goto IL_02fe;
				IL_02fe:
				if (rankLevel >= 0)
				{
					goto IL_00f5;
				}
				goto IL_0175;
				IL_00f5:
				if (rankLevel <= 25)
				{
					HDcypRhWXUr = HDcypRhWXUr with
					{
						Ladder = ArchiveLadder.Merge(HDcypRhWXUr.Ladder, new ArchiveLadder(valueOrDefault.RankLevel, utcNow, "本人资料卡 0x0B0631", valueOrDefault.WinTimes, utcNow))
					};
				}
				goto IL_0175;
				end_IL_00d8:
				break;
			}
		}
	}

	private void Y1TypvrTY9t(uint P_0, byte[] P_1, CombatCatalog? catalog)
	{
		int num = 3;
		bool flag = default(bool);
		bool flag2 = default(bool);
		bool flag3 = default(bool);
		while (cZJyps1lt0y > 0)
		{
			cZJyps1lt0y--;
			while (true)
			{
				int? num2 = null;
				num = 10;
				while (true)
				{
					switch (num)
					{
					case 991:
						break;
					case 0:
						goto end_IL_0009;
					case 3:
						goto end_IL_003a;
					case 1:
						return;
					default:
						goto end_IL_0046;
					case 10:
						try
						{
							CombatReader combatReader = new CombatReader(P_1);
							while (true)
							{
								IL_01f7:
								if (CombatCodec.ReadReturnCode(combatReader).Code == 0)
								{
									int num3 = 21;
									while (true)
									{
										IL_01e0:
										num2 = combatReader.U16();
										while (true)
										{
											combatReader.U16();
											while (true)
											{
												IL_0281:
												combatReader.U16();
												num3 = 31;
												while (true)
												{
													IL_0244:
													int num4 = combatReader.U16();
													if (num4 <= 10000)
													{
														while (combatReader.Remaining == num4 * 16)
														{
															List<ArchivePet> list = new List<ArchivePet>(num4);
															while (true)
															{
																int num5 = 0;
																while (true)
																{
																	IL_02c5:
																	if (num5 < num4)
																	{
																		uint num6 = combatReader.U32();
																		uint value = combatReader.U32();
																		combatReader.U32();
																		while (true)
																		{
																			IL_015a:
																			int num7 = combatReader.U8();
																			while (true)
																			{
																				IL_01be:
																				combatReader.Skip(3);
																				while (true)
																				{
																					IL_0271:
																					if (num6 > 100000)
																					{
																						num3 = 10;
																						while (true)
																						{
																							switch (num3)
																							{
																							case 1:
																							case 6:
																							case 7:
																								return;
																							case 1020:
																								break;
																							case 11:
																								goto end_IL_0078;
																							case 5:
																								goto IL_0124;
																							case 24:
																								goto IL_0134;
																							case 40:
																								goto IL_013c;
																							case 16:
																								goto IL_015a;
																							case 4:
																								goto end_IL_011c;
																							case 8:
																								goto IL_01be;
																							case 20:
																								goto IL_01ca;
																							case 22:
																								goto end_IL_0171;
																							case 21:
																								goto IL_01e0;
																							case 27:
																								goto IL_01ee;
																							case 30:
																								goto IL_01f7;
																							case 23:
																								goto IL_0212;
																							default:
																								goto IL_0217;
																							case 18:
																							case 28:
																								goto end_IL_0262;
																							case 19:
																								goto IL_0235;
																							case 31:
																								goto IL_0244;
																							case 10:
																								goto IL_0251;
																							case 29:
																								goto IL_0262;
																							case 9:
																								goto IL_0271;
																							case 2:
																								goto IL_0281;
																							case 0:
																								goto end_IL_01f7;
																							case 25:
																								goto IL_02a8;
																							case 15:
																								goto IL_02b5;
																							case 26:
																								goto IL_02c5;
																							case 13:
																								goto IL_02d0;
																							case 17:
																								goto IL_02db;
																							case 32:
																								goto IL_02f6;
																							case 3:
																								goto IL_0301;
																							case 14:
																								goto IL_0316;
																							}
																							continue;
																							end_IL_0078:
																							break;
																						}
																						break;
																					}
																					if (num6 != 0)
																					{
																						goto IL_0134;
																					}
																					goto IL_0251;
																					IL_02d0:
																					flag = false;
																					num3 = 27;
																					goto IL_01ee;
																					IL_0316:
																					if (flag2)
																					{
																						throw new CombatDecodeException("仓库宠物数据无效");
																					}
																					list.Add(new ArchivePet(num6, Name(catalog, num6), num7, 0, value));
																					goto IL_01ca;
																					IL_01ee:
																					flag2 = flag;
																					goto IL_0316;
																					IL_0134:
																					flag3 = false;
																					goto IL_0217;
																					IL_0251:
																					flag3 = true;
																					goto IL_0217;
																					IL_0217:
																					flag2 = flag3;
																					goto IL_0235;
																					IL_0235:
																					if (!flag2)
																					{
																						num3 = 40;
																						goto IL_013c;
																					}
																					goto IL_0316;
																					IL_01ca:
																					num5++;
																					goto IL_02c5;
																					IL_013c:
																					if (num7 < 1)
																					{
																						goto IL_0212;
																					}
																					goto IL_02b5;
																					IL_02b5:
																					if (num7 > 100)
																					{
																						goto IL_0212;
																					}
																					goto IL_02d0;
																					IL_0212:
																					flag = true;
																					goto IL_01ee;
																				}
																				break;
																			}
																			break;
																		}
																		break;
																	}
																	goto IL_02a8;
																	IL_0301:
																	o6gyppBEUKA = true;
																	goto IL_02f6;
																	IL_02f6:
																	HuMypj2yZPK();
																	return;
																	IL_02a8:
																	if (!KEMypkuxn2r)
																	{
																		if (UJ3ypAUu1I7 <= fVnypTaVnwQ)
																		{
																			goto IL_02db;
																		}
																		goto IL_0301;
																	}
																	goto IL_0124;
																	IL_0124:
																	O13ypZ2ZaEb();
																	return;
																	IL_02db:
																	kBAypfu57HR = list.ToArray();
																	FG6ypU8T3wf(P_0);
																	return;
																}
																continue;
																end_IL_011c:
																break;
															}
															goto end_IL_0244;
															end_IL_0262:
															break;
															IL_0262:;
														}
													}
													throw new CombatDecodeException("仓库列表长度不符");
													end_IL_0244:
													break;
												}
												break;
											}
											continue;
											end_IL_0171:
											break;
										}
										break;
									}
								}
								HuMypj2yZPK();
								break;
								end_IL_01f7:
								break;
							}
							O13ypZ2ZaEb();
							return;
						}
						catch (CombatDecodeException)
						{
							if (!num2.HasValue)
							{
								o6gyppBEUKA = true;
							}
							HuMypj2yZPK();
							O13ypZ2ZaEb();
							return;
						}
					}
					continue;
					end_IL_0009:
					break;
				}
				continue;
				end_IL_003a:
				break;
			}
			continue;
			end_IL_0046:
			break;
		}
		o6gyppBEUKA = true;
		HuMypj2yZPK();
	}

	private void QlhypBjbcQV()
	{
		EHCyp1pGAGI++;
		cxAyp9CGLEF = (KEMypkuxn2r = (o6gyppBEUKA = false));
		cZJyps1lt0y = (fVnypTaVnwQ = (UJ3ypAUu1I7 = 0));
		kBAypfu57HR = null;
		u6pypz8reZf.Clear();
	}

	private void HuMypj2yZPK()
	{
		cxAyp9CGLEF = false;
		KEMypkuxn2r = true;
		kBAypfu57HR = null;
		u6pypz8reZf.Clear();
	}

	private void O13ypZ2ZaEb()
	{
		if (!KEMypkuxn2r)
		{
			return;
		}
		if (!o6gyppBEUKA)
		{
			if (cZJyps1lt0y == 0 && UJ3ypAUu1I7 == fVnypTaVnwQ)
			{
				QlhypBjbcQV();
			}
		}
		else
		{
		}
	}

	private void FG6ypU8T3wf(uint P_0)
	{
		CallbackScope26_0 CS_0024_003C_003E8__locals2 = new CallbackScope26_0();
		if (!cxAyp9CGLEF)
		{
			return;
		}
		if (kBAypfu57HR != null && cZJyps1lt0y == 0 && UJ3ypAUu1I7 == fVnypTaVnwQ)
		{
			CS_0024_003C_003E8__locals2.C1i0Z7aJNey = new HashSet<(uint, uint)>();
			ArchivePet[] pets = (from pet in kBAypfu57HR.Concat(u6pypz8reZf)
				where (pet.Instance ?? 0) == 0 || CS_0024_003C_003E8__locals2.C1i0Z7aJNey.Add((pet.Species, pet.Instance.Value))
				select pet).ToArray();
			rmfysbHSQMg["warehouse"] = Snapshot(P_0, "warehouse", pets, "官方普通仓库及扩展仓库列表");
			QlhypBjbcQV();
		}
	}

	internal ArchiveSnapshot[] fEKypmi3xLG(uint P_0)
	{
		lock (ygTyph1AsKm)
		{
			return (P_0 == RT0ypXcuGie) ? rmfysbHSQMg.Values.ToArray() : Array.Empty<ArchiveSnapshot>();
		}
	}

	internal bool lQTypti3YPL(uint P_0)
	{
		bool result = default(bool);
		lock (ygTyph1AsKm)
		{
			while (true)
			{
				IL_0035:
				if (P_0 != 0)
				{
					while (P_0 == RT0ypXcuGie)
					{
						while (!cxAyp9CGLEF)
						{
							if (KEMypkuxn2r)
							{
								int num = 11;
								while (true)
								{
									switch (num)
									{
									case 991:
										break;
									case 0:
										goto end_IL_0010;
									case 1:
										goto IL_003a;
									default:
										goto IL_0050;
									case 11:
										goto end_IL_003a;
									case 3:
										goto end_IL_0035;
									}
									continue;
									end_IL_0010:
									break;
								}
								goto IL_0035;
							}
							result = !o6gyppBEUKA;
							return result;
							end_IL_003a:
							break;
							IL_003a:;
						}
						break;
						IL_0050:;
					}
				}
				result = false;
				return result;
				end_IL_0035:
				break;
			}
		}
		return result;
	}

	private static ArchiveSnapshot Snapshot(uint account, string kind, ArchivePet[] pets, string source)
	{
		return new ArchiveSnapshot(account, kind, DateTimeOffset.UtcNow, Complete: true, source, pets, pets.Select((ArchivePet pet) => pet.Species).Distinct().ToArray());
	}

	internal static byte[]? aLoypwLe3Hd(byte[] P_0, uint P_1)
	{
		try
		{
			CombatReader combatReader = new CombatReader(P_0);
			if (P_1 != 0)
			{
				int i = default(int);
				while (CombatCodec.ReadReturnCode(combatReader).Code == 0 && combatReader.U32() == P_1)
				{
					int num = combatReader.U16();
					if (combatReader.Remaining == (num + 3) / 4)
					{
						while (true)
						{
							IL_009b:
							byte[] array = combatReader.Bytes(combatReader.Remaining);
							while (true)
							{
								IL_00e6:
								byte[] array2 = new byte[num];
								int num2 = 18;
								while (true)
								{
									switch (num2)
									{
									case 998:
										break;
									case 8:
										goto end_IL_000e;
									case 6:
										goto IL_0081;
									case 3:
										return array2;
									case 18:
										i = 0;
										goto case 0;
									case 4:
										goto IL_009b;
									default:
										goto end_IL_0081;
									case 0:
									case 2:
										for (; i < num; i++)
										{
											array2[i] = (byte)((array[i / 4] >> 6 - 2 * (i % 4)) & 3);
										}
										goto case 3;
									case 5:
										goto IL_00e6;
									case 1:
									case 9:
									case 10:
										goto end_IL_0002;
									}
									continue;
									end_IL_000e:
									break;
								}
								break;
							}
							break;
						}
					}
					else
					{
					}
					return null;
					end_IL_0081:
					break;
					IL_0081:;
				}
			}
			return null;
			end_IL_0002:;
		}
		catch (CombatDecodeException)
		{
			return null;
		}
		byte[] result = default(byte[]);
		return result;
	}

	private static (ArchivePet[], bool)? aMxypCXyMYf(byte[] P_0, CombatCatalog? catalog)
	{
		ReadOnlySpan<byte> readOnlySpan = P_0;
		List<ArchivePet> list = new List<ArchivePet>();
		bool item = false;
		HashSet<ulong> hashSet = new HashSet<ulong>();
		while (true)
		{
			if (readOnlySpan.IsEmpty)
			{
				return (list.ToArray(), item);
			}
			if (!LadderMatchRetryPolicy.TryReadProtoField(ref readOnlySpan, out var num2, out var num3, out var readOnlySpan2))
			{
				return null;
			}
			ulong num4 = num2 >> 3;
			if (num4 >= 1 && num4 <= 4 && !hashSet.Add(num4))
			{
				break;
			}
			scoped ReadOnlySpan<byte> readOnlySpan3;
			switch (num4)
			{
			case 5uL:
			{
				if ((num2 & 7) != 2 || list.Count >= 10000)
				{
					return null;
				}
				uint num7 = 0u;
				uint value = 0u;
				uint num8 = 0u;
				HashSet<ulong> hashSet2 = new HashSet<ulong>();
				while (!readOnlySpan2.IsEmpty)
				{
					if (!LadderMatchRetryPolicy.TryReadProtoField(ref readOnlySpan2, out var num9, out var num10, out readOnlySpan3))
					{
						return null;
					}
					ulong num11 = num9 >> 3;
					if ((num11 >= 1 && num11 <= 4) || 1 == 0)
					{
						if ((num9 & 7) != 0L || num10 > uint.MaxValue || !hashSet2.Add(num11))
						{
							return null;
						}
						if (num11 == 1)
						{
							num7 = (uint)num10;
						}
						if (num11 == 2)
						{
							value = (uint)num10;
						}
						if (num11 == 4)
						{
							num8 = (uint)num10;
						}
					}
				}
				int num12 = (int)((num8 >> 14) & 0xFF);
				bool flag = ((num7 > 100000 || num7 == 0) ? true : false);
				bool flag2 = flag;
				if (!flag2)
				{
					bool flag3 = ((num12 < 1 || num12 > 100) ? true : false);
					flag2 = flag3;
				}
				if (flag2)
				{
					return null;
				}
				list.Add(new ArchivePet(num7, Name(catalog, num7), num12, 0, value));
				break;
			}
			case 4uL:
				if ((num2 & 7) != 0L || num3 > 1)
				{
					return null;
				}
				item = num3 == 1;
				break;
			case 1uL:
				if ((num2 & 7) == 2)
				{
					while (!readOnlySpan2.IsEmpty)
					{
						if (!LadderMatchRetryPolicy.TryReadProtoField(ref readOnlySpan2, out var num5, out var num6, out readOnlySpan3))
						{
							return null;
						}
						if (num5 == 8 && num6 != 0L)
						{
							return null;
						}
					}
					break;
				}
				return null;
			}
		}
		return null;
	}

	private static string Name(CombatCatalog? catalog, uint species)
	{
		object obj;
		if (catalog == null)
		{
			obj = null;
		}
		else
		{
			obj = catalog.Spirit(species)?.Name;
		}
		if (obj == null)
		{
			obj = $"#{species}";
		}
		return (string)obj;
	}

	public HuiyingProfileCollector()
	{
		ygTyph1AsKm = new object();
		HDcypRhWXUr = new ArchiveProfile();
		IVXyp2K3ZNk = new HashSet<uint>();
		u6pypz8reZf = new List<ArchivePet>();
		rmfysbHSQMg = new Dictionary<string, ArchiveSnapshot>();
	}

	static HuiyingProfileCollector()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
