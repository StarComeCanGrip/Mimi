using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;

namespace MxClient.UI.Theming;

internal static class ClientAppearanceSettings
{
	private sealed class AppearanceSettingsSnapshot
	{

		[JsonPropertyName("UiFontFamily")]
		public string UiFontFamily { get; set; }

		[JsonPropertyName("UiFontSize")]
		public float UiFontSize { get; set; }

		[JsonPropertyName("UiFontScale")]
		public int UiFontScale { get; set; }

		[JsonPropertyName("UiTextOffset")]
		public int UiTextOffset { get; set; }

		[JsonPropertyName("ColorCard")]
		public string ColorCard { get; set; }

		[JsonPropertyName("ColorCardHover")]
		public string ColorCardHover { get; set; }

		[JsonPropertyName("ColorCardActive")]
		public string? ColorCardActive { get; set; }

		[JsonPropertyName("ColorMilkName")]
		public string ColorMilkName { get; set; }

		[JsonPropertyName("ToolbarHidden")]
		public string? ToolbarHidden { get; set; }

		[JsonPropertyName("ThemeGuofeng")]
		public bool ThemeGuofeng { get; set; }

		[JsonPropertyName("ThemeDark")]
		public bool ThemeDark { get; set; }

		[JsonPropertyName("ThemeStyle")]
		public string? ThemeStyle { get; set; }

		[JsonPropertyName("ChromeStyle")]
		public string? ChromeStyle { get; set; }

		[JsonPropertyName("BattleArtwork")]
		public string? BattleArtwork { get; set; }

		public AppearanceSettingsSnapshot()
		{
			this.UiFontFamily = "";
			this.UiFontSize = 9f;
			this.UiFontScale = 100;
			this.ColorCard = "";
			this.ColorCardHover = "";
			this.ColorMilkName = "";
		}

		static AppearanceSettingsSnapshot()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Color KbE6421BwH;

	private static readonly Color Yx16eqRr7y;

	private static readonly Color frH6ir4cj2;

	private static readonly Color nru6FJ5ZQ8;

	public static readonly Color Plo67KJJau;

	public static bool dRg6n1QnGQ;

	private static readonly Dictionary<string, string> Gts6ahNt4Z;

	public static Color EN56GIc9Ju(AppConfig P_0)
	{
		if (!SkinArtworkCache.uaEyIbWa6ZU())
		{
			return frH6ir4cj2;
		}
		return SkinArtworkCache.wnGyIr0ym9b;
	}

	public static Color ipn66pyjjQ(AppConfig P_0)
	{
		if (!SkinArtworkCache.uaEyIbWa6ZU())
		{
			return nru6FJ5ZQ8;
		}
		return SkinArtworkCache.aKcyI5qy02P;
	}

	public static Color DbM6ofRRZy(AppConfig P_0)
	{
		if (!SkinArtworkCache.uaEyIbWa6ZU())
		{
			if (!P_0.ThemeDark)
			{
				return Color.FromArgb(255, 248, 220);
			}
			return Color.FromArgb(51, 46, 31);
		}
		return SkinArtworkCache.aKcyI5qy02P;
	}

	public static Color zCv6M0NDEX(string? P_0, Color P_1)
	{
		if (!string.IsNullOrWhiteSpace(P_0))
		{
			try
			{
				string text = P_0.Trim().TrimStart('#');
				if (text.Length == 6)
				{
					return Color.FromArgb(Convert.ToInt32(text.Substring(0, 2), 16), Convert.ToInt32(text.Substring(2, 2), 16), Convert.ToInt32(text.Substring(4, 2), 16));
				}
				return P_1;
			}
			catch
			{
				return P_1;
			}
		}
		return P_1;
	}

	public static string v036SWNPHa(Color P_0)
	{
		return $"#{P_0.R:X2}{P_0.G:X2}{P_0.B:X2}";
	}

	public static string B0j6xLJZHg(string P_0)
	{
		if (!dRg6n1QnGQ || !Gts6ahNt4Z.TryGetValue(P_0, out var value))
		{
			return P_0;
		}
		return value;
	}

    public static void Apply(AppConfig config, string? configDir = null)
    {
        dRg6n1QnGQ = config.ThemeGuofeng;
        ClientThemeManager.DGayE0bpXES = config.ThemeDark;
        SkinArtworkCache.OTRylwHkvmn(config.SelectedBuiltInTheme.HasValue ? null : config.ThemeArtworkId, configDir);
        SkinArtworkCache.ChromeStyle = config.SelectedBuiltInTheme.HasValue ? "" : config.ThemeChromeStyle;
        bool hasArtwork = SkinArtworkCache.UFbylf2EXXC() || SkinArtworkCache.uaEyIbWa6ZU();
        ClientSkinPalette.Apply(config, hasArtwork);
        if (ClientSkinPalette.HasSkin)
            SkinArtworkCache.ChromeStyle = "";

        bool themed = ClientSkinPalette.HasSkin;
        ClientThemeManager.V4Ry03HliVo = themed ? ClientSkinPalette.Background : KbE6421BwH;
        ClientThemeManager.XH1y0BxwOkV = themed ? ClientSkinPalette.Panel : Yx16eqRr7y;
        ClientThemeManager.oluy0jZkiRd = themed ? ClientSkinPalette.Card : zCv6M0NDEX(config.ColorCard, EN56GIc9Ju(config));
        ClientThemeManager.qVSy0UllGDZ = themed ? ClientSkinPalette.Selected : ipn66pyjjQ(config);
        Color activeCard = ClientSkinPalette.ActiveBuiltInTheme.HasValue ? ClientSkinPalette.Selected : DbM6ofRRZy(config);
        ClientThemeManager.eqEy0mk9blk = zCv6M0NDEX(config.EffectiveCardActiveColor, activeCard);
        ClientThemeManager.XtOy0wdB8lV = zCv6M0NDEX(config.ColorMilkName, Plo67KJJau);
        ClientThemeManager.RpryE5Zx0Ic = Math.Clamp(config.UiTextOffset, -6, 6);
    }

	// Keep the original settings key so previously hidden toolbar buttons stay hidden.
	private static string ToolbarKey(string label) =>
		label is "打开音乐" or "关闭音乐" or "音乐开关" ? "静音设置" : label;

	public static bool elK6rieEgR(AppConfig config, string label)
	{
		string key = ToolbarKey(label);
		return key is not ("刷新重登" or "更换房间" or "修复白屏" or "清除卡圈" or "清理缓存" or "优化内存" or "静音设置") ||
			!(config.ToolbarHidden ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Contains(key);
	}

	public static void bdo6LxYXET(AppConfig config, string label, bool visible)
	{
		string key = ToolbarKey(label);
		var hidden = (config.ToolbarHidden ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
		hidden.RemoveAll(item => item == key);
		if (!visible)
			hidden.Add(key);
		config.ToolbarHidden = string.Join(",", hidden);
	}

	[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
	private static extern int wZH68j4LgH(nint P_0, int P_1, ref int P_2, int P_3);

	public static void xsS6Omi003(Form P_0, bool P_1)
	{
		try
		{
			if (P_0.IsHandleCreated)
			{
				int P_2 = (P_1 ? 1 : 0);
				if (wZH68j4LgH(P_0.Handle, 20, ref P_2, 4) != 0)
				{
					wZH68j4LgH(P_0.Handle, 19, ref P_2, 4);
				}
			}
		}
		catch
		{
		}
	}

	public static void KvF6DDGY96(bool P_0)
	{
		foreach (Form openForm in Application.OpenForms)
		{
			xsS6Omi003(openForm, P_0);
		}
	}

	public static string JIO6JJyfjo(AppConfig P_0, string? configDir = null)
	{
		ClientUiSkin clientUiTheme = P_0.ClientUiTheme;
		if ((object)clientUiTheme != null && clientUiTheme.IsValid())
		{
			return ClientUiSkinPackage.PJ1yBM5bwEE(clientUiTheme, P_0.ClientUiCardWorkspace);
		}
		byte[] array = SkinArtworkCache.HqeylmQdo7a(P_0.ThemeArtworkId, configDir);
		return JsonSerializer.Serialize(new AppearanceSettingsSnapshot
		{
			UiFontFamily = P_0.UiFontFamily,
			UiFontSize = P_0.UiFontSize,
			UiFontScale = P_0.UiFontScale,
			UiTextOffset = P_0.UiTextOffset,
			ColorCard = P_0.ColorCard,
			ColorCardHover = P_0.ColorCardHover,
			ColorCardActive = P_0.EffectiveCardActiveColor,
			ColorMilkName = P_0.ColorMilkName,
			ToolbarHidden = P_0.ToolbarHidden,
			ThemeGuofeng = P_0.ThemeGuofeng,
			ThemeDark = P_0.ThemeDark,
			ThemeStyle = ((array == null) ? null : "snow-plum"),
			ChromeStyle = ((array != null && P_0.ThemeChromeStyle == "frost-scroll") ? P_0.ThemeChromeStyle : null),
			BattleArtwork = ((array == null) ? null : Convert.ToBase64String(array))
		}, new JsonSerializerOptions
		{
			WriteIndented = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
		});
	}

	public static bool MWq6dZl2aD(AppConfig P_0, string P_1, string? configDir = null)
	{
		bool result;
		try
		{
			if (!ClientUiSkinPackage.KswyB6M8b1l(P_1))
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(P_1);
				if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object && jsonDocument.RootElement.EnumerateObject().Any(delegate(JsonProperty p)
				{
					string name = p.Name;
					if (name != null)
					{
						switch (name.Length)
						{
						case 15:
							if (!(name == "ColorCardActive"))
							{
								break;
							}
							goto IL_02c0;
						case 12:
						{
							char c = name[2];
							if (c != 'F')
							{
								if (c != 'T')
								{
									if (c != 'e' || !(name == "ThemeGuofeng"))
									{
										break;
									}
								}
								else if (!(name == "UiTextOffset"))
								{
									break;
								}
							}
							else if (!(name == "UiFontFamily"))
							{
								break;
							}
							goto IL_02c0;
						}
						case 13:
						{
							char c = name[0];
							if (c != 'B')
							{
								if (c != 'C')
								{
									if (c != 'T' || !(name == "ToolbarHidden"))
									{
										break;
									}
								}
								else if (!(name == "ColorMilkName"))
								{
									break;
								}
							}
							else if (!(name == "BattleArtwork"))
							{
								break;
							}
							goto IL_02c0;
						}
						case 10:
						{
							char c = name[0];
							if (c != 'T')
							{
								if (c != 'U' || !(name == "UiFontSize"))
								{
									break;
								}
							}
							else if (!(name == "ThemeStyle"))
							{
								break;
							}
							goto IL_02c0;
						}
						case 14:
							if (!(name == "ColorCardHover"))
							{
								break;
							}
							goto IL_02c0;
						case 9:
						{
							char c = name[0];
							if (c != 'C')
							{
								if (c != 'T' || !(name == "ThemeDark"))
								{
									break;
								}
							}
							else if (!(name == "ColorCard"))
							{
								break;
							}
							goto IL_02c0;
						}
						case 11:
							{
								char c = name[0];
								if (c != 'C')
								{
									if (c != 'U' || !(name == "UiFontScale"))
									{
										break;
									}
								}
								else if (!(name == "ChromeStyle"))
								{
									break;
								}
								goto IL_02c0;
							}
							IL_02c0:
							return true;
						}
					}
					return false;
				}))
				{
					AppearanceSettingsSnapshot appearanceSettingsSnapshot = JsonSerializer.Deserialize<AppearanceSettingsSnapshot>(P_1);
					if (appearanceSettingsSnapshot != null)
					{
						string id = "";
						string chromeStyle = appearanceSettingsSnapshot.ChromeStyle;
						if (chromeStyle == null || chromeStyle == "frost-scroll")
						{
							if ((appearanceSettingsSnapshot.ThemeStyle == null && appearanceSettingsSnapshot.BattleArtwork == null && appearanceSettingsSnapshot.ChromeStyle == null) || (!(appearanceSettingsSnapshot.ThemeStyle != "snow-plum") && SkinArtworkCache.LKZyltabq6T(appearanceSettingsSnapshot.BattleArtwork, out id, configDir)))
							{
								P_0.UiFontFamily = appearanceSettingsSnapshot.UiFontFamily ?? "";
								P_0.UiFontSize = ((appearanceSettingsSnapshot.UiFontSize <= 0f) ? 9f : Math.Clamp(appearanceSettingsSnapshot.UiFontSize, 6f, 16f));
								P_0.UiFontScale = Math.Clamp(appearanceSettingsSnapshot.UiFontScale, 80, 130);
								P_0.UiTextOffset = Math.Clamp(appearanceSettingsSnapshot.UiTextOffset, -6, 6);
								P_0.ColorCard = appearanceSettingsSnapshot.ColorCard ?? "";
								P_0.ColorCardHover = appearanceSettingsSnapshot.ColorCardHover ?? "";
								P_0.ColorCardActive = appearanceSettingsSnapshot.ColorCardActive ?? appearanceSettingsSnapshot.ColorCardHover ?? "";
								P_0.ColorMilkName = appearanceSettingsSnapshot.ColorMilkName ?? "";
								if (appearanceSettingsSnapshot.ToolbarHidden != null)
								{
									P_0.ToolbarHidden = appearanceSettingsSnapshot.ToolbarHidden;
								}
								P_0.ThemeGuofeng = appearanceSettingsSnapshot.ThemeGuofeng;
								P_0.ThemeDark = appearanceSettingsSnapshot.ThemeDark;
								P_0.ThemeArtworkId = id;
								P_0.ThemeChromeStyle = appearanceSettingsSnapshot.ChromeStyle ?? "";
								P_0.ClientUiTheme = null;
								P_0.ClientUiCardWorkspace = false;
								result = true;
							}
							else
							{
								result = false;
							}
						}
						else
						{
							result = false;
						}
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = false;
				}
			}
			else
			{
				result = ClientUiSkinPackage.XBsyBoug3fD(P_0, P_1);
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static void WM46YuG4sj(AppConfig P_0)
	{
		if ((object)P_0.ClientUiTheme != null)
		{
			P_0.ClientUiTheme = null;
			P_0.ClientUiCardWorkspace = false;
			return;
		}
		P_0.UiFontFamily = "";
		P_0.UiFontFile = "";
		P_0.UiFontSize = 9f;
		P_0.UiFontScale = 100;
		P_0.WindowScalePercent = 100;
		P_0.UiTextOffset = 0;
		string text = (P_0.ColorMilkName = "");
		string text3 = text;
		text = (P_0.ColorCardHover = text3);
		string colorCard = text;
		P_0.ColorCard = colorCard;
		P_0.ColorCardActive = "";
		P_0.ToolbarHidden = string.Empty;
		P_0.ThemeGuofeng = false;
		P_0.ThemeDark = false;
		P_0.ThemeArtworkId = "";
		P_0.ThemeChromeStyle = "";
	}

	static ClientAppearanceSettings()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		KbE6421BwH = Color.FromArgb(240, 240, 240);
		Yx16eqRr7y = Color.FromArgb(249, 249, 249);
		frH6ir4cj2 = Color.FromArgb(248, 248, 248);
		nru6FJ5ZQ8 = Color.FromArgb(232, 240, 255);
		Plo67KJJau = Color.FromArgb(0, 0, 255);
		Gts6ahNt4Z = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["基础设置"] = "乾坤定序",
			["计数助手"] = "洞若观火",
			["对战助手"] = "排兵布阵",
			["宠物助手"] = "驭灵万象",
			["改模助手"] = "千面化形",
			["娱乐助手"] = "游心物外",
			["查询助手"] = "按图索骥",
			["回放助手"] = "温故知新",
			["外观助手"] = "锦绣华章",
			["折叠顶栏"] = "藏锋守拙",
			["联系对方"] = "尺素传音",
			["加入社群"] = "高朋满座",
			["收起拓展"] = "化繁为简"
		};
	}
}
