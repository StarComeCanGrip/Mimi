using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Licensing;

public sealed class RevocationStore
{
	private readonly string U1ryvRMDH1;

	public string Path => U1ryvRMDH1;

	public RevocationStore(string path)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		U1ryvRMDH1 = path;
	}

	public bool Save(string signedJson, DateTimeOffset now, out string error)
	{
		error = "";
		if (!string.IsNullOrWhiteSpace(signedJson))
		{
			int num = 2;
			bool result = default(bool);
			while (true)
			{
				switch (num)
				{
				case 990:
					continue;
				case 1:
					break;
				case 2:
					try
					{
						Directory.CreateDirectory(System.IO.Path.GetDirectoryName(U1ryvRMDH1));
						var value = new
						{
							v = 1,
							fetchedAt = now.ToUnixTimeSeconds(),
							body = signedJson
						};
						string text = U1ryvRMDH1 + ".tmp";
						File.WriteAllText(text, JsonSerializer.Serialize(value), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
						File.Move(text, U1ryvRMDH1, overwrite: true);
						return true;
					}
					catch (Exception ex)
					{
						error = ex.GetType().Name + ": " + ex.Message;
						return false;
					}
				default:
					return result;
				}
				break;
			}
		}
		else
		{
			error = "吊销列表为空";
		}
		return false;
	}

	public RevocationLoad Load(string? publicKeyB64, long nowUnix)
	{
		if (string.IsNullOrWhiteSpace(publicKeyB64))
		{
			return new RevocationLoad(RevocationStatus.Missing, null, "没有内置授权公钥");
		}
		if (!File.Exists(U1ryvRMDH1))
		{
			return new RevocationLoad(RevocationStatus.Missing, null, "本机还没有吊销列表");
		}
		RevocationLoad result = default(RevocationLoad);
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(File.ReadAllText(U1ryvRMDH1));
			JsonElement rootElement = jsonDocument.RootElement;
			while (true)
			{
				if (!rootElement.TryGetProperty("body", out var value) || value.ValueKind != JsonValueKind.String)
				{
					result = new RevocationLoad(RevocationStatus.Invalid, null, "吊销列表封装不完整");
					return result;
				}
				while (true)
				{
					IL_00b7:
					object obj = value.GetString();
					if (obj == null)
					{
						goto IL_0102;
					}
					goto IL_0107;
					IL_0107:
					if (RevocationList.TryVerify((string)obj, publicKeyB64, out VerifiedRevocationList list, out string error))
					{
						while (true)
						{
							IL_00d0:
							if (list.IsStale(nowUnix))
							{
								int num = 14;
								while (true)
								{
									switch (num)
									{
									case 994:
										break;
									default:
										goto end_IL_0062;
									case 5:
										goto end_IL_00b7;
									case 6:
										goto IL_00b7;
									case 2:
										goto IL_00d0;
									case 1:
										goto IL_0102;
									case 14:
										goto IL_0115;
									case 3:
									case 4:
										goto end_IL_00a3;
									}
									continue;
									end_IL_0062:
									break;
								}
								break;
							}
							RevocationLoad revocationLoad = new RevocationLoad(RevocationStatus.Ok, list, "");
							goto IL_0122;
							IL_0115:
							revocationLoad = new RevocationLoad(RevocationStatus.Stale, list, "吊销列表已过期（仍可用于已知条目）");
							goto IL_0122;
							IL_0122:
							result = revocationLoad;
							return result;
						}
					}
					result = new RevocationLoad(RevocationStatus.Invalid, null, error);
					return result;
					IL_0102:
					obj = "";
					goto IL_0107;
					end_IL_00b7:
					break;
				}
				continue;
				end_IL_00a3:
				break;
			}
		}
		catch (Exception ex)
		{
			return new RevocationLoad(RevocationStatus.Invalid, null, ex.GetType().Name + ": " + ex.Message);
		}
		return result;
	}

	public void Delete()
	{
		try
		{
			if (File.Exists(U1ryvRMDH1))
			{
				File.Delete(U1ryvRMDH1);
			}
		}
		catch
		{
		}
	}

	static RevocationStore()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
