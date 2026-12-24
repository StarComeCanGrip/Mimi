using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Net;
using MxClient.Core.Net.Recovered;
using MxClient.Core.Resources;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class ResourceReplacementForm : ClientSurfaceForm
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback9_15StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public ResourceReplacementForm _003C_003E4__this;

		private TaskAwaiter<ResourceResetResult> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ResourceReplacementForm resourceReplacementForm = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00bf;
				}
				if (!resourceReplacementForm.b42ybiGkqQ4)
				{
					ApplicationStartup.GetConfig().MorphStrictMode = resourceReplacementForm.Mi3ybeQQRAU.Checked;
					if (!resourceReplacementForm.Mi3ybeQQRAU.Checked)
					{
						resourceReplacementForm.Enabled = false;
						goto IL_00bf;
					}
					if (ApplicationStartup.GetConfig().TrySave())
					{
						resourceReplacementForm.bkZybYaeUuK.Text = "严格模式已开启：保存并应用后或下次进入游戏生效。";
					}
					else
					{
						ApplicationStartup.GetConfig().MorphStrictMode = false;
						resourceReplacementForm.JRNz9XJeE1();
						resourceReplacementForm.bkZybYaeUuK.Text = "严格模式配置保存失败，未启用。";
					}
				}
				goto end_IL_0011;
				IL_00bf:
				try
				{
					TaskAwaiter<ResourceResetResult> awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<ResourceResetResult>);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter = ResourceProxyController.vTSguzrAO4D(P_0: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					ResourceResetResult result = awaiter.GetResult();
					resourceReplacementForm.bkZybYaeUuK.Text = result.aYtgKeOnUXj();
					if (!result.s6NgKdbSn1A())
					{
						ThemedMessageBox.KxVDa71I1h(resourceReplacementForm, result.aYtgKeOnUXj(), "奶龙微端 · 资源恢复", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
				catch (Exception ex)
				{
					resourceReplacementForm.bkZybYaeUuK.Text = "关闭未完成：" + ex.Message;
				}
				finally
				{
					if (num < 0)
					{
						resourceReplacementForm.Enabled = true;
					}
				}
				end_IL_0011:;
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

		static ConstructorCallback9_15StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope24_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int th6KLgU9YeY;

			public AsyncVoidMethodBuilder YVmKLHjrhfP;

			public CallbackScope24_0 eRgKL0MC8HP;

			private TaskAwaiter<ResourceResetResult> wrbKLEDSFpa;

			private void MoveNext()
			{
				int num = th6KLgU9YeY;
				CallbackScope24_0 callbackScope24_ = eRgKL0MC8HP;
				try
				{
					if (num != 0)
					{
						callbackScope24_.WDZ08geOVtU.Enabled = false;
					}
					try
					{
						TaskAwaiter<ResourceResetResult> awaiter;
						if (num == 0)
						{
							awaiter = wrbKLEDSFpa;
							wrbKLEDSFpa = default(TaskAwaiter<ResourceResetResult>);
							num = (th6KLgU9YeY = -1);
						}
						else
						{
							awaiter = ResourceProxyController.IXsgufvgRc1(P_0: true).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (th6KLgU9YeY = 0);
								wrbKLEDSFpa = awaiter;
								YVmKLHjrhfP.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						ResourceResetResult result = awaiter.GetResult();
						callbackScope24_.WvY08H1CFrX.JRNz9XJeE1();
						ThemedMessageBox.KxVDa71I1h(callbackScope24_.WDZ08geOVtU, result.aYtgKeOnUXj() + "\r\n重新打开诊断可查看操作后的状态。", "奶龙微端 · 资源替换", MessageBoxButtons.OK, result.s6NgKdbSn1A() ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
						callbackScope24_.WDZ08geOVtU.DialogResult = DialogResult.OK;
					}
					catch (Exception ex)
					{
						ThemedMessageBox.KxVDa71I1h(callbackScope24_.WDZ08geOVtU, "修复未完成：" + ex.Message);
					}
					finally
					{
						if (num < 0 && !callbackScope24_.WDZ08geOVtU.IsDisposed)
						{
							callbackScope24_.WDZ08geOVtU.Enabled = true;
						}
					}
				}
				catch (Exception exception)
				{
					th6KLgU9YeY = -2;
					YVmKLHjrhfP.SetException(exception);
					return;
				}
				th6KLgU9YeY = -2;
				YVmKLHjrhfP.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				YVmKLHjrhfP.SetStateMachine(P_0);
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

		public StringBuilder uIm08y8yh8O;

		public ClientSurfaceForm WDZ08geOVtU;

		public ResourceReplacementForm WvY08H1CFrX;

		internal void KYC0LflH1nJ(string s)
		{
			uIm08y8yh8O.AppendLine(s);
		}

		static CallbackScope24_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope27_0
	{
		public MorphRule[] hVf08EI9RFy;

		static CallbackScope27_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RestoreDefaultsStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public ResourceReplacementForm _003C_003E4__this;

		private CallbackScope27_0 _003C_003E8__1;

		private ResourceResetResult _003Creset_003E5__2;

		private TaskAwaiter<ResourceResetResult> _003C_003Eu__1;

		private TaskAwaiter<ReplacementLedgerReport> _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ResourceReplacementForm resourceReplacementForm = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_004c;
				}
				if (ThemedMessageBox.KxVDa71I1h(resourceReplacementForm, "清空所有规则并还原游戏原始资源？\n（会删除由规则写入的本机缓存条目，账号与卡密不受影响）", "奶龙微端 · 资源替换", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
				{
					resourceReplacementForm.Enabled = false;
					goto IL_004c;
				}
				goto end_IL_000f;
				IL_004c:
				try
				{
					TaskAwaiter<ReplacementLedgerReport> awaiter;
					TaskAwaiter<ResourceResetResult> awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(TaskAwaiter<ReplacementLedgerReport>);
							num = (_003C_003E1__state = -1);
							goto IL_0243;
						}
						_003C_003E8__1 = new CallbackScope27_0();
						_003C_003E8__1.hVf08EI9RFy = resourceReplacementForm.QHwybJFWY4f.ToArray();
						awaiter2 = ResourceProxyController.IXsgufvgRc1(P_0: true).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<ResourceResetResult>);
						num = (_003C_003E1__state = -1);
					}
					ResourceResetResult result = awaiter2.GetResult();
					_003Creset_003E5__2 = result;
					resourceReplacementForm.JRNz9XJeE1();
					resourceReplacementForm.YFFybDSNXw4.ReplaceAll(Array.Empty<MorphRule>());
					if (resourceReplacementForm.YFFybDSNXw4.Save())
					{
						resourceReplacementForm.QHwybJFWY4f.Clear();
						MorphRuleSet.Reload();
						resourceReplacementForm.UY8ybFQ0I4p = "";
						resourceReplacementForm.MFGyb4Ru1JC.Text = "还没有规则 —— 点左下「新增…」添加一条，或「导入规则…」批量导入。";
						resourceReplacementForm.MUsz27vVac();
						RestoreDefaultsStateMachine callbackState1 = this;
						awaiter = Task.Run(() => ResourceReplacementManager.E2IguVPFlJv(callbackState1._003C_003E8__1.hVf08EI9RFy)).GetAwaiter();
						if (awaiter.IsCompleted)
						{
							goto IL_0243;
						}
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					resourceReplacementForm.YFFybDSNXw4.ReplaceAll(_003C_003E8__1.hVf08EI9RFy);
					resourceReplacementForm.bkZybYaeUuK.Text = "规则文件保存失败，还原未完成；未清空缓存记录。";
					ThemedMessageBox.KxVDa71I1h(resourceReplacementForm, resourceReplacementForm.bkZybYaeUuK.Text, "奶龙微端 · 资源恢复", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					goto end_IL_004c;
					IL_0243:
					ReplacementLedgerReport result2 = awaiter.GetResult();
					bool flag = _003Creset_003E5__2.s6NgKdbSn1A() && result2.Succeeded;
					resourceReplacementForm.bkZybYaeUuK.Text = $"缓存：删除 {result2.Removed}，原已不存在 {result2.Missing}，失败 {result2.Failed}，待清记录 {result2.Tracked}。";
					string p_ = _003Creset_003E5__2.aYtgKeOnUXj() + "\r\n" + resourceReplacementForm.bkZybYaeUuK.Text + ((result2.Error.Length > 0) ? ("\r\n" + result2.Error) : "");
					ThemedMessageBox.KxVDa71I1h(resourceReplacementForm, p_, flag ? "按记录清理完成，请重新登录验证" : "还原尚未完成，可保留记录重试", MessageBoxButtons.OK, flag ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
					_003C_003E8__1 = null;
					_003Creset_003E5__2 = default(ResourceResetResult);
					end_IL_004c:;
				}
				catch (Exception ex)
				{
					resourceReplacementForm.bkZybYaeUuK.Text = "还原未完成：" + ex.Message;
				}
				finally
				{
					if (num < 0)
					{
						resourceReplacementForm.Enabled = true;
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

		static RestoreDefaultsStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SaveAllStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public ResourceReplacementForm _003C_003E4__this;

		private (int ok, int fail, int skipped, string error) _003Capplied_003E5__2;

		private string _003CstrictNote_003E5__3;

		private TaskAwaiter<(int ok, int fail, int skipped, string error)> _003C_003Eu__1;

		private TaskAwaiter<ResourceResetResult> _003C_003Eu__2;

		private TaskAwaiter<bool> _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ResourceReplacementForm resourceReplacementForm = _003C_003E4__this;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_06c8;
				}
				if (resourceReplacementForm.UY8ybFQ0I4p.Length <= 0)
				{
					resourceReplacementForm.Enabled = false;
					goto IL_06c8;
				}
				ThemedMessageBox.KxVDa71I1h(resourceReplacementForm, "规则读取失败，未覆盖原文件：" + resourceReplacementForm.UY8ybFQ0I4p, "奶龙微端 · 资源替换", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				goto end_IL_0022;
				IL_06c8:
				try
				{
					TaskAwaiter<(int, int, int, string)> awaiter;
					TaskAwaiter<bool> awaiter3;
					TaskAwaiter<ResourceResetResult> awaiter2;
					(int, int, int, string) result;
					ResourceResetResult result2;
					bool result3;
					List<string> list;
					IEnumerator<MorphRule> enumerator;
					int value;
					switch (num)
					{
					default:
						resourceReplacementForm.YFFybDSNXw4.ReplaceAll(resourceReplacementForm.QHwybJFWY4f);
						if (resourceReplacementForm.YFFybDSNXw4.Save())
						{
							MorphRuleSet.Reload();
							resourceReplacementForm.MUsz27vVac();
							awaiter = Task.Run(() => ResourceReplacementManager.Y6kgunclXBd()).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_01fe;
						}
						ThemedMessageBox.KxVDa71I1h(resourceReplacementForm, "写入规则文件失败（可能是权限或文件被占用）。", "奶龙微端 · 资源替换", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						goto end_IL_0080;
					case 2:
						awaiter3 = _003C_003Eu__3;
						_003C_003Eu__3 = default(TaskAwaiter<bool>);
						num = (_003C_003E1__state = -1);
						goto IL_01c5;
					case 1:
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default(TaskAwaiter<ResourceResetResult>);
						num = (_003C_003E1__state = -1);
						goto IL_02a2;
					case 0:
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(TaskAwaiter<(int, int, int, string)>);
							num = (_003C_003E1__state = -1);
							goto IL_01fe;
						}
						IL_01fe:
						result = awaiter.GetResult();
						_003Capplied_003E5__2 = result;
						_003CstrictNote_003E5__3 = "";
						if (!ApplicationStartup.GetConfig().MorphStrictMode || resourceReplacementForm.QHwybJFWY4f.Any((MorphRule r) => r.Enabled))
						{
							goto IL_02d0;
						}
						awaiter2 = ResourceProxyController.vTSguzrAO4D(P_0: true).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_02a2;
						IL_02a2:
						result2 = awaiter2.GetResult();
						resourceReplacementForm.JRNz9XJeE1();
						_003CstrictNote_003E5__3 = (result2.s6NgKdbSn1A() ? "无启用规则，已停止严格模式。" : result2.aYtgKeOnUXj());
						goto IL_02d0;
						IL_01c5:
						result3 = awaiter3.GetResult();
						_003CstrictNote_003E5__3 += (result3 ? "\u3000·\u3000严格模式已开始拦截" : ("\u3000·\u3000严格模式启动失败：" + ResourceProxyController.OSqgKPlZQyP()));
						break;
						IL_02d0:
						if (!ApplicationStartup.GetConfig().MorphStrictMode || resourceReplacementForm.QHwybJFWY4f.Count((MorphRule r) => r.Enabled) <= 0)
						{
							break;
						}
						list = new List<string>();
						enumerator = resourceReplacementForm.QHwybJFWY4f.Where((MorphRule r) => r.Enabled && r.Mode != "block").GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								string text = (enumerator.Current.Match ?? "").Trim();
								if (text.Length == 0 || (text[0] == '/' && text[text.Length - 1] == '/'))
								{
									continue;
								}
								if (!text.StartsWith("http", StringComparison.OrdinalIgnoreCase))
								{
									if (text.StartsWith('/'))
									{
										list.Add(VerConfig.Url(text));
									}
								}
								else
								{
									list.Add(text);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						value = ResourceProxyController.iw6gKgAxwdI(list);
						_003CstrictNote_003E5__3 = $"\u3000·\u3000已清缓存 {value} 条";
						awaiter3 = ResourceProxyController.Hchgu9Ni7y2(P_0: true).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_01c5;
					}
					resourceReplacementForm.bkZybYaeUuK.Text = ((_003CstrictNote_003E5__3.Length > 0) ? _003CstrictNote_003E5__3.Trim() : ((_003Capplied_003E5__2.ok + _003Capplied_003E5__2.fail + _003Capplied_003E5__2.skipped == 0) ? ("已保存 " + resourceReplacementForm.QHwybJFWY4f.Count + " 条（当前没有可立即写入的规则）。") : ($"已保存 {resourceReplacementForm.QHwybJFWY4f.Count} 条 · 立即生效 {_003Capplied_003E5__2.ok} 条" + ((_003Capplied_003E5__2.fail > 0) ? $"，失败 {_003Capplied_003E5__2.fail} 条" : "") + ((_003Capplied_003E5__2.skipped > 0) ? $"，{_003Capplied_003E5__2.skipped} 条需开「进图加速」或「严格模式」" : ""))));
					if (_003Capplied_003E5__2.error.Length > 0)
					{
						Label bkZybYaeUuK = resourceReplacementForm.bkZybYaeUuK;
						bkZybYaeUuK.Text = bkZybYaeUuK.Text + "\u3000·\u3000" + _003Capplied_003E5__2.error;
					}
					_003Capplied_003E5__2 = default((int, int, int, string));
					_003CstrictNote_003E5__3 = null;
					end_IL_0080:;
				}
				catch (Exception ex)
				{
					resourceReplacementForm.bkZybYaeUuK.Text = "应用未完成：" + ex.Message;
				}
				finally
				{
					if (num < 0)
					{
						resourceReplacementForm.Enabled = true;
					}
				}
				end_IL_0022:;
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

		static SaveAllStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly int[] FyOybO02FvW;

	private readonly MorphRuleSet YFFybDSNXw4;

	private readonly List<MorphRule> QHwybJFWY4f;

	private readonly ThemedListView RGNybdLSsyM;

	private readonly Label bkZybYaeUuK;

	private readonly Label MFGyb4Ru1JC;

	private readonly CheckBox Mi3ybeQQRAU;

	private bool b42ybiGkqQ4;

	private string UY8ybFQ0I4p;

	private MorphRule? Jxiyb88ADXW
	{
		get
		{
			if (RGNybdLSsyM.SelectedItems.Count != 1)
			{
				return null;
			}
			return RGNybdLSsyM.SelectedItems[0].Tag as MorphRule;
		}
	}

	public ResourceReplacementForm()
	{
		QHwybJFWY4f = new List<MorphRule>();
		MorphRuleSet.TryLoadForMutation(out var set, out UY8ybFQ0I4p);
		YFFybDSNXw4 = set;
		QHwybJFWY4f.AddRange(YFFybDSNXw4.Rules);
		Text = "奶龙微端 · 资源替换";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ShowInTaskbar = false;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ClientSize = new Size(780, 566);
		Font = ClientThemeManager.xkcyEbAWtZs;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		ForeColor = CardColorPalette.WmrybVUOOT4();
		Control.ControlCollection controls = base.Controls;
		SectionHeaderPanel sectionHeaderPanel = new SectionHeaderPanel();
		sectionHeaderPanel.Bounds = new Rectangle(0, 0, 780, 74);
		sectionHeaderPanel.Title = "资源替换";
		sectionHeaderPanel.gG0ybTloPek("按 URL 替换或屏蔽游戏资源，支持本地文件、远程地址与屏蔽");
		controls.Add(sectionHeaderPanel);
		SeparatorPanel separatorPanel = new SeparatorPanel
		{
			Bounds = new Rectangle(16, 80, 748, 338),
			BackColor = ClientThemeManager.XH1y0BxwOkV
		};
		RGNybdLSsyM = new ThemedListView
		{
			Bounds = new Rectangle(14, 12, 720, 314)
		};
		RGNybdLSsyM.Columns.Add("名称", FyOybO02FvW[0]);
		RGNybdLSsyM.Columns.Add("匹配（URL / 正则）", FyOybO02FvW[1]);
		RGNybdLSsyM.Columns.Add("方式", FyOybO02FvW[2]);
		RGNybdLSsyM.Columns.Add("目标", FyOybO02FvW[3]);
		RGNybdLSsyM.CheckBoxes = true;
		RGNybdLSsyM.ItemChecked += delegate(object? _, ItemCheckedEventArgs e)
		{
			if (e.Item.Tag is MorphRule morphRule)
			{
				morphRule.Enabled = e.Item.Checked;
			}
		};
		RGNybdLSsyM.DoubleClick += delegate
		{
			yutzpC1HJ2();
		};
		RGNybdLSsyM.SelectedIndexChanged += delegate
		{
			bfNzNmiQjV();
		};
		RGNybdLSsyM.Resize += delegate
		{
			C3VzQNweFp();
		};
		separatorPanel.Controls.Add(RGNybdLSsyM);
		MFGyb4Ru1JC = new Label
		{
			Bounds = new Rectangle(14, 150, 720, 24),
			Text = ((UY8ybFQ0I4p.Length == 0) ? "还没有规则 —— 点左下「新增…」添加一条，或「导入规则…」批量导入。" : "规则读取失败，已禁止普通保存；请查看诊断或明确执行一键还原。"),
			TextAlign = ContentAlignment.MiddleCenter,
			ForeColor = CardColorPalette.FJBybIxeD3I(),
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f),
			BackColor = CardColorPalette.Card
		};
		separatorPanel.Controls.Add(MFGyb4Ru1JC);
		ThemedActionButton themedActionButton = CreateActionButton("新增…", ActionButtonKind.Secondary, 16, 432, 94);
		ThemedActionButton themedActionButton2 = CreateActionButton("编辑…", ActionButtonKind.Secondary, 118, 432, 94);
		ThemedActionButton themedActionButton3 = CreateActionButton("删除", ActionButtonKind.Destructive, 220, 432, 82);
		ThemedActionButton themedActionButton4 = CreateActionButton("保存并应用", ActionButtonKind.Primary, 618, 432, 146);
		ThemedActionButton themedActionButton5 = CreateActionButton("导入规则…", ActionButtonKind.Quiet, 16, 474, 100);
		ThemedActionButton themedActionButton6 = CreateActionButton("导出规则…", ActionButtonKind.Quiet, 120, 474, 100);
		ThemedActionButton themedActionButton7 = CreateActionButton("整只宠物…", ActionButtonKind.Secondary, 224, 474, 96);
		ThemedActionButton themedActionButton8 = CreateActionButton("批量目录…", ActionButtonKind.Secondary, 324, 474, 96);
		ThemedActionButton themedActionButton9 = CreateActionButton("诊断", ActionButtonKind.Secondary, 424, 474, 64);
		ThemedActionButton themedActionButton10 = CreateActionButton("一键还原", ActionButtonKind.Destructive, 492, 474, 96);
		ThemedActionButton themedActionButton11 = CreateActionButton("关闭", ActionButtonKind.Quiet, 660, 474, 104);
		themedActionButton.Click += delegate
		{
			BcRzknEDCO();
		};
		themedActionButton2.Click += delegate
		{
			yutzpC1HJ2();
		};
		themedActionButton3.Click += delegate
		{
			EMuzsaAepE();
		};
		themedActionButton5.Click += delegate
		{
			KWNzAn8C9G();
		};
		themedActionButton6.Click += delegate
		{
			YPWz1QZWIw();
		};
		themedActionButton4.Click += delegate
		{
			b0dybgiYM92();
		};
		themedActionButton7.Click += delegate
		{
			VHIybb3EdH2();
		};
		themedActionButton8.Click += delegate
		{
			gm4zzhi5hi();
		};
		themedActionButton9.Click += delegate
		{
			vmBzfDqcHd();
		};
		themedActionButton10.Click += delegate
		{
			cJOybyJOVAm();
		};
		themedActionButton11.Click += delegate
		{
			Close();
		};
		Mi3ybeQQRAU = new CheckBox
		{
			Text = "严格模式：请求级拦截（任何 URL 都能换；会改 hosts，与明曦等辅助互斥，退出奶龙会自动清理）",
			Bounds = new Rectangle(18, 508, 700, 22),
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f),
			ForeColor = CardColorPalette.FJBybIxeD3I(),
			Checked = ApplicationStartup.GetConfig().MorphStrictMode,
			AutoSize = false
		};
		Mi3ybeQQRAU.CheckedChanged += [AsyncStateMachine(typeof(ConstructorCallback9_15StateMachine))] (object? _, EventArgs P_1) =>
		{
			ConstructorCallback9_15StateMachine stateMachine = default(ConstructorCallback9_15StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		base.Controls.Add(Mi3ybeQQRAU);
		bkZybYaeUuK = new Label
		{
			Bounds = new Rectangle(18, 536, 744, 20),
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f),
			ForeColor = CardColorPalette.FJBybIxeD3I(),
			Text = "写具体地址/路径的规则保存后立即写入缓存；正则规则需开「进图加速」；屏蔽需开「严格模式」。"
		};
		base.Controls.AddRange(new Control[13]
		{
			separatorPanel, themedActionButton, themedActionButton2, themedActionButton3, themedActionButton4, themedActionButton5, themedActionButton6, themedActionButton7, themedActionButton8, themedActionButton9,
			themedActionButton10, themedActionButton11, bkZybYaeUuK
		});
		base.AcceptButton = themedActionButton4;
		base.CancelButton = themedActionButton11;
		MUsz27vVac();
	}

	private ThemedActionButton CreateActionButton(string label, ActionButtonKind kind, int x, int y, int width)
	{
		return new ThemedActionButton
		{
			Text = label,
			Kind = kind,
			Bounds = new Rectangle(x, y, width, 32),
			Font = ClientThemeManager.xkcyEbAWtZs
		};
	}

	private void C3VzQNweFp()
	{
		if (RGNybdLSsyM.Columns.Count == FyOybO02FvW.Length)
		{
			float num = Math.Max(0.6f, (float)RGNybdLSsyM.ClientSize.Width / (float)(FyOybO02FvW.Sum() + 10));
			for (int i = 0; i < FyOybO02FvW.Length; i++)
			{
				RGNybdLSsyM.Columns[i].Width = (int)Math.Round((float)FyOybO02FvW[i] * num);
			}
		}
	}

	protected override void OnShown(EventArgs P_0)
	{
		base.OnShown(P_0);
		C3VzQNweFp();
		bfNzNmiQjV();
	}

	private void bfNzNmiQjV()
	{
		if (bkZybYaeUuK != null)
		{
			int value = QHwybJFWY4f.Count((MorphRule r) => r.Enabled);
			int num = QHwybJFWY4f.Count((MorphRule r) => r.Enabled && r.Problem.Length != 0);
			string text = $"共 {QHwybJFWY4f.Count} 条规则，已启用 {value} 条";
			if (num > 0)
			{
				text += $" · {num} 条有问题（红字行）";
			}
			bkZybYaeUuK.Text = text + "\u3000·\u3000具体地址/路径保存即生效；正则需开「进图加速」；屏蔽需开「严格模式」。";
		}
	}

	private void MUsz27vVac()
	{
		RGNybdLSsyM.BeginUpdate();
		RGNybdLSsyM.Items.Clear();
		foreach (MorphRule item in QHwybJFWY4f)
		{
			object obj = ((!string.IsNullOrWhiteSpace(item.Name)) ? item.Name : "(未命名)");
			string text = (string)obj;
			string match = item.Match;
			string mode = item.Mode;
			string text2 = ((mode == "remote") ? "远程替换" : ((!(mode == "block")) ? "本地替换" : "屏蔽"));
			string text3 = text2;
			string mode2 = item.Mode;
			string text4 = ((mode2 == "remote") ? item.RemoteUrl : ((!(mode2 == "block")) ? item.LocalPath : "—"));
			ListViewItem listViewItem = new ListViewItem(new string[4] { text, match, text3, text4 })
			{
				Tag = item,
				Checked = item.Enabled
			};
			string problem = item.Problem;
			if (problem.Length != 0)
			{
				listViewItem.ToolTipText = problem;
			}
			RGNybdLSsyM.Items.Add(listViewItem);
		}
		RGNybdLSsyM.EndUpdate();
		C3VzQNweFp();
		MFGyb4Ru1JC.Visible = QHwybJFWY4f.Count == 0;
		bfNzNmiQjV();
	}

	private void JRNz9XJeE1()
	{
		b42ybiGkqQ4 = true;
		try
		{
			Mi3ybeQQRAU.Checked = ApplicationStartup.GetConfig().MorphStrictMode;
		}
		finally
		{
			b42ybiGkqQ4 = false;
		}
	}

	private void BcRzknEDCO()
	{
		MorphRule morphRule = new MorphRule
		{
			Id = "",
			Name = "新规则",
			Enabled = true,
			Mode = "local"
		};
		if (gm2zT7JtJJ(morphRule))
		{
			QHwybJFWY4f.Add(morphRule);
			MUsz27vVac();
		}
	}

	private void yutzpC1HJ2()
	{
		MorphRule jxiyb88ADXW = Jxiyb88ADXW;
		if (jxiyb88ADXW != null && gm2zT7JtJJ(jxiyb88ADXW))
		{
			MUsz27vVac();
		}
	}

	private void EMuzsaAepE()
	{
		MorphRule jxiyb88ADXW = Jxiyb88ADXW;
		if (jxiyb88ADXW != null && ThemedMessageBox.KxVDa71I1h(this, "删除规则「" + (string.IsNullOrWhiteSpace(jxiyb88ADXW.Name) ? jxiyb88ADXW.Match : jxiyb88ADXW.Name) + "」？", "奶龙微端 · 资源替换", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
		{
			QHwybJFWY4f.Remove(jxiyb88ADXW);
			MUsz27vVac();
		}
	}

	private bool gm2zT7JtJJ(MorphRule P_0)
	{
		bool result;
		using (ResourceReplacementRuleForm resourceReplacementRuleForm = new ResourceReplacementRuleForm(P_0))
		{
			UiScaleManager.GSPyFdn57jA(resourceReplacementRuleForm, UiScaleManager.j2hyFnuv4WA);
			ClientThemeManager.j9Ey0EZQ9HN(resourceReplacementRuleForm);
			if (resourceReplacementRuleForm.ShowDialog(this) == DialogResult.OK)
			{
				resourceReplacementRuleForm.C9FyyLXNMVa(P_0);
				if (P_0.Problem.Length != 0)
				{
					ThemedMessageBox.KxVDa71I1h(this, "这条规则有问题：" + P_0.Problem, "奶龙微端 · 资源替换", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				result = true;
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	private void KWNzAn8C9G()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "导入规则文件（morph-rules.json）",
			Filter = "规则文件 (*.json)|*.json|所有文件 (*.*)|*.*"
		};
		if (openFileDialog.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		try
		{
			List<MorphRule> list = JsonSerializer.Deserialize<List<MorphRule>>(File.ReadAllText(openFileDialog.FileName));
			if (list != null)
			{
				QHwybJFWY4f.Clear();
				UY8ybFQ0I4p = "";
				QHwybJFWY4f.AddRange(list);
				MUsz27vVac();
				bkZybYaeUuK.Text = $"已导入 {list.Count} 条，点「保存并应用」写入。";
			}
		}
		catch (Exception ex)
		{
			ThemedMessageBox.KxVDa71I1h(this, "导入失败：" + ex.Message, "奶龙微端 · 资源替换", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void YPWz1QZWIw()
	{
		using SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "导出规则",
			Filter = "规则文件 (*.json)|*.json",
			FileName = "morph-rules.json"
		};
		if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		try
		{
			File.WriteAllText(saveFileDialog.FileName, JsonSerializer.Serialize(QHwybJFWY4f, new JsonSerializerOptions
			{
				WriteIndented = true,
				Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
			}));
			bkZybYaeUuK.Text = "已导出到 " + saveFileDialog.FileName;
		}
		catch (Exception ex)
		{
			ThemedMessageBox.KxVDa71I1h(this, "导出失败：" + ex.Message, "奶龙微端 · 资源替换", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void vmBzfDqcHd()
	{
		CallbackScope24_0 CS_0024_003C_003E8__locals43 = new CallbackScope24_0();
		CS_0024_003C_003E8__locals43.WvY08H1CFrX = this;
		CS_0024_003C_003E8__locals43.uIm08y8yh8O = new StringBuilder();
		CS_0024_003C_003E8__locals43.KYC0LflH1nJ("== 资源替换诊断  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		CS_0024_003C_003E8__locals43.KYC0LflH1nJ("严格模式(配置)：" + (ApplicationStartup.GetConfig().MorphStrictMode ? "开" : "关"));
		if (ApplicationStartup.GetConfig().OfflineMode)
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("旧兼容通道：仍为开启（界面已隐藏，建议在诊断里一键关闭）");
		}
		CS_0024_003C_003E8__locals43.KYC0LflH1nJ("严格模式代理运行中：" + (ResourceProxyController.nqQgK0qWjOB() ? "是" : "否"));
		int num = MitmProxy.OwnedRunningCount(true);
		CS_0024_003C_003E8__locals43.KYC0LflH1nJ("本进程兼容代理：" + num + " 个");
		if (!ResourceProxyController.nqQgK0qWjOB() && ResourceProxyController.OSqgKPlZQyP().Length > 0)
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("代理错误：" + ResourceProxyController.OSqgKPlZQyP());
		}
		string text = Path.Combine(AppContext.BaseDirectory, "assets", "mitm", "res.pfx");
		CS_0024_003C_003E8__locals43.KYC0LflH1nJ("证书文件：" + (File.Exists(text) ? text : ("缺失 " + text)));
		try
		{
			using X509Certificate2 x509Certificate = new X509Certificate2(text, "tianji");
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("证书指纹：" + x509Certificate.Thumbprint);
			bool flag = false;
			StoreLocation[] array = new StoreLocation[2]
			{
				StoreLocation.CurrentUser,
				StoreLocation.LocalMachine
			};
			foreach (StoreLocation storeLocation in array)
			{
				try
				{
					using X509Store x509Store = new X509Store(StoreName.Root, storeLocation);
					x509Store.Open(OpenFlags.ReadOnly);
					if (x509Store.Certificates.Find(X509FindType.FindByThumbprint, x509Certificate.Thumbprint, validOnly: false).Count > 0)
					{
						flag = true;
					}
				}
				catch
				{
				}
			}
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("证书受信任：" + (flag ? "是" : "否（首次开启严格模式会弹窗安装）"));
		}
		catch (Exception ex)
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("证书读取失败：" + ex.Message);
		}
		HostsStatus hostsStatus = HostsPatch.Inspect();
		if (hostsStatus.Path.Length > 0)
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("hosts路径：" + hostsStatus.Path);
		}
		if (hostsStatus.Missing)
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("hosts文件不存在，无文件映射可清理。");
		}
		else if (!hostsStatus.Readable)
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("hosts读取/解析失败：" + hostsStatus.Error);
		}
		else
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("hosts奶龙映射：" + hostsStatus.OwnedLines + " 条");
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("hosts其他资源站映射：" + hostsStatus.OtherMappings.Length + " 条（保留待核对）");
			string[] otherMappings = hostsStatus.OtherMappings;
			foreach (string text2 in otherMappings)
			{
				CS_0024_003C_003E8__locals43.KYC0LflH1nJ("  " + text2);
			}
		}
		CS_0024_003C_003E8__locals43.KYC0LflH1nJ(HostsPatch.TryReadListener(out var listening, out var error) ? ("本机443监听：" + (listening ? "有（不代表属于奶龙）" : "无")) : ("443监听状态未知：" + error));
		if (HostsPatch.LastError.Length > 0)
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("最近hosts操作：" + HostsPatch.LastError);
		}
		MitmProxy pg2gKKmWQPp = ResourceProxyController.Pg2gKKmWQPp;
		if (pg2gKKmWQPp != null)
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ($"拦截计数：命中 {pg2gKKmWQPp.Hits} · 本地回包 {pg2gKKmWQPp.Served} · 转发 {pg2gKKmWQPp.Proxied}");
		}
		string[] array2 = new string[5]
		{
			"规则：共 ",
			QHwybJFWY4f.Count.ToString(),
			" 条，启用 ",
			null,
			null
		};
		array2[3] = QHwybJFWY4f.Count((MorphRule r) => r.Enabled).ToString();
		array2[4] = " 条";
		CS_0024_003C_003E8__locals43.KYC0LflH1nJ(string.Concat(array2));
		if (!MorphRuleSet.TryLoadForMutation(out var _, out var error2))
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("磁盘规则读取失败：" + error2);
		}
		foreach (MorphRule item in QHwybJFWY4f.Where((MorphRule r) => r.Enabled))
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ($"  · {item.Name}  {item.Match}  ->  {((item.Mode == "local") ? item.LocalPath : item.RemoteUrl)}  {item.Problem}");
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji", "morph-applied.txt");
		try
		{
			object obj2 = (File.Exists(path) ? (File.ReadAllLines(path).Length + " 条") : "0 条");
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("替换缓存清理记录：" + (string)obj2 + "（不是实际缓存数量）");
		}
		catch (Exception ex2)
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("替换缓存记录读取失败：" + ex2.Message);
		}
		string path2 = Path.Combine(Path.GetTempPath(), "mx_morph.log");
		if (!File.Exists(path2))
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("-- 没有 mx_morph.log --");
		}
		else
		{
			CS_0024_003C_003E8__locals43.KYC0LflH1nJ("-- mx_morph.log（末 15 行） --");
			foreach (string item2 in File.ReadLines(path2).TakeLast(15))
			{
				CS_0024_003C_003E8__locals43.KYC0LflH1nJ("  " + item2);
			}
		}
		string text3 = Path.Combine(Path.GetTempPath(), "mx_morph-diag.txt");
		try
		{
			File.WriteAllText(text3, CS_0024_003C_003E8__locals43.uIm08y8yh8O.ToString());
		}
		catch
		{
		}
		try
		{
			Clipboard.SetText(CS_0024_003C_003E8__locals43.uIm08y8yh8O.ToString());
		}
		catch
		{
		}
		CS_0024_003C_003E8__locals43.WDZ08geOVtU = new ClientSurfaceForm
		{
			Text = "奶龙微端 · 资源替换诊断",
			StartPosition = FormStartPosition.CenterParent,
			ClientSize = new Size(760, 480),
			Font = ClientThemeManager.xkcyEbAWtZs,
			BackColor = ClientThemeManager.XH1y0BxwOkV
		};
		try
		{
			UiScaleManager.GSPyFdn57jA(CS_0024_003C_003E8__locals43.WDZ08geOVtU, UiScaleManager.j2hyFnuv4WA);
			TextBox value = new TextBox
			{
				Multiline = true,
				ReadOnly = true,
				ScrollBars = ScrollBars.Both,
				WordWrap = false,
				Dock = DockStyle.Fill,
				Font = ClientFontManager.Xi3yi1K7ByU("Consolas", 9f),
				Text = CS_0024_003C_003E8__locals43.uIm08y8yh8O.ToString(),
				BackColor = (ClientThemeManager.DGayE0bpXES ? Color.FromArgb(30, 30, 30) : Color.White),
				ForeColor = (ClientThemeManager.DGayE0bpXES ? Color.FromArgb(224, 224, 224) : Color.Black)
			};
			BufferedPanel bufferedPanel = new BufferedPanel
			{
				Dock = DockStyle.Bottom,
				Height = 44,
				BackColor = ClientThemeManager.XH1y0BxwOkV
			};
			ThemedActionButton themedActionButton = new ThemedActionButton
			{
				Text = "复制",
				Kind = ActionButtonKind.Secondary,
				Bounds = new Rectangle(560, 8, 88, 28),
				Font = ClientThemeManager.xkcyEbAWtZs
			};
			themedActionButton.Click += delegate
			{
				try
				{
					Clipboard.SetText(CS_0024_003C_003E8__locals43.uIm08y8yh8O.ToString());
				}
				catch
				{
				}
			};
			ThemedActionButton themedActionButton2 = new ThemedActionButton
			{
				Text = "关闭",
				Kind = ActionButtonKind.Quiet,
				Bounds = new Rectangle(656, 8, 88, 28),
				Font = ClientThemeManager.xkcyEbAWtZs,
				DialogResult = DialogResult.Cancel
			};
			ThemedActionButton themedActionButton3 = new ThemedActionButton
			{
				Text = "清理 hosts / 关闭严格模式",
				Kind = ActionButtonKind.Destructive,
				Bounds = new Rectangle(330, 8, 214, 28),
				Font = ClientThemeManager.xkcyEbAWtZs
			};
			themedActionButton3.Click += [AsyncStateMachine(typeof(CallbackScope24_0.AsyncCallbackStateMachine))] (object? _, EventArgs _) =>
			{
				CallbackScope24_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope24_0.AsyncCallbackStateMachine);
				stateMachine.YVmKLHjrhfP = AsyncVoidMethodBuilder.Create();
				stateMachine.eRgKL0MC8HP = CS_0024_003C_003E8__locals43;
				stateMachine.th6KLgU9YeY = -1;
				stateMachine.YVmKLHjrhfP.Start(ref stateMachine);
			};
			bufferedPanel.Controls.AddRange(new Control[3] { themedActionButton3, themedActionButton, themedActionButton2 });
			CS_0024_003C_003E8__locals43.WDZ08geOVtU.Controls.Add(value);
			CS_0024_003C_003E8__locals43.WDZ08geOVtU.Controls.Add(bufferedPanel);
			CS_0024_003C_003E8__locals43.WDZ08geOVtU.CancelButton = themedActionButton2;
			ClientThemeManager.j9Ey0EZQ9HN(CS_0024_003C_003E8__locals43.WDZ08geOVtU);
			CS_0024_003C_003E8__locals43.WDZ08geOVtU.ShowDialog(this);
			bkZybYaeUuK.Text = "诊断结果已复制，并保存到 " + text3;
		}
		finally
		{
			if (CS_0024_003C_003E8__locals43.WDZ08geOVtU != null)
			{
				((IDisposable)CS_0024_003C_003E8__locals43.WDZ08geOVtU).Dispose();
			}
		}
	}

	private void gm4zzhi5hi()
	{
		using DirectoryReplacementForm directoryReplacementForm = new DirectoryReplacementForm();
		UiScaleManager.GSPyFdn57jA(directoryReplacementForm, UiScaleManager.j2hyFnuv4WA);
		ClientThemeManager.j9Ey0EZQ9HN(directoryReplacementForm);
		if (directoryReplacementForm.ShowDialog(this) == DialogResult.OK && directoryReplacementForm.llvziZ3H1g().Count != 0)
		{
			QHwybJFWY4f.AddRange(directoryReplacementForm.llvziZ3H1g());
			MUsz27vVac();
			bkZybYaeUuK.Text = $"已加入 {directoryReplacementForm.llvziZ3H1g().Count} 条规则，点「保存并应用」写入缓存。";
		}
	}

	private void VHIybb3EdH2()
	{
		using PetResourceReplacementForm petResourceReplacementForm = new PetResourceReplacementForm();
		UiScaleManager.GSPyFdn57jA(petResourceReplacementForm, UiScaleManager.j2hyFnuv4WA);
		ClientThemeManager.j9Ey0EZQ9HN(petResourceReplacementForm);
		if (petResourceReplacementForm.ShowDialog(this) == DialogResult.OK && petResourceReplacementForm.K2czjxsGV8().Count != 0)
		{
			QHwybJFWY4f.AddRange(petResourceReplacementForm.K2czjxsGV8());
			MUsz27vVac();
			bkZybYaeUuK.Text = $"已加入 {petResourceReplacementForm.K2czjxsGV8().Count} 条规则，点「保存并应用」写入缓存。";
		}
	}

	[AsyncStateMachine(typeof(RestoreDefaultsStateMachine))]
	private void cJOybyJOVAm()
	{
		RestoreDefaultsStateMachine stateMachine = default(RestoreDefaultsStateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[AsyncStateMachine(typeof(SaveAllStateMachine))]
	private void b0dybgiYM92()
	{
		SaveAllStateMachine stateMachine = default(SaveAllStateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	static ResourceReplacementForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		FyOybO02FvW = new int[4] { 176, 258, 96, 218 };
	}

	[CompilerGenerated]
	private void Bi9ybHC1jqR(object? _, EventArgs P_1)
	{
		yutzpC1HJ2();
	}

	[CompilerGenerated]
	private void BVIyb0hcx8q(object? _, EventArgs P_1)
	{
		bfNzNmiQjV();
	}

	[CompilerGenerated]
	private void axQybE3lyQt(object? _, EventArgs P_1)
	{
		C3VzQNweFp();
	}

	[CompilerGenerated]
	private void fU8ybua1d2O(object? _, EventArgs P_1)
	{
		BcRzknEDCO();
	}

	[CompilerGenerated]
	private void xjFybKndxxx(object? _, EventArgs P_1)
	{
		yutzpC1HJ2();
	}

	[CompilerGenerated]
	private void gEFybPgL7pf(object? _, EventArgs P_1)
	{
		EMuzsaAepE();
	}

	[CompilerGenerated]
	private void jsuybGm1xwB(object? _, EventArgs P_1)
	{
		KWNzAn8C9G();
	}

	[CompilerGenerated]
	private void SiRyb6T2lns(object? _, EventArgs P_1)
	{
		YPWz1QZWIw();
	}

	[CompilerGenerated]
	private void dh8ybo66civ(object? _, EventArgs P_1)
	{
		b0dybgiYM92();
	}

	[CompilerGenerated]
	private void HSVybM1Ox5Y(object? _, EventArgs P_1)
	{
		VHIybb3EdH2();
	}

	[CompilerGenerated]
	private void PP1ybSE0iuu(object? _, EventArgs P_1)
	{
		gm4zzhi5hi();
	}

	[CompilerGenerated]
	private void HDQybx0jDbT(object? _, EventArgs P_1)
	{
		vmBzfDqcHd();
	}

	[CompilerGenerated]
	private void gCAybcHEcSm(object? _, EventArgs P_1)
	{
		cJOybyJOVAm();
	}

	[CompilerGenerated]
	private void sSiybrtVnqZ(object? _, EventArgs P_1)
	{
		Close();
	}

	[AsyncStateMachine(typeof(ConstructorCallback9_15StateMachine))]
	[CompilerGenerated]
	private void sCoyb5aiC1c(object? _, EventArgs P_1)
	{
		ConstructorCallback9_15StateMachine stateMachine = default(ConstructorCallback9_15StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}
}
