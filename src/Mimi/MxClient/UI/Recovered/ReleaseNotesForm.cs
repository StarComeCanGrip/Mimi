using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class ReleaseNotesForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope38_0
	{
		public ReleaseNotesForm vBB0nvB0RiD;

		public double PUI0nBpngr2;

		public string yih0njx5N8f;

		internal void mnt0nqxVEQs()
		{
			vBB0nvB0RiD.eWiy7ukhIr7 = Math.Clamp(PUI0nBpngr2, 0.0, 1.0);
			vBB0nvB0RiD.xAny7KUivWn = yih0njx5N8f ?? "";
			vBB0nvB0RiD.Invalidate();
		}

		static CallbackScope38_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly string BdeyFp4W3jR;

	private readonly string vJUyFsQNLlH;

	private readonly bool yclyFTFMTZL;

	private List<string> EKByFAJCeNa;

	private int oyuyF1c3DZM;

	private List<string> IxqyFf1GZQo;

	private int FL5yFz1GZxk;

	private Rectangle Tlry7bBWDnC;

	private Rectangle NISy7yfGBEZ;

	private bool gcXy7gCiyoh;

	private bool lgQy7H6Mbhx;

	private bool wC0y70fbg7M;

	private Point QPEy7EZtg7A;

	private double eWiy7ukhIr7;

	private string xAny7KUivWn;

	[SpecialName]
	private float jYJyFqyXh0N()
	{
		return Math.Max(0.5f, (float)base.Width / 460f);
	}

	[SpecialName]
	private int KcryFBNxS2K()
	{
		return (int)Math.Round(24f * jYJyFqyXh0N());
	}

	[SpecialName]
	private int betyFZRUFO1()
	{
		return (int)Math.Round(46f * jYJyFqyXh0N());
	}

	[SpecialName]
	private int uMryFmNq80B()
	{
		return (int)Math.Round(54f * jYJyFqyXh0N());
	}

	[SpecialName]
	private Font xaKyFwRhTv8()
	{
		return LauncherDrawingTheme.piSscO7GGc(15f * jYJyFqyXh0N());
	}

	[SpecialName]
	private Font i38yFhtiotG()
	{
		return LauncherDrawingTheme.uIwsrX8s8c(13.5f * jYJyFqyXh0N());
	}

	[SpecialName]
	private Font WcLyFRY3IP9()
	{
		return LauncherDrawingTheme.uIwsrX8s8c(13f * jYJyFqyXh0N());
	}

	[SpecialName]
	private Font IlmyFNCYIDS()
	{
		return LauncherDrawingTheme.uIwsrX8s8c(12f * jYJyFqyXh0N());
	}

	[SpecialName]
	private int ejuyF9rJ5V3()
	{
		return (int)Math.Ceiling(i38yFhtiotG().GetHeight()) + (int)Math.Round(4f * jYJyFqyXh0N());
	}

	public ReleaseNotesForm(string P_0, string P_1 = "奶龙微端 · 更新说明", bool P_2 = false)
	{
		EKByFAJCeNa = new List<string>();
		oyuyF1c3DZM = -1;
		IxqyFf1GZQo = new List<string>();
		xAny7KUivWn = "";
		yclyFTFMTZL = P_2;
		BdeyFp4W3jR = (string.IsNullOrWhiteSpace(P_1) ? "更新说明" : P_1);
		vJUyFsQNLlH = P_0 ?? string.Empty;
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.CenterParent;
		base.ShowInTaskbar = false;
		BackColor = LauncherDrawingTheme.XVmsU52UeI();
		DoubleBuffered = true;
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		int num = Math.Max(3, Math.Min(8, vJUyFsQNLlH.Replace("\r\n", "\n").Split('\n').Length + 1));
		base.ClientSize = new Size(460, 46 + num * 22 + 54 + 10);
		VnjyFImTvS7();
	}

	public void RSTyFliydLb(double P_0, string P_1)
	{
		CallbackScope38_0 CS_0024_003C_003E8__locals9 = new CallbackScope38_0();
		CS_0024_003C_003E8__locals9.vBB0nvB0RiD = this;
		CS_0024_003C_003E8__locals9.PUI0nBpngr2 = P_0;
		CS_0024_003C_003E8__locals9.yih0njx5N8f = P_1;
		if (base.InvokeRequired)
		{
			BeginInvoke(delegate
			{
				CS_0024_003C_003E8__locals9.vBB0nvB0RiD.eWiy7ukhIr7 = Math.Clamp(CS_0024_003C_003E8__locals9.PUI0nBpngr2, 0.0, 1.0);
				CS_0024_003C_003E8__locals9.vBB0nvB0RiD.xAny7KUivWn = CS_0024_003C_003E8__locals9.yih0njx5N8f ?? "";
				CS_0024_003C_003E8__locals9.vBB0nvB0RiD.Invalidate();
			});
		}
		else
		{
			CS_0024_003C_003E8__locals9.mnt0nqxVEQs();
		}
	}

	private void VnjyFImTvS7()
	{
		using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(new RectangleF(0f, 0f, base.Width, base.Height), 14f * jYJyFqyXh0N());
		base.Region = new Region(path);
	}

	protected override void OnResize(EventArgs P_0)
	{
		base.OnResize(P_0);
		if (base.Width > 0)
		{
			VnjyFImTvS7();
		}
	}

	private List<string> JEUyFWyxSct(Graphics P_0)
	{
		int num = base.Width - KcryFBNxS2K() * 2;
		if (oyuyF1c3DZM == num)
		{
			return IxqyFf1GZQo;
		}
		Font p_ = i38yFhtiotG();
		List<string> list = new List<string>();
		string[] array = vJUyFsQNLlH.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
		foreach (string text in array)
		{
			if (text.Length != 0)
			{
				string text2 = "";
				string text3 = text;
				for (int j = 0; j < text3.Length; j++)
				{
					char c = text3[j];
					string text4 = text2 + c;
					if (LauncherDrawingTheme.NdAs44SqO3(P_0, text4, p_, 0.2f * jYJyFqyXh0N()) > (float)num && text2.Length > 0)
					{
						list.Add(text2);
						text2 = c.ToString();
					}
					else
					{
						text2 = text4;
					}
				}
				if (text2.Length > 0)
				{
					list.Add(text2);
				}
			}
			else
			{
				list.Add(string.Empty);
			}
		}
		IxqyFf1GZQo = list;
		oyuyF1c3DZM = num;
		return list;
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		int num = 0;
		Rectangle clip = default(Rectangle);
		int num2 = 0;
		Font font = null;
		Pen pen = null;
		float num3 = 0f;
		float num4 = 0f;
		float y = 0f;
		int num5 = 0;
		Rectangle rectangle = default(Rectangle);
		SolidBrush solidBrush = null;
		bool flag = false;
		string text = null;
		int num6 = 0;
		int num7 = 0;
		SolidBrush solidBrush2 = null;
		SolidBrush solidBrush3 = null;
		Rectangle rectangle2 = default(Rectangle);
		SolidBrush solidBrush4 = null;
		bool flag2 = false;
		GraphicsState gstate = null;
		Font p_ = null;
		Color p_2 = default(Color);
		while (true)
		{
			Graphics graphics = P_0.Graphics;
			while (true)
			{
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				while (true)
				{
					IL_0cac:
					graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
					while (true)
					{
						IL_00a0:
						float num8 = jYJyFqyXh0N();
						while (true)
						{
							IL_00af:
							int num9 = KcryFBNxS2K();
							int num10 = betyFZRUFO1();
							while (true)
							{
								IL_00c9:
								int num11 = uMryFmNq80B();
								while (true)
								{
									IL_00d8:
									RectangleF rect = new RectangleF(0f, 0f, base.Width, base.Height);
									while (true)
									{
										IL_00fe:
										using (LinearGradientBrush brush = new LinearGradientBrush(rect, LauncherDrawingTheme.jdQstMESLq(), LauncherDrawingTheme.XVmsU52UeI(), 90f))
										{
											graphics.FillRectangle(brush, rect);
										}
										while (true)
										{
											IL_013a:
											LauncherDrawingTheme.KFusO4bsRt(graphics, new PointF((float)base.Width - 60f * num8, -30f * num8), 210f * num8, 150f * num8, LauncherDrawingTheme.JiIsXClNhl(), 26);
											LauncherDrawingTheme.KFusO4bsRt(graphics, new PointF(30f * num8, (float)base.Height + 20f * num8), 190f * num8, 130f * num8, LauncherDrawingTheme.xvmTMOYJNN, 16);
											using (Pen pen2 = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 58), Math.Max(1f, 1f * num8)))
											{
												using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(new RectangleF(0.5f, 0.5f, base.Width - 1, base.Height - 1), 14f * num8);
												graphics.DrawPath(pen2, path);
											}
											LauncherDrawingTheme.gZgsVbSJ4B(graphics, new RectangleF(6f * num8, 6f * num8, (float)base.Width - 12f * num8, (float)base.Height - 12f * num8), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 96), 12f * num8, 0f);
											while (true)
											{
												IL_0290:
												LauncherDrawingTheme.cAoseO7Jgf(graphics, BdeyFp4W3jR, xaKyFwRhTv8(), LauncherDrawingTheme.OZ3sQW3yRZ(), num9, 14f * num8, 1.4f * num8);
												while (true)
												{
													IL_02c3:
													LauncherDrawingTheme.pxOsnoMpgQ(graphics, num9, num10, base.Width - num9 * 2, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 52));
													float num12 = (float)(base.Width - num9) - 14f * num8;
													while (true)
													{
														IL_0305:
														float num13 = 20f * num8;
														while (true)
														{
															IL_0319:
															NISy7yfGBEZ = (yclyFTFMTZL ? Rectangle.Empty : new Rectangle((int)(num12 - 8f * num8), (int)(num13 - 8f * num8), (int)(26f * num8), (int)(26f * num8)));
															if (yclyFTFMTZL)
															{
																goto IL_03cb;
															}
															goto IL_03e4;
															IL_0400:
															Color color = LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OgassWGul9(), 180);
															goto IL_0414;
															IL_036f:
															num = ejuyF9rJ5V3();
															goto IL_0379;
															IL_03cb:
															EKByFAJCeNa = JEUyFWyxSct(graphics);
															font = i38yFhtiotG();
															goto IL_036f;
															IL_03e4:
															if (!lgQy7H6Mbhx)
															{
																goto IL_0400;
															}
															color = LauncherDrawingTheme.OZ3sQW3yRZ();
															goto IL_0414;
															IL_0379:
															clip = new Rectangle(num9, num10 + (int)(8f * num8), base.Width - num9 * 2, base.Height - num10 - num11 - (int)(8f * num8));
															num2 = Math.Max(1, clip.Height / Math.Max(1, num));
															int num14 = 7;
															goto IL_043d;
															IL_0414:
															pen = new Pen(color, Math.Max(1f, 1.2f * num8));
															num14 = 20;
															goto IL_043d;
															IL_043d:
															while (true)
															{
																IL_043d_2:
																int num15 = num14;
																while (true)
																{
																	Color color2;
																	Color color3;
																	Font font2;
																	switch (num15)
																	{
																	case 13:
																		break;
																	case 25:
																		goto IL_00a0;
																	case 47:
																		goto IL_00af;
																	case 29:
																		goto IL_00c9;
																	case 37:
																		goto IL_00d8;
																	case 3:
																		goto IL_00fe;
																	case 9:
																		goto IL_013a;
																	case 33:
																		goto IL_0290;
																	case 2:
																		goto IL_02c3;
																	case 41:
																		goto IL_0305;
																	case 49:
																		goto IL_0319;
																	case 19:
																		goto IL_036f;
																	case 21:
																		goto IL_0379;
																	case 48:
																		goto IL_03e4;
																	case 0:
																		goto IL_0400;
																	case 45:
																		num3 = Math.Max(24f * num8, num4 * (float)num2 / (float)EKByFAJCeNa.Count);
																		y = (float)clip.Y + 4f * num8 + (num4 - num3) * ((float)FL5yFz1GZxk / (float)num5);
																		goto case 42;
																	case 15:
																		try
																		{
																			using GraphicsPath path4 = LauncherDrawingTheme.AGjsJcoASl(rectangle, 4f * num8);
																			graphics.FillPath(solidBrush, path4);
																		}
																		finally
																		{
																			((IDisposable)solidBrush)?.Dispose();
																		}
																		LauncherDrawingTheme.cAoseO7Jgf(graphics, xAny7KUivWn, IlmyFNCYIDS(), LauncherDrawingTheme.OgassWGul9(), num9, (float)(base.Height - num11) + 2f * num8, 0.3f * num8);
																		goto case 50;
																	case 44:
																		color2 = LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 225);
																		goto IL_0b56;
																	case 22:
																		color2 = LauncherDrawingTheme.zwYsklbTWh();
																		goto IL_0b56;
																	case 24:
																		color3 = LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 14);
																		goto IL_0b7f;
																	case 39:
																		font2 = font;
																		goto IL_0b60;
																	case 30:
																		flag = text.StartsWith("版本 ", StringComparison.Ordinal);
																		goto case 12;
																	case 46:
																		if (num5 > 0)
																		{
																			num4 = (float)clip.Height - 8f * num8;
																			goto case 45;
																		}
																		goto case 43;
																	case 26:
																		num6 = FL5yFz1GZxk + num7;
																		goto case 34;
																	case 50:
																		Tlry7bBWDnC = Rectangle.Empty;
																		return;
																	case 10:
																		try
																		{
																			using GraphicsPath path3 = LauncherDrawingTheme.AGjsJcoASl(Tlry7bBWDnC, 8f * num8);
																			using Pen pen3 = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), gcXy7gCiyoh ? 190 : 120), Math.Max(1f, num8));
																			graphics.FillPath(solidBrush2, path3);
																			graphics.DrawPath(pen3, path3);
																		}
																		finally
																		{
																			((IDisposable)solidBrush2)?.Dispose();
																		}
																		goto default;
																	case 18:
																		graphics.SetClip(clip);
																		num7 = 0;
																		goto case 5;
																	case 42:
																		solidBrush3 = new SolidBrush(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 110));
																		goto case 8;
																	case 43:
																		LauncherDrawingTheme.pxOsnoMpgQ(graphics, num9, base.Height - num11, base.Width - num9 * 2, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 40));
																		goto case 31;
																	case 58:
																		try
																		{
																			using GraphicsPath path2 = LauncherDrawingTheme.AGjsJcoASl(rectangle2, 4f * num8);
																			graphics.FillPath(solidBrush4, path2);
																		}
																		finally
																		{
																			((IDisposable)solidBrush4)?.Dispose();
																		}
																		goto case 4;
																	case 28:
																		if (FL5yFz1GZxk <= num5)
																		{
																			goto case 32;
																		}
																		goto case 6;
																	case 7:
																		num5 = Math.Max(0, EKByFAJCeNa.Count - num2);
																		goto case 28;
																	case 40:
																		solidBrush4 = new SolidBrush(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 26));
																		num14 = 58;
																		goto IL_043d_2;
																	case 5:
																	case 38:
																		if (num7 < num2)
																		{
																			goto case 26;
																		}
																		goto IL_0b92;
																	case 1:
																	case 27:
																		return;
																	case 51:
																		rectangle2 = new Rectangle(num9, base.Height - num11 + (int)(22f * num8), base.Width - num9 * 2, (int)Math.Max(4f, 8f * num8));
																		goto case 40;
																	case 17:
																		if (flag2)
																		{
																			goto case 44;
																		}
																		goto case 22;
																	case 8:
																		try
																		{
																			graphics.FillRectangle(solidBrush3, (float)base.Width - 12f * num8, y, 2.5f * num8, num3);
																		}
																		finally
																		{
																			((IDisposable)solidBrush3)?.Dispose();
																		}
																		goto case 43;
																	case 31:
																		if (!yclyFTFMTZL)
																		{
																			LauncherDrawingTheme.cAoseO7Jgf(graphics, "Esc 关闭 · 滚轮翻页", IlmyFNCYIDS(), LauncherDrawingTheme.u3jsAEsLPA(), num9, (float)(base.Height - num11) + 18f * num8, 0.3f * num8);
																			goto case 11;
																		}
																		goto case 51;
																	case 34:
																		if (num6 < EKByFAJCeNa.Count)
																		{
																			text = EKByFAJCeNa[num6];
																			flag2 = text.StartsWith("有问题请加群反馈", StringComparison.Ordinal);
																			goto case 30;
																		}
																		goto IL_0b92;
																	case 11:
																		Tlry7bBWDnC = new Rectangle(base.Width - num9 - (int)(96f * num8), base.Height - num11 + (int)(12f * num8), (int)(96f * num8), (int)(30f * num8));
																		if (!gcXy7gCiyoh)
																		{
																			goto case 24;
																		}
																		color3 = LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 34);
																		goto IL_0b7f;
																	case 16:
																		num7++;
																		goto case 5;
																	case 32:
																		gstate = graphics.Save();
																		goto case 18;
																	case 4:
																		rectangle = new Rectangle(rectangle2.X, rectangle2.Y, Math.Max(2, (int)((double)rectangle2.Width * eWiy7ukhIr7)), rectangle2.Height);
																		solidBrush = new SolidBrush(LauncherDrawingTheme.JiIsXClNhl());
																		goto case 15;
																	case 6:
																		FL5yFz1GZxk = num5;
																		goto case 32;
																	case 12:
																		if (!flag)
																		{
																			goto case 39;
																		}
																		font2 = LauncherDrawingTheme.d6Ls5EiKVm(13f * num8);
																		goto IL_0b60;
																	case 36:
																		LauncherDrawingTheme.cAoseO7Jgf(graphics, text, p_, p_2, clip.X, clip.Y + num7 * num, (flag ? 0.6f : 0.2f) * num8);
																		goto case 16;
																	default:
																		LauncherDrawingTheme.TO0sFCaAyX(graphics, "知道了", WcLyFRY3IP9(), gcXy7gCiyoh ? LauncherDrawingTheme.OZ3sQW3yRZ() : LauncherDrawingTheme.zwYsklbTWh(), Tlry7bBWDnC, 1.2f * num8);
																		return;
																	case 1039:
																		continue;
																	case 20:
																		goto IL_0bbf;
																	case 23:
																		goto IL_0cac;
																	case 14:
																		goto end_IL_007e;
																		IL_0b56:
																		p_2 = color2;
																		goto case 36;
																		IL_0b60:
																		p_ = font2;
																		if (!flag)
																		{
																			goto case 17;
																		}
																		color2 = LauncherDrawingTheme.OZ3sQW3yRZ();
																		goto IL_0b56;
																		IL_0b92:
																		graphics.Restore(gstate);
																		goto case 46;
																		IL_0b7f:
																		solidBrush2 = new SolidBrush(color3);
																		num14 = 10;
																		goto IL_043d_2;
																	}
																	break;
																}
																break;
															}
															break;
															IL_0bbf:
															try
															{
																graphics.DrawLine(pen, num12 - 4f * num8, num13 + 2f * num8, num12 + 4f * num8, num13 + 10f * num8);
																graphics.DrawLine(pen, num12 + 4f * num8, num13 + 2f * num8, num12 - 4f * num8, num13 + 10f * num8);
															}
															finally
															{
																((IDisposable)pen)?.Dispose();
															}
															goto IL_03cb;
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
				}
				continue;
				end_IL_007e:
				break;
			}
		}
	}

	protected override void OnMouseWheel(MouseEventArgs P_0)
	{
		base.OnMouseWheel(P_0);
		if (P_0.Delta > 0)
		{
			FL5yFz1GZxk = Math.Max(0, FL5yFz1GZxk - 1);
		}
		else
		{
			FL5yFz1GZxk++;
		}
		Invalidate();
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		base.OnMouseDown(P_0);
		if (P_0.Button == MouseButtons.Left && !Tlry7bBWDnC.Contains(P_0.Location) && (NISy7yfGBEZ.IsEmpty || !NISy7yfGBEZ.Contains(P_0.Location)))
		{
			wC0y70fbg7M = true;
			QPEy7EZtg7A = P_0.Location;
		}
	}

	protected override void OnMouseUp(MouseEventArgs P_0)
	{
		base.OnMouseUp(P_0);
		wC0y70fbg7M = false;
		if (Tlry7bBWDnC.Contains(P_0.Location) || (!NISy7yfGBEZ.IsEmpty && NISy7yfGBEZ.Contains(P_0.Location)))
		{
			Close();
		}
	}

	protected override void OnMouseMove(MouseEventArgs P_0)
	{
		base.OnMouseMove(P_0);
		if (wC0y70fbg7M)
		{
			base.Left += P_0.X - QPEy7EZtg7A.X;
			base.Top += P_0.Y - QPEy7EZtg7A.Y;
			return;
		}
		bool flag = Tlry7bBWDnC.Contains(P_0.Location);
		bool flag2 = !NISy7yfGBEZ.IsEmpty && NISy7yfGBEZ.Contains(P_0.Location);
		if (flag != gcXy7gCiyoh || flag2 != lgQy7H6Mbhx)
		{
			gcXy7gCiyoh = flag;
			lgQy7H6Mbhx = flag2;
			Cursor = ((flag || flag2) ? Cursors.Hand : Cursors.Default);
			Invalidate();
		}
	}

	protected override bool ProcessDialogKey(Keys P_0)
	{
		if ((P_0 == Keys.Return || P_0 == Keys.Escape) ? true : false)
		{
			Close();
			return true;
		}
		return base.ProcessDialogKey(P_0);
	}

	static ReleaseNotesForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
