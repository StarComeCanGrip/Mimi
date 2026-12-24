using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Server;

namespace MxClient.UI.Recovered;

internal sealed class QrCodeLoginForm : Form
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback9_1StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public QrCodeLoginForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			QrCodeLoginForm qrCodeLoginForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = qrCodeLoginForm.g6VyxHd09vD().GetAwaiter();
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

		static ConstructorCallback9_1StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CreateAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(string Code, string DeskUrl)> _003C_003Et__builder;

		private HttpClient _003Chttp_003E5__2;

		private StringContent _003Ccontent_003E5__3;

		private HttpResponseMessage _003Cresp_003E5__4;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			string text = null;
			(string, string) result = default((string, string));
			int num = _003C_003E1__state;
			try
			{
				if ((uint)num > 1u)
				{
					text = MimiServerConfig.LicenseBaseUrl ?? throw new InvalidOperationException("未配置服务端地址");
					_003Chttp_003E5__2 = new HttpClient
					{
						Timeout = TimeSpan.FromSeconds(20.0)
					};
				}
				try
				{
					if ((uint)num > 1u)
					{
						string content = JsonSerializer.Serialize(new
						{
							device = nRUyxEQ1IOS()
						});
						_003Ccontent_003E5__3 = new StringContent(content, Encoding.UTF8, "application/json");
					}
					try
					{
						ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
						if (num != 0)
						{
							if (num == 1)
							{
								goto IL_0171;
							}
							awaiter = _003Chttp_003E5__2.PostAsync(text + "/api/login/qr", _003Ccontent_003E5__3).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						HttpResponseMessage result2 = awaiter.GetResult();
						_003Cresp_003E5__4 = result2;
						goto IL_0171;
						IL_0171:
						try
						{
							ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter2;
							if (num == 1)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
							}
							else
							{
								awaiter2 = _003Cresp_003E5__4.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = awaiter2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									return;
								}
							}
							JsonDocument jsonDocument = JsonDocument.Parse(awaiter2.GetResult());
							try
							{
								JsonElement rootElement = jsonDocument.RootElement;
								if (!rootElement.TryGetProperty("code", out var value) || !rootElement.TryGetProperty("deskUrl", out var value2))
								{
									throw new InvalidOperationException("服务端未返回登录码");
								}
								result = (value.GetString() ?? "", value2.GetString() ?? "");
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)jsonDocument)?.Dispose();
								}
							}
						}
						finally
						{
							if (num < 0 && _003Cresp_003E5__4 != null)
							{
								((IDisposable)_003Cresp_003E5__4).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003Ccontent_003E5__3 != null)
						{
							((IDisposable)_003Ccontent_003E5__3).Dispose();
						}
					}
				}
				finally
				{
					if (num < 0 && _003Chttp_003E5__2 != null)
					{
						((IDisposable)_003Chttp_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Chttp_003E5__2 = null;
				_003Ccontent_003E5__3 = null;
				_003Cresp_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Chttp_003E5__2 = null;
			_003Ccontent_003E5__3 = null;
			_003Cresp_003E5__4 = null;
			_003C_003Et__builder.SetResult(result);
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

		static CreateAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct PollAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public QrCodeLoginForm _003C_003E4__this;

		private HttpClient _003Chttp_003E5__2;

		private JsonDocument _003Cdoc_003E5__3;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			QrCodeLoginForm qrCodeLoginForm = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_007f;
				}
				if (qrCodeLoginForm.k6SyxrvCF5n.Length != 0 && (object)qrCodeLoginForm.gUbyxMKtLUp == null)
				{
					if (!(DateTime.UtcNow > qrCodeLoginForm.gahyx5Av425))
					{
						goto IL_007f;
					}
					qrCodeLoginForm.rOZyxcUg1iY.Stop();
					qrCodeLoginForm.s3WyxxrnnB1.Text = "二维码已过期，请关闭重试";
				}
				goto end_IL_0010;
				IL_007f:
				try
				{
					string text = null;
					if ((uint)num > 1u)
					{
						text = MimiServerConfig.LicenseBaseUrl;
						_003Chttp_003E5__2 = new HttpClient
						{
							Timeout = TimeSpan.FromSeconds(15.0)
						};
					}
					try
					{
						ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter;
						if (num != 0)
						{
							if (num == 1)
							{
								goto IL_0182;
							}
							awaiter = _003Chttp_003E5__2.GetStringAsync(text + "/api/login/qr/" + qrCodeLoginForm.k6SyxrvCF5n + "/status").ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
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
							_003C_003Eu__1 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
						}
						string result = awaiter.GetResult();
						_003Cdoc_003E5__3 = JsonDocument.Parse(result);
						goto IL_0182;
						IL_0182:
						try
						{
							ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
							if (num == 1)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_03d1;
							}
							JsonElement rootElement = _003Cdoc_003E5__3.RootElement;
							JsonElement value;
							object obj = ((!rootElement.TryGetProperty("state", out value)) ? "" : value.GetString());
							if (!((string)obj != "confirmed"))
							{
								qrCodeLoginForm.rOZyxcUg1iY.Stop();
								if (rootElement.TryGetProperty("license", out var value2) && value2.ValueKind == JsonValueKind.Object)
								{
									qrCodeLoginForm.gUbyxMKtLUp = MimiServerLicense.Adopt(value2.GetRawText());
									JsonElement value3;
									object obj2 = (rootElement.TryGetProperty("qq", out value3) ? value3.GetString() : "");
									string text2 = (string)obj2;
									if (!string.IsNullOrEmpty(text2))
									{
										MimiIdentity.SetQq(text2);
									}
									qrCodeLoginForm.s3WyxxrnnB1.Text = (qrCodeLoginForm.gUbyxMKtLUp.Valid ? ("授权成功（QQ " + text2 + "）") : ("授权失败：" + qrCodeLoginForm.gUbyxMKtLUp.Message));
									if (qrCodeLoginForm.gUbyxMKtLUp.Valid)
									{
										awaiter2 = Task.Delay(400).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
										if (awaiter2.IsCompleted)
										{
											goto IL_03d1;
										}
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
								}
								goto IL_042e;
							}
							goto end_IL_0182;
							IL_03d1:
							awaiter2.GetResult();
							qrCodeLoginForm.DialogResult = DialogResult.OK;
							qrCodeLoginForm.Close();
							goto IL_042e;
							end_IL_0182:;
						}
						finally
						{
							if (num < 0 && _003Cdoc_003E5__3 != null)
							{
								((IDisposable)_003Cdoc_003E5__3).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003Chttp_003E5__2 != null)
						{
							((IDisposable)_003Chttp_003E5__2).Dispose();
						}
					}
					goto end_IL_007f;
					IL_042e:
					_003Chttp_003E5__2 = null;
					_003Cdoc_003E5__3 = null;
					end_IL_007f:;
				}
				catch
				{
				}
				end_IL_0010:;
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

		static PollAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct StartAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public QrCodeLoginForm _003C_003E4__this;

		private string _003CdeskUrl_003E5__2;

		private ConfiguredTaskAwaitable<(string Code, string DeskUrl)>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<CoreWebView2Environment>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			QrCodeLoginForm qrCodeLoginForm = _003C_003E4__this;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<(string, string)>.ConfiguredTaskAwaiter awaiter3;
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter2;
					ConfiguredTaskAwaitable<CoreWebView2Environment>.ConfiguredTaskAwaiter awaiter;
					CoreWebView2Environment result;
					(string, string) result2;
					string item;
					switch (num)
					{
					default:
						awaiter3 = aWKyx083LT0().ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_0177;
					case 0:
						awaiter3 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<(string, string)>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_0177;
					case 2:
						awaiter2 = _003C_003Eu__3;
						_003C_003Eu__3 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_00fc;
					case 1:
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<CoreWebView2Environment>.ConfiguredTaskAwaiter);
							_003C_003E1__state = -1;
							goto IL_021f;
						}
						IL_021f:
						result = awaiter.GetResult();
						awaiter2 = qrCodeLoginForm.E2yyxSZgyYg.EnsureCoreWebView2Async(result).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 2;
							_003C_003Eu__3 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_00fc;
						IL_0177:
						result2 = awaiter3.GetResult();
						item = result2.Item1;
						_003CdeskUrl_003E5__2 = result2.Item2;
						qrCodeLoginForm.k6SyxrvCF5n = item;
						qrCodeLoginForm.gahyx5Av425 = DateTime.UtcNow.AddSeconds(170.0);
						awaiter = CoreWebView2Environment.CreateAsync(null, Path.Combine(AppConfig.gJ1yIUQ1wcR(), "QrWebView2")).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_021f;
						IL_00fc:
						awaiter2.GetResult();
						qrCodeLoginForm.E2yyxSZgyYg.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
						qrCodeLoginForm.E2yyxSZgyYg.CoreWebView2.Settings.IsStatusBarEnabled = false;
						qrCodeLoginForm.E2yyxSZgyYg.Source = new Uri(_003CdeskUrl_003E5__2);
						qrCodeLoginForm.s3WyxxrnnB1.Text = "用手机扫码，填 QQ 确认后本机自动授权";
						qrCodeLoginForm.rOZyxcUg1iY.Start();
						_003CdeskUrl_003E5__2 = null;
						break;
					}
				}
				catch (Exception ex)
				{
					qrCodeLoginForm.s3WyxxrnnB1.Text = "生成二维码失败：" + ex.Message;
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

		static StartAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly WebView2 E2yyxSZgyYg;

	private readonly Label s3WyxxrnnB1;

	private readonly Timer rOZyxcUg1iY;

	private string k6SyxrvCF5n;

	private DateTime gahyx5Av425;

	public ServerLicenseResult? gUbyxMKtLUp { get; private set; }

	public QrCodeLoginForm()
	{
		E2yyxSZgyYg = new WebView2();
		s3WyxxrnnB1 = new Label();
		rOZyxcUg1iY = new Timer
		{
			Interval = 1500
		};
		k6SyxrvCF5n = "";
		gahyx5Av425 = DateTime.MaxValue;
		Text = "扫码登录 · 奶龙微端";
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(420, 560);
		BackColor = Color.FromArgb(246, 241, 231);
		Font = new Font("Microsoft YaHei UI", 9f);
		base.ShowInTaskbar = false;
		base.TopMost = true;
		s3WyxxrnnB1.Dock = DockStyle.Bottom;
		s3WyxxrnnB1.Height = 44;
		s3WyxxrnnB1.TextAlign = ContentAlignment.MiddleCenter;
		s3WyxxrnnB1.ForeColor = Color.FromArgb(107, 83, 35);
		s3WyxxrnnB1.Text = "正在生成二维码…";
		E2yyxSZgyYg.Dock = DockStyle.Fill;
		base.Controls.Add(E2yyxSZgyYg);
		base.Controls.Add(s3WyxxrnnB1);
		rOZyxcUg1iY.Tick += delegate
		{
			jNbyxuZrxpG();
		};
		base.Shown += [AsyncStateMachine(typeof(ConstructorCallback9_1StateMachine))] (object? _, EventArgs P_1) =>
		{
			ConstructorCallback9_1StateMachine stateMachine = default(ConstructorCallback9_1StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		base.FormClosed += delegate
		{
			rOZyxcUg1iY.Stop();
		};
	}

	[AsyncStateMachine(typeof(StartAsyncStateMachine))]
	private Task g6VyxHd09vD()
	{
		StartAsyncStateMachine stateMachine = default(StartAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(CreateAsyncStateMachine))]
	private static Task<(string, string)> aWKyx083LT0()
	{
		CreateAsyncStateMachine stateMachine = default(CreateAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<(string, string)>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static string nRUyxEQ1IOS()
	{
		string s = Environment.MachineName + "|" + Environment.UserName;
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).Substring(0, 12);
	}

	[AsyncStateMachine(typeof(PollAsyncStateMachine))]
	private Task jNbyxuZrxpG()
	{
		PollAsyncStateMachine stateMachine = default(PollAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[CompilerGenerated]
	private void g5uyxK9DDVD(object? _, EventArgs P_1)
	{
		jNbyxuZrxpG();
	}

	[AsyncStateMachine(typeof(ConstructorCallback9_1StateMachine))]
	[CompilerGenerated]
	private void iOjyxPPexNt(object? _, EventArgs P_1)
	{
		ConstructorCallback9_1StateMachine stateMachine = default(ConstructorCallback9_1StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	private void EXeyxGEIDky(object? _, FormClosedEventArgs P_1)
	{
		rOZyxcUg1iY.Stop();
	}

	static QrCodeLoginForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
