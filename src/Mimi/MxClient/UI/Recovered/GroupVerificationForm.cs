using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.UI;

using MxClient.UI.Theming;
using MxClient.Core.Server.Recovered;
using MxClient.UI.Controls;


namespace MxClient.UI.Recovered;

internal sealed class GroupVerificationForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope17_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int n1JK8rnwMPp;

			public AsyncVoidMethodBuilder tNmK85SpjaP;

			public CallbackScope17_0 jCiK8LKxTw3;

			private TaskAwaiter rG1K88ytw6r;

			private void MoveNext()
			{
				int num2 = n1JK8rnwMPp;
				CallbackScope17_0 _003C_003Ec__DisplayClass17_2 = jCiK8LKxTw3;
				try
				{
					TaskAwaiter awaiter;
					if (num2 == 0)
					{
						awaiter = rG1K88ytw6r;
						rG1K88ytw6r = default(TaskAwaiter);
						num2 = (n1JK8rnwMPp = -1);
					}
					else
					{
						awaiter = _003C_003Ec__DisplayClass17_2.VdW0nwJhNT9.lULynHZpvA0().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num2 = (n1JK8rnwMPp = 0);
							rG1K88ytw6r = awaiter;
							tNmK85SpjaP.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					n1JK8rnwMPp = -2;
					tNmK85SpjaP.SetException(exception);
					return;
				}
				n1JK8rnwMPp = -2;
				tNmK85SpjaP.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				tNmK85SpjaP.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine2 : IAsyncStateMachine
		{
			public int qKJK8Dn3QZe;

			public AsyncVoidMethodBuilder kxOK8JaqZnW;

			public CallbackScope17_0 n9gK8dRMnRY;

			private TaskAwaiter sfbK8YvM0w4;

			private void MoveNext()
			{
				int num2 = qKJK8Dn3QZe;
				CallbackScope17_0 _003C_003Ec__DisplayClass17_2 = n9gK8dRMnRY;
				try
				{
					TaskAwaiter awaiter;
					if (num2 != 0)
					{
						awaiter = _003C_003Ec__DisplayClass17_2.VdW0nwJhNT9.lULynHZpvA0().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num2 = (qKJK8Dn3QZe = 0);
							sfbK8YvM0w4 = awaiter;
							kxOK8JaqZnW.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = sfbK8YvM0w4;
						sfbK8YvM0w4 = default(TaskAwaiter);
						num2 = (qKJK8Dn3QZe = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					qKJK8Dn3QZe = -2;
					kxOK8JaqZnW.SetException(exception);
					return;
				}
				qKJK8Dn3QZe = -2;
				kxOK8JaqZnW.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				kxOK8JaqZnW.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine2()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public GroupVerificationForm VdW0nwJhNT9;

		public AppConfig zGu0nC04rNk;

		public CallbackScope17_0()
		{
		}

		static CallbackScope17_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope17_1
	{
		public BufferedPanel ifu0nXmBmIh;

		public CallbackScope17_1()
		{
		}

		static CallbackScope17_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public BufferedPanel M160nQt4tOq;

		public CallbackScope18_0()
		{
		}

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SubmitAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public GroupVerificationForm _003C_003E4__this;

		private TaskAwaiter<(bool Ok, string Message, bool NetworkError)> _003C_003Eu__1;

		private void MoveNext()
		{
			int num2 = _003C_003E1__state;
			GroupVerificationForm uEc6bTy71GRyt5YOPu8v = _003C_003E4__this;
			try
			{
				if (num2 != 0)
				{
					Button b9syn5vExfM = uEc6bTy71GRyt5YOPu8v.B9syn5vExfM;
					bool enabled = (uEc6bTy71GRyt5YOPu8v.mwFyn8R7oNj.Enabled = false);
					b9syn5vExfM.Enabled = enabled;
					goto IL_0304;
				}
				goto IL_0316;
				IL_0316:
				int num3 = 10;
				while (true)
				{
					switch (num3)
					{
					case 990:
						break;
					case 10:
						try
						{
							TaskAwaiter<(bool, string, bool)> awaiter;
							if (num2 == 0)
							{
								awaiter = _003C_003Eu__1;
								_003C_003Eu__1 = default(TaskAwaiter<(bool, string, bool)>);
								num2 = (_003C_003E1__state = -1);
								goto IL_00cd;
							}
							if (!uint.TryParse(uEc6bTy71GRyt5YOPu8v.wphynxZt8ji.Text.Trim(), out var result))
							{
								goto IL_01f6;
							}
							if (result == 0)
							{
								goto IL_01f6;
							}
							string text = uEc6bTy71GRyt5YOPu8v.udlyncwq1xw.Text.Trim();
							if (text.Length >= 4)
							{
								awaiter = GroupVerificationClient.JPTypr4ZhwI(uEc6bTy71GRyt5YOPu8v.lW1ynSGgess, result, text, CancellationToken.None).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num2 = (_003C_003E1__state = 0);
									_003C_003Eu__1 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								goto IL_00cd;
							}
							uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.ForeColor = o0UynotZFNB;
							uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.Text = "请填写群公告里的口令。";
							goto end_IL_0059;
							IL_0151:
							string text2;
							uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.Text = text2;
							bool flag2;
							bool flag3;
							if (flag2)
							{
								uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.ForeColor = SDqynMFNYCj;
								uEc6bTy71GRyt5YOPu8v.DialogResult = DialogResult.OK;
								uEc6bTy71GRyt5YOPu8v.Close();
							}
							else
							{
								uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.ForeColor = o0UynotZFNB;
								if (flag3)
								{
									uEc6bTy71GRyt5YOPu8v.nDcynL6uuGB.Focus();
								}
							}
							goto end_IL_0059;
							IL_01f6:
							uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.ForeColor = o0UynotZFNB;
							uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.Text = "请填写正确的 QQ 号。";
							goto end_IL_0059;
							IL_00cd:
							(flag2, text2, flag3) = awaiter.GetResult();
							if (flag2)
							{
								goto IL_0151;
							}
							if (!text2.Contains("不在奶龙微端群里"))
							{
								goto IL_0151;
							}
							uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.ForeColor = o0UynotZFNB;
							uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.Text = text2 + "（退群后名单会移除，需要重新加群）";
							end_IL_0059:;
						}
						catch (Exception ex)
						{
							uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.ForeColor = o0UynotZFNB;
							uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.Text = "验证异常：" + ex.Message;
						}
						finally
						{
							if (num2 < 0)
							{
								Button b9syn5vExfM2 = uEc6bTy71GRyt5YOPu8v.B9syn5vExfM;
								bool enabled = (uEc6bTy71GRyt5YOPu8v.mwFyn8R7oNj.Enabled = true);
								b9syn5vExfM2.Enabled = enabled;
							}
						}
						goto end_IL_0025;
					default:
						goto end_IL_0032;
					case 2:
						goto IL_031d;
					case 0:
						goto end_IL_0025;
					}
					continue;
					end_IL_0032:
					break;
				}
				goto IL_0304;
				IL_0304:
				uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.ForeColor = FMjyn6etIpe;
				goto IL_031d;
				IL_031d:
				uEc6bTy71GRyt5YOPu8v.ocBynrmBHV3.Text = "正在验证…";
				goto IL_0316;
				end_IL_0025:;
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
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		static SubmitAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Color ka8ynuvnkjl;

	private static readonly Color lVQynKiUeeL;

	private static readonly Color OgUynPu9nCH;

	private static readonly Color RrkynGlowvf;

	private static readonly Color FMjyn6etIpe;

	private static readonly Color o0UynotZFNB;

	private static readonly Color SDqynMFNYCj;

	private readonly AppConfig lW1ynSGgess;

	private readonly TextBox wphynxZt8ji;

	private readonly TextBox udlyncwq1xw;

	private readonly Label ocBynrmBHV3;

	private readonly Button B9syn5vExfM;

	private readonly Button nDcynL6uuGB;

	private readonly Button mwFyn8R7oNj;

	private readonly Func<uint> irKynOeSTCE;

#if DEBUG
	internal bool DebugModeRequested { get; private set; }

	internal void EnableDebugEntry()
	{
		ClientSize = new Size(ClientSize.Width, 382);
		var debugButton = new Button
		{
			Name = "debugModeButton",
			Text = "调试模式 · 进入主界面",
			AccessibleDescription = "仅 Debug 构建可用，不保存群验证状态。",
			TabIndex = 5
		};
		mATynbpRVIa(debugButton, Color.FromArgb(242, 245, 248), RrkynGlowvf, 22, 330, 416, 36);
		debugButton.Click += (_, _) =>
		{
			DebugModeRequested = true;
			DialogResult = DialogResult.Ignore;
			Close();
		};
		Controls.Add(debugButton);
	}
#endif

	public GroupVerificationForm(AppConfig P_0, Func<uint> P_1)
	{
		wphynxZt8ji = new TextBox();
		udlyncwq1xw = new TextBox();
		ocBynrmBHV3 = new Label();
		B9syn5vExfM = new Button();
		nDcynL6uuGB = new Button();
		mwFyn8R7oNj = new Button();
		CallbackScope17_0 CS_0024_003C_003E8__locals20 = new CallbackScope17_0();
		CS_0024_003C_003E8__locals20.zGu0nC04rNk = P_0;
		CS_0024_003C_003E8__locals20.VdW0nwJhNT9 = this;
		CallbackScope17_1 CS_0024_003C_003E8__locals12 = new CallbackScope17_1();
		lW1ynSGgess = CS_0024_003C_003E8__locals20.zGu0nC04rNk;
		irKynOeSTCE = P_1;
		Text = "奶龙微端 · 群验证";
		base.FormBorderStyle = FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.StartPosition = FormStartPosition.CenterScreen;
		base.ClientSize = new Size(460, 330);
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		Font = ClientThemeManager.xkcyEbAWtZs;
		DoubleBuffered = true;
		CS_0024_003C_003E8__locals12.ifu0nXmBmIh = new BufferedPanel
		{
			Dock = DockStyle.Top,
			Height = 78
		};
		CS_0024_003C_003E8__locals12.ifu0nXmBmIh.Paint += delegate(object? _, PaintEventArgs e)
		{
			if (!ClientSkinPalette.HasSkin)
			{
				using LinearGradientBrush brush = new LinearGradientBrush(CS_0024_003C_003E8__locals12.ifu0nXmBmIh.ClientRectangle, ka8ynuvnkjl, lVQynKiUeeL, LinearGradientMode.Horizontal);
				e.Graphics.FillRectangle(brush, CS_0024_003C_003E8__locals12.ifu0nXmBmIh.ClientRectangle);
			}
			else
			{
				ClientSkinPalette.DrawSurface(e.Graphics, CS_0024_003C_003E8__locals12.ifu0nXmBmIh.ClientRectangle, ClientSkinPalette.Panel, ClientSkinPalette.Radius);
			}
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using Font font = new Font("Microsoft YaHei UI", 15f, FontStyle.Bold);
			using SolidBrush brush2 = new SolidBrush(ClientSkinPalette.HasSkin ? ClientSkinPalette.Text : Color.White);
			e.Graphics.DrawString("奶龙微端", font, brush2, 20f, 14f);
			using Font font2 = new Font("Microsoft YaHei UI", 8.5f);
			using SolidBrush brush3 = new SolidBrush(ClientSkinPalette.HasSkin ? ClientSkinPalette.Muted : Color.FromArgb(200, 220, 240));
			e.Graphics.DrawString("QQ 群专属 · 验证后才能使用", font2, brush3, 22f, 47f);
			using Font font3 = new Font("Microsoft YaHei UI", 8f);
			string text = "v" + Application.ProductVersion;
			SizeF sizeF = e.Graphics.MeasureString(text, font3);
			using SolidBrush brush4 = new SolidBrush(ClientSkinPalette.HasSkin ? ClientSkinPalette.Muted : Color.FromArgb(158, 186, 212));
			e.Graphics.DrawString(text, font3, brush4, (float)CS_0024_003C_003E8__locals12.ifu0nXmBmIh.Width - sizeF.Width - 18f, 16f);
		};
		base.Controls.Add(CS_0024_003C_003E8__locals12.ifu0nXmBmIh);
		Label value = new Label
		{
			Text = "请输入群公告里的口令（管理员每天更新）",
			Left = 22,
			Top = 92,
			Width = 420,
			Height = 22,
			ForeColor = FMjyn6etIpe,
			BackColor = Color.Transparent
		};
		base.Controls.Add(value);
		Control value2 = bAJy7zP6lxi("QQ 号", wphynxZt8ji, "你的 QQ 号", 120);
		Control value3 = bAJy7zP6lxi("群口令", udlyncwq1xw, "口令（区分大小写）", 166);
		base.Controls.Add(value2);
		base.Controls.Add(value3);
		ocBynrmBHV3.Left = 22;
		ocBynrmBHV3.Top = 208;
		ocBynrmBHV3.Width = 420;
		ocBynrmBHV3.Height = 34;
		ocBynrmBHV3.ForeColor = FMjyn6etIpe;
		ocBynrmBHV3.BackColor = Color.Transparent;
		base.Controls.Add(ocBynrmBHV3);
		B9syn5vExfM.Text = "验证并进入";
		mATynbpRVIa(B9syn5vExfM, OgUynPu9nCH, Color.White, 22, 252, 140, 36);
		B9syn5vExfM.Click += [AsyncStateMachine(typeof(CallbackScope17_0.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope17_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope17_0.AsyncCallbackStateMachine);
			stateMachine.tNmK85SpjaP = AsyncVoidMethodBuilder.Create();
			stateMachine.jCiK8LKxTw3 = CS_0024_003C_003E8__locals20;
			stateMachine.n1JK8rnwMPp = -1;
			stateMachine.tNmK85SpjaP.Start(ref stateMachine);
		};
		nDcynL6uuGB.Text = "加入 QQ 群";
		mATynbpRVIa(nDcynL6uuGB, Color.FromArgb(242, 245, 248), RrkynGlowvf, 172, 252, 170, 36);
		nDcynL6uuGB.Click += delegate
		{
			CS_0024_003C_003E8__locals20.VdW0nwJhNT9.MYhyngCkhRI();
		};
		mwFyn8R7oNj.Text = "重试";
		mATynbpRVIa(mwFyn8R7oNj, Color.FromArgb(242, 245, 248), RrkynGlowvf, 352, 252, 86, 36);
		mwFyn8R7oNj.Click += [AsyncStateMachine(typeof(CallbackScope17_0.AsyncCallbackStateMachine2))] (object? _, EventArgs _) =>
		{
			CallbackScope17_0.AsyncCallbackStateMachine2 stateMachine = default(CallbackScope17_0.AsyncCallbackStateMachine2);
			stateMachine.kxOK8JaqZnW = AsyncVoidMethodBuilder.Create();
			stateMachine.n9gK8dRMnRY = CS_0024_003C_003E8__locals20;
			stateMachine.qKJK8Dn3QZe = -1;
			stateMachine.kxOK8JaqZnW.Start(ref stateMachine);
		};
		base.Controls.Add(B9syn5vExfM);
		base.Controls.Add(nDcynL6uuGB);
		base.Controls.Add(mwFyn8R7oNj);
		Label value4 = new Label
		{
			Text = "群号 " + CommunityLinks.DefaultGroupNumber + " · 验证记录保存 7 天，换电脑需重新验证",
			Left = 22,
			Top = 298,
			Width = 420,
			Height = 20,
			ForeColor = Color.FromArgb(154, 154, 154),
			BackColor = Color.Transparent
		};
		base.Controls.Add(value4);
		CS_0024_003C_003E8__locals12.ifu0nXmBmIh.BringToFront();
		base.AcceptButton = B9syn5vExfM;
		base.ActiveControl = wphynxZt8ji;
		base.Shown += delegate
		{
			if (CS_0024_003C_003E8__locals20.zGu0nC04rNk.AccessVerifiedQq == 0)
			{
				uint num3 = CS_0024_003C_003E8__locals20.VdW0nwJhNT9.irKynOeSTCE();
				if (num3 != 0)
				{
					CS_0024_003C_003E8__locals20.VdW0nwJhNT9.wphynxZt8ji.Text = num3.ToString();
				}
			}
			else
			{
				CS_0024_003C_003E8__locals20.VdW0nwJhNT9.wphynxZt8ji.Text = CS_0024_003C_003E8__locals20.zGu0nC04rNk.AccessVerifiedQq.ToString();
			}
		};
	}

	private Control bAJy7zP6lxi(string P_0, TextBox P_1, string P_2, int P_3)
	{
		CallbackScope18_0 CS_0024_003C_003E8__locals6 = new CallbackScope18_0();
		BufferedPanel obj = new BufferedPanel
		{
			Left = 22,
			Top = P_3,
			Width = 416,
			Height = 38,
			BackColor = Color.Transparent,
			Controls = { (Control?)new Label
			{
				Text = P_0,
				Left = 0,
				Top = 9,
				Width = 70,
				Height = 22,
				ForeColor = RrkynGlowvf,
				BackColor = Color.Transparent
			} }
		};
		CS_0024_003C_003E8__locals6.M160nQt4tOq = new BufferedPanel
		{
			Left = 74,
			Top = 0,
			Width = 342,
			Height = 36,
			BackColor = Color.White,
			Padding = new Padding(10, 8, 10, 8)
		};
		CS_0024_003C_003E8__locals6.M160nQt4tOq.Paint += delegate(object? _, PaintEventArgs e)
		{
			using Pen pen = new Pen(Color.FromArgb(213, 218, 224));
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using GraphicsPath path = sllynyRfqDq(new Rectangle(0, 0, CS_0024_003C_003E8__locals6.M160nQt4tOq.Width - 1, CS_0024_003C_003E8__locals6.M160nQt4tOq.Height - 1), 8);
			e.Graphics.DrawPath(pen, path);
		};
		P_1.BorderStyle = BorderStyle.None;
		P_1.Font = new Font("Microsoft YaHei UI", 10f);
		P_1.Dock = DockStyle.Fill;
		P_1.PlaceholderText = P_2;
		P_1.BackColor = Color.White;
		CS_0024_003C_003E8__locals6.M160nQt4tOq.Controls.Add(P_1);
		obj.Controls.Add(CS_0024_003C_003E8__locals6.M160nQt4tOq);
		return obj;
	}

	private static void mATynbpRVIa(Button P_0, Color P_1, Color P_2, int P_3, int P_4, int P_5, int P_6)
	{
		P_0.Left = P_3;
		P_0.Top = P_4;
		P_0.Width = P_5;
		P_0.Height = P_6;
		P_0.FlatStyle = FlatStyle.Flat;
		P_0.FlatAppearance.BorderSize = ((!(P_1 == OgUynPu9nCH)) ? 1 : 0);
		P_0.FlatAppearance.BorderColor = Color.FromArgb(208, 215, 222);
		P_0.BackColor = P_1;
		P_0.ForeColor = P_2;
		P_0.Font = new Font("Microsoft YaHei UI", 9.5f, (P_1 == OgUynPu9nCH) ? FontStyle.Bold : FontStyle.Regular);
		P_0.Cursor = Cursors.Hand;
	}

	private static GraphicsPath sllynyRfqDq(Rectangle P_0, int P_1)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int num = P_1 * 2;
		graphicsPath.AddArc(P_0.X, P_0.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(P_0.X, P_0.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	[SpecialName]
	private static string gFByn0wA76R()
	{
		return CommunityLinks.ResolveInvitation(MxClient.Startup.ApplicationStartup.GetConfig());
	}

	private void MYhyngCkhRI()
	{
		try
		{
			Process.Start(new ProcessStartInfo(gFByn0wA76R())
			{
				UseShellExecute = true
			});
		}
		catch
		{
			ocBynrmBHV3.ForeColor = o0UynotZFNB;
			ocBynrmBHV3.Text = "打不开链接：" + gFByn0wA76R();
		}
	}

	[AsyncStateMachine(typeof(SubmitAsyncStateMachine))]
	private Task lULynHZpvA0()
	{
		SubmitAsyncStateMachine stateMachine = default(SubmitAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	static GroupVerificationForm()
	{
		int num = 5;
		while (true)
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
			while (true)
			{
				while (true)
				{
					ka8ynuvnkjl = Color.FromArgb(27, 43, 60);
					lVQynKiUeeL = Color.FromArgb(46, 90, 125);
					while (true)
					{
						IL_0062:
						OgUynPu9nCH = Color.FromArgb(46, 139, 224);
						while (true)
						{
							IL_0081:
							RrkynGlowvf = Color.FromArgb(43, 43, 43);
							num = 12;
							while (true)
							{
								switch (num)
								{
								case 993:
									break;
								case 3:
									return;
								case 2:
									goto end_IL_000a;
								case 0:
									goto IL_0062;
								case 4:
									goto end_IL_003b;
								default:
									goto IL_0081;
								case 5:
									goto end_IL_007a;
								case 12:
									FMjyn6etIpe = Color.FromArgb(122, 122, 122);
									o0UynotZFNB = Color.FromArgb(192, 58, 58);
									SDqynMFNYCj = Color.FromArgb(30, 142, 62);
									return;
								}
								continue;
								end_IL_000a:
								break;
							}
							break;
						}
						break;
					}
					continue;
					end_IL_003b:
					break;
				}
				continue;
				end_IL_007a:
				break;
			}
		}
	}
}
