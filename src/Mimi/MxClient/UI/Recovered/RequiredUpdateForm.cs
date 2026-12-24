using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Update;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class RequiredUpdateForm : ClientSurfaceForm
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct StartUpdateAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public RequiredUpdateForm _003C_003E4__this;

		private ConfiguredTaskAwaitable<AutoUpdatePackage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			RequiredUpdateForm CS_0024_003C_003E8__locals62 = _003C_003E4__this;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_00ec;
				}
				if (!CS_0024_003C_003E8__locals62.W3wy7ZTwkRh && CS_0024_003C_003E8__locals62.Cjky7Rbx0pc == null)
				{
					CS_0024_003C_003E8__locals62.W3wy7ZTwkRh = true;
					CS_0024_003C_003E8__locals62.NYHy7tMXcQ3 = "";
					CS_0024_003C_003E8__locals62.Nbay7wHbF7O = "";
					CS_0024_003C_003E8__locals62.NNLy7h6LiB3 = 0.0;
					CS_0024_003C_003E8__locals62.wOZy7XgQPaR = 0L;
					CS_0024_003C_003E8__locals62.sDNy7mMAHQp = "";
					CS_0024_003C_003E8__locals62.Wfay7UxkVL9 = "正在连接更新服务器…";
					CS_0024_003C_003E8__locals62.Cjky7Rbx0pc = new CancellationTokenSource();
					CS_0024_003C_003E8__locals62.Invalidate();
					goto IL_00ec;
				}
				goto end_IL_001a;
				IL_00ec:
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
					ConfiguredTaskAwaitable<AutoUpdatePackage>.ConfiguredTaskAwaiter awaiter;
					AutoUpdatePackage result;
					AutoUpdatePackage result2;
					Progress<AutoUpdateProgress> progress;
					switch (num)
					{
					default:
						awaiter = AutoUpdate.FetchAsync(CS_0024_003C_003E8__locals62.k2Ny7q7M2K8, "stable", CS_0024_003C_003E8__locals62.Cjky7Rbx0pc.Token).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_032a;
					case 2:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						break;
					case 0:
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<AutoUpdatePackage>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_032a;
					case 1:
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<AutoUpdatePackage>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_01f3;
						}
						IL_01f3:
						result = awaiter.GetResult();
						if (!CS_0024_003C_003E8__locals62.IsDisposed && !CS_0024_003C_003E8__locals62.Disposing)
						{
							CS_0024_003C_003E8__locals62.Wfay7UxkVL9 = "下载完成，正在校验 SHA-256…";
							CS_0024_003C_003E8__locals62.NNLy7h6LiB3 = 1.0;
							CS_0024_003C_003E8__locals62.wOZy7XgQPaR = result.Size;
							CS_0024_003C_003E8__locals62.sDNy7mMAHQp = MRfy7xTI2db(result.Size);
							CS_0024_003C_003E8__locals62.Invalidate();
							if (!AutoUpdate.ApplyAndRestart(result, out var error))
							{
								throw new AutoUpdateException("APPLY_FAILED", "无法启动更新程序：" + error, result.DownloadUrl);
							}
							CS_0024_003C_003E8__locals62.Wfay7UxkVL9 = "更新程序已启动，正在重启…";
							CS_0024_003C_003E8__locals62.Invalidate();
							awaiter2 = Task.Delay(700).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							break;
						}
						goto end_IL_00ec;
						IL_032a:
						result2 = awaiter.GetResult();
						CS_0024_003C_003E8__locals62.Nbay7wHbF7O = result2.DownloadUrl;
						CS_0024_003C_003E8__locals62.Wfay7UxkVL9 = "正在下载 " + result2.Version + "…";
						CS_0024_003C_003E8__locals62.Invalidate();
						progress = new Progress<AutoUpdateProgress>(delegate(AutoUpdateProgress P_0)
						{
							if (!CS_0024_003C_003E8__locals62.IsDisposed && !CS_0024_003C_003E8__locals62.Disposing && CS_0024_003C_003E8__locals62.W3wy7ZTwkRh && P_0.Done >= CS_0024_003C_003E8__locals62.wOZy7XgQPaR)
							{
								CS_0024_003C_003E8__locals62.wOZy7XgQPaR = P_0.Done;
								CS_0024_003C_003E8__locals62.NNLy7h6LiB3 = P_0.Ratio;
								CS_0024_003C_003E8__locals62.sDNy7mMAHQp = MRfy7xTI2db(P_0.Done) + " / " + MRfy7xTI2db(P_0.Total) + "   ·   " + h9Py7cSpJXJ(P_0.BytesPerSecond);
								if ((DateTime.UtcNow - CS_0024_003C_003E8__locals62.BaTy7p8fnOX).TotalMilliseconds >= 33.0)
								{
									CS_0024_003C_003E8__locals62.BaTy7p8fnOX = DateTime.UtcNow;
									CS_0024_003C_003E8__locals62.Invalidate();
								}
							}
						});
						awaiter = AutoUpdate.DownloadAsync(result2, progress, CS_0024_003C_003E8__locals62.Cjky7Rbx0pc.Token).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01f3;
					}
					awaiter2.GetResult();
					if (!CS_0024_003C_003E8__locals62.IsDisposed && !CS_0024_003C_003E8__locals62.Disposing)
					{
						CS_0024_003C_003E8__locals62.DialogResult = DialogResult.OK;
						CS_0024_003C_003E8__locals62.Close();
					}
					end_IL_00ec:;
				}
				catch (OperationCanceledException)
				{
					if (!CS_0024_003C_003E8__locals62.IsDisposed && !CS_0024_003C_003E8__locals62.Disposing)
					{
						CS_0024_003C_003E8__locals62.W3wy7ZTwkRh = false;
						CS_0024_003C_003E8__locals62.Cjky7Rbx0pc?.Dispose();
						CS_0024_003C_003E8__locals62.Cjky7Rbx0pc = null;
						CS_0024_003C_003E8__locals62.NNLy7h6LiB3 = 0.0;
						CS_0024_003C_003E8__locals62.Wfay7UxkVL9 = "";
						CS_0024_003C_003E8__locals62.sDNy7mMAHQp = "";
						CS_0024_003C_003E8__locals62.NYHy7tMXcQ3 = "已取消下载，没有修改任何文件。";
						CS_0024_003C_003E8__locals62.kWTy7CbJ5dA = "立即更新";
						CS_0024_003C_003E8__locals62.Invalidate();
					}
				}
				catch (AutoUpdateException ex2)
				{
					CS_0024_003C_003E8__locals62.nqFy7SvGmWU(ex2.Message, ex2.DownloadUrl ?? CS_0024_003C_003E8__locals62.Nbay7wHbF7O);
				}
				catch (Exception ex3)
				{
					CS_0024_003C_003E8__locals62.nqFy7SvGmWU(ex3.Message, CS_0024_003C_003E8__locals62.Nbay7wHbF7O);
				}
				finally
				{
					if (num < 0)
					{
						if (CS_0024_003C_003E8__locals62.Cjky7Rbx0pc != null)
						{
							CS_0024_003C_003E8__locals62.Cjky7Rbx0pc.Dispose();
							CS_0024_003C_003E8__locals62.Cjky7Rbx0pc = null;
						}
						if (!CS_0024_003C_003E8__locals62.IsDisposed && !CS_0024_003C_003E8__locals62.Disposing)
						{
							CS_0024_003C_003E8__locals62.W3wy7ZTwkRh = false;
							CS_0024_003C_003E8__locals62.Invalidate();
						}
					}
				}
				end_IL_001a:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static StartUpdateAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly string k2Ny7q7M2K8;

	private readonly string eB5y7vTSFL7;

	private readonly string TJgy7Bt8Psl;

	private readonly string snmy7jp2t0l;

	private bool W3wy7ZTwkRh;

	private string Wfay7UxkVL9;

	private string sDNy7mMAHQp;

	private string NYHy7tMXcQ3;

	private string Nbay7wHbF7O;

	private string kWTy7CbJ5dA;

	private double NNLy7h6LiB3;

	private long wOZy7XgQPaR;

	private CancellationTokenSource? Cjky7Rbx0pc;

	private bool tLVy7QKFy50;

	private bool qu5y7NvePcZ;

	private bool IZIy72ivOXu;

	private bool Va4y79AhOmT;

	private Point QyWy7kQMsge;

	private DateTime BaTy7p8fnOX;

	private Rectangle cvby7shvotm;

	private Rectangle Id7y7TadAWN;

	private Rectangle gh6y7ALYq7D;

	[SpecialName]
	private float eMpy78vM0au()
	{
		return Math.Max(0.6f, (float)base.Width / 560f);
	}

	[SpecialName]
	private int U8Ay7DBVKPy()
	{
		return (int)Math.Round(26f * eMpy78vM0au());
	}

	[SpecialName]
	private int kUty7dCV5Jc()
	{
		return (int)Math.Round(48f * eMpy78vM0au());
	}

	[SpecialName]
	private int kRIy741nxBJ()
	{
		return (int)Math.Round(74f * eMpy78vM0au());
	}

	[SpecialName]
	private Font nmgy7i9RyfP()
	{
		return LauncherDrawingTheme.piSscO7GGc(15f * eMpy78vM0au());
	}

	[SpecialName]
	private Font GXLy77GyXOl()
	{
		return LauncherDrawingTheme.uIwsrX8s8c(12.5f * eMpy78vM0au());
	}

	[SpecialName]
	private Font VjUy7auSgp1()
	{
		return LauncherDrawingTheme.d6Ls5EiKVm(12f * eMpy78vM0au());
	}

	[SpecialName]
	private Font S5Cy7VkDZOp()
	{
		return LauncherDrawingTheme.uIwsrX8s8c(12.5f * eMpy78vM0au());
	}

	[SpecialName]
	private Font ROJy7IojYY6()
	{
		return LauncherDrawingTheme.uIwsrX8s8c(11f * eMpy78vM0au());
	}

	public RequiredUpdateForm(string P_0, string P_1, string P_2)
	{
		snmy7jp2t0l = "这个版本已经不能继续使用。\n点「立即更新」会自动下载新版本、校验 SHA-256，然后关闭程序并原地替换；\n替换失败会还原旧版本，并给出手动下载地址。";
		Wfay7UxkVL9 = "";
		sDNy7mMAHQp = "";
		NYHy7tMXcQ3 = "";
		Nbay7wHbF7O = "";
		kWTy7CbJ5dA = "立即更新";
		BaTy7p8fnOX = DateTime.MinValue;
		k2Ny7q7M2K8 = (string.IsNullOrWhiteSpace(P_0) ? "未知" : P_0);
		eB5y7vTSFL7 = (string.IsNullOrWhiteSpace(P_1) ? "最新版" : P_1);
		TJgy7Bt8Psl = P_2 ?? "";
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.CenterParent;
		base.ShowInTaskbar = false;
		BackColor = LauncherDrawingTheme.XVmsU52UeI();
		Text = "奶龙微端 · 需要更新";
		DoubleBuffered = true;
		base.KeyPreview = true;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.ClientSize = new Size(560, 330);
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		float num = eMpy78vM0au();
		int num2 = U8Ay7DBVKPy();
		RectangleF rect = new RectangleF(0f, 0f, base.Width, base.Height);
		using (LinearGradientBrush brush = new LinearGradientBrush(rect, LauncherDrawingTheme.jdQstMESLq(), LauncherDrawingTheme.XVmsU52UeI(), 90f))
		{
			graphics.FillRectangle(brush, rect);
		}
		LauncherDrawingTheme.KFusO4bsRt(graphics, new PointF((float)base.Width - 70f * num, -34f * num), 220f * num, 160f * num, LauncherDrawingTheme.JiIsXClNhl(), 24);
		LauncherDrawingTheme.KFusO4bsRt(graphics, new PointF(26f * num, (float)base.Height + 30f * num), 190f * num, 130f * num, LauncherDrawingTheme.xvmTMOYJNN, 14);
		using (Pen pen = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 58), Math.Max(1f, num)))
		{
			using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(new RectangleF(0.5f, 0.5f, base.Width - 1, base.Height - 1), 14f * num);
			graphics.DrawPath(pen, path);
		}
		LauncherDrawingTheme.gZgsVbSJ4B(graphics, new RectangleF(6f * num, 6f * num, (float)base.Width - 12f * num, (float)base.Height - 12f * num), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 96), 12f * num, 0f);
		LauncherDrawingTheme.cAoseO7Jgf(graphics, "奶龙微端 · 需要更新", nmgy7i9RyfP(), LauncherDrawingTheme.OZ3sQW3yRZ(), num2, 14f * num, 1.4f * num);
		LauncherDrawingTheme.pxOsnoMpgQ(graphics, num2, kUty7dCV5Jc(), base.Width - num2 * 2, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 52));
		float num3 = (float)kUty7dCV5Jc() + 10f * num;
		LauncherDrawingTheme.cAoseO7Jgf(graphics, "当前版本 " + k2Ny7q7M2K8 + "    最低版本 " + eB5y7vTSFL7, VjUy7auSgp1(), LauncherDrawingTheme.zwYsklbTWh(), num2, num3, 0.5f * num);
		num3 += VjUy7auSgp1().GetHeight() + 8f * num;
		foreach (string item in p8Fy7oZ3lLr(graphics, snmy7jp2t0l, GXLy77GyXOl(), base.Width - num2 * 2))
		{
			LauncherDrawingTheme.cAoseO7Jgf(graphics, item, GXLy77GyXOl(), LauncherDrawingTheme.zwYsklbTWh(), num2, num3, 0.2f * num);
			num3 += GXLy77GyXOl().GetHeight() + 2f * num;
		}
		num3 += 4f * num;
		if (TJgy7Bt8Psl.Length > 0)
		{
			foreach (string item2 in p8Fy7oZ3lLr(graphics, "下载地址：" + TJgy7Bt8Psl, ROJy7IojYY6(), base.Width - num2 * 2))
			{
				LauncherDrawingTheme.cAoseO7Jgf(graphics, item2, ROJy7IojYY6(), LauncherDrawingTheme.ebns2DCbOe(), num2, num3, 0.2f * num);
				num3 += ROJy7IojYY6().GetHeight() + 2f * num;
			}
		}
		int num4 = base.Height - kRIy741nxBJ();
		Rectangle rectangle = new Rectangle(num2, num4 - (int)(56f * num), base.Width - num2 * 2, (int)Math.Max(4f, 7f * num));
		if (W3wy7ZTwkRh)
		{
			using (SolidBrush brush2 = new SolidBrush(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 26)))
			{
				using GraphicsPath path2 = LauncherDrawingTheme.AGjsJcoASl(rectangle, 4f * num);
				graphics.FillPath(brush2, path2);
			}
			Rectangle rectangle2 = new Rectangle(rectangle.X, rectangle.Y, Math.Max(2, (int)((double)rectangle.Width * Math.Clamp(NNLy7h6LiB3, 0.0, 1.0))), rectangle.Height);
			using (SolidBrush brush3 = new SolidBrush(LauncherDrawingTheme.JiIsXClNhl()))
			{
				using GraphicsPath path3 = LauncherDrawingTheme.AGjsJcoASl(rectangle2, 4f * num);
				graphics.FillPath(brush3, path3);
			}
			float num5 = (float)rectangle.Y - GXLy77GyXOl().GetHeight() - 8f * num;
			LauncherDrawingTheme.cAoseO7Jgf(graphics, Wfay7UxkVL9, GXLy77GyXOl(), LauncherDrawingTheme.OZ3sQW3yRZ(), num2, num5, 0.2f * num);
			if (sDNy7mMAHQp.Length > 0)
			{
				float num6 = LauncherDrawingTheme.NdAs44SqO3(graphics, sDNy7mMAHQp, ROJy7IojYY6(), 0.2f * num);
				LauncherDrawingTheme.cAoseO7Jgf(graphics, sDNy7mMAHQp, ROJy7IojYY6(), LauncherDrawingTheme.OgassWGul9(), (float)(base.Width - num2) - num6, num5 + 2f * num, 0.2f * num);
			}
			if (NNLy7h6LiB3 > 0.0 && NNLy7h6LiB3 < 1.0)
			{
				LauncherDrawingTheme.cAoseO7Jgf(graphics, (NNLy7h6LiB3 * 100.0).ToString("0") + "%", ROJy7IojYY6(), LauncherDrawingTheme.OgassWGul9(), rectangle.X, (float)(rectangle.Y + rectangle.Height) + 4f * num, 0.2f * num);
			}
			gh6y7ALYq7D = new Rectangle(base.Width - num2 - (int)(112f * num), num4 + (int)(16f * num), (int)(112f * num), (int)(32f * num));
			BCLy767nANh(graphics, gh6y7ALYq7D, "取消下载", P_3: false, IZIy72ivOXu);
			cvby7shvotm = (Id7y7TadAWN = Rectangle.Empty);
			return;
		}
		if (NYHy7tMXcQ3.Length > 0)
		{
			int num7 = num4 - (int)(56f * num);
			List<string> list = p8Fy7oZ3lLr(graphics, NYHy7tMXcQ3, ROJy7IojYY6(), base.Width - num2 * 2);
			float num8 = Math.Max((float)kUty7dCV5Jc() + 8f * num, (float)num7 - (float)list.Count * (ROJy7IojYY6().GetHeight() + 2f * num));
			for (int i = 0; i < list.Count; i++)
			{
				LauncherDrawingTheme.cAoseO7Jgf(graphics, list[i], ROJy7IojYY6(), LauncherDrawingTheme.cGJTPshNmw(), num2, num8 + (float)i * (ROJy7IojYY6().GetHeight() + 2f * num), 0.2f * num);
			}
		}
		int num9 = (int)(112f * num);
		int height = (int)(32f * num);
		Rectangle p_ = new Rectangle(base.Width - num2 - num9, num4 + (int)(16f * num), num9, height);
		Rectangle rectangle3 = new Rectangle(p_.X - (int)(12f * num) - num9, p_.Y, num9, height);
		cvby7shvotm = p_;
		Id7y7TadAWN = rectangle3;
		gh6y7ALYq7D = Rectangle.Empty;
		BCLy767nANh(graphics, p_, kWTy7CbJ5dA, P_3: true, tLVy7QKFy50);
		BCLy767nANh(graphics, rectangle3, "退出", P_3: false, qu5y7NvePcZ);
		LauncherDrawingTheme.cAoseO7Jgf(graphics, "下载到 %TEMP%\\tianji-update，不会改动其它文件", ROJy7IojYY6(), LauncherDrawingTheme.u3jsAEsLPA(), num2, num4 + (int)(26f * num), 0.2f * num);
	}

	private void BCLy767nANh(Graphics P_0, Rectangle P_1, string P_2, bool P_3, bool P_4)
	{
		float num = eMpy78vM0au();
		using SolidBrush brush = new SolidBrush(P_3 ? LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), P_4 ? 60 : 38) : LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), P_4 ? 24 : 10));
		using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(P_1, 8f * num);
		using Pen pen = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), (!P_3) ? (P_4 ? 150 : 90) : (P_4 ? 210 : 150)), Math.Max(1f, num));
		P_0.FillPath(brush, path);
		P_0.DrawPath(pen, path);
		LauncherDrawingTheme.TO0sFCaAyX(P_0, P_2, S5Cy7VkDZOp(), P_3 ? LauncherDrawingTheme.OZ3sQW3yRZ() : LauncherDrawingTheme.zwYsklbTWh(), P_1, 1.1f * num);
	}

	private List<string> p8Fy7oZ3lLr(Graphics P_0, string P_1, Font P_2, float P_3)
	{
		List<string> list = new List<string>();
		string[] array = (P_1 ?? "").Replace("\r\n", "\n").Split('\n');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Length != 0)
			{
				string text2 = "";
				string text3 = text;
				for (int j = 0; j < text3.Length; j++)
				{
					char c = text3[j];
					string text4 = text2 + c;
					if (LauncherDrawingTheme.NdAs44SqO3(P_0, text4, P_2, 0.2f * eMpy78vM0au()) > P_3 && text2.Length > 0)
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
				list.Add("");
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(StartUpdateAsyncStateMachine))]
	private void MVpy7MXNBxk()
	{
		StartUpdateAsyncStateMachine stateMachine = default(StartUpdateAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	private void nqFy7SvGmWU(string P_0, string? url)
	{
		if (base.IsDisposed || base.Disposing)
		{
			return;
		}
		W3wy7ZTwkRh = false;
		NNLy7h6LiB3 = 0.0;
		sDNy7mMAHQp = "";
		Wfay7UxkVL9 = "";
		NYHy7tMXcQ3 = ((P_0.Length > 160) ? (P_0.Substring(0, 160) + "…") : P_0);
		kWTy7CbJ5dA = "重试更新";
		Nbay7wHbF7O = (string.IsNullOrWhiteSpace(url) ? AutoUpdate.FallbackManualUrl() : url);
		if (!base.IsDisposed && !base.Disposing)
		{
			Invalidate();
		}
		string p_ = "自动更新失败，请手动下载：\n" + Nbay7wHbF7O + "\n\n" + P_0;
		try
		{
			ThemedMessageBox.KxVDa71I1h(this, p_, "奶龙微端 · 自动更新失败", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		catch
		{
		}
	}

	private static string MRfy7xTI2db(long P_0)
	{
		if (P_0 < 1048576)
		{
			return ((double)P_0 / 1024.0).ToString("0") + " KB";
		}
		return ((double)P_0 / 1048576.0).ToString("0.0") + " MB";
	}

	private static string h9Py7cSpJXJ(double P_0)
	{
		if (!(P_0 >= 1048576.0))
		{
			return Math.Max(0.0, P_0 / 1024.0).ToString("0") + " KB/s";
		}
		return (P_0 / 1048576.0).ToString("0.0") + " MB/s";
	}

	private void LHYy7rmuPaQ()
	{
		if (Cjky7Rbx0pc != null)
		{
			Wfay7UxkVL9 = "正在取消…";
			try
			{
				Cjky7Rbx0pc.Cancel();
			}
			catch
			{
			}
			Invalidate();
		}
	}

	private void J7Oy75aOWHk()
	{
		if (!W3wy7ZTwkRh)
		{
			base.DialogResult = DialogResult.Cancel;
			Close();
		}
		else
		{
			LHYy7rmuPaQ();
		}
	}

	protected override void OnMouseMove(MouseEventArgs P_0)
	{
		base.OnMouseMove(P_0);
		if (Va4y79AhOmT)
		{
			base.Left += P_0.X - QyWy7kQMsge.X;
			base.Top += P_0.Y - QyWy7kQMsge.Y;
			return;
		}
		bool flag = cvby7shvotm.Contains(P_0.Location);
		bool flag2 = Id7y7TadAWN.Contains(P_0.Location);
		bool flag3 = gh6y7ALYq7D.Contains(P_0.Location);
		if (flag != tLVy7QKFy50 || flag2 != qu5y7NvePcZ || flag3 != IZIy72ivOXu)
		{
			tLVy7QKFy50 = flag;
			qu5y7NvePcZ = flag2;
			IZIy72ivOXu = flag3;
			Cursor = ((flag || flag2 || flag3) ? Cursors.Hand : Cursors.Default);
			Invalidate();
		}
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		base.OnMouseDown(P_0);
		if (P_0.Button == MouseButtons.Left && !cvby7shvotm.Contains(P_0.Location) && !Id7y7TadAWN.Contains(P_0.Location) && !gh6y7ALYq7D.Contains(P_0.Location))
		{
			Va4y79AhOmT = true;
			QyWy7kQMsge = P_0.Location;
		}
	}

	protected override void OnMouseUp(MouseEventArgs P_0)
	{
		base.OnMouseUp(P_0);
		Va4y79AhOmT = false;
		if (cvby7shvotm.Contains(P_0.Location))
		{
			if (!W3wy7ZTwkRh)
			{
				MVpy7MXNBxk();
			}
		}
		else if (!gh6y7ALYq7D.Contains(P_0.Location))
		{
			if (Id7y7TadAWN.Contains(P_0.Location))
			{
				J7Oy75aOWHk();
			}
		}
		else
		{
			LHYy7rmuPaQ();
		}
	}

	protected override bool ProcessDialogKey(Keys P_0)
	{
		if ((P_0 & Keys.KeyCode) != Keys.Escape)
		{
			if ((P_0 & Keys.KeyCode) == Keys.Return && !W3wy7ZTwkRh)
			{
				MVpy7MXNBxk();
				return true;
			}
			return base.ProcessDialogKey(P_0);
		}
		if (W3wy7ZTwkRh)
		{
			LHYy7rmuPaQ();
			return true;
		}
		J7Oy75aOWHk();
		return true;
	}

	protected override void OnFormClosing(FormClosingEventArgs P_0)
	{
		if (W3wy7ZTwkRh && P_0.CloseReason == CloseReason.UserClosing)
		{
			try
			{
				Cjky7Rbx0pc?.Cancel();
			}
			catch
			{
			}
			base.DialogResult = DialogResult.Cancel;
		}
		base.OnFormClosing(P_0);
	}

	[CompilerGenerated]
	private void IcIy7LHmbH6(AutoUpdateProgress P_0)
	{
		if (!base.IsDisposed && !base.Disposing && W3wy7ZTwkRh && P_0.Done >= wOZy7XgQPaR)
		{
			wOZy7XgQPaR = P_0.Done;
			NNLy7h6LiB3 = P_0.Ratio;
			sDNy7mMAHQp = MRfy7xTI2db(P_0.Done) + " / " + MRfy7xTI2db(P_0.Total) + "   ·   " + h9Py7cSpJXJ(P_0.BytesPerSecond);
			if ((DateTime.UtcNow - BaTy7p8fnOX).TotalMilliseconds >= 33.0)
			{
				BaTy7p8fnOX = DateTime.UtcNow;
				Invalidate();
			}
		}
	}

	static RequiredUpdateForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
