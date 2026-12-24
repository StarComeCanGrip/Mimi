using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatRuntime
{
	private DateTime VrogDam6vUS;

	public CombatCatalog Catalog { get; }

	public CombatSession Session { get; }

	public AutoBattlePolicy Policy { get; }

	public StartResponse? LastStarted { get; private set; }

	public bool AutoPlay { get; set; }

	public int MinActionIntervalMs { get; set; }

	public CombatRuntime(CombatCatalog catalog, CombatSessionOptions? options = null, AutoBattlePolicy? policy = null)
	{
		VrogDam6vUS = DateTime.MinValue;
		this.Catalog = catalog;
		this.Session = new CombatSession(options);
		this.Policy = policy ?? new AutoBattlePolicy
		{
			Catalog = catalog
		};
		Session.RoundSettled += pM4gDFP0okw;
		Session.Started += delegate(object? _, CombatStartedEvent P_1)
		{
			LastStarted = P_1.Start;
		};
	}

	public bool Feed(byte[] adfFrame)
	{
		return Session.HandleAdf(adfFrame);
	}

	public void Feed(uint cmdId, byte[] body)
	{
		Session.HandleFrame(cmdId, body);
	}

	private void pM4gDFP0okw(object? sender, CombatRoundSettledEvent P_1)
	{
		if (!AutoPlay)
		{
			return;
		}
		CombatResultInfo combatResInfo = P_1.Result.CombatResInfo;
		if (combatResInfo == null)
		{
		}
		else if (combatResInfo.Finished != 0)
		{
			return;
		}
		if (MinActionIntervalMs <= 0 || !((DateTime.UtcNow - VrogDam6vUS).TotalMilliseconds < (double)MinActionIntervalMs))
		{
			CombatAction combatAction = Policy.Decide(Session.Model);
			if ((object)combatAction != null)
			{
				VrogDam6vUS = DateTime.UtcNow;
				Session.SelectAction(combatAction.SkillType, combatAction.SpiritIndex, combatAction.SkillId);
			}
		}
	}

	[CompilerGenerated]
	private void WVPgD70mVyt(object? _, CombatStartedEvent P_1)
	{
		LastStarted = P_1.Start;
	}

	static CombatRuntime()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
