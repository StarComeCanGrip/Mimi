using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Xml.Linq;
using MxClient.Core.Behavior;
using MxClient.UI;

using MxClient.Core.Behavior.Recovered;
using MxClient.UI.Layout;


namespace MxClient.UI.Controls;

internal sealed partial class FlashActiveXHost : AxHost
{
	[CompilerGenerated]
	private UiWorkMeter? dN64XcE5S0;

	[CompilerGenerated]
	private Func<string, string>? Frm4RfVboP;

	private ConnectionPointCookie? y5n4QSVVht;

	private FlashEventSink? LWv4NfamuX;

	[CompilerGenerated]
	private string S8U42hkfSr;

	internal UiWorkMeter? la44q8PIEy
	{
		[CompilerGenerated]
		get
		{
			return dN64XcE5S0;
		}
		[CompilerGenerated]
		set
		{
			dN64XcE5S0 = value;
		}
	}

	internal Func<string, string>? FrI4jRlX5Q
	{
		[CompilerGenerated]
		get
		{
			return Frm4RfVboP;
		}
		[CompilerGenerated]
		set
		{
			Frm4RfVboP = value;
		}
	}

	private object? fav4w4LRyH
	{
		get
		{
			try
			{
				return GetOcx();
			}
			catch
			{
				return null;
			}
		}
	}

	public FlashActiveXHost() : base("D27CDB6E-AE6D-11cf-96B8-444553540000")
	{
		S8U42hkfSr = "";
		
	}

	public override bool PreProcessMessage(ref Message P_0)
	{
		if (P_0.Msg == 256)
		{
			Keys keys = (Keys)((int)Control.ModifierKeys | ((IntPtr)P_0.WParam).ToInt32());
			if (UiScaleManager.TePyFD86dDu(keys))
			{
				if (ProcessCmdKey(ref P_0, keys))
				{
					return true;
				}
			}
			else
			{
			}
		}
		return base.PreProcessMessage(ref P_0);
	}

	[SpecialName]
	[CompilerGenerated]
	internal string AF54Zolt99()
	{
		return S8U42hkfSr;
	}

	[SpecialName]
	[CompilerGenerated]
	private void I1C4UVtAmW(string P_0)
	{
		S8U42hkfSr = P_0;
	}

	protected override void CreateSink()
	{
		if (y5n4QSVVht != null)
		{
			return;
		}
		try
		{
			LWv4NfamuX = new FlashEventSink(joG4HsPHVN);
			y5n4QSVVht = new ConnectionPointCookie(GetOcx(), LWv4NfamuX, Type.GetTypeFromHandle(typeof(global::MxClient.UI.IFlashEvents).TypeHandle));
			I1C4UVtAmW("");
		}
		catch (Exception ex)
		{
			LWv4NfamuX = null;
			y5n4QSVVht = null;
			I1C4UVtAmW(ex.GetType().Name + " 0x" + ex.HResult.ToString("X8"));
		}
	}

	protected override void DetachSink()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 990:
				continue;
			case 2:
				break;
			case 0:
				y5n4QSVVht = null;
				break;
			default:
				try
				{
					y5n4QSVVht?.Disconnect();
				}
				catch
				{
				}
				goto case 0;
			}
			break;
		}
		LWv4NfamuX = null;
	}

	private void joG4HsPHVN(string P_0)
	{
		string text = "<null/>";
		try
		{
			text = FrI4jRlX5Q?.Invoke(P_0) ?? "<null/>";
		}
		catch
		{
		}
		g7d4EvMylM("SetReturnValue", text);
	}

	public bool VSe40MR9nt(string P_0, object P_1)
	{
		using (la44q8PIEy?.Measure(UiWorkKind.FlashCall) ?? default(UiWorkMeter.Scope))
		{
			object obj = fav4w4LRyH;
			if (obj != null)
			{
				while (true)
				{
					IL_004c:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 990:
							continue;
						case 1:
							goto end_IL_0029;
						case 0:
							goto IL_004c;
						}
						try
						{
							obj.GetType().InvokeMember(P_0, BindingFlags.SetProperty, null, obj, new object[1] { P_1 });
							return true;
						}
						catch
						{
							return false;
						}
						end_IL_0029:
						break;
					}
					break;
				}
			}
			return false;
		}
	}

	public bool g7d4EvMylM(string P_0, params object[] args)
	{
		bool result = default(bool);
		using (la44q8PIEy?.Measure(UiWorkKind.FlashCall) ?? default(UiWorkMeter.Scope))
		{
			object obj = fav4w4LRyH;
			if (obj == null)
			{
				result = false;
				return result;
			}
			int num2 = 10;
			while (true)
			{
				switch (num2)
				{
				case 990:
					continue;
				case 0:
					goto end_IL_002c;
				}
				try
				{
					obj.GetType().InvokeMember(P_0, BindingFlags.InvokeMethod, null, obj, args);
					result = true;
					return result;
				}
				catch
				{
					result = false;
					return result;
				}
				end_IL_002c:
				break;
			}
		}
		return result;
	}

	public object? f9j4uyS6ZE(string P_0)
	{
		object result = default(object);
		using (la44q8PIEy?.Measure(UiWorkKind.FlashCall) ?? default(UiWorkMeter.Scope))
		{
			object obj = fav4w4LRyH;
			if (obj == null)
			{
				goto IL_0041;
			}
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 989:
					continue;
				case 0:
					break;
				case 9:
					goto end_IL_0024;
				default:
					try
					{
						result = obj.GetType().InvokeMember(P_0, BindingFlags.GetProperty, null, obj, null);
					}
					catch
					{
						result = null;
					}
					goto end_IL_0024;
				}
				goto IL_0041;
				end_IL_0024:
				break;
			}
			goto end_IL_0019;
			IL_0041:
			result = null;
			num2 = 9;
			end_IL_0019:;
		}
		return result;
	}

	[SpecialName]
	public bool EdH4C2Oew8()
	{
		return fav4w4LRyH != null;
	}

	public object? HFV4KU1caa(string P_0, params object[] args)
	{
		using (la44q8PIEy?.Measure(UiWorkKind.FlashCall) ?? default(UiWorkMeter.Scope))
		{
			object obj = fav4w4LRyH;
			if (obj == null)
			{
				return null;
			}
			try
			{
				return obj.GetType().InvokeMember(P_0, BindingFlags.InvokeMethod, null, obj, args);
			}
			catch
			{
				return null;
			}
		}
	}

	public int PercentLoaded()
	{
		object obj = HFV4KU1caa("PercentLoaded");
		if (obj != null)
		{
			if (!int.TryParse(obj.ToString(), out var result))
			{
				return -1;
			}
			return result;
		}
		return -1;
	}

	public bool IsPlaying()
	{
		object obj = HFV4KU1caa("IsPlaying");
		if (obj != null)
		{
			return obj.ToString() == "True";
		}
		return false;
	}

	public double? XvT4P44px4()
	{
		return mr74V1HUp8("tianjiSample");
	}

	public bool dRi4G1AM67()
	{
		return mr74V1HUp8("tianjiPlaybackReady") == 3.0;
	}

	public NativeNavigationHealth? eR046edm8w()
	{
		string text = HFV4KU1caa("CallFunction", "<invoke name=\"tianjiNativeNavigationV4\" returntype=\"xml\"><arguments/></invoke>") as string;
		if (text == null || text.Length != 26 || !text.StartsWith("<string>", StringComparison.Ordinal) || !text.EndsWith("</string>", StringComparison.Ordinal))
		{
			return null;
		}
		string text2 = text;
		if (!NativeNavigationHealth.TryParse(text2.Substring(8, text2.Length - 9 - 8), out var health))
		{
			return null;
		}
		return health;
	}

	public bool? rkZ4o4WOV2()
	{
		double? num = mr74V1HUp8("tianjiBattleState");
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault == 0.0)
			{
				return false;
			}
			if (valueOrDefault == 1.0)
			{
				return true;
			}
		}
		return null;
	}

	public bool Psm4MCeo63(int P_0)
	{
		return mr74V1HUp8("tianjiSceneFrameRate", P_0) == (double)P_0;
	}

	public bool QuG4SYOUWP(decimal P_0)
	{
		double? num2 = mr74V1HUp8("tianjiSpeed", P_0);
		if (num2.HasValue)
		{
			return num2.GetValueOrDefault() > 0.0;
		}
		return false;
	}

	public bool v774xd44u6(decimal P_0)
	{
		double? num = mr74V1HUp8("tianjiBattleSpeed", P_0);
		if (num.HasValue && num.GetValueOrDefault() > 0.0)
		{
			FlashPlaybackState? flashPlaybackState = OsM4e83j2R();
			if (flashPlaybackState.HasValue)
			{
				return Math.Abs(flashPlaybackState.GetValueOrDefault().BattleFactor - P_0) < 0.001m;
			}
		}
		return false;
	}

	public bool mfx4cwGEut()
	{
		return mr74V1HUp8("tianjiClearMiniLoading") == 1.0;
	}

	internal bool qOs4r9q6rn()
	{
		return mr74V1HUp8("tianjiReservedSkillV1") == 3.0;
	}

	internal bool wqo45AJB01()
	{
		return mr74V1HUp8("tianjiReservedActionV2") == 3.0;
	}

	internal CombatBarClickResult cwx4L27DE8(uint P_0, uint P_1, uint P_2, int P_3, ushort P_4, int P_5, uint P_6)
	{
		string text = ((P_5 == 0) ? "tianjiReservedSkillV1" : "tianjiReservedActionV2");
		string text2 = ((P_5 == 0) ? "" : FormattableString.Invariant($"<number>{P_5}</number><number>{P_6}</number>"));
		string text3 = FormattableString.Invariant($"<invoke name=\"{text}\" returntype=\"xml\"><arguments><number>{P_0}</number><number>{P_1}</number><number>{P_2}</number><number>{P_3}</number><number>{P_4}</number>{text2}</arguments></invoke>");
		CombatBarClickResult result;
		switch (HFV4KU1caa("CallFunction", text3) as string)
		{
		case "<number>2</number>":
			result = CombatBarClickResult.Waiting;
			break;
		case "<number>0</number>":
		case "<number>3</number>":
			result = CombatBarClickResult.Unavailable;
			break;
		default:
			result = CombatBarClickResult.Unknown;
			break;
		case "<number>1</number>":
			result = CombatBarClickResult.Clicked;
			break;
		case "<number>4</number>":
		{
			result = CombatBarClickResult.SelectionBarClosed;
			break;
		}
		case "<number>5</number>":
			result = CombatBarClickResult.ActionChosen;
			break;
		}
		return result;
	}

	public bool? W1448ZK02E(bool? P_0)
	{
		double? num2 = mr74V1HUp8("tianjiHostBattleState", (!P_0.HasValue) ? (-1m) : (P_0.Value ? 1m : 0m));
		if (!num2.HasValue)
		{
			goto IL_002c;
		}
		double valueOrDefault = num2.GetValueOrDefault();
		bool? result;
		if (valueOrDefault != 0.0)
		{
			if (valueOrDefault != 1.0)
			{
				goto IL_002c;
			}
			result = true;
		}
		else
		{
			result = false;
		}
		goto IL_0036;
		IL_0036:
		return result;
		IL_002c:
		result = null;
		goto IL_0036;
	}

	public bool Wu34Or41AX(string P_0)
	{
		return Ii244rRm8N("tianjiSetBagAppearance", P_0);
	}

	public bool FCG4Dbr6YT(string P_0)
	{
		return Ii244rRm8N("tianjiSetBattleArtwork", P_0);
	}

	public double? v304J5lQq7()
	{
		return mr74V1HUp8("tianjiBattleArtworkStatus");
	}

	public bool Bul4dau6aE(string P_0)
	{
		return Ii244rRm8N("tianjiSetStaticBackground", P_0);
	}

	public double? iFe4Y06Hbc()
	{
		return mr74V1HUp8("tianjiStaticBackgroundStatus");
	}

	private bool Ii244rRm8N(string P_0, string P_1)
	{
		XElement xElement = new XElement("invoke", new XAttribute("name", P_0), new XAttribute("returntype", "xml"), new XElement("arguments", new XElement("string", P_1)));
		if (HFV4KU1caa("CallFunction", xElement.ToString(SaveOptions.DisableFormatting)) is string text)
		{
			return text == "<number>1</number>";
		}
		return false;
	}

	public FlashPlaybackState? OsM4e83j2R()
	{
		if (HFV4KU1caa("CallFunction", "<invoke name=\"tianjiPlaybackState\" returntype=\"xml\"><arguments/></invoke>") is string text)
		{
			if (text.Length <= 384)
			{
				FlashPlaybackState? result;
				try
				{
					XElement xElement = XElement.Parse(text);
					result = ((xElement.Name.LocalName == "string" && FlashPlaybackState.TryParse(xElement.Value, out var state)) ? new FlashPlaybackState?(state) : ((FlashPlaybackState?)null));
				}
				catch
				{
					result = null;
				}
				return result;
			}
		}
		return null;
	}

	public FlashSessionRenewal? wH84iSi7A5()
	{
		if (HFV4KU1caa("CallFunction", "<invoke name=\"tianjiSessionRenewal\" returntype=\"xml\"><arguments/></invoke>") is string text)
		{
			if (text.Length <= 256)
			{
				FlashSessionRenewal? result;
				try
				{
					XElement xElement = XElement.Parse(text);
					result = ((xElement.Name.LocalName == "string" && FlashSessionRenewal.TryParse(xElement.Value, out var state)) ? new FlashSessionRenewal?(state) : ((FlashSessionRenewal?)null));
				}
				catch
				{
					result = null;
				}
				return result;
			}
		}
		return null;
	}

	public FlashPerformanceSample? Fmq4FURNn5()
	{
		if (!(HFV4KU1caa("CallFunction", "<invoke name=\"tianjiHealth\" returntype=\"xml\"><arguments/></invoke>") is string { Length: <=512 } text))
		{
			FlashPerformanceSample? result = null;
			return result;
		}
		try
		{
			XElement xElement = XElement.Parse(text);
			FlashPerformanceSample? result2;
			if (!(xElement.Name.LocalName == "string") || !FlashPerformanceSample.TryParse(xElement.Value, out var sample))
			{
				FlashPerformanceSample? result = null;
				result2 = result;
			}
			else
			{
				result2 = sample;
			}
			return result2;
		}
		catch
		{
			return null;
		}
	}

	public (string, int)[]? C6l47BQoZD()
	{
		if (HFV4KU1caa("CallFunction", "<invoke name=\"tianjiCombatEvents\" returntype=\"xml\"><arguments/></invoke>") is string text)
		{
			(string, int)[] result = default((string, int)[]);
			while (text.Length <= 2048)
			{
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 990:
						continue;
					case 0:
					case 10:
						try
						{
							XElement xElement = XElement.Parse(text);
							if (xElement.Name.LocalName != "string")
							{
								return null;
							}
							string[] array = xElement.Value.Split('|');
							if (array.Length > 49 || array[0] != "1")
							{
								return null;
							}
							(string, int)[] array2 = new(string, int)[array.Length - 1];
							int num2 = 1;
							while (true)
							{
								if (num2 >= array.Length)
								{
									return array2;
								}
								string text2 = array[num2];
								int num3 = text2.IndexOf(':');
								if (num3 < 1)
								{
									break;
								}
								if (!int.TryParse(text2.AsSpan(num3 + 1), NumberStyles.None, CultureInfo.InvariantCulture, out var result2) || result2 > 120000)
								{
									break;
								}
								string text3 = text2.Substring(0, num3);
								bool flag;
								switch (text3)
								{
								default:
									flag = false;
									break;
								case "ESCAES_END":
								case "EMAGIC_HIT":
								case "EMAGIC_END":
								case "ATTACK_HIT":
								case "ATTACK_END":
								case "APPEAR_END":
								case "EMAGIC_FOCUS_END":
								case "UNDER_ATTACK_END":
								case "BEAT_DOWN_END":
								case "MAGIC_END":
								case "BTS_END":
								case "STB_END":
								case "MISS_RESUMED":
								case "DEAD_END":
								case "MISS_END":
								case "MAGIC_START":
								case "EATTACK_END":
								case "EATTACK_HIT":
									flag = true;
									break;
								}
								if (!flag)
								{
									return null;
								}
								array2[num2 - 1] = (text3, result2);
								num2++;
							}
							return null;
						}
						catch
						{
							return null;
						}
					case 1:
						break;
					default:
						return result;
					}
					break;
				}
			}
		}
		return null;
	}

	public CombatStateObservation? qOH4npdEGT()
	{
		if (!(HFV4KU1caa("CallFunction", "<invoke name=\"tianjiCombatStateProbeV1\" returntype=\"xml\"><arguments/></invoke>") is string xml) || !CombatStateObservation.TryParseCallback(xml, out CombatStateObservation observation))
		{
			return null;
		}
		return observation;
	}

	internal bool AI24aWpYkO(uint P_0, uint P_1, int P_2, uint P_3)
	{
		string text = FormattableString.Invariant($"<invoke name=\"tianjiRestoreRivalVisualV1\" returntype=\"xml\"><arguments><number>{P_0}</number><number>{P_1}</number><number>{P_2}</number><number>{P_3}</number></arguments></invoke>");
		if (HFV4KU1caa("CallFunction", text) is string text2)
		{
			return text2 == "<number>1</number>";
		}
		return false;
	}

	public bool? g9143sMVxY()
	{
		double? num = mr74V1HUp8("tianjiCombatVisualMode");
		bool? result;
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault == 0.0)
			{
				result = false;
			}
			else
			{
				if (valueOrDefault != 1.0)
				{
					goto IL_0067;
				}
				result = true;
			}
			goto IL_0017;
		}
		goto IL_0067;
		IL_0017:
		return result;
		IL_0067:
		result = null;
		goto IL_0017;
	}

	private double? mr74V1HUp8(string P_0, decimal? P_1 = null)
	{
		string value = (P_1.HasValue ? ("<number>" + P_1.GetValueOrDefault().ToString(CultureInfo.InvariantCulture) + "</number>") : "");
		string text = $"<invoke name=\"{P_0}\" returntype=\"xml\"><arguments>{value}</arguments></invoke>";
		string text2 = HFV4KU1caa("CallFunction", text) as string;
		if (text2 != null)
		{
			if (!text2.StartsWith("<number>", StringComparison.Ordinal))
			{
			}
			else if (text2.EndsWith("</number>", StringComparison.Ordinal))
			{
				if (!double.TryParse(text2.AsSpan(8, text2.Length - 17), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !double.IsFinite(result) || !(result >= 0.0))
				{
					return null;
				}
				return result;
			}
		}
		return null;
	}

	public string LoadMovie(string url, string flashVars)
	{
		u4G4lpduFO(url, flashVars, out string result);
		return result;
	}

	public bool u4G4lpduFO(string P_0, string P_1, out string P_2)
	{
		bool flag = VSe40MR9nt("FlashVars", P_1);
		P_2 = "varsProp=" + flag;
		if (!flag)
		{
			return false;
		}
		bool flag2 = VSe40MR9nt("Movie", P_0);
		P_2 = P_2 + " movieProp=" + flag2;
		if (!flag2)
		{
			flag2 = g7d4EvMylM("LoadMovie", 0, P_0);
			P_2 = P_2 + " loadMovie=" + flag2;
		}
		P_2 = P_2 + " setVar=" + g7d4EvMylM("SetVariable", "FlashVars", P_1);
		return flag2;
	}
}
