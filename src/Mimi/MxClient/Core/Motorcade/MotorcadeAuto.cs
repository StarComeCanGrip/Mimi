using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Motorcade;

public sealed class MotorcadeAuto
{
	public delegate bool InjectHandler(uint cmdId, byte[] body, uint serial);

	public delegate void LogHandler(int color, string text);

	public sealed class Options
	{
		public MotorcadeMode Mode;

		public uint KeyValue;

		public DateTime Deadline;

		public HashSet<uint> AllMembers;

		public HashSet<uint> MoleMembers;

		public int MaxMatchTry;

		public int MatchRetryDelayMs;

		public int ResponseTimeoutMs;

		public int ActionIntervalMs;

		public int MaxRounds;

		public bool EscapeStrangers;

		public ushort[] Skills;

		public Func<RankSnapshot>? CaptureRank;

		public Action<SettleResult>? OnSettled;

		public int VerifyDelayMs;

		public int VerifyTimeoutMs;

		public Options()
		{
			Mode = MotorcadeMode.Ladder;
			Deadline = DateTime.MinValue;
			AllMembers = new HashSet<uint>();
			MoleMembers = new HashSet<uint>();
			MaxMatchTry = 20;
			MatchRetryDelayMs = 50;
			ResponseTimeoutMs = 3000;
			ActionIntervalMs = 2500;
			MaxRounds = 60;
			EscapeStrangers = true;
			Skills = new ushort[1] { 1639 };
			VerifyDelayMs = 3000;
			VerifyTimeoutMs = 30000;
		}

		static Options()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public readonly struct OpenWarInfo(byte type, uint selfUin, string selfName, uint oppUin, string oppName)
	{
		public readonly byte Type = type;

		public readonly uint SelfUin = selfUin;

		public readonly string SelfName = selfName;

		public readonly uint OppUin = oppUin;

		public readonly string OppName = oppName;

		static OpenWarInfo()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint CmdMatch = 722201u;

	public const uint CmdQuery = 720897u;

	public const uint CmdAction = 720899u;

	public const uint CmdSettle = 720900u;

	public const uint CmdMvEnd = 720902u;

	public const uint CmdCancel = 722199u;

	private readonly Options ODtg6AFPfNU;

	private readonly ModeSpec cnug61Y8B3s;

	private readonly InjectHandler nx8g6faPXBM;

	private readonly LogHandler vwGg6zPjr5R;

	private uint hqVgobEN0WR;

	private long ab4goyJJWTU;

	private long NtqgogdR26l;

	private int ubugoHw74C5;

	private byte[]? cmTgo05nx0u;

	public MotorcadePhase Phase { get; private set; }

	public uint OpponentUin { get; private set; }

	public string OpponentName { get; private set; }

	public uint SelfUin { get; private set; }

	public string SelfName { get; private set; }

	public int MatchTry => ubugoHw74C5;

	public string LastError { get; private set; }

	private bool QfmgooaNuRv;

	private static readonly byte[] Na8goMg2iTk;

	private long xKNgoSatoxb;

	private long sqYgoxodH2L;

	private int jQvgoc5eg7D;

	private int pL5gorwYMfx;

	private int b5Igo56wMhm;

	private RankSnapshot? wn4goLdiRe2;

	private long IjHgo8iPGOH;

	private readonly SettleResult nAugoOhlVD4;

	public const uint CmdSwap = 720908u;

	public string PhaseText => Phase switch
	{
		MotorcadePhase.Opening => "等待开战数据", 
		MotorcadePhase.Verifying => "等待战绩", 
		MotorcadePhase.Aborted => "已放弃", 
		MotorcadePhase.Idle => "未启动", 
		MotorcadePhase.Rushing => "抢跑中", 
		MotorcadePhase.Fighting => "战斗中", 
		MotorcadePhase.Matching => "匹配中", 
		MotorcadePhase.Waiting => "等待开打时间", 
		MotorcadePhase.Settled => "已结束", 
		_ => "未知", 
	};

	public SettleResult LastSettle => nAugoOhlVD4;

	public MotorcadeAuto(Options options, InjectHandler inject, LogHandler? log = null)
	{
		this.OpponentName = "";
		this.SelfName = "";
		this.LastError = "";
		pL5gorwYMfx = -1;
		nAugoOhlVD4 = new SettleResult();
		ODtg6AFPfNU = options ?? throw new ArgumentNullException("options");
		cnug61Y8B3s = ModeSpec.For(ODtg6AFPfNU.Mode);
		if (inject == null)
		{
			throw new ArgumentNullException("inject");
		}
		nx8g6faPXBM = inject;
		vwGg6zPjr5R = log ?? ((LogHandler)delegate
		{
		});
	}

	public void Start(long nowMs)
	{
		Phase = ((ODtg6AFPfNU.Deadline == DateTime.MinValue || DateTime.Now >= ODtg6AFPfNU.Deadline) ? MotorcadePhase.Waiting : MotorcadePhase.Waiting);
		ab4goyJJWTU = nowMs;
		ubugoHw74C5 = 0;
		LastError = "";
		VqOg6XEfgeD(0, "车队任务启动，目标时刻 " + ODtg6AFPfNU.Deadline.ToString("HH:mm:ss"));
	}

	public void Stop(string reason)
	{
		MotorcadePhase phase = Phase;
		if ((phase != MotorcadePhase.Idle && phase != MotorcadePhase.Aborted) || 1 == 0)
		{
			Phase = MotorcadePhase.Aborted;
			LastError = reason;
			VqOg6XEfgeD(255, "车队任务终止：" + reason);
		}
	}

	public void Tick(long nowMs)
	{
		switch (Phase)
		{
		case MotorcadePhase.Fighting:
			if (nowMs - sqYgoxodH2L >= ODtg6AFPfNU.ActionIntervalMs)
			{
				tiCg6U57Wge(nowMs);
			}
			break;
		case MotorcadePhase.Matching:
			if (nowMs - NtqgogdR26l > ODtg6AFPfNU.ResponseTimeoutMs)
			{
				v7sg6W9IIWW(nowMs, "匹配回执超时");
			}
			else if (nowMs - NtqgogdR26l >= ODtg6AFPfNU.MatchRetryDelayMs && QfmgooaNuRv)
			{
				QfmgooaNuRv = false;
				VHYg6IajeI4(nowMs);
			}
			break;
		case MotorcadePhase.Verifying:
			if (nowMs - IjHgo8iPGOH >= ODtg6AFPfNU.VerifyDelayMs)
			{
				TbFg6wYxAWJ(nowMs);
			}
			break;
		case MotorcadePhase.Waiting:
			if (DateTime.Now >= ODtg6AFPfNU.Deadline)
			{
				Erug6lC3ViK(nowMs);
			}
			break;
		case MotorcadePhase.Opening:
			if (nowMs - NtqgogdR26l > ODtg6AFPfNU.ResponseTimeoutMs)
			{
				Stop("开战数据超时");
			}
			break;
		case MotorcadePhase.Rushing:
			break;
		}
	}

	private void Erug6lC3ViK(long P_0)
	{
		Phase = MotorcadePhase.Matching;
		ab4goyJJWTU = P_0;
		ubugoHw74C5 = 0;
		cmTgo05nx0u = BuildMatchBody(ODtg6AFPfNU.KeyValue, cnug61Y8B3s.Tail);
		VHYg6IajeI4(P_0);
	}

	private void VHYg6IajeI4(long P_0)
	{
		ubugoHw74C5++;
		NtqgogdR26l = P_0;
		if (!nx8g6faPXBM(cnug61Y8B3s.Match, cmTgo05nx0u, aeOg6hRLV6U()))
		{
			Stop("匹配包发送失败");
		}
		else
		{
			VqOg6XEfgeD(0, "发起匹配 第" + ubugoHw74C5 + "次");
		}
	}

	private bool v7sg6W9IIWW(long P_0, string P_1)
	{
		if (ubugoHw74C5 < ODtg6AFPfNU.MaxMatchTry)
		{
			VqOg6XEfgeD(255, P_1 + "，原包重发");
			VHYg6IajeI4(P_0);
			return true;
		}
		Stop("匹配重试已达上限：" + P_1);
		return false;
	}

	public void OnFrame(uint cmd, byte[] body, long nowMs)
	{
		if (cmd == cnug61Y8B3s.Match)
		{
			HSqg6q9c02o(body, nowMs);
		}
		else if (cmd != cnug61Y8B3s.Query)
		{
			switch (cmd)
			{
			case 720899u:
				GsIg6mYdMIV(body, nowMs);
				break;
			case 720900u:
				RpEg6tmsqPZ(body, nowMs);
				break;
			}
		}
		else
		{
			CvZg6B4TakY(body, nowMs);
		}
	}

	private void HSqg6q9c02o(byte[] P_0, long P_1)
	{
		if (Phase == MotorcadePhase.Matching)
		{
			var (num, text) = ParseResult(P_0);
			if (num == 0L)
			{
				VqOg6XEfgeD(33023, "匹配成功 第" + ubugoHw74C5 + "次");
				LA4g6vXuGpA(P_1);
			}
			else
			{
				VqOg6XEfgeD(255, "匹配失败 code=" + num + " " + text);
				QfmgooaNuRv = true;
			}
		}
	}

	private void LA4g6vXuGpA(long P_0)
	{
		Phase = MotorcadePhase.Opening;
		ab4goyJJWTU = P_0;
		NtqgogdR26l = P_0;
		byte[] body = new byte[9] { 17, 0, 0, 0, 0, 0, 0, 0, 0 };
		if (nx8g6faPXBM(cnug61Y8B3s.Query, body, aeOg6hRLV6U()))
		{
			VqOg6XEfgeD(0, "请求开战数据");
		}
		else
		{
			Stop("开战查询发送失败");
		}
	}

	private void CvZg6B4TakY(byte[] P_0, long P_1)
	{
		if (Phase != MotorcadePhase.Opening)
		{
			return;
		}
		OpenWarInfo? openWarInfo = ParseOpenWar(P_0);
		if (!openWarInfo.HasValue)
		{
			Stop("开战包结构不符，长度 " + P_0.Length);
			return;
		}
		wn4goLdiRe2 = ODtg6AFPfNU.CaptureRank?.Invoke();
		SelfUin = openWarInfo.Value.SelfUin;
		SelfName = openWarInfo.Value.SelfName;
		OpponentUin = openWarInfo.Value.OppUin;
		OpponentName = openWarInfo.Value.OppName;
		VqOg6XEfgeD(33023, "开战 对手 " + OpponentName + "(" + OpponentUin + ")");
		string text = heug6j6lvqO(OpponentUin);
		if ((text == "passerby" || text == "mole") ? true : false)
		{
			string text2 = ((text == "mole") ? "内鬼" : "路人");
			if (ODtg6AFPfNU.EscapeStrangers && nx8g6faPXBM(720899u, Na8goMg2iTk, aeOg6hRLV6U()))
			{
				nx8g6faPXBM(720902u, CombatCodec.EncodeMovieEnd(), aeOg6hRLV6U());
				VqOg6XEfgeD(33023, "判定：" + text2 + " → 已发逃跑，本局结束（-11）");
			}
			vM3g6ZsBwHP("判定：" + text2 + "，放弃本轮");
		}
		else
		{
			tiCg6U57Wge(P_1);
		}
	}

	private string heug6j6lvqO(uint P_0)
	{
		if (ODtg6AFPfNU.MoleMembers.Contains(P_0))
		{
			return "mole";
		}
		if (ODtg6AFPfNU.AllMembers.Count == 0)
		{
			return "fight";
		}
		if (ODtg6AFPfNU.AllMembers.Contains(P_0))
		{
			return "fight";
		}
		if (P_0 == SelfUin)
		{
			return "fight";
		}
		return "passerby";
	}

	private void vM3g6ZsBwHP(string P_0)
	{
		VqOg6XEfgeD(255, P_0);
		Phase = MotorcadePhase.Aborted;
		LastError = P_0;
	}

	private void tiCg6U57Wge(long P_0)
	{
		Phase = MotorcadePhase.Rushing;
		xKNgoSatoxb = P_0;
		sqYgoxodH2L = P_0;
		ushort num = (ushort)((ODtg6AFPfNU.Skills.Length != 0) ? ODtg6AFPfNU.Skills[b5Igo56wMhm % ODtg6AFPfNU.Skills.Length] : 1639);
		byte[] body = new byte[6]
		{
			1,
			1,
			0,
			0,
			(byte)(num >> 8),
			(byte)(num & 0xFF)
		};
		if (!nx8g6faPXBM(720899u, body, aeOg6hRLV6U()))
		{
			Stop("出招包发送失败");
		}
		else
		{
			VqOg6XEfgeD(0, "出招");
		}
	}

	private void GsIg6mYdMIV(byte[] P_0, long P_1)
	{
		if (Phase == MotorcadePhase.Rushing || Phase == MotorcadePhase.Fighting)
		{
			if (Phase == MotorcadePhase.Rushing)
			{
				VqOg6XEfgeD(33023, "打印成功。回执 " + (P_1 - xKNgoSatoxb) + "ms");
			}
			jQvgoc5eg7D++;
			pL5gorwYMfx = ParsePp(P_0);
			sqYgoxodH2L = P_1;
			Phase = MotorcadePhase.Fighting;
			VqOg6XEfgeD(0, "回合 " + jQvgoc5eg7D + " 回执 PP=" + pL5gorwYMfx);
			if (jQvgoc5eg7D >= ODtg6AFPfNU.MaxRounds)
			{
				vM3g6ZsBwHP("回合已达上限");
			}
			else if (pL5gorwYMfx == 0)
			{
				b5Igo56wMhm++;
			}
		}
	}

	private void RpEg6tmsqPZ(byte[] P_0, long P_1)
	{
		if ((uint)(Phase - 4) > 1u)
		{
			return;
		}
		int num = 0;
		try
		{
			num = CombatCodec.DecodeFightResult(P_0).CombatResInfo?.Finished ?? 0;
		}
		catch
		{
		}
		if (nx8g6faPXBM(720902u, CombatCodec.EncodeMovieEnd(), aeOg6hRLV6U()))
		{
			if (num != 0)
			{
				Phase = MotorcadePhase.Verifying;
				IjHgo8iPGOH = P_1;
				VqOg6XEfgeD(33023, "对局结束 finished=" + num + "，等待战绩刷新 " + P_0.Length + " 字节");
			}
			else
			{
				tiCg6U57Wge(P_1);
			}
		}
		else
		{
			Stop("动画结束帧发送失败");
		}
	}

	public static int ParsePp(byte[] body)
	{
		if (body != null && body.Length >= 3)
		{
			return body[^2];
		}
		return -1;
	}

	private void TbFg6wYxAWJ(long P_0)
	{
		if (ODtg6AFPfNU.CaptureRank != null)
		{
			RankSnapshot rankSnapshot = ODtg6AFPfNU.CaptureRank();
			RankSnapshot? rankSnapshot2 = wn4goLdiRe2;
			if (rankSnapshot2.HasValue)
			{
				RankSnapshot valueOrDefault = rankSnapshot2.GetValueOrDefault();
				if (rankSnapshot.IsValid && valueOrDefault.IsValid)
				{
					int num = rankSnapshot.Level - valueOrDefault.Level;
					int num2 = rankSnapshot.Star - valueOrDefault.Star;
					if (num != 0 || num2 != 0)
					{
						IVrg6CAuUow(num, num2, (num2 > 0 || num > 0) ? "胜" : "负");
						return;
					}
				}
			}
			if (P_0 - IjHgo8iPGOH > ODtg6AFPfNU.VerifyTimeoutMs)
			{
				IVrg6CAuUow(0, 0, "未确认");
			}
		}
		else
		{
			IVrg6CAuUow(0, 0, "未确认");
		}
	}

	private void IVrg6CAuUow(int P_0, int P_1, string P_2)
	{
		Phase = MotorcadePhase.Settled;
		nAugoOhlVD4.Decided = P_2 != "未确认";
		nAugoOhlVD4.DeltaLevel = P_0;
		nAugoOhlVD4.DeltaStar = P_1;
		nAugoOhlVD4.Verdict = P_2;
		VqOg6XEfgeD(33023, "战绩 " + P_2 + " 星数 " + ((P_1 >= 0) ? "+" : "") + P_1);
		ODtg6AFPfNU.OnSettled?.Invoke(nAugoOhlVD4);
	}

	public bool SwapSpirit(byte from, byte to)
	{
		MotorcadePhase phase = Phase;
		if ((uint)(phase - 4) <= 1u)
		{
			if (from <= 5 && to <= 5 && from != to)
			{
				bool flag = nx8g6faPXBM(720908u, new byte[2] { from, to }, aeOg6hRLV6U());
				VqOg6XEfgeD(flag ? 33023 : 255, (flag ? "换宠 " : "换宠失败 ") + from + " → " + to);
				return flag;
			}
			return false;
		}
		return false;
	}

	private uint aeOg6hRLV6U()
	{
		return ++hqVgobEN0WR;
	}

	private void VqOg6XEfgeD(int P_0, string P_1)
	{
		vwGg6zPjr5R(P_0, P_1);
	}

	public static byte[] BuildMatchBody(uint key)
	{
		return BuildMatchBody(key, new byte[2] { 16, 0 });
	}

	public static byte[] BuildMatchBody(uint key, byte[] tail)
	{
		List<byte> list = new List<byte>();
		uint num = key;
		byte b;
		while (true)
		{
			b = (byte)(num & 0x7F);
			num >>= 7;
			if (num == 0)
			{
				break;
			}
			list.Add((byte)(b | 0x80));
		}
		list.Add(b);
		if (tail == null)
		{
			tail = Array.Empty<byte>();
		}
		byte[] array = new byte[1 + list.Count + tail.Length];
		array[0] = 8;
		for (int i = 0; i < list.Count; i++)
		{
			array[1 + i] = list[i];
		}
		for (int j = 0; j < tail.Length; j++)
		{
			array[1 + list.Count + j] = tail[j];
		}
		return array;
	}

	private static long LC3g6ROFqfp(byte[] P_0, ref int P_1)
	{
		long num = 0L;
		int num2 = 0;
		while (P_1 < P_0.Length)
		{
			byte b = P_0[P_1++];
			num |= (long)(b & 0x7F) << num2;
			if ((b & 0x80) == 0)
			{
				return num;
			}
			num2 += 7;
			if (num2 > 63)
			{
				break;
			}
		}
		return num;
	}

	public static (long code, string message) ParseResult(byte[] body)
	{
		int P_ = 0;
		long item = 0L;
		string item2 = "";
		while (P_ < body.Length)
		{
			long num = LC3g6ROFqfp(body, ref P_);
			int num2 = (int)(num >> 3);
			switch ((int)(num & 7))
			{
			case 5:
				P_ += 4;
				continue;
			case 1:
				P_ += 8;
				continue;
			case 2:
			{
				int num3 = (int)LC3g6ROFqfp(body, ref P_);
				if (P_ + num3 > body.Length)
				{
					break;
				}
				if (num2 == 1)
				{
					int P_2 = P_;
					int num4 = P_ + num3;
					while (P_2 < num4)
					{
						long num5 = LC3g6ROFqfp(body, ref P_2);
						int num6 = (int)(num5 >> 3);
						switch ((int)(num5 & 7))
						{
						case 2:
						{
							int num8 = (int)LC3g6ROFqfp(body, ref P_2);
							if (num6 == 2 && P_2 + num8 <= body.Length)
							{
								item2 = q5eg6NddgGH(body, P_2, num8);
							}
							P_2 += num8;
							continue;
						}
						case 0:
						{
							long num7 = LC3g6ROFqfp(body, ref P_2);
							if (num6 == 1)
							{
								item = num7;
							}
							continue;
						}
						}
						break;
					}
				}
				P_ += num3;
				continue;
			}
			case 0:
				LC3g6ROFqfp(body, ref P_);
				continue;
			}
			break;
		}
		return (code: item, message: item2);
	}

	public static OpenWarInfo? ParseOpenWar(byte[] body)
	{
		if (body != null && body.Length >= 40)
		{
			try
			{
				StartResponse startResponse = CombatCodec.DecodeStartResponse(body);
				bool flag = startResponse.Code.Code != 0;
				if (!flag)
				{
					byte combatType = startResponse.CombatType;
					bool flag2 = ((combatType == 17 || combatType == 21) ? true : false);
					flag = !flag2;
				}
				if (!flag)
				{
					if (startResponse.MyInfo != null && startResponse.RivalInfo != null)
					{
						return new OpenWarInfo(startResponse.CombatType, startResponse.MyInfo.Id, startResponse.MyInfo.NickName, startResponse.RivalInfo.Id, startResponse.RivalInfo.NickName);
					}
					return null;
				}
				return null;
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private static uint TJug6QGQTug(byte[] P_0, int P_1)
	{
		return (uint)((P_0[P_1] << 24) | (P_0[P_1 + 1] << 16) | (P_0[P_1 + 2] << 8) | P_0[P_1 + 3]);
	}

	private static string q5eg6NddgGH(byte[] P_0, int P_1, int P_2)
	{
		if (P_2 <= 0 || P_1 + P_2 > P_0.Length)
		{
			return "";
		}
		try
		{
			return Encoding.GetEncoding(936).GetString(P_0, P_1, P_2);
		}
		catch
		{
			return Encoding.ASCII.GetString(P_0, P_1, P_2);
		}
	}

	static MotorcadeAuto()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Na8goMg2iTk = new byte[6] { 4, 4, 0, 0, 0, 0 };
	}
}
