using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class ReorderableLineupControl : Control, IUiScalable
{
	private sealed class LineupDragItem
	{
		public string qas076eq4X1;

		public Image? AlO07oGhJN3;

		public float cM507M37oER;

		public float j0907S8YJyI;

		public float IyP07xm75qS;

		public float byf07cOcCU6;

		public bool UkF07rpSNk7;

		public LineupDragItem()
		{
			qas076eq4X1 = "";
			j0907S8YJyI = 1f;
			IyP07xm75qS = 1f;
		}

		static LineupDragItem()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly List<LineupDragItem> YJHyYmYD1bN;

	private readonly System.Windows.Forms.Timer ly7yYtTsKQJ;

	private readonly ToolTip y0byYwE9t1X;

	private float fpLyYCaP98I;

	private LineupDragItem? bJkyYhrd4bP;

	private int XmyyYXjBkvn;

	private float FreyYRQaOZw;

	private Point BgUyYQOotSX;

	private bool HtPyYNTji3y;

	private string faoyY23KdsQ;

	[CompilerGenerated]
	private Action<int[]>? oElyY9nCNt5;

	[CompilerGenerated]
	private bool XDHyYkFLGMq;

	public float UiScale
	{
		set
		{
			fpLyYCaP98I = UiScaleManager.UMdyFOqwu84(value);
			Invalidate();
		}
	}

	public event Action<int[]>? kifyYUayy82
	{
		[CompilerGenerated]
		add
		{
			Action<int[]> action = oElyY9nCNt5;
			Action<int[]> action2;
			do
			{
				action2 = action;
				Action<int[]> value2 = (Action<int[]>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref oElyY9nCNt5, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int[]> action = oElyY9nCNt5;
			Action<int[]> action2;
			do
			{
				action2 = action;
				Action<int[]> value2 = (Action<int[]>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref oElyY9nCNt5, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool HA4yYq1Tlig()
	{
		return XDHyYkFLGMq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void LBSyYvEcYxa(bool P_0)
	{
		XDHyYkFLGMq = P_0;
	}

	public ReorderableLineupControl()
	{
		YJHyYmYD1bN = new List<LineupDragItem>();
		ly7yYtTsKQJ = new System.Windows.Forms.Timer
		{
			Interval = 15
		};
		y0byYwE9t1X = ThemedToolTips.pIXDsYlKFw(new ToolTip
		{
			InitialDelay = 300
		});
		fpLyYCaP98I = 1f;
		XmyyYXjBkvn = -1;
		faoyY23KdsQ = "";
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.Width = 255;
		base.Height = 42;
		ly7yYtTsKQJ.Tick += delegate
		{
			Step();
		};
	}

	private static float GFpyYFpZ08d(int P_0)
	{
		return P_0 * 43;
	}

	public bool wisyY7uJ0Og(IReadOnlyList<(string, Image?)> pets)
	{
		if (bJkyYhrd4bP == null)
		{
			if (pets.Count != YJHyYmYD1bN.Count((LineupDragItem p) => !p.UkF07rpSNk7) || !pets.Select<(string, Image), string>(((string Name, Image Image) p) => p.Name).SequenceEqual(from p in YJHyYmYD1bN
				where !p.UkF07rpSNk7
				select p.qas076eq4X1))
			{
				YJHyYmYD1bN.Clear();
				for (int num = 0; num < pets.Count && num < 6; num++)
				{
					YJHyYmYD1bN.Add(new LineupDragItem
					{
						qas076eq4X1 = pets[num].Item1,
						AlO07oGhJN3 = pets[num].Item2,
						cM507M37oER = GFpyYFpZ08d(num)
					});
				}
				Invalidate();
				return true;
			}
			List<LineupDragItem> list = YJHyYmYD1bN.Where((LineupDragItem p) => !p.UkF07rpSNk7).ToList();
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				list[num2].AlO07oGhJN3 = pets[num2].Item2 ?? list[num2].AlO07oGhJN3;
			}
			Invalidate();
			return true;
		}
		return false;
	}

	public void JbjyYnO5Ti1()
	{
		LineupDragItem lineupDragItem = YJHyYmYD1bN.FirstOrDefault((LineupDragItem p) => !p.UkF07rpSNk7);
		if (lineupDragItem != null)
		{
			lineupDragItem.UkF07rpSNk7 = true;
			ly7yYtTsKQJ.Start();
		}
	}

	public void g5XyYa18sLn(string P_0, Image? image)
	{
		int num = YJHyYmYD1bN.Count((LineupDragItem p) => !p.UkF07rpSNk7);
		if (num < 6)
		{
			YJHyYmYD1bN.Add(new LineupDragItem
			{
				qas076eq4X1 = P_0,
				AlO07oGhJN3 = image,
				cM507M37oER = GFpyYFpZ08d(num),
				j0907S8YJyI = 0.2f,
				IyP07xm75qS = 0f,
				byf07cOcCU6 = 6f
			});
			ly7yYtTsKQJ.Start();
		}
	}

	private void Step()
	{
		int num = 1;
		int num2 = 0;
		List<LineupDragItem>.Enumerator enumerator = default(List<LineupDragItem>.Enumerator);
		bool flag = false;
		while (true)
		{
			int num3 = num;
			while (true)
			{
				switch (num3)
				{
				default:
					num2 = 0;
					goto end_IL_02f5;
				case 11:
					try
					{
						while (enumerator.MoveNext())
						{
							LineupDragItem current = enumerator.Current;
							if (!current.UkF07rpSNk7)
							{
								if (current != bJkyYhrd4bP)
								{
									float num4 = GFpyYFpZ08d(num2);
									float num5 = num4 - current.cM507M37oER;
									if (Math.Abs(num5) > 0.4f)
									{
										current.cM507M37oER += num5 * 0.28f;
										flag = true;
									}
									else
									{
										current.cM507M37oER = num4;
									}
								}
								if (current.j0907S8YJyI < 1f)
								{
									current.j0907S8YJyI = Math.Min(1.08f, current.j0907S8YJyI + 0.09f);
									flag = true;
								}
								else if (current.j0907S8YJyI > 1f)
								{
									current.j0907S8YJyI = Math.Max(1f, current.j0907S8YJyI - 0.02f);
									flag = true;
								}
								if (current.IyP07xm75qS < 1f)
								{
									current.IyP07xm75qS = Math.Min(1f, current.IyP07xm75qS + 0.1f);
									flag = true;
								}
								if (!(Math.Abs(current.byf07cOcCU6) > 0.3f) || current == bJkyYhrd4bP)
								{
									if (current != bJkyYhrd4bP)
									{
										current.byf07cOcCU6 = 0f;
									}
								}
								else
								{
									current.byf07cOcCU6 *= 0.7f;
									flag = true;
								}
								num2++;
							}
							else
							{
								current.cM507M37oER += 4f;
								current.byf07cOcCU6 -= 2.2f;
								current.j0907S8YJyI = Math.Max(0.3f, current.j0907S8YJyI - 0.045f);
								current.IyP07xm75qS -= 0.07f;
								if (current.IyP07xm75qS <= 0f)
								{
									YJHyYmYD1bN.Remove(current);
								}
								else
								{
									flag = true;
								}
							}
						}
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					Invalidate();
					if (!flag)
					{
						break;
					}
					return;
				case 2:
					break;
				case 3:
					return;
				case 1:
					flag = false;
					goto default;
				case 992:
					continue;
				case 4:
					goto end_IL_02f5;
				}
				if (!HtPyYNTji3y)
				{
					ly7yYtTsKQJ.Stop();
				}
				return;
				end_IL_02f5:
				break;
			}
			enumerator = YJHyYmYD1bN.ToList().GetEnumerator();
			num = 11;
		}
	}

	private PointF N7FyY3SurcZ(Point P_0)
	{
		return new PointF((float)P_0.X / fpLyYCaP98I, (float)P_0.Y / fpLyYCaP98I);
	}

	private int PfeyYV7fdvf(float P_0)
	{
		return Math.Clamp((int)Math.Floor((P_0 + 1.5f) / 43f), 0, 5);
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		base.OnMouseDown(P_0);
		if (P_0.Button == MouseButtons.Left && !HA4yYq1Tlig())
		{
			PointF pointF = N7FyY3SurcZ(P_0.Location);
			int num = PfeyYV7fdvf(pointF.X);
			List<LineupDragItem> list = YJHyYmYD1bN.Where((LineupDragItem p) => !p.UkF07rpSNk7).ToList();
			if (num < list.Count && list.Count >= 2)
			{
				bJkyYhrd4bP = list[num];
				XmyyYXjBkvn = num;
				FreyYRQaOZw = pointF.X - bJkyYhrd4bP.cM507M37oER;
				BgUyYQOotSX = P_0.Location;
				HtPyYNTji3y = false;
				base.Capture = true;
			}
		}
	}

	protected override void OnMouseMove(MouseEventArgs P_0)
	{
		base.OnMouseMove(P_0);
		PointF pointF = N7FyY3SurcZ(P_0.Location);
		if (bJkyYhrd4bP == null)
		{
			List<LineupDragItem> list = YJHyYmYD1bN.Where((LineupDragItem p) => !p.UkF07rpSNk7).ToList();
			int num = PfeyYV7fdvf(pointF.X);
			string text = ((num < list.Count) ? (list[num].qas076eq4X1 + (HA4yYq1Tlig() ? "" : "（按住左右拖动可调整出战顺序）")) : "");
			Cursor = ((num < list.Count && !HA4yYq1Tlig() && list.Count > 1) ? Cursors.SizeWE : Cursors.Default);
			if (text != faoyY23KdsQ)
			{
				faoyY23KdsQ = text;
				y0byYwE9t1X.SetToolTip(this, text);
			}
		}
		else
		{
			if (!HtPyYNTji3y && Math.Abs(P_0.X - BgUyYQOotSX.X) < 4)
			{
				return;
			}
			HtPyYNTji3y = true;
			bJkyYhrd4bP.cM507M37oER = Math.Clamp(pointF.X - FreyYRQaOZw, 0f, GFpyYFpZ08d(5));
			bJkyYhrd4bP.byf07cOcCU6 = -4f;
			List<LineupDragItem> list2 = YJHyYmYD1bN.Where((LineupDragItem p) => !p.UkF07rpSNk7).ToList();
			int num2 = Math.Clamp(PfeyYV7fdvf(bJkyYhrd4bP.cM507M37oER + 20f - 1.5f), 0, list2.Count - 1);
			int num3 = list2.IndexOf(bJkyYhrd4bP);
			if (num2 != num3)
			{
				YJHyYmYD1bN.Remove(bJkyYhrd4bP);
				List<LineupDragItem> list3 = YJHyYmYD1bN.Where((LineupDragItem p) => !p.UkF07rpSNk7).ToList();
				int index = ((num2 < list3.Count) ? YJHyYmYD1bN.IndexOf(list3[num2]) : YJHyYmYD1bN.Count);
				YJHyYmYD1bN.Insert(index, bJkyYhrd4bP);
			}
			ly7yYtTsKQJ.Start();
		}
	}

	protected override void OnMouseUp(MouseEventArgs P_0)
	{
		base.OnMouseUp(P_0);
		base.Capture = false;
		LineupDragItem lineupDragItem = bJkyYhrd4bP;
		bool htPyYNTji3y = HtPyYNTji3y;
		bJkyYhrd4bP = null;
		HtPyYNTji3y = false;
		if (lineupDragItem == null)
		{
			return;
		}
		lineupDragItem.byf07cOcCU6 = 0f;
		ly7yYtTsKQJ.Start();
		if (!htPyYNTji3y)
		{
			return;
		}
		int num = YJHyYmYD1bN.Where((LineupDragItem p) => !p.UkF07rpSNk7).ToList().IndexOf(lineupDragItem);
		if (num != XmyyYXjBkvn && num >= 0)
		{
			int count = YJHyYmYD1bN.Count((LineupDragItem p) => !p.UkF07rpSNk7);
			List<int> list = Enumerable.Range(0, count).ToList();
			list.RemoveAt(XmyyYXjBkvn);
			list.Insert(num, XmyyYXjBkvn);
			oElyY9nCNt5?.Invoke(list.ToArray());
		}
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		ClientThemeManager.caEy0MiDoZg(graphics, ThemedControlPainter.Hvay82Owt0x(this), base.ClientRectangle);
		int num = (int)Math.Round(40f * fpLyYCaP98I);
		int y = (int)Math.Round(fpLyYCaP98I);
		for (int i = 0; i < 6; i++)
		{
			Rectangle p_ = new Rectangle((int)Math.Round(GFpyYFpZ08d(i) * fpLyYCaP98I), y, num, num);
			ClientThemeManager.caEy0MiDoZg(graphics, Color.White, p_);
			ClientThemeManager.tnny0xTpoOR(graphics, SystemColors.WindowFrame, p_);
		}
		GraphicsState gstate = graphics.Save();
		if (Math.Abs(fpLyYCaP98I - 1f) > 0.001f)
		{
			graphics.ScaleTransform(fpLyYCaP98I, fpLyYCaP98I);
		}
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		IEnumerable<LineupDragItem> first = YJHyYmYD1bN.Where((LineupDragItem e3ePD707Guv4hUEnEfDu2) => e3ePD707Guv4hUEnEfDu2 != bJkyYhrd4bP);
		IEnumerable<LineupDragItem> second;
		if (bJkyYhrd4bP != null)
		{
			IEnumerable<LineupDragItem> enumerable = new LineupDragItem[1] { bJkyYhrd4bP };
			second = enumerable;
		}
		else
		{
			IEnumerable<LineupDragItem> enumerable = Array.Empty<LineupDragItem>();
			second = enumerable;
		}
		foreach (LineupDragItem item in first.Concat(second))
		{
			tE6yYl4K2b7(graphics, item);
		}
		graphics.Restore(gstate);
	}

	private void tE6yYl4K2b7(Graphics P_0, LineupDragItem P_1)
	{
		float j0907S8YJyI = P_1.j0907S8YJyI;
		float num = 38f * j0907S8YJyI;
		RectangleF rectangleF = new RectangleF(P_1.cM507M37oER + 1f + (38f - num) / 2f, 2f + P_1.byf07cOcCU6 + (38f - num) / 2f, num, num);
		if (P_1 == bJkyYhrd4bP && HtPyYNTji3y)
		{
			using SolidBrush brush = new SolidBrush(Color.FromArgb(60, 0, 0, 0));
			P_0.FillRectangle(brush, rectangleF.X + 2f, rectangleF.Y + 3f, rectangleF.Width, rectangleF.Height);
		}
		Image alO07oGhJN = P_1.AlO07oGhJN3;
		if (alO07oGhJN == null)
		{
			Color p_ = ClientThemeManager.vE9yHfQ4kRh(Color.FromArgb((int)(255f * Math.Clamp(P_1.IyP07xm75qS, 0f, 1f)), 51, 51, 51));
			DpiTextMetrics.erUyMgry6Mk(P_0, P_1.qas076eq4X1, Font, Rectangle.Round(rectangleF), p_, TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
		}
		else if (P_1.IyP07xm75qS >= 0.99f)
		{
			P_0.DrawImage(alO07oGhJN, rectangleF);
		}
		else
		{
			using ImageAttributes imageAttributes = new ImageAttributes();
			ColorMatrix colorMatrix = new ColorMatrix
			{
				Matrix33 = Math.Clamp(P_1.IyP07xm75qS, 0f, 1f)
			};
			imageAttributes.SetColorMatrix(colorMatrix);
			P_0.DrawImage(alO07oGhJN, Rectangle.Round(rectangleF), 0, 0, alO07oGhJN.Width, alO07oGhJN.Height, GraphicsUnit.Pixel, imageAttributes);
		}
		if (P_1 == bJkyYhrd4bP && HtPyYNTji3y)
		{
			using (Pen pen = new Pen(Color.FromArgb(10, 132, 255)))
			{
				P_0.DrawRectangle(pen, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
			}
		}
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			ly7yYtTsKQJ.Dispose();
			y0byYwE9t1X.Dispose();
		}
		base.Dispose(P_0);
	}

	[CompilerGenerated]
	private void UE8yYIkDxAd(object? _, EventArgs P_1)
	{
		Step();
	}

	[CompilerGenerated]
	private bool SwAyYWdUlLc(LineupDragItem P_0)
	{
		return P_0 != bJkyYhrd4bP;
	}

	static ReorderableLineupControl()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
