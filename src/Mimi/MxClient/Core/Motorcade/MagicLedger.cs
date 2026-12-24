using System;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Mimi.Deobfuscation;


namespace MxClient.Core.Motorcade;

public sealed class MagicLedger
{
	public delegate void LogHandler(int color, string text);

	[CompilerGenerated]
	private sealed class CallbackScope8_0
	{
		public string B9P0k54wdDU;

		public CallbackScope8_0()
		{
		}

		static CallbackScope8_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ClaimAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<LedgerResult> _003C_003Et__builder;

		public string angelUin;

		public string angelKey;

		public string skey;

		public MagicLedger _003C_003E4__this;

		public CancellationToken ct;

		private LedgerResult _003Cres_003E5__2;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num2 = _003C_003E1__state;
			MagicLedger magicLedger = _003C_003E4__this;
			LedgerResult result;
			try
			{
				string requestUri = default(string);
				if (num2 != 0)
				{
					_003Cres_003E5__2 = new LedgerResult();
					try
					{
						requestUri = BuildUrl(angelUin, angelKey, skey, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
					}
					catch (Exception ex)
					{
						_003Cres_003E5__2.Message = "URL 拼接失败：" + ex.Message;
						result = _003Cres_003E5__2;
						goto end_IL_0022;
					}
				}
				string result2;
				try
				{
					ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter;
					if (num2 != 0)
					{
						awaiter = magicLedger.s9Ng63b27Lb.GetStringAsync(requestUri, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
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
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
						num2 = (_003C_003E1__state = -1);
					}
					result2 = awaiter.GetResult();
				}
				catch (Exception ex2)
				{
					_003Cres_003E5__2.Message = "请检查网络";
					_003Cres_003E5__2.Raw = ex2.Message;
					magicLedger.zuAg6VGw5JL(255, "魔法账本: 请检查网络");
					result = _003Cres_003E5__2;
					goto end_IL_0022;
				}
				_003Cres_003E5__2.Raw = result2;
				if (!string.IsNullOrWhiteSpace(result2))
				{
					_003Cres_003E5__2.Message = ExtractTag(result2, "msg");
					if (long.TryParse(ExtractTag(result2, "money"), out var result3))
					{
						_003Cres_003E5__2.Money = result3;
					}
					_003Cres_003E5__2.Ok = _003Cres_003E5__2.Message.Contains("成功") || _003Cres_003E5__2.Money > 0;
					magicLedger.zuAg6VGw5JL(_003Cres_003E5__2.Ok ? 33023 : 255, "魔法账本: " + (_003Cres_003E5__2.Ok ? "成功获得奖励" : _003Cres_003E5__2.Message) + ((_003Cres_003E5__2.Money > 0) ? (" 币 " + _003Cres_003E5__2.Money) : ""));
					result = _003Cres_003E5__2;
				}
				else
				{
					_003Cres_003E5__2.Message = "请检查网络";
					magicLedger.zuAg6VGw5JL(255, "魔法账本: 请检查网络");
					result = _003Cres_003E5__2;
				}
				end_IL_0022:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cres_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cres_003E5__2 = null;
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

		static ClaimAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string CgiPath = "hurdle_game_award?id=2121&score=10000&type=2";

	public const string CgiTemplate = "https://17roco.qq.com/cgi-bin/{0}&unkown={1}&skey={2}&angel_uin={4}&angel_key={3}&platfrom=2";

	private readonly HttpClient s9Ng63b27Lb;

	private readonly LogHandler zuAg6VGw5JL;

	public MagicLedger(HttpClient? http = null, LogHandler? log = null)
	{
		s9Ng63b27Lb = http ?? new HttpClient(new HttpClientHandler
		{
			AllowAutoRedirect = true,
			UseCookies = true
		})
		{
			Timeout = TimeSpan.FromSeconds(15.0)
		};
		zuAg6VGw5JL = log ?? ((LogHandler)delegate
		{
		});
	}

	public static string BuildUrl(string angelUin, string angelKey, string skey, long unkown)
	{
		return string.Format("https://17roco.qq.com/cgi-bin/{0}&unkown={1}&skey={2}&angel_uin={4}&angel_key={3}&platfrom=2", "hurdle_game_award?id=2121&score=10000&type=2", unkown, skey, angelKey, angelUin);
	}

	[AsyncStateMachine(typeof(ClaimAsyncStateMachine))]
	public Task<LedgerResult> ClaimAsync(string angelUin, string angelKey, string skey, CancellationToken ct = default(CancellationToken))
	{
		ClaimAsyncStateMachine stateMachine = default(ClaimAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<LedgerResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.angelUin = angelUin;
		stateMachine.angelKey = angelKey;
		stateMachine.skey = skey;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static string ExtractTag(string xml, string tag)
	{
		CallbackScope8_0 CS_0024_003C_003E8__locals4 = new CallbackScope8_0();
		CS_0024_003C_003E8__locals4.B9P0k54wdDU = tag;
		if (!string.IsNullOrEmpty(xml))
		{
			try
			{
				XElement xElement = XDocument.Parse(xml).Descendants().FirstOrDefault((XElement e) => e.Name.LocalName == CS_0024_003C_003E8__locals4.B9P0k54wdDU);
				if (xElement != null)
				{
					return xElement.Value.Trim();
				}
			}
			catch
			{
			}
			string text = "<" + CS_0024_003C_003E8__locals4.B9P0k54wdDU + ">";
			string value = "</" + CS_0024_003C_003E8__locals4.B9P0k54wdDU + ">";
			int num2 = xml.IndexOf(text, StringComparison.OrdinalIgnoreCase);
			if (num2 >= 0)
			{
				num2 += text.Length;
				int num3 = xml.IndexOf(value, num2, StringComparison.OrdinalIgnoreCase);
				if (num3 < 0)
				{
					return "";
				}
				string text2 = xml.Substring(num2, num3 - num2).Trim();
				if (text2.StartsWith("<![CDATA["))
				{
					text2 = text2.Substring(9);
				}
				if (text2.EndsWith("]]>"))
				{
					text2 = text2.Substring(0, text2.Length - 3);
				}
				return text2.Trim();
			}
			return "";
		}
		return "";
	}

	static MagicLedger()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
