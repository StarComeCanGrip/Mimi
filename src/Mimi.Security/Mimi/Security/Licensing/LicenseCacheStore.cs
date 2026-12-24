using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;


using Mimi.Security.Crypto;
using Mimi.Security.Diagnostics;

namespace Mimi.Security.Licensing;

public sealed class LicenseCacheStore
{
	private readonly ISecretProtector JTIGpKrY4C;

	private readonly string L9pGHq3uwU;

	private readonly string HHYGk3wc4E;

	private readonly byte[] lddGjyicGR;

	private readonly SecurityLog? UbAGhKCvGL;

	private readonly JsonSerializerOptions cujGnD6PRE;

	public string Path => L9pGHq3uwU;

	public LicenseCacheStore(ISecretProtector protector, string path, string deviceTag, SecurityLog? log = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		cujGnD6PRE = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		};
		JTIGpKrY4C = protector;
		L9pGHq3uwU = path;
		HHYGk3wc4E = deviceTag;
		lddGjyicGR = DpapiSecretProtector.Entropy(deviceTag, "license-cache");
		UbAGhKCvGL = log;
	}

	public LicenseCacheLoad Load()
	{
		if (!JTIGpKrY4C.IsAvailable)
		{
			return new LicenseCacheLoad(CacheStatus.Unavailable, null, "本地加密不可用（DPAPI）");
		}
		if (File.Exists(L9pGHq3uwU))
		{
			LicenseCacheLoad result = default(LicenseCacheLoad);
			while (true)
			{
				ProtectedLicenseCacheEnvelope zgPMDAGvIGEPrMSfMaD2;
				try
				{
					zgPMDAGvIGEPrMSfMaD2 = JsonSerializer.Deserialize<ProtectedLicenseCacheEnvelope>(File.ReadAllText(L9pGHq3uwU), cujGnD6PRE);
				}
				catch (Exception ex)
				{
					UbAGhKCvGL?.Warn("license", "CACHE_CORRUPT", ex.Message);
					return new LicenseCacheLoad(CacheStatus.Corrupt, null, "封装 JSON 解析失败: " + ex.Message);
				}
				while (true)
				{
					IL_0063:
					if (zgPMDAGvIGEPrMSfMaD2 != null)
					{
						while (zgPMDAGvIGEPrMSfMaD2.QoHGVaaIfI() == 1)
						{
							while (!string.IsNullOrWhiteSpace(zgPMDAGvIGEPrMSfMaD2.BonGblFtR0()))
							{
								if (!string.Equals(zgPMDAGvIGEPrMSfMaD2.JMnGWTWMIA(), JTIGpKrY4C.Scheme, StringComparison.Ordinal))
								{
									goto IL_025e;
								}
								if (string.Equals(zgPMDAGvIGEPrMSfMaD2.VnZGdd8M0c(), HHYGk3wc4E, StringComparison.Ordinal))
								{
									while (true)
									{
										IL_0247:
										if (!Base64Url.TryDecode(zgPMDAGvIGEPrMSfMaD2.BonGblFtR0(), out byte[] bytes))
										{
											return new LicenseCacheLoad(CacheStatus.Tampered, null, "body 不是合法 base64url");
										}
										if (JTIGpKrY4C.TryUnprotect(bytes, lddGjyicGR, out byte[] plaintext, out string error))
										{
											while (true)
											{
												IL_0081:
												int num = 19;
												while (true)
												{
													switch (num)
													{
													case 999:
														break;
													case 11:
														goto end_IL_0006;
													case 8:
														goto IL_0063;
													case 1:
														goto IL_006e;
													case 4:
														goto IL_0081;
													case 19:
														try
														{
															LicenseCacheRecord licenseCacheRecord = JsonSerializer.Deserialize<LicenseCacheRecord>(Encoding.UTF8.GetString(plaintext), cujGnD6PRE);
															if (licenseCacheRecord != null && licenseCacheRecord.V == 1 && !string.IsNullOrWhiteSpace(licenseCacheRecord.Token))
															{
																return new LicenseCacheLoad(CacheStatus.Ok, licenseCacheRecord, "");
															}
															return new LicenseCacheLoad(CacheStatus.Corrupt, null, "缓存内容不完整");
														}
														catch (Exception ex2)
														{
															return new LicenseCacheLoad(CacheStatus.Corrupt, null, "缓存内容解析失败: " + ex2.Message);
														}
													default:
														goto IL_0112;
													case 0:
														goto end_IL_0063;
													case 6:
														return result;
													case 3:
													case 7:
														goto IL_023a;
													case 9:
														goto IL_0247;
													case 2:
														goto IL_025e;
													case 10:
														goto IL_0296;
													}
													continue;
													end_IL_0006:
													break;
												}
												break;
											}
											break;
										}
										UbAGhKCvGL?.Warn("license", "CACHE_TAMPERED", error);
										goto IL_006e;
										IL_006e:
										return new LicenseCacheLoad(CacheStatus.Tampered, null, "解封失败（被改过或用户不匹配）: " + error);
									}
									continue;
								}
								goto IL_0296;
								IL_025e:
								return new LicenseCacheLoad(CacheStatus.NotProtected, null, "缓存 scheme 不是 " + JTIGpKrY4C.Scheme + "（旧明文缓存需重新激活）");
								IL_0296:
								UbAGhKCvGL?.Warn("license", "CACHE_DEVICE_MISMATCH", "缓存属于其它设备，已拒绝复用");
								goto IL_023a;
								IL_023a:
								return new LicenseCacheLoad(CacheStatus.DeviceMismatch, null, "授权缓存不属于本机");
							}
							break;
							IL_0112:;
						}
					}
					return new LicenseCacheLoad(CacheStatus.Corrupt, null, "封装结构不对");
					end_IL_0063:
					break;
				}
			}
		}
		return new LicenseCacheLoad(CacheStatus.Missing, null, "没有授权缓存");
	}

	public bool Save(LicenseCacheRecord record, out string error)
	{
		error = "";
		ArgumentNullException.ThrowIfNull(record, "record");
		int num = 1;
		bool result = default(bool);
		while (true)
		{
			if (JTIGpKrY4C.IsAvailable)
			{
				num = 10;
				while (true)
				{
					switch (num)
					{
					case 990:
						break;
					case 2:
						return result;
					default:
						goto end_IL_0003;
					case 10:
						try
						{
							byte[] array = JsonSerializer.SerializeToUtf8Bytes(record, cujGnD6PRE);
							while (true)
							{
								IL_01a3:
								if (JTIGpKrY4C.TryProtect(array, lddGjyicGR, out byte[] blob, out string error2))
								{
									while (true)
									{
										IL_0167:
										ProtectedLicenseCacheEnvelope obj = new ProtectedLicenseCacheEnvelope();
										obj.PVbGMYV0dc(JTIGpKrY4C.Scheme);
										obj.KEwGObP7Gm(HHYGk3wc4E);
										obj.vU5GQLdSsS(Base64Url.Encode(blob));
										ProtectedLicenseCacheEnvelope value = obj;
										while (true)
										{
											IL_014d:
											Directory.CreateDirectory(System.IO.Path.GetDirectoryName(L9pGHq3uwU));
											int num2 = 16;
											while (true)
											{
												string text = L9pGHq3uwU + ".tmp";
												while (true)
												{
													IL_0132:
													File.WriteAllText(text, JsonSerializer.Serialize(value, cujGnD6PRE), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
													if (File.Exists(L9pGHq3uwU))
													{
														try
														{
															File.Copy(L9pGHq3uwU, L9pGHq3uwU + ".bak", overwrite: true);
														}
														catch
														{
														}
														File.Move(text, L9pGHq3uwU, overwrite: true);
														num2 = 4;
														while (true)
														{
															switch (num2)
															{
															case 996:
																break;
															case 16:
																goto end_IL_0071;
															case 1:
																goto end_IL_00ad;
															default:
																goto IL_012a;
															case 8:
																goto IL_0132;
															case 6:
																goto IL_014d;
															case 0:
																goto IL_0167;
															case 2:
																goto IL_01a3;
															case 3:
															case 7:
																goto end_IL_01a3;
															}
															continue;
															end_IL_0071:
															break;
														}
														break;
													}
													File.Move(text, L9pGHq3uwU);
													goto IL_012a;
													IL_012a:
													return true;
												}
												continue;
												end_IL_00ad:
												break;
											}
											break;
										}
										break;
									}
								}
								error = "封装失败: " + error2;
								return false;
								end_IL_01a3:
								break;
							}
						}
						catch (Exception ex)
						{
							error = ex.GetType().Name + ": " + ex.Message;
							UbAGhKCvGL?.Error("license", "CACHE_SAVE_FAILED", error);
							return false;
						}
						goto case 2;
					case 0:
						goto end_IL_0027;
					}
					continue;
					end_IL_0003:
					break;
				}
				continue;
			}
			error = "本地加密不可用，拒绝明文落盘";
			break;
			end_IL_0027:
			break;
		}
		return false;
	}

	public void Delete()
	{
		try
		{
			if (File.Exists(L9pGHq3uwU))
			{
				File.Delete(L9pGHq3uwU);
			}
		}
		catch
		{
		}
	}

	static LicenseCacheStore()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
