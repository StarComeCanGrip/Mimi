using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class BattleReplay
{
	private CombatCatalog? x1tgexlprtX;

	public CombatModel Model { get; }

	public CombatRules Rules { get; }

	public BattleBroadcast Broadcast { get; }

	public bool InBattle { get; private set; }

	public Action<string>? Trace { get; set; }

	public BattleSnapshot? Snapshot { get; private set; }

	private long PhhgeDnLBjV;

	public long SnapshotVersion => PhhgeDnLBjV;

	public Func<long> Clock { get; set; }

	private bool ADGgedxKCVk;

	public CombatCatalog? Catalog
	{
		get
		{
			return x1tgexlprtX;
		}
		set
		{
			x1tgexlprtX = value;
			Model.IsChangeSkill = delegate(uint P_0)
			{
				CombatSkill combatSkill = x1tgexlprtX?.Skill(P_0);
				return combatSkill != null && combatSkill.DamageType == 3;
			};
			Model.IsPowerSkill = delegate(uint P_0)
			{
				CombatSkill combatSkill = x1tgexlprtX?.Skill(P_0);
				return combatSkill != null && combatSkill.PowerValue > 0;
			};
		}
	}

	public BattleReplay()
	{
		this.Model = new CombatModel();
		this.Broadcast = new BattleBroadcast();
		this.Clock = () => Environment.TickCount64;
		this.Rules = new CombatRules(Model);
	}

	public void Feed(uint cmd, byte[] body, bool sent = false)
	{
		if (Gu2geGd4syA(cmd, body, sent))
		{
			long version = ++PhhgeDnLBjV;
			Snapshot = BattleSnapshotBuilder.Capture(Model, Rules, Broadcast, InBattle, version, Clock(), null, ADGgedxKCVk);
			ADGgedxKCVk = false;
		}
	}

	private bool Gu2geGd4syA(uint P_0, byte[] P_1, bool P_2)
	{
		if (!P_2)
		{
			switch (P_0)
			{
			case 720903u:
			{
				if (!InBattle)
				{
					goto default;
				}
				ReplaceSpirit cs = CombatCodec.DecodeReplaceSpirit(P_1);
				CombatRound.Switch(Model, Rules, Broadcast, cs, Catalog, Clock());
				ADGgedxKCVk = true;
				return true;
			}
			case 720904u:
				if (!InBattle)
				{
					goto default;
				}
				if (P_1.Length >= 4)
				{
					if (!CombatRound.Ready(Model, Rules, Broadcast, Catalog, Clock()) && !Rules.Delay.Snapshot.Active)
					{
						return Broadcast.ShowExtras;
					}
					return true;
				}
				return false;
			case 720899u:
			{
				if (P_1.Length < 4)
				{
					return false;
				}
				int num = (P_1[0] << 24) | (P_1[1] << 16) | (P_1[2] << 8) | P_1[3];
				bool result = false;
				if (InBattle)
				{
					try
					{
						CombatCodec.DecodeResLoadedAck(P_1);
						Rules.Delay.ActionAck(Clock());
						result = true;
					}
					catch (CombatDecodeException)
					{
					}
				}
				if (num == 0)
				{
					try
					{
						FightAck fightAck = CombatCodec.DecodeFightAck(P_1);
						bool flag = Model.NoteActionAck(fightAck.ReqType, fightAck.SpiritIndex, fightAck.SkillIndex, fightAck.PpLeft);
						if (flag && InBattle)
						{
							Rules.Morpheus.NoteConfirmedUse(fightAck.SpiritIndex, fightAck.SkillIndex, fightAck.PpLeft);
						}
						if (flag)
						{
							ADGgedxKCVk = true;
						}
						if (flag)
						{
							return true;
						}
						return InBattle;
					}
					catch
					{
					}
					return result;
				}
				return result;
			}
			case 720898u:
				if (!InBattle)
				{
					goto default;
				}
				try
				{
					if (CombatCodec.DecodeResLoadedAck(P_1).Code.Code != 0)
					{
						return false;
					}
				}
				catch (CombatDecodeException)
				{
					return false;
				}
				if (!CombatRound.Ready(Model, Rules, Broadcast, Catalog, Clock()) && !Rules.Delay.Snapshot.Active)
				{
					return Broadcast.ShowExtras;
				}
				return true;
			case 720900u:
				if (InBattle)
				{
					FightResult fightResult = CombatCodec.DecodeFightResult(P_1);
					if (!Rules.WnIgj0KIDWu(fightResult.Round, P_1))
					{
						if (!CombatRound.f3hgBfBRxt0(Model, Rules, Broadcast, fightResult, Catalog, Trace, Clock()))
						{
							return false;
						}
						Rules.GergjEhE5Ni(fightResult.Round, P_1);
						CombatResultInfo combatResInfo = fightResult.CombatResInfo;
						if (combatResInfo != null && combatResInfo.Finished != 0)
						{
							InBattle = false;
						}
						ADGgedxKCVk = true;
						return true;
					}
					return false;
				}
				return false;
			case 720897u:
			{
				StartResponse startResponse = CombatCodec.DecodeStartResponse(P_1);
				if (startResponse.Code.Code == 0)
				{
					CombatRound.Start(Model, Rules, Broadcast, startResponse, Catalog);
					InBattle = true;
					ADGgedxKCVk = true;
					return true;
				}
				return false;
			}
			default:
				return false;
			}
		}
		if (P_0 == 720899 && P_1.Length >= 6 && P_1[0] == 1)
		{
			uint num2 = (uint)((P_1[2] << 24) | (P_1[3] << 16) | (P_1[4] << 8) | P_1[5]);
			Model.NoteSkillSent(num2, P_1[1]);
			if (InBattle)
			{
				Rules.Morpheus.NoteRequestedUse(P_1[1], num2);
			}
			if (InBattle)
			{
				Rules.Satiety.NoteRequestedUse(P_1[1], num2);
			}
			ADGgedxKCVk = true;
			return true;
		}
		return false;
	}

	public static bool IsBattleFrame(uint cmd)
	{
		if (cmd - 720897 > 3 && cmd - 720903 > 1)
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private bool o91ge6b8UBl(uint P_0)
	{
		CombatSkill combatSkill = x1tgexlprtX?.Skill(P_0);
		if (combatSkill != null)
		{
			return combatSkill.DamageType == 3;
		}
		return false;
	}

	[CompilerGenerated]
	private bool fdwgeopwXvP(uint P_0)
	{
		CombatSkill combatSkill = x1tgexlprtX?.Skill(P_0);
		if (combatSkill != null)
		{
			return combatSkill.PowerValue > 0;
		}
		return false;
	}

	static BattleReplay()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
