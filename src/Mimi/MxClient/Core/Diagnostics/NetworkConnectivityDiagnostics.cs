using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;

namespace MxClient.Core.Diagnostics;

internal sealed class NetworkConnectivityDiagnostics
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CheckResolutionAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool?> _003C_003Et__builder;

		private CancellationTokenSource _003Ctimeout_003E5__2;

		private ConfiguredTaskAwaitable<IPAddress[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool? result2;
			try
			{
				if (num != 0)
				{
					_003Ctimeout_003E5__2 = new CancellationTokenSource(TimeSpan.FromMilliseconds(900.0));
				}
				try
				{
					ConfiguredTaskAwaitable<IPAddress[]>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = Dns.GetHostAddressesAsync("localhost.ptlogin2.qq.com", _003Ctimeout_003E5__2.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<IPAddress[]>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					IPAddress[] result = awaiter.GetResult();
					result2 = BU3grdXcsDp(result);
				}
				catch (Exception ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					Exception obj = ex;
					return ((Func<bool>)delegate
					{
						SocketException ex3 = obj as SocketException;
						int value = default(int);
						Unsafe.SkipInit<int>(out value);
						if (ex3 != null)
						{
							SocketException ex4 = ex3;
							SocketError socketErrorCode = ex4.SocketErrorCode;
							bool flag = ((socketErrorCode == SocketError.HostNotFound || socketErrorCode == SocketError.NoData) ? true : false);
							value = (flag ? 1 : 0);
						}
						else
						{
							value = 0;
						}
						return (byte)value != 0;
					})();
				}).Invoke())
				{
					result2 = true;
				}
				catch (Exception ex2) when (((ex2 is SocketException || ex2 is OperationCanceledException) ? 1 : 0) != 0)
				{
					result2 = null;
				}
				finally
				{
					if (num < 0 && _003Ctimeout_003E5__2 != null)
					{
						((IDisposable)_003Ctimeout_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctimeout_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctimeout_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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

		static CheckResolutionAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Lazy<Task<bool?>> mJEgrlMsjW1;

	private readonly Dictionary<string, (int, string)> J79grI0WVS0;

	private readonly HashSet<(int, string, string)> LqFgrWBvWyG;

	private readonly Action<int, string, string> vDbgrqJl0FK;

	internal static Task<bool?> f64grJhAq2M()
	{
		return mJEgrlMsjW1.Value;
	}

	internal static bool BU3grdXcsDp(IPAddress[] P_0)
	{
		if (P_0.Length != 0)
		{
			return P_0.Any((IPAddress address) => !IPAddress.IsLoopback(address));
		}
		return true;
	}

	[AsyncStateMachine(typeof(CheckResolutionAsyncStateMachine))]
	private static Task<bool?> Ig7grYbS9jc()
	{
		CheckResolutionAsyncStateMachine stateMachine = default(CheckResolutionAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool?>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public NetworkConnectivityDiagnostics(Action<int, string, string> P_0)
	{
		J79grI0WVS0 = new Dictionary<string, (int, string)>(StringComparer.Ordinal);
		LqFgrWBvWyG = new HashSet<(int, string, string)>();
		vDbgrqJl0FK = P_0;
	}

	public void J7hgr4yLMqQ()
	{
		J79grI0WVS0.Clear();
		LqFgrWBvWyG.Clear();
	}

	public void KOcgre2grhm(string P_0, int P_1)
	{
		if (qsZgr7A3ZoY(P_0, out var endpoint) && P_1 >= 100 && P_1 <= 599)
		{
			NYngrng5gJx(endpoint, $"http-{P_1}");
		}
	}

	public void EdqgriPb8bD(string P_0)
	{
		if (qsZgr7A3ZoY(P_0, out var endpoint))
		{
			NYngrng5gJx(endpoint, "tls");
		}
	}

	public void nFYgrFw5M7v(string P_0, string P_1)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_1);
			JsonElement rootElement = jsonDocument.RootElement;
			string text = lyggrag56UT(rootElement, "requestId");
			if (text == null)
			{
				return;
			}
			int length = text.Length;
			if (length <= 0 || length > 96)
			{
				return;
			}
			if (!(P_0 == "request"))
			{
				if (J79grI0WVS0.Remove(text, out var value) && LqFgrWBvWyG.Count < 32)
				{
					string p_ = ((P_0 == "response") ? xYqgr3FexSQ(rootElement) : AxhgrVDrPdu(rootElement));
					NYngrng5gJx(value, p_);
				}
			}
			else
			{
				J79grI0WVS0.Remove(text);
				if (J79grI0WVS0.Count < 32 && rootElement.TryGetProperty("request", out var value2) && qsZgr7A3ZoY(lyggrag56UT(value2, "url"), out var endpoint))
				{
					J79grI0WVS0[text] = endpoint;
				}
			}
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj = ex;
			return ((Func<bool>)delegate
			{
				Exception ex2 = obj;
				int value3 = default(int);
				if (ex2 != null)
				{
					Exception ex3 = ex2;
					bool flag = ((ex3 is JsonException || ex3 is InvalidOperationException) ? true : false);
					value3 = (flag ? 1 : 0);
				}
				else
				{
					value3 = 0;
				}
				Unsafe.SkipInit<int>(out value3);
				return (byte)value3 != 0;
			})();
		}).Invoke())
		{
		}
	}

	private static bool qsZgr7A3ZoY(string? P_0, out (int, string) endpoint)
	{
		endpoint = default((int, string));
		Uri result;
		bool flag = !Uri.TryCreate(P_0, UriKind.Absolute, out result);
		if (!flag)
		{
			string scheme = result.Scheme;
			bool flag2 = ((scheme == "http" || scheme == "https") ? true : false);
			flag = !flag2;
		}
		if (!flag && !(result.Host != "localhost.ptlogin2.qq.com"))
		{
			int port = result.Port;
			string scheme;
			switch (result.AbsolutePath)
			{
			default:
				scheme = "other";
				break;
			case "/pt_get_uins":
			case "/mc_get_uins":
				scheme = "accounts";
				break;
			case "/pt_get_st":
				scheme = "confirm";
				break;
			}
			endpoint = (port, scheme);
			return true;
		}
		return false;
	}

	private void NYngrng5gJx((int, string) endpoint, string P_1)
	{
		if (LqFgrWBvWyG.Count < 32 && LqFgrWBvWyG.Add((endpoint.Item1, endpoint.Item2, P_1)))
		{
			vDbgrqJl0FK(endpoint.Item1, endpoint.Item2, P_1);
		}
	}

	private static string? lyggrag56UT(JsonElement P_0, string P_1)
	{
		if (P_0.ValueKind != JsonValueKind.Object || !P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static string xYqgr3FexSQ(JsonElement P_0)
	{
		if (P_0.TryGetProperty("response", out var value) && value.ValueKind == JsonValueKind.Object && value.TryGetProperty("status", out var value2) && value2.ValueKind == JsonValueKind.Number && value2.TryGetInt32(out var value3) && value3 >= 100 && value3 <= 599)
		{
			return $"http-{value3}";
		}
		return "response";
	}

	private static string AxhgrVDrPdu(JsonElement P_0)
	{
		bool flag = P_0.TryGetProperty("corsErrorStatus", out var value);
		if (flag)
		{
			bool flag2;
			switch (lyggrag56UT(value, "corsError"))
			{
			default:
				flag2 = false;
				break;
			case "LocalNetworkAccessPermissionDenied":
			case "InvalidLocalNetworkAccess":
			case "InsecureLocalNetwork":
			case "PrivateNetworkAccessPermissionDenied":
			case "PrivateNetworkAccessPermissionUnavailable":
				flag2 = true;
				break;
			}
			flag = flag2;
		}
		if (!flag)
		{
			string text = lyggrag56UT(P_0, "blockedReason");
			switch (text)
			{
			case "inspector":
			case "mixed-content":
			case "origin":
			case "csp":
			case "subresource-filter":
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				return text;
			}
			switch (lyggrag56UT(P_0, "errorText"))
			{
			case "net::ERR_PROXY_CONNECTION_FAILED":
			case "net::ERR_TUNNEL_CONNECTION_FAILED":
				return "proxy";
			case "net::ERR_CONNECTION_RESET":
			case "net::ERR_CONNECTION_CLOSED":
				return "connection-closed";
			case "net::ERR_CONNECTION_REFUSED":
				return "connection-refused";
			default:
				return "failed";
			case "net::ERR_TIMED_OUT":
			case "net::ERR_CONNECTION_TIMED_OUT":
				return "timeout";
			case "net::ERR_CERT_COMMON_NAME_INVALID":
			case "net::ERR_CERT_AUTHORITY_INVALID":
			case "net::ERR_CERT_DATE_INVALID":
				return "tls";
			case "net::ERR_ABORTED":
				return "cancelled";
			case "net::ERR_NAME_NOT_RESOLVED":
				return "dns";
			case "net::ERR_BLOCKED_BY_PRIVATE_NETWORK_ACCESS_CHECKS":
			case "net::ERR_BLOCKED_BY_LOCAL_NETWORK_ACCESS_CHECKS":
				return "local-network-policy";
			}
		}
		return "local-network-policy";
	}

	static NetworkConnectivityDiagnostics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		mJEgrlMsjW1 = new Lazy<Task<bool?>>(Ig7grYbS9jc);
	}
}
