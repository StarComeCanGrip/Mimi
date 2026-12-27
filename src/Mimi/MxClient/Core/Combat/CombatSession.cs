using System;
using System.Collections.Generic;

namespace MxClient.Core.Combat;

public sealed class CombatSession
{
	public const byte SkillTypeSkill = 1;
	public const byte SkillTypeChangeSpirit = 2;
	public const byte SkillTypeUseItem = 3;
	public const byte SkillTypeEscape = 4;

	private readonly Queue<Action> notifications = new();
	private bool dispatching;

	public CombatSessionOptions Options { get; }
	public CombatState State { get; private set; }
	public CombatModel Model { get; } = new();
	public Action<uint, byte[]>? Sender { get; set; }
	public List<(uint CmdId, byte[] Body)> Sent { get; } = new();

	public event EventHandler<CombatStartedEvent>? Started;
	public event EventHandler<CombatResourceLoadedEvent>? ResourceLoaded;
	public event EventHandler<CombatActionSelectedEvent>? ActionSelected;
	public event EventHandler<CombatRoundSettledEvent>? RoundSettled;
	public event EventHandler<CombatSpiritSummonedEvent>? SpiritSummoned;
	public event EventHandler<CombatAllMovieEndedEvent>? AllMovieEnded;
	public event EventHandler<ReplaceSkillAck>? SkillChanged;
	public event EventHandler<SpiritUpgrade>? SpiritUpgraded;
	public event EventHandler<CombatDecodeException>? DecodeFailed;

	public CombatSession(CombatSessionOptions? options = null)
	{
		Options = options ?? new CombatSessionOptions();
	}

	public void RequestStart(byte combatType, uint rivalId, uint catchTime = 0u, bool sendResLoadImmediately = false)
	{
		State = CombatState.WaitingStart;
		Send(720897, CombatCodec.EncodeReqStart(combatType, rivalId, catchTime));
		if (sendResLoadImmediately) SendResLoad(ok: true);
	}

	public void SendResLoad(bool ok)
	{
		State = CombatState.WaitingOther;
		Send(720898, CombatCodec.EncodeResLoad(ok));
	}

	public void SelectAction(byte skillType, byte spiritIndex, uint skillId)
	{
		State = CombatState.WaitingResult;
		Send(720899, CombatCodec.EncodeReqFight(skillType, spiritIndex, skillId));
	}

	public void SendMovieEnd(uint flag = 0u) => Send(720902, CombatCodec.EncodeMovieEnd(flag));

	public void SendReplaceSkill(byte spiritIndex, short oldSkill, short newSkill, uint version) =>
		Send(720901, CombatCodec.EncodeReqCSkill(spiritIndex, oldSkill, newSkill, version));

	public void SendSwapSpirits(byte from, byte to) => Send(720908, CombatCodec.EncodeSwapSpirits(from, to));

	public void SendUseItem(uint speciesId, byte petIndex, uint itemId) =>
		Send(720911, CombatCodec.EncodeSpiritUseItem(speciesId, petIndex, itemId));

	private void Send(uint command, byte[] body)
	{
		Sent.Add((command, body));
		Sender?.Invoke(command, body);
	}

	public bool HandleAdf(byte[] frame)
	{
		if (Adf.TryRead(frame, out var message) <= 0) return false;
		HandleFrame(message.Head.CmdId, message.Body);
		return true;
	}

	public void HandleFrame(uint cmdId, byte[] body)
	{
		try
		{
			switch (cmdId)
			{
				case 720897:
					StartBattle(CombatCodec.DecodeStartResponse(body));
					break;
				case 720898:
					ResourcesLoaded(CombatCodec.DecodeResLoadedAck(body));
					break;
				case 720899:
					ConfirmAction(CombatCodec.DecodeFightAck(body));
					break;
				case 720900:
					SettleRound(CombatCodec.DecodeFightResult(body));
					break;
				case 720901:
					var change = CombatCodec.DecodeReplaceSkill(body);
					Notify(() => SkillChanged?.Invoke(this, change));
					break;
				case 720903:
					ReplaceActive(CombatCodec.DecodeReplaceSpirit(body));
					break;
				case 720904:
					uint flag = body.Length >= 4 ? new CombatReader(body).U32() : 0;
					if (State == CombatState.PlayResult) State = CombatState.PlayResultEnd;
					NotifyMovieEnd(cmdId, flag);
					break;
				case 720927:
					var upgrade = CombatCodec.DecodeSpiritUpgrade(body);
					Notify(() => SpiritUpgraded?.Invoke(this, upgrade));
					break;
			}
		}
		catch (CombatDecodeException error)
		{
			Notify(() => DecodeFailed?.Invoke(this, error));
		}
	}

	private void StartBattle(StartResponse start)
	{
		if (start.IsEmptySuccess) return;
		if (start.Code.Code != 0)
		{
			State = CombatState.WaitingCall;
			return;
		}
		Model.ApplyStart(start);
		State = CombatState.WaitingLoad;
		Notify(() => Started?.Invoke(this, new CombatStartedEvent { CmdId = 720897, Start = start }));
		if (Options.AutoResLoad) SendResLoad(ok: true);
	}

	private void ResourcesLoaded(ResLoadedAck ack)
	{
		Notify(() => ResourceLoaded?.Invoke(this, new CombatResourceLoadedEvent { CmdId = 720898, Ack = ack }));
		State = ack.Code.Code < 0 ? CombatState.WaitingCall :
			Options.NoAnimation ? CombatState.WaitingFight : CombatState.SpiritOut;
	}

	private void ConfirmAction(FightAck ack)
	{
		Notify(() => ActionSelected?.Invoke(this, new CombatActionSelectedEvent { CmdId = 720899, Ack = ack }));
		State = ack.Code.Code == 0 ? CombatState.WaitingResult : CombatState.WaitingFight;
	}

	private void SettleRound(FightResult result)
	{
		Model.ApplyRound(result);
		State = CombatState.PlayResult;
		Notify(() => RoundSettled?.Invoke(this, new CombatRoundSettledEvent { CmdId = 720900, Result = result, Model = Model }));
		if (result.CombatResInfo is { Finished: not 0 })
		{
			State = CombatState.PlayResultEnd;
			if (Options.NoAnimation) State = CombatState.WaitingCall;
			return;
		}
		if (Options.AutoMovieEnd) SendMovieEnd();
		State = CombatState.WaitingFight;
		if (Options.AutoSkipAnimation) NotifyMovieEnd(720900, result.Round);
	}

	private void ReplaceActive(ReplaceSpirit swap)
	{
		Model.ApplyReplaceSpirit(swap);
		State = Model.IsMine(swap.Id) ? CombatState.PlayMyChangeSpirit : CombatState.PlayOtherChangeSpirit;
		Notify(() => SpiritSummoned?.Invoke(this, new CombatSpiritSummonedEvent { CmdId = 720903, Spirit = swap }));
		if (Options.NoAnimation) State = CombatState.WaitingFight;
	}

	private void NotifyMovieEnd(uint command, uint flag) =>
		Notify(() => AllMovieEnded?.Invoke(this, new CombatAllMovieEndedEvent { CmdId = command, Flag = flag }));

	private void Notify(Action notification)
	{
		notifications.Enqueue(notification);
		if (dispatching) return;
		dispatching = true;
		try
		{
			while (notifications.TryDequeue(out var next)) next();
		}
		finally
		{
			dispatching = false;
		}
	}
}
