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
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Pet;
using MxClient.UI.Controls;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class BattlePlanEditorForm : ClientSurfaceForm
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback24_12StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public BattlePlanEditorForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattlePlanEditorForm battlePlanEditorForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = battlePlanEditorForm.PjUyMBV1y04().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					_003C_003E1__state = -1;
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

		static ConstructorCallback24_12StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback24_14StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public BattlePlanEditorForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattlePlanEditorForm battlePlanEditorForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					_003C_003E1__state = -1;
				}
				else
				{
					awaiter = battlePlanEditorForm.CWUyMjYLyNb().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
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

		static ConstructorCallback24_14StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback24_3StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public BattlePlanEditorForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattlePlanEditorForm battlePlanEditorForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					_003C_003E1__state = -1;
				}
				else
				{
					awaiter = battlePlanEditorForm.Kj3yMJ1ruJu().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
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

		static ConstructorCallback24_3StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback24_6StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public BattlePlanEditorForm _003C_003E4__this;

		private TaskAwaiter<TeamPet[]?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattlePlanEditorForm battlePlanEditorForm = _003C_003E4__this;
			try
			{
				TaskAwaiter<TeamPet[]> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<TeamPet[]>);
					_003C_003E1__state = -1;
				}
				else
				{
					awaiter = battlePlanEditorForm.eigyMAuukav.RefreshCustomPlanTeamAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				bool flag = awaiter.GetResult() != null;
				if (!battlePlanEditorForm.IsDisposed)
				{
					battlePlanEditorForm.MbyyS07aYom.Text = (flag ? "已刷新背包。" : "未收到背包数据，先回到游戏场景。");
					battlePlanEditorForm.Di5yMnWbSsp();
				}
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

		static ConstructorCallback24_6StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope24_0
	{
		public AnimatedContextMenu Skt0J8JVFVE;

		public AnimatedContextMenu Ewd0JOQhc7n;

		public BattlePlanEditorForm aJB0JDoJkjC;

		static CallbackScope24_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope24_1
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int BE6KLMp7c1w;

			public AsyncVoidMethodBuilder t8YKLSCKybF;

			public CallbackScope24_1 GScKLxTNyKZ;

			private TaskAwaiter YAdKLcboQ42;

			private void MoveNext()
			{
				int num = BE6KLMp7c1w;
				CallbackScope24_1 callbackScope24_ = GScKLxTNyKZ;
				try
				{
					TaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = YAdKLcboQ42;
						YAdKLcboQ42 = default(TaskAwaiter);
						BE6KLMp7c1w = -1;
					}
					else
					{
						awaiter = callbackScope24_.joA0J4vVCnd.aJB0JDoJkjC.Sf0yM7jdMh4(callbackScope24_.Kbq0JY6PUM4).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							BE6KLMp7c1w = 0;
							YAdKLcboQ42 = awaiter;
							t8YKLSCKybF.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					BE6KLMp7c1w = -2;
					t8YKLSCKybF.SetException(exception);
					return;
				}
				BE6KLMp7c1w = -2;
				t8YKLSCKybF.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				t8YKLSCKybF.SetStateMachine(P_0);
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

		public int Kbq0JY6PUM4;

		public CallbackScope24_0 joA0J4vVCnd;

		static CallbackScope24_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope24_2
	{
		public int kXc0JFMDaxx;

		public AnimatedContextMenu ndj0J72SwMp;

		public CallbackScope24_0 B4e0JnvrF9K;

		static CallbackScope24_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope24_3
	{
		public uint rEk0J3hTWMC;

		public CallbackScope24_2 RXY0JVujRhf;

		static CallbackScope24_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope30_0
	{
		public Action a2d0JI6dT3R;

		static CallbackScope30_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope38_0
	{
		public int gUH0Jv5Le4g;

		public TeamPet rws0JBE6kd7;

		static CallbackScope38_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct AddUnequipStepsAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public BattlePlanEditorForm _003C_003E4__this;

		public int slot;

		private TeamPet _003Cpet_003E5__2;

		private PlanStep[] _003Cbasis_003E5__3;

		private string _003Cselected_003E5__4;

		private TaskAwaiter<EquipItem[]?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattlePlanEditorForm battlePlanEditorForm = _003C_003E4__this;
			try
			{
				TaskAwaiter<EquipItem[]> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<EquipItem[]>);
					_003C_003E1__state = -1;
					goto IL_004e;
				}
				battlePlanEditorForm.vC1yMdE38M3();
				_003Cpet_003E5__2 = battlePlanEditorForm.aypyMiAqMaK(slot);
				if ((object)_003Cpet_003E5__2 != null)
				{
					_003Cbasis_003E5__3 = battlePlanEditorForm.WR9yMYUQaUR();
					_003Cselected_003E5__4 = battlePlanEditorForm.sLryMfZ0FqO.SelectedItem as string;
					battlePlanEditorForm.MbyyS07aYom.Text = "正在读取这只宠物的装备…";
					awaiter = battlePlanEditorForm.eigyMAuukav.Hk3V6M9a6Q(_003Cpet_003E5__2).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_004e;
				}
				goto end_IL_0013;
				IL_004e:
				EquipItem[] result = awaiter.GetResult();
				if (!battlePlanEditorForm.IsDisposed)
				{
					battlePlanEditorForm.vC1yMdE38M3();
					if (!_003Cbasis_003E5__3.SequenceEqual(battlePlanEditorForm.WR9yMYUQaUR()) || _003Cselected_003E5__4 != battlePlanEditorForm.sLryMfZ0FqO.SelectedItem as string)
					{
						goto IL_02d0;
					}
					TeamPet teamPet = battlePlanEditorForm.aypyMiAqMaK(slot);
					if ((object)teamPet == null || teamPet.Species != _003Cpet_003E5__2.Species || teamPet.CatchTime != _003Cpet_003E5__2.CatchTime)
					{
						goto IL_02d0;
					}
					if (result != null && result.Length != 0)
					{
						battlePlanEditorForm.vg8yMFgCIgU();
						EquipItem[] array = result;
						foreach (EquipItem equipItem in array)
						{
							PlanOp planOp = new PlanOp(PlanAction.Unequip, slot, _003Cpet_003E5__2.Species, equipItem.ServerId, equipItem.Uid, _003Cpet_003E5__2.CatchTime, 1, 0u, 0, 0);
							battlePlanEditorForm.QWgyM4TK6xj(planOp.ToStep($"【{battlePlanEditorForm.eigyMAuukav.gVLVK0sgtU(_003Cpet_003E5__2.Species)}】卸下【{equipItem.Name}】"));
						}
						battlePlanEditorForm.Di5yMnWbSsp();
						battlePlanEditorForm.MbyyS07aYom.Text = $"已加入 {result.Length} 条脱装备步骤。";
					}
					else
					{
						battlePlanEditorForm.MbyyS07aYom.Text = ((result == null) ? "未能确认装备清单。" : "这只宠物当前没有穿戴装备。");
					}
				}
				goto end_IL_0013;
				IL_02d0:
				battlePlanEditorForm.MbyyS07aYom.Text = "方案或背包已变化，请重新选择宠物。";
				end_IL_0013:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpet_003E5__2 = null;
				_003Cbasis_003E5__3 = null;
				_003Cselected_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpet_003E5__2 = null;
			_003Cbasis_003E5__3 = null;
			_003Cselected_003E5__4 = null;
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

		static AddUnequipStepsAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ChangeRecordingAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public BattlePlanEditorForm _003C_003E4__this;

		private TaskAwaiter<BattlePlanRecorder?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattlePlanEditorForm battlePlanEditorForm = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00f3;
				}
				if (battlePlanEditorForm.tvCySg5JaqW.Checked)
				{
					if (!battlePlanEditorForm.w8IySLxpu9K && battlePlanEditorForm.sIAyScM606e == null)
					{
						battlePlanEditorForm.w8IySLxpu9K = true;
						battlePlanEditorForm.tvCySg5JaqW.Enabled = false;
						battlePlanEditorForm.MbyyS07aYom.Text = "正在读取背包…";
						goto IL_00f3;
					}
				}
				else
				{
					battlePlanEditorForm.vC1yMdE38M3();
					if (battlePlanEditorForm.sIAyScM606e == null || !battlePlanEditorForm.qRtyS5MZ7Is)
					{
						battlePlanEditorForm.sIAyScM606e?.Dispose();
						battlePlanEditorForm.sIAyScM606e = null;
						battlePlanEditorForm.qRtyS5MZ7Is = false;
						battlePlanEditorForm.WbQySxBRI9N.Stop();
					}
					else
					{
						battlePlanEditorForm.tvCySg5JaqW.Checked = true;
						battlePlanEditorForm.MbyyS07aYom.Text = "等待本场结算或背包回执后再停止录制。";
					}
				}
				goto end_IL_000f;
				IL_00f3:
				try
				{
					TaskAwaiter<BattlePlanRecorder> awaiter;
					if (num != 0)
					{
						awaiter = battlePlanEditorForm.eigyMAuukav.IdnVSHktQl(battlePlanEditorForm, battlePlanEditorForm.E0WySHK1BiH.Checked).GetAwaiter();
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
						_003C_003Eu__1 = default(TaskAwaiter<BattlePlanRecorder>);
						num = (_003C_003E1__state = -1);
					}
					BattlePlanRecorder result = awaiter.GetResult();
					if (battlePlanEditorForm.IsDisposed || !battlePlanEditorForm.tvCySg5JaqW.Checked)
					{
						result?.Dispose();
					}
					else if (result == null)
					{
						battlePlanEditorForm.tvCySg5JaqW.Checked = false;
						battlePlanEditorForm.MbyyS07aYom.Text = "请在脱战并收到背包数据后开始录制。";
					}
					else
					{
						battlePlanEditorForm.sIAyScM606e = result;
						result.Vv0zuPqybC = battlePlanEditorForm.E0WySHK1BiH.Checked;
						battlePlanEditorForm.WbQySxBRI9N.Start();
						battlePlanEditorForm.MbyyS07aYom.Text = (result.aamfmX7Qeg() ? "正在录制。回到游戏操作即可。" : "正在录制。血脉网页未挂接，可右键宠物槽加入血脉步骤。");
					}
				}
				finally
				{
					if (num < 0)
					{
						battlePlanEditorForm.w8IySLxpu9K = false;
						if (!battlePlanEditorForm.IsDisposed)
						{
							battlePlanEditorForm.tvCySg5JaqW.Enabled = true;
						}
					}
				}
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

		static ChangeRecordingAsyncStateMachine()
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

		public BattlePlanEditorForm _003C_003E4__this;

		private Control[] _003Cdisabled_003E5__2;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattlePlanEditorForm CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			CustomPlan customPlan = null;
			try
			{
				if (num == 0)
				{
					goto IL_021e;
				}
				if (CS_0024_003C_003E8__locals22.Y7jyS8dQjqR)
				{
					CS_0024_003C_003E8__locals22.eigyMAuukav.HV7VxeB0iZ();
					CS_0024_003C_003E8__locals22.MbyyS07aYom.Text = "正在收尾…";
				}
				else
				{
					CS_0024_003C_003E8__locals22.vC1yMdE38M3();
					if (!CS_0024_003C_003E8__locals22.qRtyS5MZ7Is && !CS_0024_003C_003E8__locals22.w8IySLxpu9K)
					{
						customPlan = CS_0024_003C_003E8__locals22.x66yMlGQOyQ();
						if ((object)customPlan != null)
						{
							CS_0024_003C_003E8__locals22.tvCySg5JaqW.Checked = false;
							CS_0024_003C_003E8__locals22.Y7jyS8dQjqR = true;
							_003Cdisabled_003E5__2 = (from Control P_0 in CS_0024_003C_003E8__locals22.Controls
								where P_0.Enabled && P_0 != CS_0024_003C_003E8__locals22.JytySSugAfG && P_0 != CS_0024_003C_003E8__locals22.MbyyS07aYom
								select P_0).ToArray();
							Control[] array = _003Cdisabled_003E5__2;
							for (int num2 = 0; num2 < array.Length; num2++)
							{
								array[num2].Enabled = false;
							}
							CS_0024_003C_003E8__locals22.JytySSugAfG.Text = "停止执行";
							CS_0024_003C_003E8__locals22.MbyyS07aYom.Text = "正在核对背包并执行…";
							goto IL_021e;
						}
						CS_0024_003C_003E8__locals22.MbyyS07aYom.Text = "先从右边选择方案。";
					}
					else
					{
						CS_0024_003C_003E8__locals22.MbyyS07aYom.Text = "请先等当前操作结束。";
					}
				}
				goto end_IL_0025;
				IL_021e:
				try
				{
					TaskAwaiter<string> awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<string>);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter = CS_0024_003C_003E8__locals22.eigyMAuukav.ayHV86XtGB(customPlan).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					string result = awaiter.GetResult();
					if (!CS_0024_003C_003E8__locals22.IsDisposed)
					{
						CS_0024_003C_003E8__locals22.MbyyS07aYom.Text = result;
					}
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals22.Y7jyS8dQjqR = false;
						if (!CS_0024_003C_003E8__locals22.IsDisposed)
						{
							Control[] array2 = _003Cdisabled_003E5__2;
							for (int num2 = 0; num2 < array2.Length; num2++)
							{
								array2[num2].Enabled = true;
							}
							CS_0024_003C_003E8__locals22.JytySSugAfG.Text = "执行所选方案";
						}
					}
				}
				end_IL_0025:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdisabled_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdisabled_003E5__2 = null;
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
	private struct VerifyAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public BattlePlanEditorForm _003C_003E4__this;

		private CustomPlan _003Cplan_003E5__2;

		private TaskAwaiter<TeamPet[]?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattlePlanEditorForm battlePlanEditorForm = _003C_003E4__this;
			try
			{
				TaskAwaiter<TeamPet[]> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<TeamPet[]>);
					_003C_003E1__state = -1;
					goto IL_00c0;
				}
				_003Cplan_003E5__2 = battlePlanEditorForm.x66yMlGQOyQ();
				if ((object)_003Cplan_003E5__2 != null)
				{
					awaiter = battlePlanEditorForm.eigyMAuukav.RefreshCustomPlanTeamAsync().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00c0;
				}
				battlePlanEditorForm.MbyyS07aYom.Text = "先从右边选择方案。";
				goto end_IL_0014;
				IL_00c0:
				TeamPet[] result = awaiter.GetResult();
				if (!battlePlanEditorForm.IsDisposed && !battlePlanEditorForm.Y7jyS8dQjqR && string.Equals(battlePlanEditorForm.sLryMfZ0FqO.SelectedItem as string, _003Cplan_003E5__2.Name, StringComparison.OrdinalIgnoreCase))
				{
					if (result != null)
					{
						TeamPet[] arranged;
						PlanOp[] operations;
						string text = PlanOp.AlignTeam(_003Cplan_003E5__2, result, out arranged, out operations);
						battlePlanEditorForm.MbyyS07aYom.Text = ((text.Length > 0) ? text : (GameForm.lXQVJDBYgX(result, arranged) ? "阵容和技能校验通过。" : "阵容校验通过。执行时会调整站位，结束后归位。"));
					}
					else
					{
						battlePlanEditorForm.MbyyS07aYom.Text = "未收到背包数据。";
					}
				}
				end_IL_0014:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cplan_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cplan_003E5__2 = null;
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

		static VerifyAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly GameForm eigyMAuukav;

	private readonly ListView qjYyM1m6epG;

	private readonly ListBox sLryMfZ0FqO;

	private readonly TextBox MZxyMzstFeL;

	private readonly NumericUpDown v3wySbcLaDL;

	private readonly CheckBox LavySygxrni;

	private readonly CheckBox tvCySg5JaqW;

	private readonly CheckBox E0WySHK1BiH;

	private readonly Label MbyyS07aYom;

	private readonly PictureBox[] I4xySEnyFtl;

	private readonly ToolTip k0fySulm2I0;

	private readonly HashSet<int> HurySKjNtJa;

	private readonly Timer BpIySPi6M9c;

	private int[] TpKySG4Id6C;

	private long SieyS6xdtnj;

	private readonly float CvSySoabFTT;

	private readonly Font zhJySMuCduH;

	private readonly Button JytySSugAfG;

	private readonly Timer WbQySxBRI9N;

	private BattlePlanRecorder? sIAyScM606e;

	private CustomPlan? MAJySreVy6P;

	private bool qRtyS5MZ7Is;

	private bool w8IySLxpu9K;

	private bool Y7jyS8dQjqR;

	public BattlePlanEditorForm(GameForm P_0, float P_1, Size P_2)
	{
		qjYyM1m6epG = new ListView
		{
			View = View.Details,
			FullRowSelect = true,
			MultiSelect = false,
			HideSelection = false
		};
		sLryMfZ0FqO = new ListBox();
		MZxyMzstFeL = new TextBox();
		v3wySbcLaDL = new NumericUpDown
		{
			Minimum = 1m,
			Maximum = 4294967294m,
			Value = 800501m
		};
		LavySygxrni = new CheckBox
		{
			Text = "生效"
		};
		tvCySg5JaqW = new CheckBox
		{
			Text = "记录操作"
		};
		E0WySHK1BiH = new CheckBox
		{
			Text = "记录背包操作",
			Checked = true
		};
		MbyyS07aYom = new Label
		{
			AutoEllipsis = true
		};
		I4xySEnyFtl = new PictureBox[6];
		k0fySulm2I0 = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		HurySKjNtJa = new HashSet<int>();
		BpIySPi6M9c = new Timer
		{
			Interval = 250
		};
		TpKySG4Id6C = new int[6];
		WbQySxBRI9N = new Timer
		{
			Interval = 125
		};
		CallbackScope24_0 CS_0024_003C_003E8__locals41 = new CallbackScope24_0();
		CS_0024_003C_003E8__locals41.aJB0JDoJkjC = this;
		eigyMAuukav = P_0;
		CvSySoabFTT = Math.Clamp(Math.Min(P_1, Math.Min(((float)P_2.Width - 24f) / 796f, ((float)P_2.Height - 64f) / 397f)), 0.5f, 2f);
		zhJySMuCduH = new Font(ClientThemeManager.xkcyEbAWtZs.FontFamily, ClientThemeManager.xkcyEbAWtZs.SizeInPoints * 96f / 72f * CvSySoabFTT, ClientThemeManager.xkcyEbAWtZs.Style, GraphicsUnit.Pixel);
		Text = "奶龙微端 · 自定义方案制作";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ShowInTaskbar = false;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ClientSize = new Size(WgWyMrh6YTL(796), WgWyMrh6YTL(397));
		Font = zhJySMuCduH;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		SFyyM5616yp(qjYyM1m6epG, 12, 12, 413, 280);
		qjYyM1m6epG.Columns.Add("操作类型", WgWyMrh6YTL(98));
		qjYyM1m6epG.Columns.Add("具体内容", WgWyMrh6YTL(295));
		CS_0024_003C_003E8__locals41.Skt0J8JVFVE = new AnimatedContextMenu();
		CS_0024_003C_003E8__locals41.Skt0J8JVFVE.Items.Add("删除该操作", null, delegate
		{
			if (!qRtyS5MZ7Is && !Y7jyS8dQjqR && qjYyM1m6epG.SelectedItems.Count != 0)
			{
				qjYyM1m6epG.SelectedItems[0].Remove();
				Di5yMnWbSsp();
			}
		});
		CS_0024_003C_003E8__locals41.Skt0J8JVFVE.Items.Add(new ToolStripSeparator());
		int num = 1;
		do
		{
			CallbackScope24_1 CS_0024_003C_003E8__locals42 = new CallbackScope24_1();
			CS_0024_003C_003E8__locals42.joA0J4vVCnd = CS_0024_003C_003E8__locals41;
			CS_0024_003C_003E8__locals42.Kbq0JY6PUM4 = num;
			ToolStripMenuItem value = new ToolStripMenuItem($"{CS_0024_003C_003E8__locals42.Kbq0JY6PUM4} 号宠物")
			{
				DropDownItems = 
				{
					{
						"卸血脉",
						(Image?)null,
						(EventHandler?)delegate
						{
							CS_0024_003C_003E8__locals42.joA0J4vVCnd.aJB0JDoJkjC.bWqyMeAZyPW(CS_0024_003C_003E8__locals42.Kbq0JY6PUM4, 4u);
						}
					},
					{
						"脱装备",
						(Image?)null,
						(EventHandler?)([AsyncStateMachine(typeof(CallbackScope24_1.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
						{
							CallbackScope24_1.AsyncCallbackStateMachine stateMachine = default(CallbackScope24_1.AsyncCallbackStateMachine);
							stateMachine.t8YKLSCKybF = AsyncVoidMethodBuilder.Create();
							stateMachine.GScKLxTNyKZ = CS_0024_003C_003E8__locals42;
							stateMachine.BE6KLMp7c1w = -1;
							stateMachine.t8YKLSCKybF.Start(ref stateMachine);
						})
					}
				}
			};
			CS_0024_003C_003E8__locals42.joA0J4vVCnd.Skt0J8JVFVE.Items.Add(value);
			num++;
		}
		while (num <= 6);
		qjYyM1m6epG.ContextMenuStrip = CS_0024_003C_003E8__locals41.Skt0J8JVFVE;
		dDXyMLwGO5W("小火龙模拟 BOSS", 440, 12, 167);
		dDXyMLwGO5W("BOSS 编号", 440, 42, 74);
		SFyyM5616yp(v3wySbcLaDL, 518, 37, 91, 26);
		SFyyM5616yp(LavySygxrni, 440, 69, 62, 24);
		X4ByM8uHaRv("去天空城", 509, 66, 100, eigyMAuukav.dm0Vc8eAbx);
		SFyyM5616yp(tvCySg5JaqW, 440, 110, 165, 24);
		SFyyM5616yp(E0WySHK1BiH, 440, 137, 165, 24);
		v3wySbcLaDL.ValueChanged += delegate
		{
			if (LavySygxrni.Checked)
			{
				Gt6yMO687Gu();
			}
		};
		LavySygxrni.CheckedChanged += delegate
		{
			Gt6yMO687Gu();
		};
		tvCySg5JaqW.CheckedChanged += [AsyncStateMachine(typeof(ConstructorCallback24_3StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback24_3StateMachine stateMachine = default(ConstructorCallback24_3StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		E0WySHK1BiH.CheckedChanged += delegate
		{
			if (sIAyScM606e != null)
			{
				sIAyScM606e.Vv0zuPqybC = E0WySHK1BiH.Checked;
			}
		};
		dDXyMLwGO5W("方案命名", 440, 175, 165);
		SFyyM5616yp(MZxyMzstFeL, 440, 197, 169, 26);
		X4ByM8uHaRv("清空操作", 440, 231, 81, asyyMVKE3v5);
		X4ByM8uHaRv("保存方案", 528, 231, 81, UtvyMqR8TWV);
		X4ByM8uHaRv("刷新背包", 440, 265, 169, delegate
		{
		}).Click += [AsyncStateMachine(typeof(ConstructorCallback24_6StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback24_6StateMachine stateMachine = default(ConstructorCallback24_6StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		dDXyMLwGO5W("现有方案", 624, 12, 158);
		sLryMfZ0FqO.IntegralHeight = false;
		SFyyM5616yp(sLryMfZ0FqO, 624, 35, 160, 258);
		sLryMfZ0FqO.SelectedIndexChanged += delegate
		{
			Di5yMnWbSsp();
		};
		sLryMfZ0FqO.DoubleClick += delegate
		{
			LlhyMWkRxDH();
		};
		CS_0024_003C_003E8__locals41.Ewd0JOQhc7n = new AnimatedContextMenu();
		CS_0024_003C_003E8__locals41.Ewd0JOQhc7n.Items.Add("载入方案", null, delegate
		{
			LlhyMWkRxDH();
		});
		CS_0024_003C_003E8__locals41.Ewd0JOQhc7n.Items.Add("删除方案", null, delegate
		{
			AU9yMv2gyV4();
		});
		sLryMfZ0FqO.ContextMenuStrip = CS_0024_003C_003E8__locals41.Ewd0JOQhc7n;
		dDXyMLwGO5W("方案所需宠物", 12, 320, 92);
		for (int num2 = 0; num2 < I4xySEnyFtl.Length; num2++)
		{
			CallbackScope24_2 CS_0024_003C_003E8__locals43 = new CallbackScope24_2();
			CS_0024_003C_003E8__locals43.B4e0JnvrF9K = CS_0024_003C_003E8__locals41;
			CS_0024_003C_003E8__locals43.kXc0JFMDaxx = num2 + 1;
			CS_0024_003C_003E8__locals43.ndj0J72SwMp = new AnimatedContextMenu();
			CS_0024_003C_003E8__locals43.ndj0J72SwMp.Items.Add("加入卸血脉步骤", null, delegate
			{
				CS_0024_003C_003E8__locals43.B4e0JnvrF9K.aJB0JDoJkjC.bWqyMeAZyPW(CS_0024_003C_003E8__locals43.kXc0JFMDaxx, 4u);
			});
			uint num3 = 0u;
			do
			{
				CallbackScope24_3 CS_0024_003C_003E8__locals44 = new CallbackScope24_3();
				CS_0024_003C_003E8__locals44.RXY0JVujRhf = CS_0024_003C_003E8__locals43;
				CS_0024_003C_003E8__locals44.rEk0J3hTWMC = num3;
				CS_0024_003C_003E8__locals44.RXY0JVujRhf.ndj0J72SwMp.Items.Add($"加入携带血脉 {num3 + 1} 步骤", null, delegate
				{
					CS_0024_003C_003E8__locals44.RXY0JVujRhf.B4e0JnvrF9K.aJB0JDoJkjC.bWqyMeAZyPW(CS_0024_003C_003E8__locals44.RXY0JVujRhf.kXc0JFMDaxx, CS_0024_003C_003E8__locals44.rEk0J3hTWMC);
				});
				num3++;
			}
			while (num3 < 3);
			I4xySEnyFtl[num2] = new PictureBox
			{
				BorderStyle = BorderStyle.FixedSingle,
				SizeMode = PictureBoxSizeMode.Zoom,
				ContextMenuStrip = CS_0024_003C_003E8__locals43.ndj0J72SwMp
			};
			base.FormClosed += delegate
			{
				CS_0024_003C_003E8__locals43.ndj0J72SwMp.Dispose();
			};
			SFyyM5616yp(I4xySEnyFtl[num2], 107 + num2 * 69, 310, 44, 44);
		}
		X4ByM8uHaRv("校验阵容", 536, 317, 110, delegate
		{
		}).Click += [AsyncStateMachine(typeof(ConstructorCallback24_12StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback24_12StateMachine stateMachine = default(ConstructorCallback24_12StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		JytySSugAfG = X4ByM8uHaRv("执行所选方案", 652, 317, 132, delegate
		{
		});
		JytySSugAfG.Click += [AsyncStateMachine(typeof(ConstructorCallback24_14StateMachine))] (object? _, EventArgs e) =>
		{
			ConstructorCallback24_14StateMachine stateMachine = default(ConstructorCallback24_14StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		SFyyM5616yp(MbyyS07aYom, 12, 366, 770, 22);
		WbQySxBRI9N.Tick += delegate
		{
			vC1yMdE38M3();
		};
		BpIySPi6M9c.Tick += delegate
		{
			cLkyMaRcAYx();
		};
		base.FormClosing += delegate(object? _, FormClosingEventArgs e)
		{
			vC1yMdE38M3();
			if (e.CloseReason == CloseReason.UserClosing && Y7jyS8dQjqR)
			{
				e.Cancel = true;
			}
			else if (e.CloseReason == CloseReason.UserClosing && !JsYyM3QLFjN())
			{
				e.Cancel = true;
			}
		};
		base.FormClosed += delegate
		{
			CS_0024_003C_003E8__locals41.aJB0JDoJkjC.WbQySxBRI9N.Dispose();
			CS_0024_003C_003E8__locals41.aJB0JDoJkjC.sIAyScM606e?.Dispose();
			CS_0024_003C_003E8__locals41.aJB0JDoJkjC.eigyMAuukav.xYaVoqZ1eA(0u);
			CS_0024_003C_003E8__locals41.Skt0J8JVFVE.Dispose();
			CS_0024_003C_003E8__locals41.Ewd0JOQhc7n.Dispose();
		};
		iU3yMI10W8Z();
		Di5yMnWbSsp();
		MbyyS07aYom.Text = "选好 BOSS 并勾选生效，然后去天空城点小火龙。";
	}

	protected override void OnDpiChanged(DpiChangedEventArgs P_0)
	{
		P_0.Cancel = true;
		base.OnDpiChanged(P_0);
	}

	private int WgWyMrh6YTL(int P_0)
	{
		return (int)Math.Round((float)P_0 * CvSySoabFTT);
	}

	private void SFyyM5616yp(Control P_0, int P_1, int P_2, int P_3, int P_4)
	{
		P_0.SetBounds(WgWyMrh6YTL(P_1), WgWyMrh6YTL(P_2), WgWyMrh6YTL(P_1 + P_3) - WgWyMrh6YTL(P_1), WgWyMrh6YTL(P_2 + P_4) - WgWyMrh6YTL(P_2));
		base.Controls.Add(P_0);
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			BpIySPi6M9c.Dispose();
			k0fySulm2I0.Dispose();
		}
		base.Dispose(P_0);
		if (P_0)
		{
			zhJySMuCduH.Dispose();
		}
	}

	private void dDXyMLwGO5W(string P_0, int P_1, int P_2, int P_3)
	{
		SFyyM5616yp(new Label
		{
			Text = P_0
		}, P_1, P_2, P_3, 21);
	}

	private Button X4ByM8uHaRv(string P_0, int P_1, int P_2, int P_3, Action P_4)
	{
		CallbackScope30_0 CS_0024_003C_003E8__locals2 = new CallbackScope30_0();
		CS_0024_003C_003E8__locals2.a2d0JI6dT3R = P_4;
		Button button = new Button
		{
			Text = P_0
		};
		button.Click += delegate
		{
			CS_0024_003C_003E8__locals2.a2d0JI6dT3R();
		};
		SFyyM5616yp(button, P_1, P_2, P_3, 28);
		return button;
	}

	private void Gt6yMO687Gu()
	{
		if (LavySygxrni.Checked)
		{
			if (eigyMAuukav.xYaVoqZ1eA((uint)v3wySbcLaDL.Value))
			{
				MbyyS07aYom.Text = $"已设置 BOSS {(uint)v3wySbcLaDL.Value}。去天空城点小火龙。";
			}
			else
			{
				LavySygxrni.Checked = false;
				MbyyS07aYom.Text = "请在非战斗场景操作，并先关闭娱乐助手的模拟对战。";
			}
		}
		else
		{
			eigyMAuukav.xYaVoqZ1eA(0u);
		}
	}

	internal void XaTyMDlH5uU()
	{
		if (LavySygxrni.Checked)
		{
			LavySygxrni.Checked = false;
			MbyyS07aYom.Text = "游戏连接已切换。请重新勾选 BOSS 生效。";
		}
	}

	[AsyncStateMachine(typeof(ChangeRecordingAsyncStateMachine))]
	private Task Kj3yMJ1ruJu()
	{
		ChangeRecordingAsyncStateMachine stateMachine = default(ChangeRecordingAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void vC1yMdE38M3()
	{
		BattlePlanRecorder battlePlanRecorder = sIAyScM606e;
		if (battlePlanRecorder != null)
		{
			(PlanStep[], string, bool) tuple = battlePlanRecorder.wjwfarSRAO();
			PlanStep[] item = tuple.Item1;
			string item2 = tuple.Item2;
			bool item3 = tuple.Item3;
			PlanStep[] array = item;
			foreach (PlanStep p_ in array)
			{
				QWgyM4TK6xj(p_);
			}
			qRtyS5MZ7Is = item3;
			if (item.Length != 0)
			{
				Di5yMnWbSsp();
			}
			if (item2 != null)
			{
				MbyyS07aYom.Text = item2;
			}
			if (!battlePlanRecorder.a3NfwZdggN())
			{
				sIAyScM606e = null;
				battlePlanRecorder.Dispose();
				tvCySg5JaqW.Checked = false;
				MbyyS07aYom.Text = "连接或账号已变化，录制已停止。";
			}
		}
	}

	private PlanStep[] WR9yMYUQaUR()
	{
		return (from ListViewItem row in qjYyM1m6epG.Items
			select (PlanStep)row.Tag).ToArray();
	}

	private void QWgyM4TK6xj(PlanStep P_0)
	{
		ListViewItem listViewItem = new ListViewItem(new string[2] { P_0.Kind, P_0.Detail })
		{
			Tag = P_0
		};
		qjYyM1m6epG.Items.Add(listViewItem);
		listViewItem.EnsureVisible();
	}

	private void bWqyMeAZyPW(int P_0, uint P_1)
	{
		vC1yMdE38M3();
		TeamPet teamPet = aypyMiAqMaK(P_0);
		if ((object)teamPet != null)
		{
			vg8yMFgCIgU();
			PlanOp planOp = new PlanOp(PlanAction.Blood, P_0, teamPet.Species, P_1, 0u, teamPet.CatchTime, 1, 0u, 0, 0);
			QWgyM4TK6xj(planOp.ToStep("【" + eigyMAuukav.gVLVK0sgtU(teamPet.Species) + "】" + planOp.Kind + ((P_1 == 4) ? "" : $" {P_1 + 1}")));
			Di5yMnWbSsp();
		}
	}

	private TeamPet? aypyMiAqMaK(int P_0)
	{
		CallbackScope38_0 CS_0024_003C_003E8__locals8 = new CallbackScope38_0();
		CS_0024_003C_003E8__locals8.gUH0Jv5Le4g = P_0;
		if (Y7jyS8dQjqR || qRtyS5MZ7Is)
		{
			MbyyS07aYom.Text = "请先等当前操作结束。";
			return null;
		}
		TeamPet[] array = eigyMAuukav.JJbV0t7Qwi();
		PlanStep[] array2 = WR9yMYUQaUR();
		CustomPlan customPlan = ((array2.Length == 0) ? x66yMlGQOyQ() : new CustomPlan(MZxyMzstFeL.Text, (uint)v3wySbcLaDL.Value, Enabled: true, RecordOps: true, RecordBag: true, MAJySreVy6P?.Pets, array2));
		CustomPlan customPlan2 = customPlan;
		object obj = customPlan2?.Steps;
		PlanStep[] array3 = (PlanStep[])obj;
		if (array3 != null && array3.Length != 0)
		{
			TeamPet[] arranged;
			PlanOp[] operations;
			string text = PlanOp.AlignTeam(customPlan2, array, out arranged, out operations);
			if (text.Length > 0)
			{
				MbyyS07aYom.Text = text;
				return null;
			}
			foreach (PlanOp item in operations.Where((PlanOp op) => op.Action == PlanAction.BagSwap))
			{
				ref TeamPet reference = ref arranged[item.Slot - 1];
				ref TeamPet reference2 = ref arranged[item.Value - 1];
				TeamPet teamPet = arranged[item.Value - 1];
				TeamPet teamPet2 = arranged[item.Slot - 1];
				reference = teamPet;
				reference2 = teamPet2;
			}
			CS_0024_003C_003E8__locals8.rws0JBE6kd7 = arranged.ElementAtOrDefault(CS_0024_003C_003E8__locals8.gUH0Jv5Le4g - 1);
		}
		else
		{
			CS_0024_003C_003E8__locals8.rws0JBE6kd7 = array.FirstOrDefault((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals8.gUH0Jv5Le4g);
		}
		TeamPet teamPet3 = (((object)CS_0024_003C_003E8__locals8.rws0JBE6kd7 == null) ? null : array.FirstOrDefault((TeamPet p) => p.Species == CS_0024_003C_003E8__locals8.rws0JBE6kd7.Species && p.CatchTime != 0 && p.CatchTime == CS_0024_003C_003E8__locals8.rws0JBE6kd7.CatchTime));
		if ((object)teamPet3 != null)
		{
			TeamPet teamPet4 = eigyMAuukav.esHVGEjAuU(teamPet3.Slot);
			if ((object)teamPet4 != null && teamPet4.Species == teamPet3.Species && teamPet4.CatchTime == teamPet3.CatchTime)
			{
				return teamPet4;
			}
		}
		MbyyS07aYom.Text = "请在脱战后刷新背包，确认该槽位的宠物。";
		return null;
	}

	private void vg8yMFgCIgU()
	{
		if (qjYyM1m6epG.Items.Count != 0)
		{
			return;
		}
		CustomPlan customPlan = x66yMlGQOyQ();
		if ((object)customPlan == null)
		{
			return;
		}
		MAJySreVy6P = customPlan;
		if (string.IsNullOrWhiteSpace(MZxyMzstFeL.Text))
		{
			MZxyMzstFeL.Text = customPlan.Name;
		}
		PlanStep[] array = customPlan.Steps ?? Array.Empty<PlanStep>();
		PlanStep[] array2 = array;
		foreach (PlanStep planStep in array2)
		{
			if ((object)planStep != null)
			{
				QWgyM4TK6xj(planStep);
			}
		}
	}

	[AsyncStateMachine(typeof(AddUnequipStepsAsyncStateMachine))]
	private Task Sf0yM7jdMh4(int P_0)
	{
		AddUnequipStepsAsyncStateMachine stateMachine = default(AddUnequipStepsAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.slot = P_0;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void Di5yMnWbSsp()
	{
		if (base.IsDisposed || base.Disposing)
		{
			return;
		}
		PlanStep[] array = WR9yMYUQaUR();
		CustomPlan customPlan = ((array.Length == 0) ? x66yMlGQOyQ() : null);
		IEnumerable<PlanStep> steps;
		if (array.Length == 0)
		{
			IEnumerable<PlanStep> enumerable = customPlan?.Steps ?? Array.Empty<PlanStep>();
			steps = enumerable;
		}
		else
		{
			IEnumerable<PlanStep> enumerable = array;
			steps = enumerable;
		}
		TpKySG4Id6C = PlanOp.RequiredSpecies(steps, customPlan?.BossId ?? ((uint)v3wySbcLaDL.Value));
		for (int i = 0; i < I4xySEnyFtl.Length; i++)
		{
			int num = TpKySG4Id6C[i];
			PictureBox pictureBox = I4xySEnyFtl[i];
			if (!(pictureBox.Tag is int num2) || num2 != num)
			{
				pictureBox.Image = null;
			}
			pictureBox.Tag = num;
			k0fySulm2I0.SetToolTip(pictureBox, (num > 0) ? $"{i + 1} 号位 · {eigyMAuukav.gVLVK0sgtU(num)}" : $"{i + 1} 号位 · 随意");
			if (num > 0 && HurySKjNtJa.Add(num))
			{
				eigyMAuukav.Fl2VPfSFrS(num, P_1: true);
				SieyS6xdtnj = Environment.TickCount64 + 13000;
			}
		}
		cLkyMaRcAYx();
	}

	private void cLkyMaRcAYx()
	{
		int num = 4;
		string p_ = null;
		int num2 = 0;
		int num3 = 0;
		PictureBox pictureBox = null;
		bool flag = false;
		while (true)
		{
			int num4 = num;
			while (true)
			{
				switch (num4)
				{
				case 7:
					p_ = eigyMAuukav.Fl2VPfSFrS(num2, P_1: false);
					goto case 1;
				default:
					num3 = 0;
					goto case 14;
				case 1:
					pictureBox.Image = TeamManagementPanel.B28yKKNitLR(p_, Math.Min(pictureBox.ClientSize.Width, pictureBox.ClientSize.Height) - 2);
					flag |= pictureBox.Image == null;
					goto IL_012f;
				case 0:
					pictureBox = I4xySEnyFtl[num3];
					if (num2 > 0 && pictureBox.Image == null)
					{
						goto case 7;
					}
					goto IL_012f;
				case 5:
					num2 = TpKySG4Id6C[num3];
					goto case 0;
				case 6:
					return;
				case 14:
					if (num3 >= I4xySEnyFtl.Length)
					{
						break;
					}
					goto case 5;
				case 2:
					break;
				case 995:
					continue;
				case 4:
					goto end_IL_015b;
					IL_012f:
					num3++;
					goto case 14;
				}
				BpIySPi6M9c.Enabled = flag && Environment.TickCount64 < SieyS6xdtnj;
				return;
				end_IL_015b:
				break;
			}
			flag = false;
			num = 3;
		}
	}

	private bool JsYyM3QLFjN()
	{
		if (qjYyM1m6epG.Items.Count != 0)
		{
			return ThemedMessageBox.KxVDa71I1h(this, "放弃当前操作列表？", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
		}
		return true;
	}

	private void asyyMVKE3v5()
	{
		vC1yMdE38M3();
		if (!qRtyS5MZ7Is)
		{
			if (JsYyM3QLFjN())
			{
				qjYyM1m6epG.Items.Clear();
				MAJySreVy6P = null;
				Di5yMnWbSsp();
				MbyyS07aYom.Text = "已清空操作。";
			}
		}
		else
		{
			MbyyS07aYom.Text = "等本场和背包回包结束后再清空。";
		}
	}

	private CustomPlan? x66yMlGQOyQ()
	{
		if (!(sLryMfZ0FqO.SelectedItem is string name))
		{
			return null;
		}
		return CustomPlan.Load(name);
	}

	private void iU3yMI10W8Z(string? P_0 = null)
	{
		sLryMfZ0FqO.Items.Clear();
		ListBox.ObjectCollection items = sLryMfZ0FqO.Items;
		object[] array = CustomPlan.List();
		object[] items2 = array;
		items.AddRange(items2);
		if (P_0 != null)
		{
			sLryMfZ0FqO.SelectedItem = P_0;
		}
	}

	private void LlhyMWkRxDH()
	{
		vC1yMdE38M3();
		if (!qRtyS5MZ7Is && !Y7jyS8dQjqR)
		{
			CustomPlan customPlan = x66yMlGQOyQ();
			if ((object)customPlan == null || !JsYyM3QLFjN())
			{
				return;
			}
			tvCySg5JaqW.Checked = false;
			qjYyM1m6epG.Items.Clear();
			MAJySreVy6P = customPlan;
			MZxyMzstFeL.Text = customPlan.Name;
			PlanStep[] array = customPlan.Steps ?? Array.Empty<PlanStep>();
			PlanStep[] array2 = array;
			foreach (PlanStep planStep in array2)
			{
				if ((object)planStep != null)
				{
					QWgyM4TK6xj(planStep);
				}
			}
			Di5yMnWbSsp();
			MbyyS07aYom.Text = "已载入方案「" + customPlan.Name + "」。";
		}
		else
		{
			MbyyS07aYom.Text = "请先等当前操作结束。";
		}
	}

	private void UtvyMqR8TWV()
	{
		vC1yMdE38M3();
		if (!qRtyS5MZ7Is)
		{
			PlanStep[] array = WR9yMYUQaUR();
			if (array.Length != 0)
			{
				string text = MZxyMzstFeL.Text.Trim();
				if (!string.Equals(text, MAJySreVy6P?.Name, StringComparison.OrdinalIgnoreCase) && CustomPlan.List().Contains<string>(text, StringComparer.OrdinalIgnoreCase) && ThemedMessageBox.KxVDa71I1h(this, "覆盖同名方案？", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
				{
					return;
				}
				uint num = array.Select((PlanStep P_0) => PlanOp.Read(P_0, (uint)v3wySbcLaDL.Value)).FirstOrDefault((PlanOp op) => (object)op != null && op.Action == PlanAction.Start)?.Value ?? ((uint)v3wySbcLaDL.Value);
				if (!PlanOp.HasCompleteBattles(array, num))
				{
					MbyyS07aYom.Text = "有对局未录到结算，请重录或删除未完成的对局。";
					return;
				}
				string text2 = new CustomPlan(text, num, LavySygxrni.Checked, tvCySg5JaqW.Checked, E0WySHK1BiH.Checked, MAJySreVy6P?.Pets, array).Save();
				if (text2.Length == 0)
				{
					qjYyM1m6epG.Items.Clear();
					MZxyMzstFeL.Clear();
					MAJySreVy6P = null;
					iU3yMI10W8Z(text);
					Di5yMnWbSsp();
					MbyyS07aYom.Text = "方案「" + text + "」保存成功。";
				}
				else
				{
					MbyyS07aYom.Text = text2;
				}
			}
			else
			{
				MbyyS07aYom.Text = "先在游戏里录制操作。";
			}
		}
		else
		{
			MbyyS07aYom.Text = "等本场和背包回包结束后再保存。";
		}
	}

	private void AU9yMv2gyV4()
	{
		if (sLryMfZ0FqO.SelectedItem is string text && ThemedMessageBox.KxVDa71I1h(this, "删除「" + text + "」？", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
		{
			string text2 = CustomPlan.Delete(text);
			iU3yMI10W8Z();
			Di5yMnWbSsp();
			MbyyS07aYom.Text = ((text2.Length == 0) ? ("已删除「" + text + "」。") : text2);
		}
	}

	[AsyncStateMachine(typeof(VerifyAsyncStateMachine))]
	private Task PjUyMBV1y04()
	{
		VerifyAsyncStateMachine stateMachine = default(VerifyAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ExecuteAsyncStateMachine))]
	private Task CWUyMjYLyNb()
	{
		ExecuteAsyncStateMachine stateMachine = default(ExecuteAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[CompilerGenerated]
	private void yuSyMZqj6O2(object? _, EventArgs P_1)
	{
		if (!qRtyS5MZ7Is && !Y7jyS8dQjqR && qjYyM1m6epG.SelectedItems.Count != 0)
		{
			qjYyM1m6epG.SelectedItems[0].Remove();
			Di5yMnWbSsp();
		}
	}

	[CompilerGenerated]
	private void gbtyMUVJQeK(object? _, EventArgs P_1)
	{
		if (LavySygxrni.Checked)
		{
			Gt6yMO687Gu();
		}
	}

	[CompilerGenerated]
	private void gMXyMmIHM8Y(object? _, EventArgs P_1)
	{
		Gt6yMO687Gu();
	}

	[CompilerGenerated]
	[AsyncStateMachine(typeof(ConstructorCallback24_3StateMachine))]
	private void ihGyMt8d0Fg(object? _, EventArgs P_1)
	{
		ConstructorCallback24_3StateMachine stateMachine = default(ConstructorCallback24_3StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	private void qx8yMwTRS84(object? _, EventArgs P_1)
	{
		if (sIAyScM606e != null)
		{
			sIAyScM606e.Vv0zuPqybC = E0WySHK1BiH.Checked;
		}
	}

	[CompilerGenerated]
	[AsyncStateMachine(typeof(ConstructorCallback24_6StateMachine))]
	private void yHVyMCrW2qk(object? _, EventArgs P_1)
	{
		ConstructorCallback24_6StateMachine stateMachine = default(ConstructorCallback24_6StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	private void dI0yMhD8jAW(object? _, EventArgs P_1)
	{
		Di5yMnWbSsp();
	}

	[CompilerGenerated]
	private void vY3yMXHkrhY(object? _, EventArgs P_1)
	{
		LlhyMWkRxDH();
	}

	[CompilerGenerated]
	private void vmayMRjpnJY(object? _, EventArgs P_1)
	{
		LlhyMWkRxDH();
	}

	[CompilerGenerated]
	private void kx5yMQlLpIg(object? _, EventArgs P_1)
	{
		AU9yMv2gyV4();
	}

	[AsyncStateMachine(typeof(ConstructorCallback24_12StateMachine))]
	[CompilerGenerated]
	private void p2LyMNi7pCQ(object? _, EventArgs P_1)
	{
		ConstructorCallback24_12StateMachine stateMachine = default(ConstructorCallback24_12StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[AsyncStateMachine(typeof(ConstructorCallback24_14StateMachine))]
	[CompilerGenerated]
	private void Tp8yM21Zgfx(object? _, EventArgs P_1)
	{
		ConstructorCallback24_14StateMachine stateMachine = default(ConstructorCallback24_14StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	private void IvlyM9ieOE3(object? _, EventArgs P_1)
	{
		vC1yMdE38M3();
	}

	[CompilerGenerated]
	private void BBhyMkVZG4e(object? _, EventArgs P_1)
	{
		cLkyMaRcAYx();
	}

	[CompilerGenerated]
	private void jpkyMpqDWb0(object? _, FormClosingEventArgs P_1)
	{
		vC1yMdE38M3();
		if (P_1.CloseReason == CloseReason.UserClosing && Y7jyS8dQjqR)
		{
			P_1.Cancel = true;
		}
		else if (P_1.CloseReason == CloseReason.UserClosing && !JsYyM3QLFjN())
		{
			P_1.Cancel = true;
		}
	}

	[CompilerGenerated]
	private PlanOp M63yMsQx2E8(PlanStep P_0)
	{
		return PlanOp.Read(P_0, (uint)v3wySbcLaDL.Value);
	}

	[CompilerGenerated]
	private bool YH2yMTm8ylK(Control P_0)
	{
		if (P_0.Enabled && P_0 != JytySSugAfG)
		{
			return P_0 != MbyyS07aYom;
		}
		return false;
	}

	static BattlePlanEditorForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
