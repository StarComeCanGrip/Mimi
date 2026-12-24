using System;
using System.Collections.Generic;
using Mimi.Security.Deobfuscation;

namespace Mimi.Security.Licensing;

public static class OfflinePolicy
{

	public static LicenseDecision Evaluate(LicenseCacheLoad load, string expectedDevice, long nowUnix, ClockObservation? clock, string? publicKeyB64, string? issuer = null, string? expectedKeyId = null)
	{
		int num = 8;
		while (true)
		{
			List<string> list = new List<string>();
			while (true)
			{
				IL_03cf:
				if ((object)clock == null)
				{
					goto IL_00ed;
				}
				long num2 = clock.EffectiveNowUnix;
				goto IL_0421;
				IL_022c:
				long num3;
				return mCmGrJeh1p(LicenseStatus.NoCache, "NO_CACHE", true, num3, list, "本机还没有服务端授权，请先激活");
				IL_0421:
				num3 = num2;
				switch (load.Status)
				{
				case CacheStatus.Missing:
					break;
				case CacheStatus.Unavailable:
					return mCmGrJeh1p(LicenseStatus.Unavailable, "PROTECTOR_UNAVAILABLE", false, num3, list, load.Detail);
				case CacheStatus.NotProtected:
					return mCmGrJeh1p(LicenseStatus.NeedsOnline, "CACHE_UPGRADE_REQUIRED", true, num3, list, load.Detail);
				case CacheStatus.Tampered:
				case CacheStatus.Corrupt:
					return mCmGrJeh1p(LicenseStatus.CacheTampered, "CACHE_TAMPERED", true, num3, list, "授权缓存校验失败：" + load.Detail);
				case CacheStatus.DeviceMismatch:
					return mCmGrJeh1p(LicenseStatus.DeviceMismatch, "DEVICE_MISMATCH", true, num3, list, "授权缓存来自其它设备，必须重新激活");
				default:
					goto IL_029e;
				case CacheStatus.Ok:
					goto IL_02b3;
				}
				goto IL_022c;
				IL_02b3:
				LicenseCacheRecord record = load.Record;
				if (record.Revoked)
				{
					return mCmGrJeh1p(LicenseStatus.Revoked, string.IsNullOrWhiteSpace(record.LastReason) ? "REVOKED" : record.LastReason, false, num3, list, "服务端已判定授权失效，且离线不解封");
				}
				while (true)
				{
					IL_0450:
					if (publicKeyB64 == null)
					{
						return mCmGrJeh1p(LicenseStatus.NeedsOnline, "NO_PUBKEY", true, num3, list, "没有内置授权公钥，无法离线验签");
					}
					while (true)
					{
						IL_0308:
						TokenVerdict tokenVerdict = TokenVerifier.Verify(record.Token, publicKeyB64, new TokenVerifyOptions(issuer, expectedKeyId), nowUnix);
						while (true)
						{
							IL_0376:
							TokenStatus status = tokenVerdict.Status;
							while (true)
							{
								IL_020f:
								bool flag;
								if ((uint)(status - 3) <= 3u || status == TokenStatus.MalformedClaims)
								{
									flag = true;
									num = 4;
								}
								else
								{
									flag = false;
								}
								while (true)
								{
									IL_01d6:
									TokenClaims claims;
									if (!flag)
									{
										claims = tokenVerdict.Claims;
										if (string.Equals(claims.Device, expectedDevice, StringComparison.Ordinal))
										{
											int daysLeft = DaysLeft(Math.Min(claims.LicenseExpiresAt, record.LicenseExpiresAt), num3);
											while (true)
											{
												IL_009a:
												if (claims.LicenseExpiresAt > num3)
												{
													while (record.LicenseExpiresAt > num3)
													{
														while (true)
														{
															IL_018f:
															if ((object)clock != null)
															{
																if (clock.Verdict == ClockVerdict.Rollback)
																{
																	goto IL_02bc;
																}
																if (clock.Verdict == ClockVerdict.StateReset)
																{
																	num = 21;
																	while (true)
																	{
																		IL_03fe:
																		list.Add("clock=" + clock.Detail);
																		num = 17;
																		while (true)
																		{
																			switch (num)
																			{
																			case 1013:
																				break;
																			case 8:
																				goto end_IL_000c;
																			case 20:
																				goto IL_009a;
																			case 25:
																				goto IL_00ac;
																			case 6:
																				goto IL_00ed;
																			case 32:
																				goto IL_00f3;
																			case 3:
																				goto IL_0123;
																			case 24:
																				goto end_IL_021b;
																			case 2:
																				goto IL_018f;
																			case 9:
																				goto IL_01af;
																			case 4:
																			case 23:
																				goto IL_01d6;
																			case 16:
																				goto IL_01e3;
																			case 5:
																				goto IL_020f;
																			case 1:
																				goto IL_021b;
																			case 0:
																				goto IL_022c;
																			case 11:
																				goto IL_029e;
																			case 18:
																				goto IL_02bc;
																			default:
																				goto IL_02d4;
																			case 15:
																				goto IL_0308;
																			case 13:
																				goto IL_0328;
																			case 10:
																				goto IL_0376;
																			case 17:
																				return mCmGrJeh1p(LicenseStatus.StateReset, "CLOCK_STATE_RESET", true, num3, list, "本机安全状态被重置，需要联网重新确认授权");
																			case 19:
																				goto IL_03a9;
																			case 7:
																				goto IL_03cf;
																			case 21:
																				goto IL_03fe;
																			case 12:
																				goto IL_0450;
																			case 22:
																				goto IL_045c;
																			}
																			continue;
																			end_IL_000c:
																			break;
																		}
																		break;
																	}
																	break;
																}
																if (clock.Verdict == ClockVerdict.ForwardJump)
																{
																	goto IL_02d4;
																}
															}
															goto IL_01e3;
															IL_01e3:
															if (record.GraceUntil <= 0)
															{
																goto IL_01af;
															}
															long num4 = record.GraceUntil;
															goto IL_04b1;
															IL_01af:
															num4 = Math.Min(claims.ExpiresAt + Math.Max(0, claims.GraceSeconds), claims.LicenseExpiresAt);
															goto IL_04b1;
															IL_00f3:
															list.Add("token-expired=" + claims.ExpiresAt);
															goto IL_03a9;
															IL_03a9:
															return new LicenseDecision(LicenseStatus.GraceDegraded, "OFFLINE_GRACE", AllowLaunch: true, AllowOnlineRecovery: true, RequiresRevalidation: true, daysLeft, num3, list);
															IL_02bc:
															list.Add("clock=" + clock.Detail);
															goto IL_0328;
															IL_0328:
															return mCmGrJeh1p(LicenseStatus.ClockRollback, "CLOCK_ROLLBACK", true, num3, list, "检测到系统时间回拨，离线放行关闭；联网校验可立即恢复");
															IL_04b1:
															if (num4 <= num3)
															{
																return mCmGrJeh1p(LicenseStatus.NeedsOnline, "OFFLINE_GRACE_EXPIRED", true, num3, list, "离线宽限已用完，请联网校验");
															}
															if (claims.ExpiresAt > num3)
															{
																return new LicenseDecision(LicenseStatus.Active, "", AllowLaunch: true, AllowOnlineRecovery: true, RequiresRevalidation: false, daysLeft, num3, list);
															}
															num = 32;
															goto IL_00f3;
															IL_02d4:
															list.Add("clock=FORWARD_JUMP");
															goto IL_01e3;
														}
														goto end_IL_009a;
														end_IL_021b:
														break;
														IL_021b:;
													}
												}
												return mCmGrJeh1p(LicenseStatus.Expired, "KEY_EXPIRED", true, num3, list, "授权已到期");
												end_IL_009a:
												break;
											}
											break;
										}
										goto IL_00ac;
									}
									num = 22;
									goto IL_045c;
									IL_00ac:
									return mCmGrJeh1p(LicenseStatus.DeviceMismatch, "DEVICE_MISMATCH", true, num3, list, "token 绑定的设备 [" + claims.Device + "] 与本机不一致");
									IL_045c:
									list.Add("token=" + tokenVerdict.Status.ToString() + ((tokenVerdict.Detail.Length > 0) ? (":" + tokenVerdict.Detail) : ""));
									goto IL_0123;
									IL_0123:
									return mCmGrJeh1p(LicenseStatus.NeedsOnline, "TOKEN_" + tokenVerdict.Status.ToString().ToUpperInvariant(), true, num3, list, "授权 token 不可信：" + tokenVerdict.Detail);
								}
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				break;
				IL_029e:
				return mCmGrJeh1p(LicenseStatus.NeedsOnline, "CACHE_UNKNOWN", true, num3, list, load.Detail);
				IL_00ed:
				num2 = nowUnix;
				goto IL_0421;
			}
		}
	}

	public static int DaysLeft(long expiresUnix, long nowUnix)
	{
		long num = expiresUnix - nowUnix;
		if (num > 0)
		{
			return (int)Math.Ceiling((double)num / 86400.0);
		}
		return 0;
	}

	private static LicenseDecision mCmGrJeh1p(LicenseStatus P_0, string P_1, bool P_2, long P_3, List<string> P_4, string P_5)
	{
		P_4.Add(P_5);
		return new LicenseDecision(P_0, P_1, AllowLaunch: false, P_2, RequiresRevalidation: true, 0, P_3, P_4);
	}

	static OfflinePolicy()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
