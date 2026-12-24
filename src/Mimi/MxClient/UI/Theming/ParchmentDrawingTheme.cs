using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.UI.Theming;

internal static class ParchmentDrawingTheme
{
	public static readonly Color Jney4YKvJHR;

	public static readonly Color GsRy44jFxy1;

	public static readonly Color zJZy4env7ei;

	public static readonly Color JTBy4i1YL9P;

	public static readonly Color DWKy4FNc83v;

	public static readonly Color GKFy47RELxd;

	public static readonly Color u8ly4nv3BSB;

	public static readonly Color PM0y4aGZA9i;

	public static readonly Color I3ty43IhCHM;

	public static readonly Color LJoy4V2YhsO;

	public static readonly Color jF1y4lhQaxF;

	public static readonly Color SDGy4IqqHQn;

	public static readonly Color XYny4WV0udh;

	public static readonly Color ISwy4qO3wxa;

	public static readonly Color j9Ey4vuy84P;

	public static readonly Color Vi2y4BPNtV1;

	public static readonly Color BDwy4jJFOpi;

	public static readonly Color RfCy4ZAOGKb;

	public static readonly Color NGjy4UZ2F3L;

	public static readonly Color Juby4mEV9Og;

	public static readonly Color E7Ry4tK0jpR;

	public static readonly Color ehGy4wMDF5c;

	public static readonly Color e5By4CRlSlA;

	public static readonly Color eExy4hNMQSA;

	private static readonly Dictionary<(string, float, FontStyle), Font> dxZy4XDYquG;

	public static Font NCKy46FjZ8C(float P_0)
	{
		return X0By4SYiwjM("SimSun", P_0);
	}

	public static Font RJ0y4oqIicL(float P_0)
	{
		return X0By4SYiwjM("Microsoft YaHei", P_0);
	}

	public static Font rPry4MEjDcv(float P_0)
	{
		return X0By4SYiwjM("Consolas", P_0);
	}

	public static Font X0By4SYiwjM(string P_0, float P_1, FontStyle P_2 = FontStyle.Regular)
	{
		(string, float, FontStyle) key = (P_0, P_1, P_2);
		if (!dxZy4XDYquG.TryGetValue(key, out Font value))
		{
			value = new Font(P_0, P_1, P_2, GraphicsUnit.Pixel);
			dxZy4XDYquG[key] = value;
		}
		return value;
	}

	public static float mUNy4xorSPP(Graphics P_0, string P_1, Font P_2, float P_3)
	{
		if (!string.IsNullOrEmpty(P_1))
		{
			float num2 = 0f;
			for (int i = 0; i < P_1.Length; i++)
			{
				num2 += P_0.MeasureString(P_1[i].ToString(), P_2, PointF.Empty, StringFormat.GenericTypographic).Width + P_3;
			}
			return Math.Max(0f, num2 - P_3);
		}
		return 0f;
	}

	public static void tjOy4c3O6PN(Graphics P_0, string P_1, Font P_2, Color P_3, float P_4, float P_5, float P_6 = 0f, float? P_7 = null)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			return;
		}
		using SolidBrush brush = new SolidBrush(P_3);
		float num = (P_7.HasValue ? (P_4 + (P_7.Value - mUNy4xorSPP(P_0, P_1, P_2, P_6)) / 2f) : P_4);
		int i = 0;
		for (; i < P_1.Length; i++)
		{
			string text = P_1[i].ToString();
			P_0.DrawString(text, P_2, brush, num, P_5, StringFormat.GenericTypographic);
			num += P_0.MeasureString(text, P_2, PointF.Empty, StringFormat.GenericTypographic).Width + P_6;
		}
	}

	public static void jigy4rTALTg(Graphics P_0, string P_1, Font P_2, Color P_3, RectangleF P_4, float P_5 = 0f, bool P_6 = true)
	{
		float height = P_2.GetHeight(P_0);
		float num2 = P_4.Y + (P_4.Height - height) / 2f;
		tjOy4c3O6PN(P_0, P_1, P_2, P_3, P_4.X, num2, P_5, P_6 ? new float?(P_4.Width) : ((float?)null));
	}

	public static void FFHy45yiIpU(Graphics P_0, string P_1, Font P_2, Color P_3, RectangleF P_4, float P_5 = 0f, float P_6 = 0f)
	{
		float height = P_2.GetHeight(P_0);
		float num2 = P_4.Y + (P_4.Height - height) / 2f;
		tjOy4c3O6PN(P_0, P_1, P_2, P_3, P_4.X + P_6, num2, P_5);
	}

	public static List<string> zD1y4LdjSWV(Graphics P_0, string P_1, Font P_2, float P_3)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = P_1.Replace("\r", "").Split('\n');
		int i = 0;
		for (; i < array.Length; i++)
		{
			string obj = array[i];
			stringBuilder.Clear();
			string text = obj;
			foreach (char c in text)
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append(c);
					continue;
				}
				if (mUNy4xorSPP(P_0, stringBuilder.ToString() + c, P_2, 0f) > P_3)
				{
					list.Add(stringBuilder.ToString());
					stringBuilder.Clear();
				}
				stringBuilder.Append(c);
			}
			if (stringBuilder.Length > 0)
			{
				list.Add(stringBuilder.ToString());
			}
		}
		if (list.Count == 0)
		{
			list.Add("");
		}
		else
		{
		}
		return list;
	}

	public static void jQcy482mXN3(Graphics P_0, string P_1, Font P_2, Color P_3, float P_4, float P_5, float P_6, float P_7)
	{
		using SolidBrush brush = new SolidBrush(P_3);
		List<string> list = zD1y4LdjSWV(P_0, P_1, P_2, P_6);
		int num = 0;
		while (num < list.Count)
		{
			P_0.DrawString(list[num], P_2, brush, P_4, P_5 + (float)num * P_7, StringFormat.GenericTypographic);
			num++;
		}
	}

	public static void Card(Graphics g, RectangleF r)
	{
		using (LinearGradientBrush brush = new LinearGradientBrush(new PointF(r.X, r.Y), new PointF(r.X, r.Bottom), BDwy4jJFOpi, RfCy4ZAOGKb))
		{
			g.FillRectangle(brush, r);
		}
		using Pen pen = new Pen(I3ty43IhCHM, 1f);
		g.DrawRectangle(pen, r.X + 0.5f, r.Y + 0.5f, r.Width - 1f, r.Height - 1f);
	}

	public static void G4xy4Ocw0Xo(Graphics P_0, RectangleF P_1, Color P_2)
	{
		using Pen pen = new Pen(P_2, 1f);
		P_0.DrawRectangle(pen, P_1.X + 0.5f, P_1.Y + 0.5f, P_1.Width - 1f, P_1.Height - 1f);
	}

	public static void XMxy4DjG6el(Graphics P_0, float P_1, float P_2, float P_3, Color P_4)
	{
		using Pen pen = new Pen(P_4, 1f);
		P_0.DrawLine(pen, P_1, P_2 + 0.5f, P_1 + P_3, P_2 + 0.5f);
	}

	public static void Dqyy4Jx4TeW(Graphics P_0, float P_1, float P_2, float P_3, Color P_4)
	{
		using Pen pen = new Pen(P_4, 1f);
		P_0.DrawLine(pen, P_1 + 0.5f, P_2, P_1 + 0.5f, P_2 + P_3);
	}

	public static Color Rsfy4dG0foq(Color P_0, int P_1)
	{
		return Color.FromArgb(P_1, P_0.R, P_0.G, P_0.B);
	}

	static ParchmentDrawingTheme()
	{
		int num = 14;
		while (true)
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
			while (true)
			{
				IL_027b:
				;
				int num2 = 16;
				while (true)
				{
					IL_0007:
					num = num2;
					while (true)
					{
						switch (num)
						{
						case 1005:
							break;
						case 2:
							Juby4mEV9Og = Color.FromArgb(8, 13, 17);
							E7Ry4tK0jpR = Color.FromArgb(12, 20, 25);
							num2 = 24;
							goto IL_0007;
						case 14:
							goto end_IL_0008;
						case 3:
							ISwy4qO3wxa = Color.FromArgb(155, 196, 149);
							goto case 1;
						case 10:
							return;
						case 0:
							u8ly4nv3BSB = Color.FromArgb(191, 58, 43);
							PM0y4aGZA9i = Color.FromArgb(208, 69, 58);
							goto case 11;
						case 1:
							j9Ey4vuy84P = Color.FromArgb(224, 133, 116);
							Vi2y4BPNtV1 = Color.FromArgb(62, 53, 45);
							BDwy4jJFOpi = Color.FromArgb(70, 60, 51);
							RfCy4ZAOGKb = Color.FromArgb(60, 51, 43);
							goto case 5;
						case 24:
							ehGy4wMDF5c = Color.FromArgb(70, 244, 237, 222);
							e5By4CRlSlA = Color.FromArgb(169, 183, 192);
							eExy4hNMQSA = Color.FromArgb(213, 222, 227);
							goto case 15;
						case 12:
							GsRy44jFxy1 = Color.FromArgb(36, 30, 25);
							zJZy4env7ei = Color.FromArgb(53, 44, 37);
							JTBy4i1YL9P = Color.FromArgb(30, 25, 21);
							num2 = 8;
							goto IL_0007;
						case 8:
							DWKy4FNc83v = Color.FromArgb(62, 53, 45);
							goto case 4;
						case 17:
							jF1y4lhQaxF = Color.FromArgb(188, 174, 159);
							goto case 6;
						case 15:
							dxZy4XDYquG = new Dictionary<(string, float, FontStyle), Font>();
							return;
						case 11:
							I3ty43IhCHM = Color.FromArgb(99, 84, 71);
							goto case 9;
						case 5:
							NGjy4UZ2F3L = Color.FromArgb(115, 100, 86);
							goto case 2;
						default:
							XYny4WV0udh = Color.FromArgb(121, 168, 115);
							goto case 3;
						case 9:
							LJoy4V2YhsO = Color.FromArgb(120, 102, 87);
							goto case 17;
						case 4:
							GKFy47RELxd = Color.FromArgb(244, 237, 222);
							goto case 0;
						case 13:
							goto IL_027b;
						case 6:
							SDGy4IqqHQn = Color.FromArgb(220, 208, 192);
							goto default;
						case 16:
							Jney4YKvJHR = Color.FromArgb(47, 40, 34);
							goto case 12;
						}
						continue;
						end_IL_0008:
						break;
					}
					break;
				}
				break;
			}
		}
	}
}
