using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class BloodGiftWire
{
	public const string Url = "https://17roco.qq.com/cgi-bin/blood_gift";

	public static bool ValidIndex(uint index)
	{
		if (index > 2)
		{
			if (index != 4)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsEndpoint(string url)
	{
		return url.StartsWith("https://17roco.qq.com/cgi-bin/blood_gift?", StringComparison.OrdinalIgnoreCase);
	}

	public static BloodGiftChange? ReadChange(string url)
	{
BloodGiftChange? result3 = default;
		int num3;
		if (IsEndpoint(url))
		{
			Uri result;
			int num6 = default(int);
			string text2 = default(string);
			uint index = default(uint);
			string text = default(string);
			uint result2 = default(uint);
			int num5 = default(int);
			uint num7 = default(uint);
			uint num4 = default(uint);
			string[] array = default(string[]);
			while (Uri.TryCreate(url, UriKind.Absolute, out result))
			{
				uint num = 0u;
				int num2 = 5;
				while (true)
				{
					num3 = num2;
					while (true)
					{
						switch (num3)
						{
						case 1012:
							break;
						case 9:
							goto end_IL_0007;
						case 7:
							num6 = text2.IndexOf('=');
							goto case 16;
						case 32:
							index = uint.MaxValue;
							goto case 3;
						case 14:
							if (!(text == "angel_uin"))
							{
								goto case 11;
							}
							num = result2;
							goto case 17;
						case 17:
						case 24:
							num5++;
							goto case 4;
						case 2:
							return null;
						case 11:
							switch (text)
							{
							case "bloodindex":
								goto IL_014d;
							case "index":
								goto IL_01a3;
							case "cmd":
								goto IL_01ec;
							}
							goto case 17;
						default:
							if (num7 < 1)
							{
								goto case 2;
							}
							goto case 19;
						case 16:
							if (num6 <= 0)
							{
								goto case 17;
							}
							goto case 8;
						case 8:
							if (!uint.TryParse(text2.AsSpan(num6 + 1), NumberStyles.None, CultureInfo.InvariantCulture, out result2))
							{
								goto case 17;
							}
							goto case 23;
						case 12:
							goto IL_014d;
						case 3:
							num4 = 0u;
							text = result.Query;
							goto case 10;
						case 18:
							if (num == 0)
							{
								goto case 2;
							}
							goto case 20;
						case 20:
							if (ValidIndex(index))
							{
								return new BloodGiftChange(num, (int)num7, index);
							}
							goto case 2;
						case 23:
							text = text2.Substring(0, num6);
							goto case 14;
						case 19:
							if (num7 > 6)
							{
								goto case 2;
							}
							goto case 18;
						case 0:
						case 22:
							goto IL_01a3;
						case 4:
						case 6:
							if (num5 < array.Length)
							{
								text2 = array[num5];
								goto case 7;
							}
							if (num4 != 4)
							{
								goto case 2;
							}
							goto default;
						case 5:
							goto IL_01c2;
						case 21:
							goto end_IL_01dc;
						case 13:
							goto IL_01dc;
						case 1:
							goto IL_01ec;
						case 10:
							{
								array = text.Substring(1, text.Length - 1).Split('&');
								num5 = 0;
								goto case 4;
							}
							IL_01ec:
							num4 = result2;
							goto case 17;
							IL_01a3:
							num7 = result2;
							goto case 17;
							IL_014d:
							index = result2;
							goto case 17;
						}
						continue;
						end_IL_0007:
						break;
					}
					break;
					IL_01c2:
					num7 = 0u;
					num2 = 32;
				}
				goto IL_0086;
				end_IL_01dc:
				break;
				IL_01dc:;
			}
		}
		result3 = null;
		num3 = 9;
		goto IL_0086;
		IL_0086:
		return result3;
	}

	public static bool Accepted(XDocument? doc)
	{
		return doc?.Root?.DescendantsAndSelf("msg").FirstOrDefault()?.Value.Trim() == "ok";
	}

	public static uint? ReadEquippedIndex(XDocument? doc)
	{
		XElement xElement = doc?.Root;
		if (xElement == null)
		{
			return null;
		}
		XElement[] array = xElement.DescendantsAndSelf("msg").Take(2).ToArray();
		XElement[] array2 = xElement.Descendants("dressInfo").Take(2).ToArray();
		if (array.Length == 1 && !array[0].HasElements)
		{
			if (!(array[0].Value.Trim() != "ok"))
			{
				if (array2.Length == 1 && !array2[0].HasElements)
				{
					if (!uint.TryParse(array2[0].Value.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var result) || !ValidIndex(result))
					{
						return null;
					}
					return result;
				}
			}
			else
			{
			}
		}
		return null;
	}

	static BloodGiftWire()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
