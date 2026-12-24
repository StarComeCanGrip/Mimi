using System.Collections.Generic;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class EquipText
{

	public static int IdOf(uint serverId)
	{
		return (int)(serverId & 0xFFFFF);
	}

	public static int TypeOf(uint serverId)
	{
		return (int)((serverId >> 20) & 7);
	}

	public static int QualityOf(uint serverId)
	{
		return (int)((serverId >> 23) & 7);
	}

	public static string AttrName(int attrId)
	{
		return EquipCatalog.AttrName(attrId);
	}

	public static string NameOf(uint serverId)
	{
		return EquipCatalog.Name(TypeOf(serverId), IdOf(serverId));
	}

	public static string Describe(EquipInfo e)
	{
		if (e.ServerId != 0 || e.BaseAttr != 0 || e.SpecialAttr != 0)
		{
			List<string> list = new List<string>(3);
			string text = NameOf(e.ServerId);
			if (text.Length > 0)
			{
				list.Add(text);
			}
			string text2 = AttrName(e.BaseAttr);
			if (text2.Length > 0)
			{
				list.Add(text2 + "：" + e.BaseValue);
			}
			string text3 = AttrName(e.SpecialAttr);
			if (text3.Length > 0)
			{
				if (e.SpecialValue > 0)
				{
					list.Add(text3 + "：" + e.SpecialValue);
				}
			}
			return string.Join("\n", list);
		}
		return "";
	}

	public static string Summary(EquipInfo e)
	{
		List<string> list = new List<string>(2);
		string text = AttrName(e.BaseAttr);
		if (text != null && text.Length > 0)
		{
			list.Add(text + e.BaseValue);
		}
		if (e.SpecialValue > 0)
		{
			string text2 = AttrName(e.SpecialAttr);
			if (text2 != null && text2.Length > 0)
			{
				list.Add(text2 + e.SpecialValue);
			}
		}
		return string.Join("/", list);
	}

	static EquipText()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
