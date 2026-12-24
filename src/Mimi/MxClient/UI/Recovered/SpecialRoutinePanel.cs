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
using MxClient.UI;
using MxClient.Core.Pet.Recovered;





namespace MxClient.UI.Recovered;

internal sealed class SpecialRoutinePanel : UserControl
{
	[CompilerGenerated]
	private sealed class CallbackScope11_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int parKLsMbBc7;

			public AsyncVoidMethodBuilder Q3xKLTyg3rS;

			public CallbackScope11_0 hTnKLA5I9AZ;

			private TaskAwaiter<bool> d39KL1J8Tng;

			private void MoveNext()
			{
				int num = parKLsMbBc7;
				CallbackScope11_0 _003C_003Ec__DisplayClass11_1 = hTnKLA5I9AZ;
				try
				{
					if (num != 0)
					{
						ComboBox r2TydqFUnbf = _003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.r2TydqFUnbf;
						ComboBox rurydvkS3vm = _003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.rurydvkS3vm;
						Button m7hydUBC3xP = _003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.m7hydUBC3xP;
						bool flag = (_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.EgwydZXyevU.Enabled = false);
						bool flag3 = (m7hydUBC3xP.Enabled = flag);
						bool enabled = (rurydvkS3vm.Enabled = flag3);
						r2TydqFUnbf.Enabled = enabled;
						_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.pbeydjLMTR6.Text = "正在刷新队伍…";
					}
					try
					{
						TaskAwaiter<bool> awaiter;
						bool enabled;
						if (num == 0)
						{
							awaiter = d39KL1J8Tng;
							d39KL1J8Tng = default(TaskAwaiter<bool>);
							num = (parKLsMbBc7 = -1);
						}
						else
						{
							enabled = _003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.Ny4ydI4I1E9 != null;
							if (!enabled)
							{
								goto IL_014d;
							}
							awaiter = _003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.Ny4ydI4I1E9().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (parKLsMbBc7 = 0);
								d39KL1J8Tng = awaiter;
								Q3xKLTyg3rS.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						enabled = awaiter.GetResult();
						goto IL_014d;
						IL_014d:
						bool flag6 = enabled;
						if (!_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.IsDisposed)
						{
							_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.v9nyd3nGYRE();
							if (!flag6)
							{
								_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.pbeydjLMTR6.Text = "未能刷新队伍，请稍后重试。";
								_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.EgwydZXyevU.Enabled = false;
							}
						}
					}
					catch (Exception ex)
					{
						if (_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.IsDisposed)
						{
						}
						else
						{
							_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.pbeydjLMTR6.Text = "刷新失败：" + ex.Message;
							_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.EgwydZXyevU.Enabled = false;
						}
					}
					finally
					{
						if (num < 0 && !_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.IsDisposed)
						{
							ComboBox r2TydqFUnbf2 = _003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.r2TydqFUnbf;
							ComboBox rurydvkS3vm2 = _003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.rurydvkS3vm;
							bool flag3 = (_003C_003Ec__DisplayClass11_1.TVl0FMW4OwY.m7hydUBC3xP.Enabled = true);
							bool enabled = (rurydvkS3vm2.Enabled = flag3);
							r2TydqFUnbf2.Enabled = enabled;
						}
					}
				}
				catch (Exception exception)
				{
					parKLsMbBc7 = -2;
					Q3xKLTyg3rS.SetException(exception);
					return;
				}
				parKLsMbBc7 = -2;
				Q3xKLTyg3rS.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				Q3xKLTyg3rS.SetStateMachine(P_0);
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

		public SpecialRoutinePanel TVl0FMW4OwY;

		public SpecialRoutineChoice g510FScDCs4;

		public CallbackScope11_0()
		{
		}

		static CallbackScope11_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope13_0
	{
		public SpecialRoutineOption cwV0Fcu6j1V;

		public CallbackScope13_0()
		{
		}

		static CallbackScope13_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Func<IReadOnlyList<MicroOperationPet>> EIlydlkaZQZ;

	private readonly Func<Task<bool>>? Ny4ydI4I1E9;

	private readonly Action<SpecialRoutineSelection> fVOydWv10gU;

	private readonly ComboBox r2TydqFUnbf;

	private readonly ComboBox rurydvkS3vm;

	private readonly Label inxydB8HE7p;

	private readonly Label pbeydjLMTR6;

	private readonly Button EgwydZXyevU;

	private readonly Button m7hydUBC3xP;

	private bool sBbydmVFLt0;

	private SpecialRoutineChoice? HJyydtIKkkK;

	internal SpecialRoutinePanel(Func<IReadOnlyList<MicroOperationPet>> P_0, Func<Task<bool>>? refresh, Action<SpecialRoutineSelection> P_2, SpecialRoutineChoice? remembered = null)
	{
		r2TydqFUnbf = new ComboBox
		{
			Name = "specialMode",
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		rurydvkS3vm = new ComboBox
		{
			Name = "specialPet",
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		inxydB8HE7p = new Label();
		pbeydjLMTR6 = new Label
		{
			Name = "specialHint"
		};
		EgwydZXyevU = new Button
		{
			Name = "specialRun",
			Text = "开始执行"
		};
		m7hydUBC3xP = new Button
		{
			Text = "刷新队伍"
		};
		CallbackScope11_0 CS_0024_003C_003E8__locals14 = new CallbackScope11_0();
		CS_0024_003C_003E8__locals14.g510FScDCs4 = remembered;
		CS_0024_003C_003E8__locals14.TVl0FMW4OwY = this;
		EIlydlkaZQZ = P_0;
		Ny4ydI4I1E9 = refresh;
		fVOydWv10gU = P_2;
		HJyydtIKkkK = CS_0024_003C_003E8__locals14.g510FScDCs4;
		Dock = DockStyle.Fill;
		AutoScroll = true;
		Label label = new Label
		{
			Text = "选择专用流程和目标宠物，再开始执行。",
			Bounds = new Rectangle(20, 15, 420, 26)
		};
		Label label2 = new Label
		{
			Text = "专用流程",
			Bounds = new Rectangle(20, 57, 70, 25),
			TextAlign = ContentAlignment.MiddleLeft
		};
		Label label3 = new Label
		{
			Text = "目标宠物",
			Bounds = new Rectangle(20, 99, 70, 25),
			TextAlign = ContentAlignment.MiddleLeft
		};
		r2TydqFUnbf.SetBounds(100, 57, 340, 25);
		rurydvkS3vm.SetBounds(100, 99, 224, 25);
		m7hydUBC3xP.SetBounds(334, 97, 106, 29);
		inxydB8HE7p.SetBounds(20, 141, 420, 62);
		pbeydjLMTR6.SetBounds(20, 211, 296, 52);
		EgwydZXyevU.SetBounds(330, 218, 110, 34);
		inxydB8HE7p.ForeColor = (pbeydjLMTR6.ForeColor = SystemColors.GrayText);
		r2TydqFUnbf.AccessibleName = "专用压 PP 流程";
		rurydvkS3vm.AccessibleName = "特殊流程目标宠物";
		base.Controls.AddRange(new Control[9] { label, label2, label3, r2TydqFUnbf, rurydvkS3vm, m7hydUBC3xP, inxydB8HE7p, pbeydjLMTR6, EgwydZXyevU });
		ComboBox.ObjectCollection items = r2TydqFUnbf.Items;
		object[] xRwyJMmivqw = SpecialRoutineOption.XRwyJMmivqw;
		items.AddRange(xRwyJMmivqw);
		r2TydqFUnbf.SelectedIndexChanged += delegate
		{
			CS_0024_003C_003E8__locals14.TVl0FMW4OwY.v9nyd3nGYRE();
		};
		rurydvkS3vm.SelectedIndexChanged += delegate
		{
			if (CS_0024_003C_003E8__locals14.TVl0FMW4OwY.sBbydmVFLt0)
			{
			}
			else
			{
				if (CS_0024_003C_003E8__locals14.TVl0FMW4OwY.r2TydqFUnbf.SelectedItem is SpecialRoutineOption cNb3ujyDCVQtkHHNdfN5)
				{
					if (CS_0024_003C_003E8__locals14.TVl0FMW4OwY.rurydvkS3vm.SelectedItem is MicroOperationPet bsqjrLyOwsby58ywLTQy2)
					{
						CS_0024_003C_003E8__locals14.TVl0FMW4OwY.HJyydtIKkkK = new SpecialRoutineChoice(cNb3ujyDCVQtkHHNdfN5.Kind, bsqjrLyOwsby58ywLTQy2.ra7yDyceQux());
					}
				}
				CS_0024_003C_003E8__locals14.TVl0FMW4OwY.n4TydVR38SX();
			}
		};
		m7hydUBC3xP.Click += [AsyncStateMachine(typeof(CallbackScope11_0.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
		{
			CallbackScope11_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope11_0.AsyncCallbackStateMachine);
			stateMachine.Q3xKLTyg3rS = AsyncVoidMethodBuilder.Create();
			stateMachine.hTnKLA5I9AZ = CS_0024_003C_003E8__locals14;
			stateMachine.parKLsMbBc7 = -1;
			stateMachine.Q3xKLTyg3rS.Start(ref stateMachine);
		};
		EgwydZXyevU.Click += delegate
		{
			if (CS_0024_003C_003E8__locals14.TVl0FMW4OwY.r2TydqFUnbf.SelectedItem is SpecialRoutineOption cNb3ujyDCVQtkHHNdfN5)
			{
				if (CS_0024_003C_003E8__locals14.TVl0FMW4OwY.rurydvkS3vm.SelectedItem is MicroOperationPet bsqjrLyOwsby58ywLTQy2 && cNb3ujyDCVQtkHHNdfN5.dAfyDRLiWjf(bsqjrLyOwsby58ywLTQy2) == null)
				{
					CS_0024_003C_003E8__locals14.TVl0FMW4OwY.fVOydWv10gU(new SpecialRoutineSelection(cNb3ujyDCVQtkHHNdfN5, bsqjrLyOwsby58ywLTQy2));
				}
			}
		};
		r2TydqFUnbf.SelectedItem = SpecialRoutineOption.XRwyJMmivqw.FirstOrDefault((SpecialRoutineOption o) => o.Kind == CS_0024_003C_003E8__locals14.g510FScDCs4?.Kind) ?? SpecialRoutineOption.XRwyJMmivqw[0];
	}

	internal void v9nyd3nGYRE()
	{
		SpecialRoutineOption cNb3ujyDCVQtkHHNdfN5 = r2TydqFUnbf.SelectedItem as SpecialRoutineOption;
		if ((object)cNb3ujyDCVQtkHHNdfN5 == null)
		{
			return;
		}
		MicroOperationPet bsqjrLyOwsby58ywLTQy2 = rurydvkS3vm.SelectedItem as MicroOperationPet;
		sBbydmVFLt0 = true;
		rurydvkS3vm.BeginUpdate();
		try
		{
			rurydvkS3vm.Items.Clear();
			foreach (MicroOperationPet item in EIlydlkaZQZ().Where(cNb3ujyDCVQtkHHNdfN5.s8VyDXngGbG))
			{
				rurydvkS3vm.Items.Add(item);
			}
			int? num2 = bsqjrLyOwsby58ywLTQy2?.i0AyOfaZefv();
			int num3 = cNb3ujyDCVQtkHHNdfN5.U2byDf9MiDm();
			uint? num5 = ((num2 == num3) ? new uint?(bsqjrLyOwsby58ywLTQy2.ra7yDyceQux()) : ((HJyydtIKkkK?.Kind != cNb3ujyDCVQtkHHNdfN5.Kind) ? ((uint?)null) : new uint?(HJyydtIKkkK.CatchTime)));
			MicroOperationPet bsqjrLyOwsby58ywLTQy3 = MicroOperationPet.xcwyOhhkTSM(rurydvkS3vm.Items.Cast<MicroOperationPet>(), cNb3ujyDCVQtkHHNdfN5.U2byDf9MiDm(), num5.GetValueOrDefault());
			rurydvkS3vm.SelectedIndex = (((object)bsqjrLyOwsby58ywLTQy3 != null) ? rurydvkS3vm.Items.IndexOf(bsqjrLyOwsby58ywLTQy3) : ((rurydvkS3vm.Items.Count != 1 || num5.HasValue) ? (-1) : 0));
		}
		finally
		{
			rurydvkS3vm.EndUpdate();
			sBbydmVFLt0 = false;
		}
		inxydB8HE7p.Text = cNb3ujyDCVQtkHHNdfN5.JrLyJ0PpuPv();
		n4TydVR38SX();
	}

	private void n4TydVR38SX()
	{
		CallbackScope13_0 CS_0024_003C_003E8__locals4 = new CallbackScope13_0();
		EgwydZXyevU.Enabled = false;
		object selectedItem = r2TydqFUnbf.SelectedItem;
		CS_0024_003C_003E8__locals4.cwV0Fcu6j1V = selectedItem as SpecialRoutineOption;
		if ((object)CS_0024_003C_003E8__locals4.cwV0Fcu6j1V == null)
		{
			return;
		}
		if (rurydvkS3vm.SelectedItem is MicroOperationPet bsqjrLyOwsby58ywLTQy2)
		{
			string text = CS_0024_003C_003E8__locals4.cwV0Fcu6j1V.dAfyDRLiWjf(bsqjrLyOwsby58ywLTQy2);
			EgwydZXyevU.Enabled = text == null;
			pbeydjLMTR6.Text = text ?? $"当前防控 PP：{bsqjrLyOwsby58ywLTQy2.dapyOTMDEZD().First((MicroOperationSkill s) => s.Id == CS_0024_003C_003E8__locals4.cwV0Fcu6j1V.YCvyJyVVekx()).fXNyDOtkdRp()}。请在对局开始前执行。";
		}
		else
		{
			pbeydjLMTR6.Text = ((rurydvkS3vm.Items.Count == 0) ? "队伍中没有对应宠物，请刷新队伍。" : "请选择要操作的那只宠物。");
		}
	}

	static SpecialRoutinePanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
