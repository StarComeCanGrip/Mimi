using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet;

public sealed class TeamPlanStore
{
	[CompilerGenerated]
	private sealed class CallbackScope12_0
	{
		public string u580XhUGrZ2;

		static CallbackScope12_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope13_0
	{
		public string dgX0XQV2oMS;

		public string yNP0XN9O2E0;

		static CallbackScope13_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope14_0
	{
		public string RSh0X9BPYM8;

		static CallbackScope14_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope8_0
	{
		public string XnV0Xpqef4U;

		static CallbackScope8_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly string aOlgb7YQ2Kr;

	private readonly List<(string, List<TeamPlanPet>)> j4XgbnlOT4J;

	public string FilePath => aOlgb7YQ2Kr;

	public IReadOnlyList<string> Names => j4XgbnlOT4J.Select<(string, List<TeamPlanPet>), string>(((string Name, List<TeamPlanPet> Pets) p) => p.Name).ToList();

	public TeamPlanStore(string file)
	{
		j4XgbnlOT4J = new List<(string, List<TeamPlanPet>)>();
		aOlgb7YQ2Kr = file;
	}

	public static string PathFor(string baseDir, string uin)
	{
		return Path.Combine(baseDir, "users", uin, "TeamConfig.json");
	}

	public IReadOnlyList<TeamPlanPet>? Get(string name)
	{
		CallbackScope8_0 CS_0024_003C_003E8__locals2 = new CallbackScope8_0();
		CS_0024_003C_003E8__locals2.XnV0Xpqef4U = name;
		return j4XgbnlOT4J.FirstOrDefault<(string, List<TeamPlanPet>)>(((string Name, List<TeamPlanPet> Pets) p) => p.Name == CS_0024_003C_003E8__locals2.XnV0Xpqef4U).Item2;
	}

	public bool Load(string? importFrom = null)
	{
		j4XgbnlOT4J.Clear();
		bool result = false;
		object obj = (File.Exists(aOlgb7YQ2Kr) ? aOlgb7YQ2Kr : ((importFrom == null || !File.Exists(importFrom)) ? null : importFrom));
		string text = (string)obj;
		if (text == null)
		{
			return false;
		}
		try
		{
			Parse(File.ReadAllText(text, Encoding.UTF8));
		}
		catch
		{
			j4XgbnlOT4J.Clear();
			return false;
		}
		if (text != aOlgb7YQ2Kr && j4XgbnlOT4J.Count > 0)
		{
			result = true;
			woQgbFQRaui();
		}
		return result;
	}

	public void Parse(string json)
	{
		j4XgbnlOT4J.Clear();
		if (!(JsonNode.Parse(json) is JsonObject jsonObject))
		{
			return;
		}
		foreach (var (item, jsonNode2) in jsonObject)
		{
			if (!(jsonNode2 is JsonArray jsonArray))
			{
				continue;
			}
			List<TeamPlanPet> list = new List<TeamPlanPet>();
			foreach (JsonNode item2 in jsonArray)
			{
				if (!(item2 is JsonObject jsonObject2))
				{
					continue;
				}
				int num = jsonObject2["id"]?.GetValue<int>() ?? 0;
				long num2 = jsonObject2["catchTime"]?.GetValue<long>() ?? 0;
				List<PlanEquip> list2 = null;
				if (jsonObject2["equips"] is JsonArray jsonArray2)
				{
					list2 = new List<PlanEquip>();
					foreach (JsonNode item3 in jsonArray2)
					{
						if (!(item3 is JsonObject jsonObject3))
						{
							continue;
						}
						long? num3 = jsonObject3["sid"]?.GetValue<long>();
						if (!num3.HasValue)
						{
							continue;
						}
						long valueOrDefault = num3.GetValueOrDefault();
						num3 = jsonObject3["uid"]?.GetValue<long>();
						if (num3.HasValue)
						{
							long valueOrDefault2 = num3.GetValueOrDefault();
							if (valueOrDefault > 0 && valueOrDefault <= uint.MaxValue && valueOrDefault2 >= 0 && valueOrDefault2 <= uint.MaxValue)
							{
								list2.Add(new PlanEquip((uint)valueOrDefault, (uint)valueOrDefault2));
							}
						}
					}
				}
				if (num > 0 && num2 > 0 && num2 <= uint.MaxValue)
				{
					list.Add(new TeamPlanPet(num, (uint)num2, list2));
				}
			}
			if (list.Count > 0)
			{
				j4XgbnlOT4J.Add((item, list));
			}
		}
	}

	public string ToJson()
	{
		JsonObject jsonObject = new JsonObject();
		foreach (var item3 in j4XgbnlOT4J)
		{
			string item = item3.Item1;
			List<TeamPlanPet> item2 = item3.Item2;
			JsonArray jsonArray = new JsonArray();
			foreach (TeamPlanPet item4 in item2)
			{
				JsonObject jsonObject2 = new JsonObject
				{
					["catchTime"] = item4.CatchTime,
					["id"] = item4.Id
				};
				IReadOnlyList<PlanEquip> equips = item4.Equips;
				if (equips != null && equips.Count > 0)
				{
					JsonArray jsonArray2 = new JsonArray();
					foreach (PlanEquip item5 in equips)
					{
						jsonArray2.Add(new JsonObject
						{
							["sid"] = item5.ServerId,
							["uid"] = item5.Uid
						});
					}
					jsonObject2["equips"] = jsonArray2;
				}
				jsonArray.Add(jsonObject2);
			}
			jsonObject[item] = jsonArray;
		}
		return jsonObject.ToJsonString(new JsonSerializerOptions
		{
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		});
	}

	public string? Save(string name, IReadOnlyList<TeamPlanPet> pets, bool overwrite)
	{
		CallbackScope12_0 CS_0024_003C_003E8__locals7 = new CallbackScope12_0();
		CS_0024_003C_003E8__locals7.u580XhUGrZ2 = name;
		CS_0024_003C_003E8__locals7.u580XhUGrZ2 = (CS_0024_003C_003E8__locals7.u580XhUGrZ2 ?? "").Trim();
		if (CS_0024_003C_003E8__locals7.u580XhUGrZ2.Length == 0)
		{
			return "阵容方案名不允许为空，请输入后再保存。";
		}
		if (pets != null && pets.Count != 0)
		{
			int num = j4XgbnlOT4J.FindIndex(((string Name, List<TeamPlanPet> Pets) p) => p.Name == CS_0024_003C_003E8__locals7.u580XhUGrZ2);
			if (num < 0 || overwrite)
			{
				List<TeamPlanPet> item = pets.ToList();
				if (num >= 0)
				{
					j4XgbnlOT4J[num] = (CS_0024_003C_003E8__locals7.u580XhUGrZ2, item);
				}
				else
				{
					j4XgbnlOT4J.Add((CS_0024_003C_003E8__locals7.u580XhUGrZ2, item));
				}
				return woQgbFQRaui();
			}
			return "存在相同名称方案";
		}
		return "当前背包未携带任何宠物，储存空阵容无意义。";
	}

	public string? Rename(string from, string to)
	{
		CallbackScope13_0 CS_0024_003C_003E8__locals10 = new CallbackScope13_0();
		CS_0024_003C_003E8__locals10.dgX0XQV2oMS = from;
		CS_0024_003C_003E8__locals10.yNP0XN9O2E0 = to;
		CS_0024_003C_003E8__locals10.yNP0XN9O2E0 = (CS_0024_003C_003E8__locals10.yNP0XN9O2E0 ?? "").Trim();
		if (CS_0024_003C_003E8__locals10.yNP0XN9O2E0.Length == 0)
		{
			return "阵容方案名不允许为空，请输入后再保存。";
		}
		int num = j4XgbnlOT4J.FindIndex(((string Name, List<TeamPlanPet> Pets) p) => p.Name == CS_0024_003C_003E8__locals10.dgX0XQV2oMS);
		if (num < 0)
		{
			return "没有这个方案";
		}
		if (CS_0024_003C_003E8__locals10.dgX0XQV2oMS == CS_0024_003C_003E8__locals10.yNP0XN9O2E0)
		{
			return null;
		}
		if (j4XgbnlOT4J.Any<(string, List<TeamPlanPet>)>(((string Name, List<TeamPlanPet> Pets) p) => p.Name == CS_0024_003C_003E8__locals10.yNP0XN9O2E0))
		{
			return "存在相同名称方案";
		}
		j4XgbnlOT4J[num] = (CS_0024_003C_003E8__locals10.yNP0XN9O2E0, j4XgbnlOT4J[num].Item2);
		return woQgbFQRaui();
	}

	public string? Delete(string name)
	{
		CallbackScope14_0 CS_0024_003C_003E8__locals2 = new CallbackScope14_0();
		CS_0024_003C_003E8__locals2.RSh0X9BPYM8 = name;
		int num = j4XgbnlOT4J.FindIndex(((string Name, List<TeamPlanPet> Pets) p) => p.Name == CS_0024_003C_003E8__locals2.RSh0X9BPYM8);
		if (num < 0)
		{
			return "没有这个方案";
		}
		j4XgbnlOT4J.RemoveAt(num);
		return woQgbFQRaui();
	}

	private string? woQgbFQRaui()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(aOlgb7YQ2Kr));
			File.WriteAllText(aOlgb7YQ2Kr, ToJson(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return null;
		}
		catch
		{
			return "无文件写入权限，阵容保存失败。";
		}
	}

	static TeamPlanStore()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
