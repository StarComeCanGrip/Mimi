using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class ResistSwapRefreshGate
{
	private readonly ResistSwapRefresh G9gH6sbboBp;

	private uint kl9H6TfFADg;

	private int T1JH6AB2AD0;

	private int sEMH61nPneG;

	private bool XylH6fvJJxt;

	private string i7RH6zEqm5n;

	public bool Enabled
	{
		get
		{
			return G9gH6sbboBp.Enabled;
		}
		set
		{
			G9gH6sbboBp.Enabled = value;
		}
	}

	public bool Protected => G9gH6sbboBp.Protected;

	public int MyActive => T1JH6AB2AD0;

	public int RivalActive => sEMH61nPneG;

	public long LastRefreshMs => G9gH6sbboBp.LastRefreshMs;

	public bool PanelReady => XylH6fvJJxt;

	public string RivalName => i7RH6zEqm5n;

	public bool TakeNotice()
	{
		return G9gH6sbboBp.TakeNotice();
	}

	public int TakeLastHoldMs(long nowMs)
	{
		return G9gH6sbboBp.TakeLastHoldMs(nowMs);
	}

	public void Reset()
	{
		G9gH6sbboBp.Reset();
		kl9H6TfFADg = 0u;
		T1JH6AB2AD0 = -1;
		sEMH61nPneG = -1;
	}

	public bool TryInterceptRound0(in Adf.Frame frame, out string message)
	{
		message = "";
		Adf.Head head = frame.Head;
		if (head.CmdId == 720900)
		{
			try
			{
				FightResult fightResult = CombatCodec.DecodeFightResult(frame.Body);
				if (fightResult.Round == 0)
				{
					CombatResultInfo combatResInfo = fightResult.CombatResInfo;
					if (combatResInfo != null && combatResInfo.Finished == 1)
					{
						message = "检测到对方恶意卡匹配，已为您拦截（本局按开战失败处理）";
						return true;
					}
				}
				return false;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public int Decide(in Adf.Frame frame, long nowMs)
	{
		uint cmdId = frame.Head.CmdId;
		int t1JH6AB2AD = default(int);
		int num2 = default(int);
		bool flag = default(bool);
		bool hadSwitch = default(bool);
		bool predicate = default(bool);
		while (true)
		{
			IL_01cd:
			if (cmdId != 720897)
			{
				if (cmdId != 720900)
				{
					goto IL_01a4;
				}
				if (!G9gH6sbboBp.Protected)
				{
					return 0;
				}
				t1JH6AB2AD = T1JH6AB2AD0;
				goto IL_01dd;
			}
			goto IL_02ba;
			IL_02ba:
			try
			{
				StartResponse startResponse = CombatCodec.DecodeStartResponse(frame.Body);
				if (startResponse.Code.Code != 0)
				{
					return 0;
				}
				G9gH6sbboBp.OnStart(startResponse.CombatType);
				if (!G9gH6sbboBp.Protected)
				{
					T1JH6AB2AD0 = (sEMH61nPneG = -1);
					return 0;
				}
				kl9H6TfFADg = ((startResponse.MyInfo.Id != 0) ? startResponse.MyInfo.Id : frame.Head.Uin);
				T1JH6AB2AD0 = startResponse.MyInfo.CIndex;
				sEMH61nPneG = startResponse.RivalInfo.CIndex;
				i7RH6zEqm5n = startResponse.RivalInfo.NickName ?? "";
				XylH6fvJJxt = startResponse.MyInfo.Spirits.Count >= 6 && startResponse.RivalInfo.Spirits.Count >= 6;
			}
			catch
			{
			}
			goto IL_0184;
			IL_0184:
			return 0;
			IL_0297:
			return 0;
			IL_01dd:
			num2 = sEMH61nPneG;
			goto IL_0415;
			IL_0415:
			flag = false;
			goto IL_0089;
			IL_0089:
			try
			{
				FightResult fightResult = CombatCodec.DecodeFightResult(frame.Body);
				CombatResultInfo combatResInfo = fightResult.CombatResInfo;
				flag = (combatResInfo != null && combatResInfo.Finished != 0) || fightResult.Round == 0;
				foreach (FightBlock block in fightResult.Blocks)
				{
					if (block.Kind != FightBlockKind.Attack)
					{
					}
					else
					{
						if (!(block.Value is AttackResInfo attackResInfo))
						{
							continue;
						}
						if (attackResInfo.OffenseId != kl9H6TfFADg)
						{
							if (attackResInfo.DefenseId != kl9H6TfFADg && attackResInfo.OffenseId != 0)
							{
								sEMH61nPneG = attackResInfo.OffenseIndex;
							}
						}
						else
						{
							T1JH6AB2AD0 = attackResInfo.OffenseIndex;
						}
					}
				}
			}
			catch
			{
			}
			goto IL_01ea;
			IL_01ea:
			if (flag)
			{
				T1JH6AB2AD0 = -1;
				goto IL_019b;
			}
			goto IL_01f3;
			IL_019b:
			XylH6fvJJxt = false;
			goto IL_01f3;
			IL_01f3:
			if (t1JH6AB2AD == T1JH6AB2AD0)
			{
				goto IL_03df;
			}
			hadSwitch = true;
			goto IL_0079;
			IL_01b3:
			predicate = T1JH6AB2AD0 < 6;
			goto IL_03ee;
			IL_0079:
			int num5;
			if (XylH6fvJJxt)
			{
				if (T1JH6AB2AD0 < 0)
				{
					num5 = 24;
					goto IL_0005;
				}
				goto IL_01b3;
			}
			goto IL_0443;
			IL_0443:
			predicate = false;
			goto IL_03ee;
			IL_03ee:
			return G9gH6sbboBp.OnRoundFrame(nowMs, 20 + frame.Body.Length, flag, hadSwitch, predicate);
			IL_0005:
			int num6 = num5;
			while (true)
			{
				switch (num6)
				{
				case 1004:
					break;
				case 10:
					goto end_IL_0007;
				case 16:
					goto IL_0089;
				case 2:
					goto IL_0184;
				case 6:
					goto IL_019b;
				default:
					goto IL_01a4;
				case 15:
					goto IL_01b3;
				case 7:
					goto IL_01cd;
				case 13:
					goto IL_01dd;
				case 0:
					goto IL_01ea;
				case 1:
					goto IL_0205;
				case 3:
					goto IL_0297;
				case 11:
					goto IL_02ba;
				case 5:
					goto IL_03df;
				case 9:
					goto IL_03ee;
				case 12:
					return 0;
				case 14:
					goto IL_0415;
				case 8:
					goto end_IL_01cd;
				case 24:
					goto IL_0443;
				}
				continue;
				end_IL_0007:
				break;
			}
			goto IL_0079;
			IL_0205:
			try
			{
				ReplaceSpirit replaceSpirit = CombatCodec.DecodeReplaceSpirit(frame.Body);
				if (replaceSpirit.Id != 0 && replaceSpirit.Id == kl9H6TfFADg)
				{
					T1JH6AB2AD0 = replaceSpirit.NewIndex;
				}
				else if (replaceSpirit.Id != 0)
				{
					sEMH61nPneG = replaceSpirit.NewIndex;
				}
				G9gH6sbboBp.OnSwapNotify(nowMs);
			}
			catch
			{
			}
			break;
			IL_03df:
			hadSwitch = num2 != sEMH61nPneG;
			goto IL_0079;
			IL_01a4:
			if (cmdId == 720903)
			{
				if (!G9gH6sbboBp.Protected)
				{
					goto IL_0297;
				}
				goto IL_0205;
			}
			num5 = 12;
			goto IL_0005;
			end_IL_01cd:
			break;
		}
		return 0;
	}

	public ResistSwapRefreshGate()
	{
		G9gH6sbboBp = new ResistSwapRefresh();
		T1JH6AB2AD0 = -1;
		sEMH61nPneG = -1;
		i7RH6zEqm5n = "";
	}

	static ResistSwapRefreshGate()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
