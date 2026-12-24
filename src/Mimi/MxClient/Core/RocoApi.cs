using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Server;

namespace MxClient.Core;

public sealed class RocoApi
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope15_0
	{
		public JsonElement fLr0Vg25sCN;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ExchangeAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<LoginTicket> _003C_003Et__builder;

		public RocoApi _003C_003E4__this;

		public string code;

		public CancellationToken ct;

		public bool persistIdentity;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			LoginTicket result = null;
			CallbackScope15_0 P_ = default(CallbackScope15_0);
			int num = _003C_003E1__state;
			RocoApi rocoApi = _003C_003E4__this;
			try
			{
				string result2;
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
						awaiter = rocoApi.Dsoyjw1qGEv.GetStringAsync("https://web2.17roco.qq.com/fcgi-bin/login3?platfrom_src=2&code=" + code, ct).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					result2 = awaiter.GetResult();
				}
				catch (Exception ex)
				{
					vtTyjZYOCZg($"login3 请求异常 {ex.GetType().Name} codeLen={code.Length}");
					throw;
				}
				vtTyjZYOCZg($"login3 返回 {result2.Length} B，含 angel_key={result2.Contains("angel_key")} codeLen={code.Length}");
				Match match = T6HyjR9gqfC.Match(result2);
				if (!match.Success)
				{
					match = T6HyjR9gqfC.Match(Uri.UnescapeDataString(result2));
				}
				if (match.Success)
				{
					string value = match.Groups["angel_uin"].Value;
					if (persistIdentity)
					{
						rocoApi.zbCyjhphWAr.LastUin = value;
						MimiIdentity.SetQq(value);
						rocoApi.zbCyjhphWAr.Save();
					}
					result = new LoginTicket(value, value, match.Groups["angel_key"].Value, match.Groups["skey"].Value, match.Groups["pskey"].Value, result2);
				}
				else
				{
					try
					{
						JsonDocument jsonDocument = JsonDocument.Parse(result2);
						try
						{
							P_.fLr0Vg25sCN = jsonDocument.RootElement;
							LoginTicket loginTicket = new LoginTicket(klxyjtetVSD("uin", ref P_), klxyjtetVSD("angel_uin", ref P_), klxyjtetVSD("angel_key", ref P_), klxyjtetVSD("skey", ref P_), klxyjtetVSD("pskey", ref P_), result2);
							result = (string.IsNullOrEmpty(loginTicket.AngelKey) ? null : loginTicket);
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)jsonDocument)?.Dispose();
							}
						}
					}
					catch
					{
						result = null;
					}
				}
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

		static ExchangeAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly HttpClient Dsoyjw1qGEv;

	private readonly HttpClient _roomTicketClient;

	private readonly AppConfig zbCyjhphWAr;

	public const string LoginPageUrl = "https://17roco.qq.com/login.html";

	public const string XLoginUrl = "https://xui.ptlogin2.qq.com/cgi-bin/xlogin?appid=716027609&daid=383&style=33&hide_title_bar=1&low_login=0&qlogin_auto_open=1&no_verifyimg=1&link_target=blank&target=self&s_url=https%3A%2F%2F17roco.qq.com%2Flogintarget.html";

	public const string Login3Template = "https://web2.17roco.qq.com/fcgi-bin/login3?platfrom_src=2&code=";

	public const string GameCgiTemplate = "https://17roco.qq.com/cgi-bin/{0}&unkown={1}&skey={2}&angel_uin={4}&angel_key={3}&platfrom=2";

	public const string ConfigTemplate = "config=//res.17roco.qq.com/Global.xml&angel_uin={0}&angel_key={1}&skey={2}&pskey={3}";

	public const string MainSwf = "https://res.17roco.qq.com/main.swf";

	private static readonly Regex X39yjXso0sM;

	private static readonly Regex T6HyjR9gqfC;

	public RocoApi(AppConfig cfg)
	{
		_roomTicketClient = new HttpClient(new HttpClientHandler
		{
			AllowAutoRedirect = false,
			UseCookies = false
		})
		{
			Timeout = TimeSpan.FromSeconds(15.0)
		};
		zbCyjhphWAr = cfg;
		Dsoyjw1qGEv = new HttpClient(new HttpClientHandler
		{
			AllowAutoRedirect = true,
			UseCookies = true
		})
		{
			Timeout = TimeSpan.FromSeconds(15.0)
		};
		Dsoyjw1qGEv.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/108.0 Safari/537.36");
		_roomTicketClient.DefaultRequestHeaders.UserAgent.ParseAdd(Dsoyjw1qGEv.DefaultRequestHeaders.UserAgent.ToString());
	}

	private static void vtTyjZYOCZg(string P_0)
	{
		if (Environment.GetEnvironmentVariable("TIANJI_LOGIN_DEBUG") != "1")
		{
			return;
		}
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "tianji_login.log"), $"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss}] {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	public static string? ExtractCode(string url)
	{
		Match match = X39yjXso0sM.Match(url);
		if (!match.Success)
		{
			return null;
		}
		return match.Groups["code"].Value;
	}

	[AsyncStateMachine(typeof(ExchangeAsyncStateMachine))]
	public Task<LoginTicket?> ExchangeAsync(string code, CancellationToken ct = default(CancellationToken), bool persistIdentity = true)
	{
		ExchangeAsyncStateMachine stateMachine = default(ExchangeAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<LoginTicket>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.code = code;
		stateMachine.ct = ct;
		stateMachine.persistIdentity = persistIdentity;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	internal async Task<LoginTicket?> RenewRoomTicketAsync(LoginTicket ticket, CancellationToken cancellationToken)
	{
		if (!uint.TryParse(ticket.AngelUin, NumberStyles.None, CultureInfo.InvariantCulture, out uint account)
			|| account == 0 || !IsValidAngelKey(ticket.AngelKey))
			return null;

		string url = $"https://web2.17roco.qq.com/fcgi-bin/sign2?angel_uin={ticket.AngelUin}&angel_key={ticket.AngelKey}";
		string sessionKey = string.IsNullOrEmpty(ticket.Pskey) ? ticket.Skey : ticket.Pskey;
		if (!string.IsNullOrEmpty(sessionKey))
			url += "&unkown=" + string.Concat(sessionKey.Select(ch => "%" + ((int)ch).ToString("x2", CultureInfo.InvariantCulture)));

		using var request = new HttpRequestMessage(HttpMethod.Get, url);
		request.Headers.CacheControl = new CacheControlHeaderValue { NoCache = true, NoStore = true };
		using var response = await _roomTicketClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
		if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
			return null;
		response.EnsureSuccessStatusCode();

		const int maxResponseBytes = 8192;
		using var body = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
		byte[] buffer = new byte[maxResponseBytes + 1];
		int length = await body.ReadAtLeastAsync(buffer, buffer.Length, throwOnEndOfStream: false, cancellationToken).ConfigureAwait(false);
		if (length > maxResponseBytes)
			throw new InvalidDataException("签名接口响应过长。");

		using var content = new MemoryStream(buffer, 0, length, writable: false);
		using var reader = XmlReader.Create(content, new XmlReaderSettings
		{
			DtdProcessing = DtdProcessing.Prohibit,
			MaxCharactersInDocument = maxResponseBytes
		});
		XElement? root = XDocument.Load(reader).Root;
		if (!int.TryParse(root?.Element("result")?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
			throw new InvalidDataException("签名接口未返回有效结果。");
		if (result != 0)
			return null;

		string? renewedKey = root?.Element("angel_key")?.Value.Trim();
		if (!IsValidAngelKey(renewedKey))
			throw new InvalidDataException("签名接口未返回有效凭证。");
		LoginTicket renewed = ticket.Clone();
		renewed.AngelKey = renewedKey!;
		return renewed;
	}

	private static bool IsValidAngelKey(string? key) =>
		key is { Length: 40 or 64 } && key.All(char.IsAsciiHexDigit);

	public static string BuildFlashVars(LoginTicket t, int sceneCode)
	{
		return BuildFlashVars(t, (int?)sceneCode);
	}

	public static string BuildFlashVars(LoginTicket t, int? sceneCode)
	{
		return BuildFlashVars(t, sceneCode, null);
	}

	public static string BuildFlashVars(LoginTicket t, int? sceneCode, string? configBase)
	{
		string text = ((configBase == null || configBase.Length <= 0) ? $"config=//res.17roco.qq.com/Global.xml&angel_uin={t.AngelUin}&angel_key={t.AngelKey}&skey={t.Skey}&pskey={t.Pskey}" : $"config={configBase}/Global.xml&angel_uin={t.AngelUin}&angel_key={t.AngelKey}&skey={t.Skey}&pskey={t.Pskey}");
		string text2 = text;
		if (!sceneCode.HasValue)
		{
			return text2 + "&platfrom=2";
		}
		int valueOrDefault = sceneCode.GetValueOrDefault();
		return text2 + $"&scene={valueOrDefault}&platfrom=2";
	}

	public static string BuildGamePage(LoginTicket t, int sceneCode, string baseUrl = "https://17roco.qq.com/")
	{
		return baseUrl + "?" + BuildFlashVars(t, sceneCode);
	}

	static RocoApi()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		X39yjXso0sM = new Regex("code=(?<code>[0-9A-F]+)", RegexOptions.IgnoreCase);
		T6HyjR9gqfC = new Regex("angel_uin=(?<angel_uin>\\d+)&angel_key=(?<angel_key>[0-9A-F]+)&skey=(?<skey>[0-9A-F]+)&pskey=(?<pskey>[0-9A-F]+)", RegexOptions.IgnoreCase);
	}

	[CompilerGenerated]
	internal static string klxyjtetVSD(string P_0, ref CallbackScope15_0 P_1)
	{
		if (!P_1.fLr0Vg25sCN.TryGetProperty(P_0, out var value))
		{
			return "";
		}
		return value.ToString();
	}
}
