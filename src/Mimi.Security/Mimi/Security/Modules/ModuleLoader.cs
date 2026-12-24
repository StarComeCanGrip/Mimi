using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Diagnostics;
using Mimi.Security.Editions;
using Mimi.Security.Licensing;

namespace Mimi.Security.Modules;

public sealed class ModuleLoader
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public ModuleGrant vfDeMfcgJJ;

		public CallbackScope2_0()
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
		}

		static CallbackScope2_0()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
		}
	}

	private readonly ModuleLoaderOptions TgJ058hxZp;

	public ModuleLoader(ModuleLoaderOptions options)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		if (options != null)
		{
			TgJ058hxZp = options;
			return;
		}
		throw new ArgumentNullException("options");
	}

	public ModuleVerification Verify(string catalogJson, string grantJson, byte[] package, TokenClaims? claims, string device, string licenseId, long nowUnix)
	{
		int num = 6;
		string error2 = default(string);
		while (true)
		{
			CallbackScope2_0 CS_0024_003C_003E8__locals40 = new CallbackScope2_0();
			while (true)
			{
				IL_029e:
				if (TgJ058hxZp.Edition != Edition.Pro)
				{
					return eRE036xXGd("EDITION_STANDARD", "", "", "标准版二进制不加载任何 Pro 模块");
				}
				if ((object)claims != null)
				{
					if (!claims.HasFeature("pro"))
					{
						goto IL_0171;
					}
					while (true)
					{
						IL_018c:
						if (!EditionPolicy.MatchesToken(TgJ058hxZp.Edition, claims))
						{
							return eRE036xXGd("EDITION_MISMATCH", "", "", "token edition=" + claims.Edition + "，本机是 pro");
						}
						if (ClientVersion.IsAtLeast(TgJ058hxZp.ClientVersion, claims.MinClient))
						{
							if (ModuleCatalogVerifier.TryVerify(catalogJson, TgJ058hxZp.CatalogPublicKeyB64 ?? TgJ058hxZp.PublicKeyB64, EditionPolicy.ToWire(TgJ058hxZp.Edition), nowUnix, out ModuleCatalog catalog, out string error))
							{
								ModuleGrantVerifier.Result result = ModuleGrantVerifier.Verify(grantJson, TgJ058hxZp.GrantPublicKeyB64 ?? TgJ058hxZp.PublicKeyB64, device, EditionPolicy.ToWire(TgJ058hxZp.Edition), nowUnix);
								while (true)
								{
									IL_04a8:
									if (result.Ok)
									{
										CS_0024_003C_003E8__locals40.vfDeMfcgJJ = result.Grant;
										while (true)
										{
											IL_02b4:
											if (!string.Equals(CS_0024_003C_003E8__locals40.vfDeMfcgJJ.License, licenseId, StringComparison.Ordinal))
											{
												return eRE036xXGd("LICENSE_MISMATCH", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "授权不属于当前卡密");
											}
											if (!TgJ058hxZp.AllowedModuleIds.Any((string id) => string.Equals(id, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, StringComparison.OrdinalIgnoreCase)))
											{
												goto IL_057d;
											}
											ModuleEntry moduleEntry = catalog.Find(CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module);
											while (true)
											{
												IL_03aa:
												if ((object)moduleEntry == null)
												{
													num = 21;
													goto IL_044d;
												}
												if (!string.Equals(moduleEntry.Version, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, StringComparison.Ordinal))
												{
													return eRE036xXGd("VERSION_MISMATCH", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "目录 " + moduleEntry.Version + " != 授权 " + CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version);
												}
												while (true)
												{
													IL_060f:
													if (string.Equals(moduleEntry.Sha256, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Sha256, StringComparison.OrdinalIgnoreCase))
													{
														while (true)
														{
															IL_0108:
															if (!ClientVersion.IsAtLeast(TgJ058hxZp.ClientVersion, moduleEntry.MinClient))
															{
																goto IL_035a;
															}
															if (TgJ058hxZp.TrustStore == null)
															{
																goto IL_0401;
															}
															goto IL_04b8;
															IL_035a:
															return eRE036xXGd("MODULE_CLIENT_TOO_OLD", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "模块要求客户端 >= " + moduleEntry.MinClient);
															IL_0401:
															while (true)
															{
																IL_0401_2:
																byte[] plain = package;
																if (ModuleCrypto.IsWrapped(package))
																{
																	goto IL_04e8;
																}
																goto IL_0568;
																IL_0568:
																if (plain.LongLength == moduleEntry.Size)
																{
																	string text = Convert.ToHexString(SHA256.HashData(plain)).ToLowerInvariant();
																	if (!string.Equals(text, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Sha256, StringComparison.OrdinalIgnoreCase))
																	{
																		return eRE036xXGd("PAYLOAD_HASH_MISMATCH", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "实际 " + text);
																	}
																	ModuleTrustStore? trustStore = TgJ058hxZp.TrustStore;
																	if (trustStore == null)
																	{
																		num = 13;
																	}
																	else
																	{
																		trustStore.Record(CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version);
																	}
																	while (true)
																	{
																		IL_0341:
																		SecurityLog? log = TgJ058hxZp.Log;
																		if (log == null)
																		{
																			num = 12;
																			while (true)
																			{
																				switch (num)
																				{
																				case 1013:
																					break;
																				case 11:
																					goto end_IL_000c;
																				case 10:
																					goto IL_00e1;
																				case 23:
																					goto IL_0108;
																				case 32:
																					goto end_IL_04a8;
																				case 16:
																					goto IL_0171;
																				case 1:
																					goto IL_018c;
																				case 9:
																					goto IL_0238;
																				case 5:
																					goto IL_029e;
																				case 14:
																					goto IL_02b4;
																				case 12:
																					goto IL_02cb;
																				case 13:
																				case 24:
																					goto IL_0341;
																				case 8:
																					goto IL_035a;
																				case 6:
																					goto end_IL_029e;
																				case 15:
																					goto IL_03aa;
																				default:
																					goto IL_03ba;
																				case 4:
																					goto IL_0401_2;
																				case 17:
																					goto IL_0409;
																				case 21:
																					goto IL_044d;
																				case 7:
																					goto IL_04a8;
																				case 20:
																					goto IL_04b8;
																				case 18:
																					goto IL_04e8;
																				case 25:
																					goto IL_04fa;
																				case 3:
																					goto IL_0544;
																				case 19:
																					goto IL_057d;
																				case 0:
																					goto IL_060f;
																				case 22:
																					goto IL_0631;
																				}
																				continue;
																				end_IL_000c:
																				break;
																			}
																			break;
																		}
																		log.Info("module", "MODULE_VERIFIED", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module + "@" + CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version + " license=" + licenseId);
																		goto IL_02cb;
																		IL_02cb:
																		return new ModuleVerification(Ok: true, "", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, plain, "");
																	}
																	break;
																}
																goto IL_0238;
																IL_04fa:
																return eRE036xXGd("CONTENT_KEY_MISSING", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "模块已加密但没有内容密钥");
																IL_04e8:
																if (TgJ058hxZp.ContentKey != null)
																{
																	goto IL_0409;
																}
																goto IL_04fa;
																IL_0409:
																if (TgJ058hxZp.ContentKey.Length != 32)
																{
																	goto IL_04fa;
																}
																if (!ModuleCrypto.TryUnwrap(package, TgJ058hxZp.ContentKey, out plain, out error2))
																{
																	goto IL_0544;
																}
																goto IL_0568;
																IL_0238:
																return eRE036xXGd("SIZE_MISMATCH", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "大小 " + plain.LongLength + " != " + moduleEntry.Size);
																IL_0544:
																return eRE036xXGd("DECRYPT_FAILED", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, error2);
															}
															break;
															IL_04b8:
															if (!TgJ058hxZp.TrustStore.IsAcceptable(CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version))
															{
																goto IL_03ba;
															}
															goto IL_0401;
															IL_03ba:
															return eRE036xXGd("ROLLBACK_BLOCKED", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "本机已加载过更高版本 " + TgJ058hxZp.TrustStore.Floor(CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module));
														}
														break;
													}
													goto IL_00e1;
													IL_00e1:
													return eRE036xXGd("SHA_MISMATCH", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "目录与授权的 sha256 不一致");
												}
												break;
												IL_044d:
												return eRE036xXGd("MODULE_NOT_IN_CATALOG", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "目录里没有该模块");
											}
											break;
											IL_057d:
											return eRE036xXGd("MODULE_NOT_ALLOWED", CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module, CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Version, "不在白名单：" + CS_0024_003C_003E8__locals40.vfDeMfcgJJ.Module);
										}
									}
									return eRE036xXGd("GRANT_" + result.Status.ToString().ToUpperInvariant(), "", "", result.Detail);
									end_IL_04a8:
									break;
								}
								break;
							}
							return eRE036xXGd("CATALOG_REJECTED", "", "", error);
						}
						goto IL_0631;
						IL_0631:
						return eRE036xXGd("CLIENT_TOO_OLD", "", "", "客户端 " + TgJ058hxZp.ClientVersion + " 低于最低要求 " + claims.MinClient);
					}
				}
				else
				{
					num = 32;
				}
				return eRE036xXGd("NO_TOKEN", "", "", "没有有效授权 token");
				IL_0171:
				return eRE036xXGd("FEATURE_MISSING", "", "", "token 未授予 pro 功能");
				end_IL_029e:
				break;
			}
		}
	}

	public Assembly? Load(ModuleVerification verification, out string error)
	{
		error = "";
		if (verification.Ok)
		{
			if (verification.Payload != null)
			{
				try
				{
					AssemblyLoadContext assemblyLoadContext = new AssemblyLoadContext("tj-module-" + verification.ModuleId, isCollectible: true);
					using MemoryStream assembly = new MemoryStream(verification.Payload, writable: false);
					Assembly result = assemblyLoadContext.LoadFromStream(assembly);
					TgJ058hxZp.Log?.Info("module", "MODULE_LOADED", verification.ModuleId + "@" + verification.Version);
					return result;
				}
				catch (Exception ex)
				{
					error = ex.GetType().Name + ": " + ex.Message;
					SecurityLog? log = TgJ058hxZp.Log;
					if (log == null)
					{
					}
					else
					{
						log.Error("module", "MODULE_LOAD_FAILED", verification.ModuleId + " " + error);
					}
					return null;
				}
			}
		}
		error = "未通过校验的模块不允许加载";
		return null;
	}

	private ModuleVerification eRE036xXGd(string P_0, string P_1, string P_2, string P_3)
	{
		TgJ058hxZp.Log?.Warn("module", P_0, P_1 + " " + P_3);
		return new ModuleVerification(Ok: false, P_0, P_1, P_2, null, P_3);
	}

	static ModuleLoader()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
