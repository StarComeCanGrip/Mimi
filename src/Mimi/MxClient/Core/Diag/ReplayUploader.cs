using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Replay;
using MxClient.Core.Server;

using MxClient.Core.Server.Recovered;


namespace MxClient.Core.Diag;

public static class ReplayUploader
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct UploadAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public SharedDataPermit permit;

		public string path;

		private ByteArrayContent _003Ccontent_003E5__2;

		private HttpRequestMessage _003Crequest_003E5__3;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
CancellationToken cancellationToken = default;
string licenseBaseUrl = default;
ServerLicenseState serverLicenseState = default;
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00b8;
				}
				cancellationToken = permit.GVvyA0fYq1G();
				licenseBaseUrl = default(string);
				serverLicenseState = default(ServerLicenseState);
				if (permit.xgmyAy1AuXt() == SharedDataAccess.ReplayUpload && !cancellationToken.IsCancellationRequested)
				{
					licenseBaseUrl = MimiServerConfig.LicenseBaseUrl;
					if (licenseBaseUrl == null || !File.Exists(path))
					{
						result = false;
					}
					else
					{
						serverLicenseState = MimiServerLicense.Current ?? MimiServerLicense.Load();
						if (serverLicenseState != null && (!string.IsNullOrWhiteSpace(serverLicenseState.Key) || !string.IsNullOrWhiteSpace(serverLicenseState.Token)))
						{
							goto IL_00b8;
						}
						result = false;
					}
				}
				else
				{
					result = false;
				}
				goto end_IL_0005;
				IL_00b8:
				try
				{
					if (num == 0)
					{
						goto IL_0107;
					}
					byte[] array = KBHgrB86PQT(path, permit.CgHyTfhFr52(), cancellationToken);
					if (array != null)
					{
						cancellationToken.ThrowIfCancellationRequested();
						_003Ccontent_003E5__2 = new ByteArrayContent(array);
						goto IL_0107;
					}
					result = false;
					goto end_IL_00b8;
					IL_0107:
					try
					{
						if (num != 0)
						{
							_003Ccontent_003E5__2.Headers.ContentType = new MediaTypeHeaderValue("application/x-ndjson");
							_003Crequest_003E5__3 = new HttpRequestMessage(HttpMethod.Post, licenseBaseUrl.TrimEnd('/') + "/api/replay")
							{
								Content = _003Ccontent_003E5__2
							};
						}
						try
						{
							ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter;
							if (num != 0)
							{
								if (!string.IsNullOrWhiteSpace(serverLicenseState.Key))
								{
									_003Crequest_003E5__3.Headers.Add("X-Replay-Key", MimiLicense.Format(serverLicenseState.Key));
								}
								else
								{
									_003Crequest_003E5__3.Headers.Add("X-Replay-Token", serverLicenseState.Token);
								}
								_003Crequest_003E5__3.Headers.Add("X-Replay-Device", MimiLicense.DeviceId());
								_003Crequest_003E5__3.Headers.Add("X-Tianji-Data-Agreement", 2.ToString(CultureInfo.InvariantCulture));
								awaiter = awcgrjH1DIy.SendAsync(_003Crequest_003E5__3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
							try
							{
								result = result2.IsSuccessStatusCode;
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)result2)?.Dispose();
								}
							}
						}
						finally
						{
							if (num < 0 && _003Crequest_003E5__3 != null)
							{
								((IDisposable)_003Crequest_003E5__3).Dispose();
							}
						}
					}
					finally
					{
						if (num < 0 && _003Ccontent_003E5__2 != null)
						{
							((IDisposable)_003Ccontent_003E5__2).Dispose();
						}
					}
					end_IL_00b8:;
				}
				catch
				{
					result = false;
				}
				end_IL_0005:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

		static UploadAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient awcgrjH1DIy;

	[AsyncStateMachine(typeof(UploadAsyncStateMachine))]
	internal static Task<bool> uKygrvL4VfF(string P_0, SharedDataPermit P_1)
	{
		if (MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Task.FromResult(false);
		}
		UploadAsyncStateMachine stateMachine = default(UploadAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.path = P_0;
		stateMachine.permit = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static byte[]? KBHgrB86PQT(string P_0, uint P_1, CancellationToken P_2)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter streamWriter = new StreamWriter(memoryStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), -1, leaveOpen: true);
		bool flag = false;
		foreach (ReplayFeed.Item item in ReplayFeed.Load(P_0).ItemsForDump())
		{
			P_2.ThrowIfCancellationRequested();
			if (!InGameReplay.Feedable(item.Cmd) || Adf.TryRead(item.Bytes, out var frame) <= 0)
			{
				continue;
			}
			if (item.Cmd == 720897)
			{
				if (flag)
				{
					return null;
				}
				StartResponse startResponse = CombatCodec.DecodeStartResponse(frame.Body);
				if (startResponse.Code.Code == 0)
				{
					if (startResponse.MyInfo.Id == P_1)
					{
						flag = true;
						goto IL_020b;
					}
				}
				return null;
			}
			goto IL_020b;
			IL_020b:
			if (!flag)
			{
				continue;
			}
			if (frame.Head.Uin != 0)
			{
				if (frame.Head.Uin != P_1)
				{
					return null;
				}
			}
			streamWriter.WriteLine(JsonSerializer.Serialize(new
			{
				ts = item.Ts,
				dir = "r",
				cmd = "0x" + item.Cmd.ToString("X6"),
				uin = frame.Head.Uin,
				serial = frame.Head.Serial,
				hex = Convert.ToHexString(frame.Body)
			}));
			if (item.Cmd == 720900)
			{
				CombatResultInfo combatResInfo = CombatCodec.DecodeFightResult(frame.Body).CombatResInfo;
				if (combatResInfo != null && combatResInfo.Finished != 0)
				{
					streamWriter.Flush();
					return memoryStream.ToArray();
				}
			}
		}
		return null;
	}

	static ReplayUploader()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		awcgrjH1DIy = new MxClient.Core.Privacy.OperatorServiceHttpClient(new HttpClientHandler
		{
			UseProxy = false
		})
		{
			Timeout = TimeSpan.FromSeconds(20.0)
		};
	}
}
