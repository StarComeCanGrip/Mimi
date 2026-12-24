using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Pet.Recovered;
using MxClient.UI.Controls;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class MicroOperationAssistantForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int VOMKLjF4iqE;

			public AsyncVoidMethodBuilder Ii9KLZvTyP5;

			public CallbackScope42_0 rItKLUXJnoF;

			private TaskAwaiter zTyKLmA77VJ;

			private void MoveNext()
			{
				int num = VOMKLjF4iqE;
				CallbackScope42_0 callbackScope42_ = rItKLUXJnoF;
				try
				{
					TaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = zTyKLmA77VJ;
						zTyKLmA77VJ = default(TaskAwaiter);
						VOMKLjF4iqE = -1;
					}
					else
					{
						awaiter = callbackScope42_.eXD0e9B8D7i.gdyyOHVR7rC().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							VOMKLjF4iqE = 0;
							zTyKLmA77VJ = awaiter;
							Ii9KLZvTyP5.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					VOMKLjF4iqE = -2;
					Ii9KLZvTyP5.SetException(exception);
					return;
				}
				VOMKLjF4iqE = -2;
				Ii9KLZvTyP5.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				Ii9KLZvTyP5.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine2 : IAsyncStateMachine
		{
			public int DQpKLwwgcik;

			public AsyncVoidMethodBuilder hC7KLC0A6wa;

			public CallbackScope42_0 Dt4KLhXQXo2;

			public SpecialRoutineSelection jVUKLXqPmpp;

			private TaskAwaiter aDuKLRCQ1KM;

			private void MoveNext()
			{
				int num = DQpKLwwgcik;
				CallbackScope42_0 callbackScope42_ = Dt4KLhXQXo2;
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						callbackScope42_.eXD0e9B8D7i.MGuyOdkJhwh = jVUKLXqPmpp;
						callbackScope42_.eXD0e9B8D7i.Preferences = callbackScope42_.eXD0e9B8D7i.Preferences with
						{
							SpecialTab = true,
							Special = new SpecialRoutineChoice(jVUKLXqPmpp.w4RyDB39V10().Kind, jVUKLXqPmpp.Pet.ra7yDyceQux())
						};
						awaiter = callbackScope42_.eXD0e9B8D7i.nQQyO0yREop().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							DQpKLwwgcik = 0;
							aDuKLRCQ1KM = awaiter;
							hC7KLC0A6wa.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = aDuKLRCQ1KM;
						aDuKLRCQ1KM = default(TaskAwaiter);
						DQpKLwwgcik = -1;
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					DQpKLwwgcik = -2;
					hC7KLC0A6wa.SetException(exception);
					return;
				}
				DQpKLwwgcik = -2;
				hC7KLC0A6wa.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				hC7KLC0A6wa.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine2()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public MicroOperationAssistantForm eXD0e9B8D7i;

		public Func<Task<bool>> v3G0ekUrnUM;

		internal Label ihd0eXbUuee(string text, int x, int y, int width, int height)
		{
			return new Label
			{
				Text = text,
				Bounds = new Rectangle(x, y, width, height),
				TextAlign = ContentAlignment.MiddleLeft,
				ForeColor = Color.FromArgb(51, 51, 51),
				Font = eXD0e9B8D7i.Font
			};
		}

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_1
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int FpbKLNXfZAC;

			public AsyncVoidMethodBuilder rKrKL2DJ3pL;

			public CallbackScope42_1 MXvKL9ZeJxZ;

			private TaskAwaiter<bool> DFTKLkTaOqU;

			private void MoveNext()
			{
				int num = FpbKLNXfZAC;
				CallbackScope42_1 callbackScope42_ = MXvKL9ZeJxZ;
				try
				{
					TaskAwaiter<bool> awaiter;
					bool enabled;
					if (num != 0)
					{
						OutlinedActionButton outlinedActionButton = callbackScope42_.Unu0eToV2Hj;
						ComboBox sIvyOFFCsuS = callbackScope42_.Fx70e1YbhWF.eXD0e9B8D7i.SIvyOFFCsuS;
						ComboBox beSyO7MtM3l = callbackScope42_.Fx70e1YbhWF.eXD0e9B8D7i.BeSyO7MtM3l;
						NumericUpDown bBoyOnvAFAt = callbackScope42_.Fx70e1YbhWF.eXD0e9B8D7i.BBoyOnvAFAt;
						bool flag = (callbackScope42_.Fx70e1YbhWF.eXD0e9B8D7i.udRyOlRZKnn.Enabled = false);
						bool flag3 = flag;
						flag = (bBoyOnvAFAt.Enabled = flag3);
						bool flag5 = flag;
						flag = (beSyO7MtM3l.Enabled = flag5);
						bool flag7 = flag;
						flag = (sIvyOFFCsuS.Enabled = flag7);
						enabled = flag;
						outlinedActionButton.Enabled = enabled;
						callbackScope42_.Fx70e1YbhWF.eXD0e9B8D7i.EqhyOVW5S9x.Text = "正在刷新队伍…";
						enabled = callbackScope42_.Fx70e1YbhWF.v3G0ekUrnUM != null;
						if (!enabled)
						{
							goto IL_0174;
						}
						awaiter = callbackScope42_.Fx70e1YbhWF.v3G0ekUrnUM().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							FpbKLNXfZAC = 0;
							DFTKLkTaOqU = awaiter;
							rKrKL2DJ3pL.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = DFTKLkTaOqU;
						DFTKLkTaOqU = default(TaskAwaiter<bool>);
						FpbKLNXfZAC = -1;
					}
					enabled = awaiter.GetResult();
					goto IL_0174;
					IL_0174:
					bool flag9 = enabled;
					if (!callbackScope42_.Fx70e1YbhWF.eXD0e9B8D7i.IsDisposed)
					{
						callbackScope42_.Fx70e1YbhWF.eXD0e9B8D7i.HyWy8zwQgsq(flag9 ? "队伍已刷新。" : "暂时无法刷新，可继续使用当前队伍。");
						OutlinedActionButton outlinedActionButton2 = callbackScope42_.Unu0eToV2Hj;
						bool flag = (callbackScope42_.Fx70e1YbhWF.eXD0e9B8D7i.SIvyOFFCsuS.Enabled = true);
						enabled = flag;
						outlinedActionButton2.Enabled = enabled;
					}
				}
				catch (Exception exception)
				{
					FpbKLNXfZAC = -2;
					rKrKL2DJ3pL.SetException(exception);
					return;
				}
				FpbKLNXfZAC = -2;
				rKrKL2DJ3pL.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				rKrKL2DJ3pL.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public OutlinedActionButton Unu0eToV2Hj;

		public TabPage F1y0eAZRU0W;

		public CallbackScope42_0 Fx70e1YbhWF;

		static CallbackScope42_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_0
	{
		public MicroOperationPet DMF0ez98CyG;

		static CallbackScope43_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ExecuteAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public MicroOperationAssistantForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MicroOperationAssistantForm microOperationAssistantForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_0187;
				}
				if (microOperationAssistantForm.SIvyOFFCsuS.SelectedItem is MicroOperationPet microOperationPet && microOperationAssistantForm.BeSyO7MtM3l.SelectedItem is MicroOperationSkill microOperationSkill && microOperationSkill.fXNyDOtkdRp() != 0)
				{
					microOperationAssistantForm.MGuyOdkJhwh = null;
					microOperationAssistantForm.Slot = microOperationPet.Slot;
					microOperationAssistantForm.g9HyO64YSMK(microOperationPet.i0AyOfaZefv());
					microOperationAssistantForm.mP2yOStMpxq(microOperationSkill.Id);
					microOperationAssistantForm.bDZyOrpSbfg((int)microOperationAssistantForm.BBoyOnvAFAt.Value);
					microOperationAssistantForm.cwayO8Cfcmp(microOperationAssistantForm.f7HyOa8fhSx.Checked);
					microOperationAssistantForm.Preferences = microOperationAssistantForm.Preferences with
					{
						SpecialTab = false,
						Common = ((microOperationPet.ra7yDyceQux() == 0) ? null : new CommonRoutineChoice(microOperationPet.i0AyOfaZefv(), microOperationPet.ra7yDyceQux(), microOperationSkill.Id, microOperationAssistantForm.OopyOcErXK4(), microOperationAssistantForm.xWhyOLFV2p0()))
					};
					awaiter = microOperationAssistantForm.nQQyO0yREop().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0187;
				}
				goto end_IL_000f;
				IL_0187:
				awaiter.GetResult();
				end_IL_000f:;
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

		static ExecuteAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RunSelectionAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public MicroOperationAssistantForm _003C_003E4__this;

		private string _003Ctitle_003E5__2;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MicroOperationAssistantForm microOperationAssistantForm = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Ctitle_003E5__2 = microOperationAssistantForm.Text;
					microOperationAssistantForm.Text = _003Ctitle_003E5__2 + " · 执行中";
					microOperationAssistantForm.ONdyOeopdgk.Enabled = false;
				}
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = microOperationAssistantForm.akAyO4Fg3HS(microOperationAssistantForm).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
				}
				finally
				{
					if (num < 0 && !microOperationAssistantForm.IsDisposed && !microOperationAssistantForm.Disposing)
					{
						microOperationAssistantForm.Text = _003Ctitle_003E5__2;
						microOperationAssistantForm.ONdyOeopdgk.Enabled = true;
						microOperationAssistantForm.HyWy8zwQgsq();
						microOperationAssistantForm.fNYyOij1ZXw.v9nyd3nGYRE();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctitle_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctitle_003E5__2 = null;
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

		static RunSelectionAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Func<IReadOnlyList<MicroOperationPet>> AEbyOYgQh35;

	private readonly Func<MicroOperationAssistantForm, Task> akAyO4Fg3HS;

	private readonly TabControl ONdyOeopdgk;

	private readonly SpecialRoutinePanel fNYyOij1ZXw;

	private readonly ComboBox SIvyOFFCsuS;

	private readonly ComboBox BeSyO7MtM3l;

	private readonly NumericUpDown BBoyOnvAFAt;

	private readonly CheckBox f7HyOa8fhSx;

	private readonly Label wS1yO3G6gJS;

	private readonly Label EqhyOVW5S9x;

	private readonly Button udRyOlRZKnn;

	private readonly ToolTip W77yOIcmJKm;

	private int bXByOWDXuvI;

	private CommonRoutineChoice? toKyOqXhJBi;

	public RoutinePreferences Preferences { get; private set; }

	public int Slot { get; private set; }

	[CompilerGenerated]
	private int SyxyOj72Nb8;

	[CompilerGenerated]
	private ushort TL3yOZDsLDB;

	[CompilerGenerated]
	private int IjsyOUphY6v;

	[CompilerGenerated]
	private bool GVfyOmBC7cd;

	public SpecialRoutineSelection? MGuyOdkJhwh { get; private set; }

	[SpecialName]
	[CompilerGenerated]
	public int IsTyOGcqHnd()
	{
		return SyxyOj72Nb8;
	}

	[SpecialName]
	[CompilerGenerated]
	private void g9HyO64YSMK(int P_0)
	{
		SyxyOj72Nb8 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort q0YyOMWdHMc()
	{
		return TL3yOZDsLDB;
	}

	[SpecialName]
	[CompilerGenerated]
	private void mP2yOStMpxq(ushort P_0)
	{
		TL3yOZDsLDB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int OopyOcErXK4()
	{
		return IjsyOUphY6v;
	}

	[SpecialName]
	[CompilerGenerated]
	private void bDZyOrpSbfg(int P_0)
	{
		IjsyOUphY6v = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool xWhyOLFV2p0()
	{
		return GVfyOmBC7cd;
	}

	[SpecialName]
	[CompilerGenerated]
	private void cwayO8Cfcmp(bool P_0)
	{
		GVfyOmBC7cd = P_0;
	}

	public MicroOperationAssistantForm(Func<IReadOnlyList<MicroOperationPet>> P_0, Func<Task<bool>>? requestRefresh, RoutinePreferences? remembered, Func<MicroOperationAssistantForm, Task> P_3)
	{
		ONdyOeopdgk = new TabControl
		{
			Bounds = new Rectangle(10, 10, 460, 300)
		};
		SIvyOFFCsuS = new ComboBox();
		BeSyO7MtM3l = new ComboBox();
		BBoyOnvAFAt = new NumericUpDown
		{
			Minimum = 1m,
			Maximum = 1m,
			TextAlign = HorizontalAlignment.Center
		};
		f7HyOa8fhSx = new CheckBox();
		wS1yO3G6gJS = new Label();
		EqhyOVW5S9x = new Label();
		udRyOlRZKnn = new Button();
		W77yOIcmJKm = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		this.Slot = 1;
		IjsyOUphY6v = 1;
		CallbackScope42_0 callbackScope42_ = new CallbackScope42_0();
		callbackScope42_.v3G0ekUrnUM = requestRefresh;
		callbackScope42_.eXD0e9B8D7i = this;
		CallbackScope42_1 CS_0024_003C_003E8__locals29 = new CallbackScope42_1();
		CS_0024_003C_003E8__locals29.Fx70e1YbhWF = callbackScope42_;
		AEbyOYgQh35 = P_0;
		akAyO4Fg3HS = P_3;
		Preferences = remembered ?? new RoutinePreferences();
		CommonRoutineChoice common = Preferences.Common;
		toKyOqXhJBi = (((object)common != null && common.Species > 0 && common.CatchTime != 0 && common.Skill > 0) ? common : null);
		Text = "微操助手";
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.StartPosition = FormStartPosition.CenterParent;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ShowInTaskbar = false;
		base.ClientSize = new Size(480, 320);
		BackColor = Color.FromArgb(249, 249, 249);
		base.AutoScaleMode = AutoScaleMode.None;
		Font = ClientFontManager.B4KyiA3rHH5("Microsoft YaHei UI", 9f, 15f);
		base.KeyPreview = true;
		base.KeyDown += delegate(object? _, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.Close();
			}
		};
		Label label = CS_0024_003C_003E8__locals29.Fx70e1YbhWF.ihd0eXbUuee("通用技能 PP", 20, 12, 240, 26);
		label.Font = ClientFontManager.B4KyiA3rHH5("Microsoft YaHei UI", 13f, 22f, FontStyle.Bold);
		Label label2 = CS_0024_003C_003E8__locals29.Fx70e1YbhWF.ihd0eXbUuee("选定出战宠物与技能，再设定施放次数。", 20, 41, 420, 20);
		label2.ForeColor = Color.FromArgb(102, 102, 102);
		BufferedPanel bufferedPanel = new BufferedPanel
		{
			Bounds = new Rectangle(20, 73, 420, 130),
			BackColor = Color.FromArgb(238, 238, 238)
		};
		SIvyOFFCsuS.SetBounds(88, 13, 206, 25);
		SIvyOFFCsuS.Font = Font;
		SIvyOFFCsuS.AccessibleName = "出战宠物";
		SIvyOFFCsuS.DropDownStyle = ComboBoxStyle.DropDownList;
		SIvyOFFCsuS.DropDownWidth = 320;
		CS_0024_003C_003E8__locals29.Unu0eToV2Hj = new OutlinedActionButton
		{
			Text = "刷新队伍",
			Bounds = new Rectangle(306, 11, 98, 29),
			Cursor = Cursors.Hand,
			Font = Font
		};
		BeSyO7MtM3l.SetBounds(88, 52, 206, 25);
		BeSyO7MtM3l.Font = Font;
		BeSyO7MtM3l.AccessibleName = "施放技能";
		BeSyO7MtM3l.DropDownStyle = ComboBoxStyle.DropDownList;
		BeSyO7MtM3l.DropDownWidth = 320;
		f7HyOa8fhSx.SetBounds(306, 52, 98, 25);
		f7HyOa8fhSx.Text = "取消血脉";
		f7HyOa8fhSx.Font = Font;
		f7HyOa8fhSx.ForeColor = Color.FromArgb(51, 51, 51);
		W77yOIcmJKm.SetToolTip(f7HyOa8fhSx, "仅对本次微操生效。");
		BBoyOnvAFAt.SetBounds(88, 91, 80, 25);
		BBoyOnvAFAt.Font = Font;
		BBoyOnvAFAt.AccessibleName = "施放次数";
		wS1yO3G6gJS.SetBounds(182, 91, 220, 25);
		wS1yO3G6gJS.Font = Font;
		wS1yO3G6gJS.TextAlign = ContentAlignment.MiddleLeft;
		wS1yO3G6gJS.ForeColor = Color.FromArgb(102, 102, 102);
		udRyOlRZKnn.Text = "开始执行";
		udRyOlRZKnn.SetBounds(330, 218, 110, 34);
		udRyOlRZKnn.Cursor = Cursors.Hand;
		udRyOlRZKnn.Font = Font;
		udRyOlRZKnn.FlatStyle = FlatStyle.Flat;
		udRyOlRZKnn.FlatAppearance.BorderColor = Color.FromArgb(178, 139, 69);
		udRyOlRZKnn.BackColor = (ClientThemeManager.DGayE0bpXES ? Color.FromArgb(79, 61, 36) : Color.FromArgb(216, 179, 106));
		udRyOlRZKnn.ForeColor = (ClientThemeManager.DGayE0bpXES ? Color.FromArgb(243, 220, 174) : Color.FromArgb(48, 36, 19));
		udRyOlRZKnn.UseVisualStyleBackColor = false;
		EqhyOVW5S9x.SetBounds(20, 212, 296, 46);
		EqhyOVW5S9x.TextAlign = ContentAlignment.MiddleLeft;
		EqhyOVW5S9x.ForeColor = Color.FromArgb(102, 102, 102);
		EqhyOVW5S9x.Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f);
		bufferedPanel.Controls.AddRange(new Control[9]
		{
			CS_0024_003C_003E8__locals29.Fx70e1YbhWF.ihd0eXbUuee("出战宠物", 14, 13, 70, 25),
			SIvyOFFCsuS,
			CS_0024_003C_003E8__locals29.Unu0eToV2Hj,
			CS_0024_003C_003E8__locals29.Fx70e1YbhWF.ihd0eXbUuee("施放技能", 14, 52, 70, 25),
			BeSyO7MtM3l,
			f7HyOa8fhSx,
			CS_0024_003C_003E8__locals29.Fx70e1YbhWF.ihd0eXbUuee("施放次数", 14, 91, 70, 25),
			BBoyOnvAFAt,
			wS1yO3G6gJS
		});
		base.Controls.AddRange(new Control[5] { label, label2, bufferedPanel, EqhyOVW5S9x, udRyOlRZKnn });
		SIvyOFFCsuS.SelectedIndexChanged += delegate
		{
			if (CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.bXByOWDXuvI == 0)
			{
				CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.toKyOqXhJBi = null;
				CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.BBoyOnvAFAt.Value = 1m;
				CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.f7HyOa8fhSx.Checked = false;
				CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.b38yObfxFZd(0);
			}
		};
		BeSyO7MtM3l.SelectedIndexChanged += delegate
		{
			if (CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.bXByOWDXuvI == 0)
			{
				CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.tPwyOygYkAi();
			}
		};
		CS_0024_003C_003E8__locals29.Unu0eToV2Hj.Click += [AsyncStateMachine(typeof(CallbackScope42_1.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope42_1.AsyncCallbackStateMachine stateMachine = default(CallbackScope42_1.AsyncCallbackStateMachine);
			stateMachine.rKrKL2DJ3pL = AsyncVoidMethodBuilder.Create();
			stateMachine.MXvKL9ZeJxZ = CS_0024_003C_003E8__locals29;
			stateMachine.FpbKLNXfZAC = -1;
			stateMachine.rKrKL2DJ3pL.Start(ref stateMachine);
		};
		udRyOlRZKnn.Click += [AsyncStateMachine(typeof(CallbackScope42_0.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope42_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope42_0.AsyncCallbackStateMachine);
			stateMachine.Ii9KLZvTyP5 = AsyncVoidMethodBuilder.Create();
			stateMachine.rItKLUXJnoF = CS_0024_003C_003E8__locals29.Fx70e1YbhWF;
			stateMachine.VOMKLjF4iqE = -1;
			stateMachine.Ii9KLZvTyP5.Start(ref stateMachine);
		};
		TabPage tabPage = new TabPage("通用技能 PP")
		{
			BackColor = BackColor
		};
		tabPage.Controls.AddRange(base.Controls.Cast<Control>().ToArray());
		CS_0024_003C_003E8__locals29.F1y0eAZRU0W = new TabPage("特殊宠物防控 PP")
		{
			BackColor = BackColor
		};
		fNYyOij1ZXw = new SpecialRoutinePanel(P_0, CS_0024_003C_003E8__locals29.Fx70e1YbhWF.v3G0ekUrnUM, [AsyncStateMachine(typeof(CallbackScope42_0.AsyncCallbackStateMachine2))] (SpecialRoutineSelection selection) =>
		{
			CallbackScope42_0.AsyncCallbackStateMachine2 stateMachine = default(CallbackScope42_0.AsyncCallbackStateMachine2);
			stateMachine.hC7KLC0A6wa = AsyncVoidMethodBuilder.Create();
			stateMachine.Dt4KLhXQXo2 = CS_0024_003C_003E8__locals29.Fx70e1YbhWF;
			stateMachine.jVUKLXqPmpp = selection;
			stateMachine.DQpKLwwgcik = -1;
			stateMachine.hC7KLC0A6wa.Start(ref stateMachine);
		}, Preferences.Special);
		CS_0024_003C_003E8__locals29.F1y0eAZRU0W.Controls.Add(fNYyOij1ZXw);
		ONdyOeopdgk.TabPages.AddRange(new TabPage[2] { tabPage, CS_0024_003C_003E8__locals29.F1y0eAZRU0W });
		ONdyOeopdgk.SelectedIndexChanged += delegate
		{
			if (CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.ONdyOeopdgk.SelectedTab != CS_0024_003C_003E8__locals29.F1y0eAZRU0W)
			{
				CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.HyWy8zwQgsq();
			}
			else
			{
				CS_0024_003C_003E8__locals29.Fx70e1YbhWF.eXD0e9B8D7i.fNYyOij1ZXw.v9nyd3nGYRE();
			}
		};
		UiTransitionAnimator.YXRJgdqfyY(ONdyOeopdgk);
		base.Controls.Add(ONdyOeopdgk);
		HyWy8zwQgsq();
		if (Preferences.SpecialTab)
		{
			ONdyOeopdgk.SelectedTab = CS_0024_003C_003E8__locals29.F1y0eAZRU0W;
		}
	}

	private void HyWy8zwQgsq(string? P_0 = null)
	{
		CallbackScope43_0 CS_0024_003C_003E8__locals7 = new CallbackScope43_0();
		CS_0024_003C_003E8__locals7.DMF0ez98CyG = SIvyOFFCsuS.SelectedItem as MicroOperationPet;
		if ((object)CS_0024_003C_003E8__locals7.DMF0ez98CyG != null && BeSyO7MtM3l.SelectedItem is MicroOperationSkill microOperationSkill)
		{
			toKyOqXhJBi = new CommonRoutineChoice(CS_0024_003C_003E8__locals7.DMF0ez98CyG.i0AyOfaZefv(), CS_0024_003C_003E8__locals7.DMF0ez98CyG.ra7yDyceQux(), microOperationSkill.Id, (int)BBoyOnvAFAt.Value, f7HyOa8fhSx.Checked);
		}
		object obj = AEbyOYgQh35();
		if (obj == null)
		{
			obj = Array.Empty<MicroOperationPet>();
		}
		IReadOnlyList<MicroOperationPet> readOnlyList = (IReadOnlyList<MicroOperationPet>)obj;
		bXByOWDXuvI++;
		try
		{
			SIvyOFFCsuS.BeginUpdate();
			SIvyOFFCsuS.Items.Clear();
			foreach (MicroOperationPet item in readOnlyList)
			{
				SIvyOFFCsuS.Items.Add(item);
			}
			SIvyOFFCsuS.EndUpdate();
			if (readOnlyList.Count == 0)
			{
				BeSyO7MtM3l.Items.Clear();
				yVhyOgNUdDN("请先点「刷新队伍」。列表仍为空时，请在游戏里打开宠物背包后再试。");
				return;
			}
			CommonRoutineChoice commonRoutineChoice = toKyOqXhJBi;
			if ((object)commonRoutineChoice == null)
			{
				SIvyOFFCsuS.SelectedIndex = 0;
			}
			else
			{
				MicroOperationPet microOperationPet = ((commonRoutineChoice.CatchTime == 0 && (object)CS_0024_003C_003E8__locals7.DMF0ez98CyG != null) ? readOnlyList.FirstOrDefault((MicroOperationPet p) => p.Slot == CS_0024_003C_003E8__locals7.DMF0ez98CyG.Slot && p.i0AyOfaZefv() == CS_0024_003C_003E8__locals7.DMF0ez98CyG.i0AyOfaZefv()) : MicroOperationPet.xcwyOhhkTSM(readOnlyList, commonRoutineChoice.Species, commonRoutineChoice.CatchTime));
				SIvyOFFCsuS.SelectedItem = microOperationPet;
				if ((object)microOperationPet == null)
				{
					BeSyO7MtM3l.Items.Clear();
					f7HyOa8fhSx.Checked = false;
					yVhyOgNUdDN("上次选择的宠物不在当前队伍，请重新选择。");
					return;
				}
			}
		}
		finally
		{
			bXByOWDXuvI--;
		}
		b38yObfxFZd(toKyOqXhJBi?.Skill ?? 0);
		CommonRoutineChoice commonRoutineChoice2 = toKyOqXhJBi;
		if ((object)commonRoutineChoice2 != null && BeSyO7MtM3l.SelectedItem is MicroOperationSkill)
		{
			BBoyOnvAFAt.Value = Math.Clamp(commonRoutineChoice2.Count, 1, (int)BBoyOnvAFAt.Maximum);
			f7HyOa8fhSx.Checked = commonRoutineChoice2.CancelBloodline;
		}
		if (P_0 != null && udRyOlRZKnn.Enabled)
		{
			EqhyOVW5S9x.Text = P_0;
		}
	}

	private void b38yObfxFZd(ushort P_0 = 0)
	{
		bXByOWDXuvI++;
		try
		{
			BeSyO7MtM3l.BeginUpdate();
			BeSyO7MtM3l.Items.Clear();
			if (SIvyOFFCsuS.SelectedItem is MicroOperationPet microOperationPet)
			{
				foreach (MicroOperationSkill item in microOperationPet.dapyOTMDEZD())
				{
					BeSyO7MtM3l.Items.Add(item);
				}
			}
			BeSyO7MtM3l.EndUpdate();
			if (BeSyO7MtM3l.Items.Count == 0)
			{
				yVhyOgNUdDN("当前宠物暂无可选技能，请更换宠物或刷新队伍。");
				return;
			}
			int num = ((P_0 != 0) ? (-1) : 0);
			if (P_0 != 0)
			{
				for (int i = 0; i < BeSyO7MtM3l.Items.Count; i++)
				{
					if (((MicroOperationSkill)BeSyO7MtM3l.Items[i]).Id == P_0)
					{
						num = i;
						break;
					}
				}
			}
			BeSyO7MtM3l.SelectedIndex = num;
			if (num < 0)
			{
				yVhyOgNUdDN("上次选择的技能已更换，请重新选择技能。");
				BeSyO7MtM3l.Enabled = true;
				f7HyOa8fhSx.Checked = false;
				return;
			}
		}
		finally
		{
			bXByOWDXuvI--;
		}
		tPwyOygYkAi();
	}

	private void tPwyOygYkAi()
	{
		if (BeSyO7MtM3l.SelectedItem is MicroOperationSkill microOperationSkill)
		{
			int p_ = (SIvyOFFCsuS.SelectedItem as MicroOperationPet)?.i0AyOfaZefv() ?? 0;
			BeSyO7MtM3l.Enabled = true;
			NumericUpDown bBoyOnvAFAt = BBoyOnvAFAt;
			bool flag = (udRyOlRZKnn.Enabled = microOperationSkill.fXNyDOtkdRp() != 0);
			bool enabled = flag;
			bBoyOnvAFAt.Enabled = enabled;
			BBoyOnvAFAt.Maximum = SkillHitCountPolicy.lD4HbrBercn(p_, microOperationSkill.Id, microOperationSkill.fXNyDOtkdRp());
			wS1yO3G6gJS.Text = ((microOperationSkill.fXNyDOtkdRp() < 0) ? "剩余 PP 未知" : ((microOperationSkill.dN5yDdSIxAQ() > 0) ? $"剩余 PP  {microOperationSkill.fXNyDOtkdRp()} / {microOperationSkill.dN5yDdSIxAQ()}" : $"剩余 PP  {microOperationSkill.fXNyDOtkdRp()}"));
			EqhyOVW5S9x.Text = ((microOperationSkill.fXNyDOtkdRp() == 0) ? "当前技能 PP 已耗尽，请选择其他技能。" : (SkillHitCountPolicy.edZHbcmeEGf(p_, microOperationSkill.Id) ? "妙舞凝睇可连用 3 次，按回合结算核对 PP。" : "请在对局开始前执行。"));
		}
	}

	private void yVhyOgNUdDN(string P_0)
	{
		ComboBox beSyO7MtM3l = BeSyO7MtM3l;
		NumericUpDown bBoyOnvAFAt = BBoyOnvAFAt;
		bool flag = (udRyOlRZKnn.Enabled = false);
		bool flag3 = flag;
		flag = (bBoyOnvAFAt.Enabled = flag3);
		bool enabled = flag;
		beSyO7MtM3l.Enabled = enabled;
		BBoyOnvAFAt.Maximum = 1m;
		wS1yO3G6gJS.Text = "剩余 PP  —";
		EqhyOVW5S9x.Text = P_0;
	}

	[AsyncStateMachine(typeof(ExecuteAsyncStateMachine))]
	private Task gdyyOHVR7rC()
	{
		ExecuteAsyncStateMachine stateMachine = default(ExecuteAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(RunSelectionAsyncStateMachine))]
	private Task nQQyO0yREop()
	{
		RunSelectionAsyncStateMachine stateMachine = default(RunSelectionAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			W77yOIcmJKm.Dispose();
		}
		base.Dispose(P_0);
	}

	static MicroOperationAssistantForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
