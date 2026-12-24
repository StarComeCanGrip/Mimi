using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Server;
using MxClient.UI;

using MxClient.Core.Server.Recovered;
using MxClient.UI.Controls;

namespace MxClient.UI.Recovered;

internal sealed class PlayerBlockListForm : ClientSurfaceForm
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback11_2StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public PlayerBlockListForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num2 = _003C_003E1__state;
			PlayerBlockListForm q72kYFOUS2c9VmiH55A = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num2 != 0)
				{
					awaiter = q72kYFOUS2c9VmiH55A.RdaOCHOQUO().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num2 = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					num2 = (_003C_003E1__state = -1);
				}
				awaiter.GetResult();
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

		static ConstructorCallback11_2StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope11_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int HDSKM5pjTGt;

			public AsyncVoidMethodBuilder dQEKML29cMM;

			public CallbackScope11_0 JkiKM8KhGHf;

			private TaskAwaiter gyqKMODa3Za;

			private void MoveNext()
			{
				int num2 = HDSKM5pjTGt;
				CallbackScope11_0 _003C_003Ec__DisplayClass11_1 = JkiKM8KhGHf;
				try
				{
					TaskAwaiter awaiter;
					if (num2 == 0)
					{
						awaiter = gyqKMODa3Za;
						gyqKMODa3Za = default(TaskAwaiter);
						num2 = (HDSKM5pjTGt = -1);
					}
					else
					{
						_003C_003Ec__DisplayClass11_1.P5MHNFVDMpb.Start();
						awaiter = _003C_003Ec__DisplayClass11_1.aibHN7XbJAF.RdaOCHOQUO().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num2 = (HDSKM5pjTGt = 0);
							gyqKMODa3Za = awaiter;
							dQEKML29cMM.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					HDSKM5pjTGt = -2;
					dQEKML29cMM.SetException(exception);
					return;
				}
				HDSKM5pjTGt = -2;
				dQEKML29cMM.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				dQEKML29cMM.SetStateMachine(P_0);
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

		public ColumnHeader coBHNiFonjV;

		public System.Windows.Forms.Timer P5MHNFVDMpb;

		public PlayerBlockListForm aibHN7XbJAF;

		public CallbackScope11_0()
		{
		}

		static CallbackScope11_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RefreshAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public PlayerBlockListForm _003C_003E4__this;

		private SharedDataPermit _003Cpermit_003E5__2;

		private TaskAwaiter<Dictionary<uint, string>?> _003C_003Eu__1;

		private TaskAwaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			int num2 = _003C_003E1__state;
			PlayerBlockListForm q72kYFOUS2c9VmiH55A = _003C_003E4__this;
			try
			{
				TaskAwaiter<Dictionary<uint, string>> awaiter;
				if (num2 == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<Dictionary<uint, string>>);
					num2 = (_003C_003E1__state = -1);
					goto IL_00bd;
				}
				TaskAwaiter<int> awaiter2;
				if (num2 == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(TaskAwaiter<int>);
					num2 = (_003C_003E1__state = -1);
					goto IL_003b;
				}
				if (q72kYFOUS2c9VmiH55A.pLlO9OY3XX.Enabled)
				{
					q72kYFOUS2c9VmiH55A.pLlO9OY3XX.Enabled = false;
					q72kYFOUS2c9VmiH55A.r4dO12Z78y = "正在同步";
					q72kYFOUS2c9VmiH55A.YQ7OwVMglv();
					_003Cpermit_003E5__2 = q72kYFOUS2c9VmiH55A.eu1OTS4Yt0;
					if ((object)_003Cpermit_003E5__2 != null && !_003Cpermit_003E5__2.GVvyA0fYq1G().IsCancellationRequested)
					{
						awaiter = SharedBlacklist.MhSyNDr0l3m(_003Cpermit_003E5__2, q72kYFOUS2c9VmiH55A.RJMOspqoEY.Token).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_00bd;
						}
						num2 = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					awaiter2 = SharedBlacklist.RefreshAsync(q72kYFOUS2c9VmiH55A.RJMOspqoEY.Token).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num2 = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_003b;
				}
				goto end_IL_0033;
				IL_003b:
				bool flag = awaiter2.GetResult() >= 0;
				goto IL_004b;
				IL_00bd:
				Dictionary<uint, string> result = awaiter.GetResult();
				flag = result != null;
				if (result != null && !_003Cpermit_003E5__2.GVvyA0fYq1G().IsCancellationRequested)
				{
					q72kYFOUS2c9VmiH55A.zuQOpPD8wC = result;
				}
				goto IL_004b;
				IL_004b:
				if (!q72kYFOUS2c9VmiH55A.IsDisposed)
				{
					q72kYFOUS2c9VmiH55A.pLlO9OY3XX.Enabled = true;
					q72kYFOUS2c9VmiH55A.r4dO12Z78y = (flag ? "同步完成" : "同步失败，显示本地缓存");
					q72kYFOUS2c9VmiH55A.uBSOtRNFcU();
				}
				end_IL_0033:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpermit_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpermit_003E5__2 = null;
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

		static RefreshAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly ListView C4wOQX8hSX;

	private readonly Label Yd8ON0FNpq;

	private readonly TextBox fKAO2mVCVN;

	private readonly Button pLlO9OY3XX;

	private readonly List<(uint, string)> L5xOkPDf1k;

	private Dictionary<uint, string> zuQOpPD8wC;

	private readonly CancellationTokenSource RJMOspqoEY;

	private readonly SharedDataPermit? eu1OTS4Yt0;

	private readonly Func<uint, string?> LmrOAkZLjX;

	private string r4dO12Z78y;

	private DateTime? BCVOfGhdeL;

	public PlayerBlockListForm(SharedDataPermit? P_0, Func<uint, string?> localName)
	{
		C4wOQX8hSX = new ListView
		{
			View = View.Details,
			FullRowSelect = true,
			MultiSelect = false,
			HideSelection = false,
			HeaderStyle = ColumnHeaderStyle.Nonclickable,
			ShowItemToolTips = true
		};
		Yd8ON0FNpq = new Label();
		fKAO2mVCVN = new TextBox
		{
			Dock = DockStyle.Top,
			PlaceholderText = "按 QQ 号或游戏名字搜索",
			AccessibleName = "按 QQ 号或游戏名字搜索"
		};
		pLlO9OY3XX = new Button
		{
			Text = "同步名单",
			AutoSize = true
		};
		L5xOkPDf1k = new List<(uint, string)>();
		zuQOpPD8wC = new Dictionary<uint, string>();
		RJMOspqoEY = new CancellationTokenSource();
		r4dO12Z78y = "本地缓存";
		CallbackScope11_0 CS_0024_003C_003E8__locals13 = new CallbackScope11_0();
		CS_0024_003C_003E8__locals13.aibHN7XbJAF = this;
		eu1OTS4Yt0 = P_0;
		LmrOAkZLjX = localName;
		Text = "屏蔽名单 · 奶龙微端";
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(460, 380);
		MinimumSize = new Size(400, 320);
		base.ShowInTaskbar = false;
		base.AutoScaleMode = AutoScaleMode.None;
		Font = new Font("Microsoft YaHei UI", 9f);
		Label value = new Label
		{
			Dock = DockStyle.Top,
			Height = 52,
			Padding = new Padding(10, 8, 10, 0),
			Text = "开启「黑名单避让」后，奶龙会拦截名单内玩家发来和你发给他们的自由对战邀请。"
		};
		Yd8ON0FNpq.Dock = DockStyle.Top;
		Yd8ON0FNpq.Height = 24;
		Yd8ON0FNpq.Padding = new Padding(10, 2, 10, 0);
		Yd8ON0FNpq.ForeColor = SystemColors.GrayText;
		C4wOQX8hSX.Dock = DockStyle.Fill;
		C4wOQX8hSX.Columns.Add("QQ 号", 104);
		CS_0024_003C_003E8__locals13.coBHNiFonjV = C4wOQX8hSX.Columns.Add("洛克ID（游戏名字）", 205);
		C4wOQX8hSX.Columns.Add("屏蔽原因", 95);
		C4wOQX8hSX.ClientSizeChanged += delegate
		{
			CS_0024_003C_003E8__locals13.coBHNiFonjV.Width = Math.Max(120, CS_0024_003C_003E8__locals13.aibHN7XbJAF.C4wOQX8hSX.ClientSize.Width - CS_0024_003C_003E8__locals13.aibHN7XbJAF.C4wOQX8hSX.Columns[0].Width - CS_0024_003C_003E8__locals13.aibHN7XbJAF.C4wOQX8hSX.Columns[2].Width - SystemInformation.VerticalScrollBarWidth - 4);
		};
		C4wOQX8hSX.BorderStyle = BorderStyle.FixedSingle;
		C4wOQX8hSX.TabStop = true;
		fKAO2mVCVN.TextChanged += delegate
		{
			YQ7OwVMglv();
		};
		BufferedFlowLayoutPanel j3cqtMDQZxfY3CEuPaT = new BufferedFlowLayoutPanel
		{
			Dock = DockStyle.Bottom,
			Height = 44,
			Padding = new Padding(8),
			WrapContents = false
		};
		pLlO9OY3XX.Click += [AsyncStateMachine(typeof(ConstructorCallback11_2StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback11_2StateMachine stateMachine = default(ConstructorCallback11_2StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		Button button = new Button
		{
			Text = "关闭",
			AutoSize = true,
			DialogResult = DialogResult.Cancel
		};
		j3cqtMDQZxfY3CEuPaT.Controls.AddRange(new Control[2] { pLlO9OY3XX, button });
		base.Controls.Add(C4wOQX8hSX);
		base.Controls.Add(Yd8ON0FNpq);
		base.Controls.Add(fKAO2mVCVN);
		base.Controls.Add(value);
		base.Controls.Add(j3cqtMDQZxfY3CEuPaT);
		base.CancelButton = button;
		uBSOtRNFcU();
		CS_0024_003C_003E8__locals13.P5MHNFVDMpb = new System.Windows.Forms.Timer
		{
			Interval = 2000
		};
		CS_0024_003C_003E8__locals13.P5MHNFVDMpb.Tick += delegate
		{
			SharedDataPermit? obj = eu1OTS4Yt0;
			if ((object)obj != null && obj.GVvyA0fYq1G().IsCancellationRequested && zuQOpPD8wC.Count > 0)
			{
				zuQOpPD8wC.Clear();
				YQ7OwVMglv();
			}
			if (pLlO9OY3XX.Enabled)
			{
				uBSOtRNFcU(true);
			}
		};
		base.Shown += [AsyncStateMachine(typeof(CallbackScope11_0.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope11_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope11_0.AsyncCallbackStateMachine);
			stateMachine.dQEKML29cMM = AsyncVoidMethodBuilder.Create();
			stateMachine.JkiKM8KhGHf = CS_0024_003C_003E8__locals13;
			stateMachine.HDSKM5pjTGt = -1;
			stateMachine.dQEKML29cMM.Start(ref stateMachine);
		};
		base.FormClosed += delegate
		{
			CS_0024_003C_003E8__locals13.P5MHNFVDMpb.Stop();
		};
		base.Disposed += delegate
		{
			CS_0024_003C_003E8__locals13.P5MHNFVDMpb.Dispose();
			CS_0024_003C_003E8__locals13.aibHN7XbJAF.RJMOspqoEY.Cancel();
			CS_0024_003C_003E8__locals13.aibHN7XbJAF.RJMOspqoEY.Dispose();
		};
	}

	private void uBSOtRNFcU(bool P_0 = false)
	{
		try
		{
			string filePath = SharedBlacklist.FilePath;
			FileInfo fileInfo = new FileInfo(filePath);
			DateTime? dateTime = (fileInfo.Exists ? new DateTime?(fileInfo.LastWriteTimeUtc) : ((DateTime?)null));
			if (P_0 && BCVOfGhdeL == dateTime)
			{
				return;
			}
			object obj = (dateTime.HasValue ? ((object)File.ReadAllLines(filePath)) : ((object)Array.Empty<string>()));
			L5xOkPDf1k.Clear();
			string[] array = (string[])obj;
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length == 0 || text[0] == '#')
				{
					continue;
				}
				int num2 = text.IndexOfAny(new char[3] { ' ', '\t', ',' });
				if (uint.TryParse((num2 < 0) ? text : text.Substring(0, num2), NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result != 0)
				{
					object obj2;
					if (num2 >= 0)
					{
						string text2 = text;
						int num3 = num2 + 1;
						obj2 = text2.Substring(num3, text2.Length - num3).Trim();
					}
					else
					{
						obj2 = "";
					}
					string text3 = (string)obj2;
					if (text3.StartsWith("stall ", StringComparison.Ordinal))
					{
						string text2 = text3;
						text3 = "卡加载 " + text2.Substring(6, text2.Length - 6);
					}
					else if (text3.StartsWith("fleet ", StringComparison.Ordinal))
					{
						string text2 = text3;
						text3 = "车队 " + text2.Substring(6, text2.Length - 6);
					}
					else if (text3.StartsWith("delay ", StringComparison.Ordinal))
					{
						string text2 = text3;
						text3 = "卡秒 " + text2.Substring(6, text2.Length - 6);
					}
					L5xOkPDf1k.Add((result, text3));
				}
			}
			BCVOfGhdeL = dateTime;
			if (P_0)
			{
				r4dO12Z78y = (dateTime.HasValue ? "后台已同步" : "本地缓存");
			}
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			bool flag = default(bool);
			if (!(ex is IOException) && !(ex is UnauthorizedAccessException))
			{
				flag = false;
			}
			else
			{
				flag = true;
			}
			return flag;
		}).Invoke())
		{
			r4dO12Z78y = "本地名单读取失败";
		}
		YQ7OwVMglv();
	}

	private void YQ7OwVMglv()
	{
		string text = fKAO2mVCVN.Text.Trim();
		string text2 = ((C4wOQX8hSX.SelectedItems.Count > 0) ? C4wOQX8hSX.SelectedItems[0].Name : null);
		C4wOQX8hSX.BeginUpdate();
		try
		{
			C4wOQX8hSX.Items.Clear();
			foreach (var item in L5xOkPDf1k)
			{
				string text3 = item.Item1.ToString(CultureInfo.InvariantCulture);
				SharedDataPermit? obj = eu1OTS4Yt0;
				string text4 = (((object)obj != null && !obj.GVvyA0fYq1G().IsCancellationRequested) ? zuQOpPD8wC.GetValueOrDefault(item.Item1) : null);
				if (text4 == null)
				{
					text4 = LmrOAkZLjX(item.Item1);
				}
				if (!text3.Contains(text, StringComparison.Ordinal))
				{
					if (text4 == null)
					{
						continue;
					}
					if (!text4.Contains(text, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
				}
				ListViewItem listViewItem = new ListViewItem(new string[3]
				{
					text3,
					string.IsNullOrWhiteSpace(text4) ? "暂无昵称" : text4,
					item.Item2
				})
				{
					Name = text3,
					ToolTipText = (text4 ?? "")
				};
				C4wOQX8hSX.Items.Add(listViewItem);
				if (text3 == text2)
				{
					listViewItem.Selected = true;
				}
			}
		}
		finally
		{
			C4wOQX8hSX.EndUpdate();
		}
		DateTime? bCVOfGhdeL = BCVOfGhdeL;
		object obj2;
		if (bCVOfGhdeL.HasValue)
		{
			DateTime valueOrDefault = bCVOfGhdeL.GetValueOrDefault();
			obj2 = $" · {valueOrDefault.ToLocalTime():HH:mm:ss}";
		}
		else
		{
			obj2 = "";
		}
		string value = (string)obj2;
		Yd8ON0FNpq.Text = $"{r4dO12Z78y}{value} · 共 {L5xOkPDf1k.Count} 条" + ((text.Length > 0) ? $" · 匹配 {C4wOQX8hSX.Items.Count} 条" : "");
	}

	[AsyncStateMachine(typeof(RefreshAsyncStateMachine))]
	private Task RdaOCHOQUO()
	{
		RefreshAsyncStateMachine stateMachine = default(RefreshAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[CompilerGenerated]
	private void X1iOhf6xy9(object? _, EventArgs P_1)
	{
		YQ7OwVMglv();
	}

	[CompilerGenerated]
	[AsyncStateMachine(typeof(ConstructorCallback11_2StateMachine))]
	private void DxROXWrRL7(object? _, EventArgs P_1)
	{
		ConstructorCallback11_2StateMachine stateMachine = default(ConstructorCallback11_2StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	private void GBIOR3wYSB(object? _, EventArgs P_1)
	{
		SharedDataPermit? obj = eu1OTS4Yt0;
		if ((object)obj != null && obj.GVvyA0fYq1G().IsCancellationRequested && zuQOpPD8wC.Count > 0)
		{
			zuQOpPD8wC.Clear();
			YQ7OwVMglv();
		}
		if (pLlO9OY3XX.Enabled)
		{
			uBSOtRNFcU(true);
		}
	}

	static PlayerBlockListForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
