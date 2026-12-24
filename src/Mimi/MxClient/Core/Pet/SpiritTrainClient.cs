using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Pet.Recovered;

namespace MxClient.Core.Pet;

public sealed class SpiritTrainClient
{
	internal sealed record QueryTiming(int HttpStatus, long ElapsedMs, long? ServerClockOffsetMs, string Outcome);

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ChangeBloodGiftAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public uint index;

		public uint? expectedIndex;

		public SpiritTrainClient _003C_003E4__this;

		public uint uin;

		public int slot;

		public Func<bool> stillOutsideBattle;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<uint?>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<(XDocument? Doc, string Raw, int Status)>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SpiritTrainClient spiritTrainClient = _003C_003E4__this;
			bool result;
			try
			{
				ConfiguredTaskAwaitable<uint?>.ConfiguredTaskAwaiter awaiter;
				ConfiguredTaskAwaitable<(XDocument, string, int)>.ConfiguredTaskAwaiter awaiter2;
				uint? result2;
				switch (num)
				{
				case 2:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<uint?>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_02c2;
				case 0:
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<uint?>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_0148;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default(ConfiguredTaskAwaitable<(XDocument, string, int)>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_02f9;
				default:
					{
						if (BloodGiftWire.ValidIndex(index) && (!expectedIndex.HasValue || BloodGiftWire.ValidIndex(expectedIndex.Value)))
						{
							awaiter = spiritTrainClient.LdHyzED1cu2(uin, slot, stillOutsideBattle, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0148;
						}
						result = false;
						goto end_IL_000f;
					}
					IL_0148:
					result2 = awaiter.GetResult();
					if (result2.HasValue && (!expectedIndex.HasValue || result2 == expectedIndex) && stillOutsideBattle())
					{
						if (result2 != index)
						{
							(string, string) tuple = ("index", slot.ToString(CultureInfo.InvariantCulture));
							(string, string) tuple2 = ("platfrom", "2");
							string p_ = "https://17roco.qq.com/cgi-bin/blood_gift?" + spiritTrainClient.BuildQuery("4", tuple, ("bloodindex", index.ToString(CultureInfo.InvariantCulture)), tuple2);
							awaiter2 = spiritTrainClient.FetchAsync(p_, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								_003C_003E1__state = 1;
								_003C_003Eu__2 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_02f9;
						}
						result = true;
					}
					else
					{
						result = false;
					}
					goto end_IL_000f;
					IL_02f9:
					if (!BloodGiftWire.Accepted(awaiter2.GetResult().Item1) || !stillOutsideBattle())
					{
						break;
					}
					awaiter = spiritTrainClient.LdHyzED1cu2(uin, slot, stillOutsideBattle, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 2;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_02c2;
					IL_02c2:
					result = awaiter.GetResult() == index;
					goto end_IL_000f;
				}
				result = false;
				end_IL_000f:;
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

		static ChangeBloodGiftAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReadEquippedBloodGiftAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<BloodGiftReadResult> _003C_003Et__builder;

		public CancellationToken ct;

		public uint uin;

		public SpiritTrainClient _003C_003E4__this;

		public int slot;

		public Func<bool> stillOutsideBattle;

		private ConfiguredTaskAwaitable<(XDocument? Doc, string Raw, int Status)>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SpiritTrainClient spiritTrainClient = _003C_003E4__this;
			BloodGiftReadResult result2;
			try
			{
				ConfiguredTaskAwaitable<(XDocument, string, int)>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<(XDocument, string, int)>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
					goto IL_022c;
				}
				ct.ThrowIfCancellationRequested();
				uint result;
				bool flag = uin == 0 || !uint.TryParse(spiritTrainClient._credentials.AngelUin, out result) || result != uin;
				if (!flag)
				{
					bool flag2 = ((slot < 1 || slot > 6) ? true : false);
					flag = flag2;
				}
				if (!flag && stillOutsideBattle())
				{
					(string, string) tuple = ("index", slot.ToString(CultureInfo.InvariantCulture));
					(string, string) tuple2 = ("platfrom", "2");
					awaiter = spiritTrainClient.FetchAsync("https://17roco.qq.com/cgi-bin/blood_gift?" + spiritTrainClient.BuildQuery("0", tuple, tuple2), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_022c;
				}
				result2 = new BloodGiftReadResult(null, BloodGiftReadStatus.InvalidTarget);
				goto end_IL_001e;
				IL_022c:
				var (doc, _, num2) = awaiter.GetResult();
				if (stillOutsideBattle())
				{
					if ((num2 != 401 && num2 != 403) || 1 == 0)
					{
						if (num2 < 200 || num2 >= 300)
						{
							result2 = new BloodGiftReadResult(null, BloodGiftReadStatus.RequestFailed);
						}
						else
						{
							uint? num3 = BloodGiftWire.ReadEquippedIndex(doc);
							BloodGiftReadResult bloodGiftReadResult;
							if (num3.HasValue)
							{
								uint valueOrDefault = num3.GetValueOrDefault();
								bloodGiftReadResult = new BloodGiftReadResult(valueOrDefault, BloodGiftReadStatus.Success);
							}
							else
							{
								bloodGiftReadResult = new BloodGiftReadResult(null, BloodGiftReadStatus.InvalidResponse);
							}
							result2 = bloodGiftReadResult;
						}
					}
					else
					{
						result2 = new BloodGiftReadResult(null, BloodGiftReadStatus.LoginRequired);
					}
				}
				else
				{
					result2 = new BloodGiftReadResult(null, BloodGiftReadStatus.InvalidTarget);
				}
				end_IL_001e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

		static ReadEquippedBloodGiftAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ReadEquippedBloodGiftIndexAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<uint?> _003C_003Et__builder;

		public SpiritTrainClient _003C_003E4__this;

		public uint uin;

		public int slot;

		public Func<bool> stillOutsideBattle;

		public CancellationToken ct;

		private ConfiguredTaskAwaitable<BloodGiftReadResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			SpiritTrainClient spiritTrainClient = _003C_003E4__this;
			uint? result2;
			try
			{
				ConfiguredTaskAwaitable<BloodGiftReadResult>.ConfiguredTaskAwaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(ConfiguredTaskAwaitable<BloodGiftReadResult>.ConfiguredTaskAwaiter);
					_003C_003E1__state = -1;
				}
				else
				{
					awaiter = spiritTrainClient.QRHyz0TJc0M(uin, slot, stillOutsideBattle, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				BloodGiftReadResult result = awaiter.GetResult();
				result2 = ((result.Status == BloodGiftReadStatus.Success) ? result.CSUyfstD171() : ((uint?)null));
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

		static ReadEquippedBloodGiftIndexAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string BaseUrl = "https://17roco.qq.com/cgi-bin/spirit_train";

	public const string HasItemUrl = "https://17roco.qq.com/cgi-bin/has_item";

	public const string BuyItemsUrl = "https://17roco.qq.com/cgi-bin/buy_items";

	public const long ItemTreat = 67373731L;

	public const long ItemHealth = 67373701L;

	public const long ItemFood = 67373623L;

	public static readonly IReadOnlyList<SpiritTrainItem> Items;

	public Action<string>? Trace { get; set; }

	internal Action<QueryTiming>? FirstQueryObserver;

	private readonly SpiritTrainCredentials _credentials;

	private readonly HttpClient _http;

	private static readonly Regex SensitiveQueryFields;

	public static SpiritTrainItem? ItemByName(string? name) =>
		string.IsNullOrEmpty(name) ? null : Items.FirstOrDefault(item => item.Name == name);

	public SpiritTrainClient(SpiritTrainCredentials credentials, HttpClient? http = null)
	{
		_credentials = credentials;
		_http = http ?? new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(20.0)
		};
		if (_http.DefaultRequestHeaders.UserAgent.Count == 0)
		{
			_http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/124.0 Safari/537.36");
		}
	}

	private string BuildQuery(string command, params (string, string)[] extra)
	{
		List<string> list = new List<string>
		{
			"angel_uin=" + Uri.EscapeDataString(_credentials.AngelUin),
			"angel_key=" + Uri.EscapeDataString(_credentials.AngelKey),
			"time=" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture),
			"cmd=" + command,
			"unkown=" + Uri.EscapeDataString(_credentials.Unknown),
			"skey=" + Uri.EscapeDataString(_credentials.Skey)
		};
		list.AddRange(extra.Select(((string Key, string Value) e) => e.Key + "=" + Uri.EscapeDataString(e.Value)));
		return string.Join("&", list);
	}

	internal bool HasSameCredentials(SpiritTrainClient P_0)
	{
		return _credentials == P_0._credentials;
	}

	internal bool HasSameAccount(SpiritTrainClient P_0)
	{
		return _credentials.AngelUin == P_0._credentials.AngelUin;
	}

	[AsyncStateMachine(typeof(ReadEquippedBloodGiftAsyncStateMachine))]
	internal Task<BloodGiftReadResult> QRHyz0TJc0M(uint P_0, int P_1, Func<bool> P_2, CancellationToken P_3)
	{
		ReadEquippedBloodGiftAsyncStateMachine stateMachine = default(ReadEquippedBloodGiftAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<BloodGiftReadResult>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.uin = P_0;
		stateMachine.slot = P_1;
		stateMachine.stillOutsideBattle = P_2;
		stateMachine.ct = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ReadEquippedBloodGiftIndexAsyncStateMachine))]
	internal Task<uint?> LdHyzED1cu2(uint P_0, int P_1, Func<bool> P_2, CancellationToken P_3)
	{
		ReadEquippedBloodGiftIndexAsyncStateMachine stateMachine = default(ReadEquippedBloodGiftIndexAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<uint?>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.uin = P_0;
		stateMachine.slot = P_1;
		stateMachine.stillOutsideBattle = P_2;
		stateMachine.ct = P_3;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(ChangeBloodGiftAsyncStateMachine))]
	internal Task<bool> maAyzup08SF(uint P_0, int P_1, uint P_2, Func<bool> P_3, CancellationToken P_4, uint? P_5 = null)
	{
		ChangeBloodGiftAsyncStateMachine stateMachine = default(ChangeBloodGiftAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.uin = P_0;
		stateMachine.slot = P_1;
		stateMachine.index = P_2;
		stateMachine.stillOutsideBattle = P_3;
		stateMachine.ct = P_4;
		stateMachine.expectedIndex = P_5;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static string Redact(string? url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return "";
		}
		return SensitiveQueryFields.Replace(url, delegate(Match m)
		{
			string value = m.Groups[1].Value;
			string text = Uri.UnescapeDataString(m.Groups[2].Value);
			string text2 = ((text.Length <= 6) ? new string('*', text.Length) : (text.Substring(0, 6) + "…*" + (text.Length - 6)));
			return value + "=" + text2;
		});
	}

	private static string TruncateForLog(string? s, int P_1 = 700)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		if (s.Length > P_1)
		{
			return s.Substring(0, P_1) + "…(len=" + s.Length + ")";
		}
		return s;
	}

	private async Task<(XDocument? Doc, string Raw, int Status)> FetchAsync(string url, CancellationToken ct, Action<DateTimeOffset?>? observeDate = null)
	{
		try
		{
			using var response = await _http.GetAsync(url, ct).ConfigureAwait(false);
			observeDate?.Invoke(response.Headers.Date);
			string raw = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
			int status = (int)response.StatusCode;
			Trace?.Invoke($"GET {Redact(url)} -> HTTP {status} body={TruncateForLog(raw)}");
			if (!response.IsSuccessStatusCode)
				return (null, raw, status);
			try
			{
				return (XDocument.Parse(raw), raw, status);
			}
			catch (System.Xml.XmlException ex)
			{
				Trace?.Invoke("XML 解析失败 " + ex.Message);
				return (null, raw, status);
			}
		}
		catch (OperationCanceledException) { throw; }
		catch (Exception ex)
		{
			Trace?.Invoke("HTTP 异常 " + Redact(url) + " " + ex.Message);
			return (null, ex.Message, 0);
		}
	}

	public async Task<string> RawGetAsync(string url, CancellationToken ct = default)
	{
		return (await FetchAsync(url, ct).ConfigureAwait(false)).Raw;
	}

	private static SpiritTrainResult ReadResult(XDocument? doc, string P_1)
	{
		if (doc == null)
		{
			return new SpiritTrainResult(Ok: false, "HTTP/XML 解析失败", P_1);
		}
		string text = doc.Root?.Element("result")?.Attribute("value")?.Value;
		string text2 = doc.Root?.Element("result")?.Element("msg")?.Value ?? "";
		return new SpiritTrainResult(text == "0", string.IsNullOrEmpty(text2) ? "ok" : text2, P_1);
	}

	public async Task<SpiritTrainState> QueryAsync(int petId, int platform = 0, CancellationToken ct = default, long expectedCatchTime = 0)
	{
		var observer = Interlocked.Exchange(ref FirstQueryObserver, null);
		var started = DateTimeOffset.UtcNow;
		long tick = Environment.TickCount64;
		DateTimeOffset? serverDate = null;
		string url = BaseUrl + "?" + BuildQuery("0",
			("id", petId.ToString(CultureInfo.InvariantCulture)), ("platfrom", platform.ToString(CultureInfo.InvariantCulture)));
		var (document, raw, status) = await FetchAsync(url, ct, observer == null ? null : date => serverDate = date).ConfigureAwait(false);
		var root = document?.Root;
		var result = root?.Element("result");
		bool ok = result?.Attribute("value")?.Value == "0";
		string message = result?.Element("msg")?.Value ?? "";
		if (observer != null)
		{
			string outcome = result == null ? "unreadable" : ok ? "ok" :
				message.Contains("签名校验失败") && message.Contains("时间戳超时") ? "signature_expired" : "rejected";
			observer(new QueryTiming(status, Environment.TickCount64 - tick, serverDate?.ToUnixTimeMilliseconds() - started.ToUnixTimeMilliseconds(), outcome));
		}
		if (root == null)
			return new SpiritTrainState(false, "查询失败", 0, 0, petId, 0, 0, 0, 0, Array.Empty<int>(), raw);

		var matches = root.Elements("PetInfo").Where(p => ParseInt(p.Element("id")?.Value) == petId &&
			(expectedCatchTime <= 0 || ParseLong(p.Element("catch_time")?.Value) == expectedCatchTime)).Take(2).ToArray();
		var pet = matches.Length == 1 ? matches[0] : null;
		return new SpiritTrainState(ok, message, ParseInt(root.Element("times")?.Value), ParseInt(root.Element("limit")?.Value),
			ParseInt(pet?.Element("id")?.Value), ParseInt(pet?.Element("level")?.Value), ParseLong(pet?.Element("catch_time")?.Value),
			ParseInt(pet?.Element("intimacy")?.Value), int.TryParse(pet?.Element("type")?.Value, out int relation) ? relation : -1,
			ReadAttributes(pet), raw);
	}

	private static int[] ReadAttributes(XElement? element) =>
		element?.Elements("attr").Select(attribute => ParseInt(attribute.Value)).ToArray() ?? Array.Empty<int>();

	private static int ParseInt(string? value) => int.TryParse(value, out int number) ? number : 0;

	private static long ParseLong(string? value) => long.TryParse(value, out long number) ? number : 0;

	public async Task<SpiritTrainResult> UseItemAsync(int petId, long catchTime, int type, int index, long itemId, int num, CancellationToken ct = default)
	{
		string url = BaseUrl + "?" + BuildQuery("1",
			("id", petId.ToString(CultureInfo.InvariantCulture)),
			("catchtime", catchTime.ToString(CultureInfo.InvariantCulture)),
			("type", type.ToString(CultureInfo.InvariantCulture)),
			("index", index.ToString(CultureInfo.InvariantCulture)),
			("itemid", itemId.ToString(CultureInfo.InvariantCulture)),
			("num", num.ToString(CultureInfo.InvariantCulture)));
		var (document, raw, _) = await FetchAsync(url, ct).ConfigureAwait(false);
		return ReadResult(document, raw);
	}

	public async Task<SpiritTrainResult> CommitAsync(int petId, long catchTime, int addType = 50, CancellationToken ct = default)
	{
		string url = BaseUrl + "?" + BuildQuery("6",
			("id", petId.ToString(CultureInfo.InvariantCulture)),
			("catchtime", catchTime.ToString(CultureInfo.InvariantCulture)),
			("addtype", addType.ToString(CultureInfo.InvariantCulture)),
			("platfrom", "2"));
		var (document, raw, _) = await FetchAsync(url, ct).ConfigureAwait(false);
		return ReadResult(document, raw);
	}

	public async Task<SpiritTrainUseResult> UseItemExAsync(int petId, long catchTime, int type, int index, long itemId, int num, CancellationToken ct = default)
	{
		string url = BaseUrl + "?" + BuildQuery("1",
			("id", petId.ToString(CultureInfo.InvariantCulture)), ("catchtime", catchTime.ToString(CultureInfo.InvariantCulture)),
			("type", type.ToString(CultureInfo.InvariantCulture)), ("index", index.ToString(CultureInfo.InvariantCulture)),
			("itemid", itemId.ToString(CultureInfo.InvariantCulture)), ("num", num.ToString(CultureInfo.InvariantCulture)), ("platfrom", "2"));
		var (document, raw, _) = await FetchAsync(url, ct).ConfigureAwait(false);
		var result = ReadResult(document, raw);
		var root = document?.Root;
		return new SpiritTrainUseResult(result.Ok, result.Message, ParseInt(root?.Element("score")?.Value),
			int.TryParse(root?.Element("intimacy")?.Value, out int intimacy) ? intimacy : -1,
			ReadAttributes(root), ParseInt(root?.Element("num")?.Value), raw);
	}

	public async Task<SpiritTrainResult> ConfirmAsync(int petId, long catchTime, CancellationToken ct = default)
	{
		string url = BaseUrl + "?" + BuildQuery("4",
			("id", petId.ToString(CultureInfo.InvariantCulture)),
			("catchtime", catchTime.ToString(CultureInfo.InvariantCulture)),
			("platfrom", "2"));
		var (document, raw, _) = await FetchAsync(url, ct).ConfigureAwait(false);
		var result = ReadResult(document, raw);
		var types = document?.Root?.Descendants("type").Take(2).ToArray();
		if (result.Ok && types is { Length: 1 } && int.TryParse(types[0].Value, out int relation) && relation is > 0 and <= 5)
			result.RelationType = relation;
		return result;
	}

	public async Task<SpiritTrainResult> ResetAsync(int petId, long catchTime, CancellationToken ct = default)
	{
		string url = BaseUrl + "?" + BuildQuery("8",
			("id", petId.ToString(CultureInfo.InvariantCulture)),
			("catchtime", catchTime.ToString(CultureInfo.InvariantCulture)),
			("platfrom", "2"));
		var (document, raw, _) = await FetchAsync(url, ct).ConfigureAwait(false);
		return ReadResult(document, raw);
	}

	internal async Task<int?> QueryInventoryCountAsync(long itemId, int type, CancellationToken ct)
	{
		string url = BaseUrl + "?" + BuildQuery("5");
		var (document, _, _) = await FetchAsync(url, ct).ConfigureAwait(false);
		var root = document?.Root;
		if (root == null || root.Element("result")?.Attribute("value")?.Value is not (null or "0"))
			return null;

		foreach (var item in root.Descendants("item"))
		{
			if (long.TryParse(item.Attribute("id")?.Value, out long id) && id == itemId
				&& int.TryParse(item.Attribute("type")?.Value, out int category) && category == type
				&& int.TryParse(item.Attribute("count")?.Value, out int count) && count >= 0)
				return count;
		}
		return null;
	}

	public async Task<bool?> HasItemAsync(long itemId, int platform = 0, CancellationToken ct = default)
	{
		string url = HasItemUrl + "?angel_uin=" + Uri.EscapeDataString(_credentials.AngelUin)
			+ "&angel_key=" + Uri.EscapeDataString(_credentials.AngelKey)
			+ "&itemId=" + itemId.ToString(CultureInfo.InvariantCulture)
			+ "&platfrom=" + platform.ToString(CultureInfo.InvariantCulture)
			+ "&cmd=0";
		var (document, _, _) = await FetchAsync(url, ct).ConfigureAwait(false);
		string? flag = document?.Root?.Element("flag")?.Value;
		return flag == null ? null : flag != "0";
	}

	public async Task<SpiritTrainResult> BuyItemsAsync(long itemId, int num, CancellationToken ct = default)
	{
		string nonce = Random.Shared.Next(100000, 999999).ToString(CultureInfo.InvariantCulture);
		string url = BuyItemsUrl + "?angel_uin=" + Uri.EscapeDataString(_credentials.AngelUin)
			+ "&angel_key=" + Uri.EscapeDataString(_credentials.AngelKey)
			+ "&id=" + itemId.ToString(CultureInfo.InvariantCulture)
			+ "&num=" + num.ToString(CultureInfo.InvariantCulture)
			+ "&ran=" + nonce;
		var (document, raw, _) = await FetchAsync(url, ct).ConfigureAwait(false);
		return ReadResult(document, raw);
	}

	static SpiritTrainClient()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Items = new SpiritTrainItem[6]
		{
			new SpiritTrainItem("云朵棉花糖", 67373623L, 0, 0),
			new SpiritTrainItem("彩虹棒棒糖", 67373597L, 0, 0),
			new SpiritTrainItem("火花便当", 67373634L, 0, 1),
			new SpiritTrainItem("金豌豆", 67373667L, 0, 2),
			new SpiritTrainItem("圣水", 67373701L, 1, 2),
			new SpiritTrainItem("海洋之心", 67373731L, 2, 2)
		};
		SensitiveQueryFields = new Regex("(angel_key|skey|unkown)=([^&]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
