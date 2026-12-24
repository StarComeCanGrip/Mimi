using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class CombatSession
{
	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public CombatSession FQyExUn5BGj;

		public CombatDecodeException SZMExm95DCN;

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope60_0
	{
		public CombatSession twhExw1HMWZ;

		public StartResponse k1LExCeZCUX;

		static CallbackScope60_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope61_0
	{
		public CombatSession bnuExXJabY3;

		public ResLoadedAck BPtExRSbbt7;

		static CallbackScope61_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope62_0
	{
		public CombatSession YZgExN7FLiu;

		public FightAck ri1Ex2kR3UR;

		static CallbackScope62_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope63_0
	{
		public CombatSession xHrExpQfHCt;

		public FightResult zWYExspwCir;

		static CallbackScope63_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public CombatSession caiExAE6FjV;

		public ReplaceSpirit B9wEx1o0pch;

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope65_0
	{
		public CombatSession BNdExzXLt6G;

		public uint cvFEcbrUM9d;

		static CallbackScope65_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope66_0
	{
		public CombatSession u5rEcgma9Od;

		public ReplaceSkillAck oKHEcHhPKZZ;

		static CallbackScope66_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope67_0
	{
		public CombatSession BF4EcETbI11;

		public SpiritUpgrade yt8Ecue6unB;

		static CallbackScope67_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const byte SkillTypeSkill = 1;

	public const byte SkillTypeChangeSpirit = 2;

	public const byte SkillTypeUseItem = 3;

	public const byte SkillTypeEscape = 4;

	private readonly Queue<Action> fbngZfxWWUx;

	private bool pZwgZzkEGpx;

	public CombatSessionOptions Options { get; }

	public CombatState State { get; private set; }

	public CombatModel Model { get; }

	public Action<uint, byte[]>? Sender { get; set; }

	[CompilerGenerated]
	private readonly List<(uint, byte[])> vFagU0gg3g7;

	[CompilerGenerated]
	private EventHandler<CombatStartedEvent>? ilhgUE9B7wf;

	[CompilerGenerated]
	private EventHandler<CombatResourceLoadedEvent>? ExQgUut1kee;

	[CompilerGenerated]
	private EventHandler<CombatActionSelectedEvent>? fvfgUKAV4Oh;

	[CompilerGenerated]
	private EventHandler<CombatRoundSettledEvent>? ok5gUPI0aQl;

	[CompilerGenerated]
	private EventHandler<CombatSpiritSummonedEvent>? CaFgUGV71L0;

	[CompilerGenerated]
	private EventHandler<CombatAllMovieEndedEvent>? tJwgU60knRU;

	[CompilerGenerated]
	private EventHandler<ReplaceSkillAck>? CStgUo3itGg;

	[CompilerGenerated]
	private EventHandler<SpiritUpgrade>? rwLgUMdy3h5;

	[CompilerGenerated]
	private EventHandler<CombatDecodeException>? NKwgUScbr96;

	public List<(uint CmdId, byte[] Body)> Sent
	{
		[CompilerGenerated]
		get
		{
			return vFagU0gg3g7;
		}
	}

	public event EventHandler<CombatStartedEvent>? Started
	{
		[CompilerGenerated]
		add
		{
			EventHandler<CombatStartedEvent> eventHandler = ilhgUE9B7wf;
			EventHandler<CombatStartedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatStartedEvent> value2 = (EventHandler<CombatStartedEvent>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ilhgUE9B7wf, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<CombatStartedEvent> eventHandler = ilhgUE9B7wf;
			EventHandler<CombatStartedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatStartedEvent> value2 = (EventHandler<CombatStartedEvent>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ilhgUE9B7wf, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CombatResourceLoadedEvent>? ResourceLoaded
	{
		[CompilerGenerated]
		add
		{
			EventHandler<CombatResourceLoadedEvent> eventHandler = ExQgUut1kee;
			EventHandler<CombatResourceLoadedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatResourceLoadedEvent> value2 = (EventHandler<CombatResourceLoadedEvent>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ExQgUut1kee, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<CombatResourceLoadedEvent> eventHandler = ExQgUut1kee;
			EventHandler<CombatResourceLoadedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatResourceLoadedEvent> value2 = (EventHandler<CombatResourceLoadedEvent>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ExQgUut1kee, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CombatActionSelectedEvent>? ActionSelected
	{
		[CompilerGenerated]
		add
		{
			EventHandler<CombatActionSelectedEvent> eventHandler = fvfgUKAV4Oh;
			EventHandler<CombatActionSelectedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatActionSelectedEvent> value2 = (EventHandler<CombatActionSelectedEvent>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref fvfgUKAV4Oh, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<CombatActionSelectedEvent> eventHandler = fvfgUKAV4Oh;
			EventHandler<CombatActionSelectedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatActionSelectedEvent> value2 = (EventHandler<CombatActionSelectedEvent>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref fvfgUKAV4Oh, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CombatRoundSettledEvent>? RoundSettled
	{
		[CompilerGenerated]
		add
		{
			EventHandler<CombatRoundSettledEvent> eventHandler = ok5gUPI0aQl;
			EventHandler<CombatRoundSettledEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatRoundSettledEvent> value2 = (EventHandler<CombatRoundSettledEvent>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ok5gUPI0aQl, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<CombatRoundSettledEvent> eventHandler = ok5gUPI0aQl;
			EventHandler<CombatRoundSettledEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatRoundSettledEvent> value2 = (EventHandler<CombatRoundSettledEvent>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ok5gUPI0aQl, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CombatSpiritSummonedEvent>? SpiritSummoned
	{
		[CompilerGenerated]
		add
		{
			EventHandler<CombatSpiritSummonedEvent> eventHandler = CaFgUGV71L0;
			EventHandler<CombatSpiritSummonedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatSpiritSummonedEvent> value2 = (EventHandler<CombatSpiritSummonedEvent>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref CaFgUGV71L0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<CombatSpiritSummonedEvent> eventHandler = CaFgUGV71L0;
			EventHandler<CombatSpiritSummonedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatSpiritSummonedEvent> value2 = (EventHandler<CombatSpiritSummonedEvent>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref CaFgUGV71L0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CombatAllMovieEndedEvent>? AllMovieEnded
	{
		[CompilerGenerated]
		add
		{
			EventHandler<CombatAllMovieEndedEvent> eventHandler = tJwgU60knRU;
			EventHandler<CombatAllMovieEndedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatAllMovieEndedEvent> value2 = (EventHandler<CombatAllMovieEndedEvent>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref tJwgU60knRU, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<CombatAllMovieEndedEvent> eventHandler = tJwgU60knRU;
			EventHandler<CombatAllMovieEndedEvent> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatAllMovieEndedEvent> value2 = (EventHandler<CombatAllMovieEndedEvent>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref tJwgU60knRU, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<ReplaceSkillAck>? SkillChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler<ReplaceSkillAck> eventHandler = CStgUo3itGg;
			EventHandler<ReplaceSkillAck> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ReplaceSkillAck> value2 = (EventHandler<ReplaceSkillAck>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref CStgUo3itGg, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<ReplaceSkillAck> eventHandler = CStgUo3itGg;
			EventHandler<ReplaceSkillAck> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ReplaceSkillAck> value2 = (EventHandler<ReplaceSkillAck>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref CStgUo3itGg, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<SpiritUpgrade>? SpiritUpgraded
	{
		[CompilerGenerated]
		add
		{
			EventHandler<SpiritUpgrade> eventHandler = rwLgUMdy3h5;
			EventHandler<SpiritUpgrade> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<SpiritUpgrade> value2 = (EventHandler<SpiritUpgrade>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref rwLgUMdy3h5, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<SpiritUpgrade> eventHandler = rwLgUMdy3h5;
			EventHandler<SpiritUpgrade> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<SpiritUpgrade> value2 = (EventHandler<SpiritUpgrade>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref rwLgUMdy3h5, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<CombatDecodeException>? DecodeFailed
	{
		[CompilerGenerated]
		add
		{
			EventHandler<CombatDecodeException> eventHandler = NKwgUScbr96;
			EventHandler<CombatDecodeException> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatDecodeException> value2 = (EventHandler<CombatDecodeException>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref NKwgUScbr96, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<CombatDecodeException> eventHandler = NKwgUScbr96;
			EventHandler<CombatDecodeException> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<CombatDecodeException> value2 = (EventHandler<CombatDecodeException>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref NKwgUScbr96, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public CombatSession(CombatSessionOptions? options = null)
	{
		fbngZfxWWUx = new Queue<Action>();
		this.Model = new CombatModel();
		vFagU0gg3g7 = new List<(uint, byte[])>();
		this.Options = options ?? new CombatSessionOptions();
	}

	public void RequestStart(byte combatType, uint rivalId, uint catchTime = 0u, bool sendResLoadImmediately = false)
	{
		State = CombatState.WaitingStart;
		Qh6gZTgDZWZ(720897u, CombatCodec.EncodeReqStart(combatType, rivalId, catchTime));
		if (sendResLoadImmediately)
		{
			SendResLoad(ok: true);
		}
	}

	public void SendResLoad(bool ok)
	{
		State = CombatState.WaitingOther;
		Qh6gZTgDZWZ(720898u, CombatCodec.EncodeResLoad(ok));
	}

	public void SelectAction(byte skillType, byte spiritIndex, uint skillId)
	{
		State = CombatState.WaitingResult;
		Qh6gZTgDZWZ(720899u, CombatCodec.EncodeReqFight(skillType, spiritIndex, skillId));
	}

	public void SendMovieEnd(uint flag = 0u)
	{
		Qh6gZTgDZWZ(720902u, CombatCodec.EncodeMovieEnd(flag));
	}

	public void SendReplaceSkill(byte spiritIndex, short oldSkill, short newSkill, uint version)
	{
		Qh6gZTgDZWZ(720901u, CombatCodec.EncodeReqCSkill(spiritIndex, oldSkill, newSkill, version));
	}

	public void SendSwapSpirits(byte from, byte to)
	{
		Qh6gZTgDZWZ(720908u, CombatCodec.EncodeSwapSpirits(from, to));
	}

	public void SendUseItem(uint speciesId, byte petIndex, uint itemId)
	{
		Qh6gZTgDZWZ(720911u, CombatCodec.EncodeSpiritUseItem(speciesId, petIndex, itemId));
	}

	public void HandleFrame(uint cmdId, byte[] body)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals5 = new CallbackScope58_0();
		CS_0024_003C_003E8__locals5.FQyExUn5BGj = this;
		try
		{
			switch (cmdId)
			{
			case 720898u:
				tshgZQ6glW4(body);
				break;
			case 720904u:
				vyxgZkbImeM(body);
				break;
			case 720897u:
				W0EgZRLDQJu(body);
				break;
			case 720927u:
				RvrgZsZ6UxV(body);
				break;
			case 720903u:
				S0HgZ9ivCTa(body);
				break;
			case 720899u:
				hUTgZNF9Qcc(body);
				break;
			case 720901u:
				FxlgZpUQOnU(body);
				break;
			case 720900u:
				vm9gZ2mLOXY(body);
				break;
			}
		}
		catch (CombatDecodeException sZMExm95DCN)
		{
			CS_0024_003C_003E8__locals5.SZMExm95DCN = sZMExm95DCN;
			hlRgZAkW95P(delegate
			{
				CS_0024_003C_003E8__locals5.FQyExUn5BGj.NKwgUScbr96?.Invoke(CS_0024_003C_003E8__locals5.FQyExUn5BGj, CS_0024_003C_003E8__locals5.SZMExm95DCN);
			});
		}
	}

	public bool HandleAdf(byte[] frame)
	{
		if (Adf.TryRead(frame, out var frame2) <= 0)
		{
			return false;
		}
		HandleFrame(frame2.Head.CmdId, frame2.Body);
		return true;
	}

	private void W0EgZRLDQJu(byte[] P_0)
	{
		CallbackScope60_0 CS_0024_003C_003E8__locals8 = new CallbackScope60_0();
		CS_0024_003C_003E8__locals8.twhExw1HMWZ = this;
		CS_0024_003C_003E8__locals8.k1LExCeZCUX = CombatCodec.DecodeStartResponse(P_0);
		if (CS_0024_003C_003E8__locals8.k1LExCeZCUX.IsEmptySuccess)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals8.k1LExCeZCUX.Code.Code != 0)
		{
			State = CombatState.WaitingCall;
			return;
		}
		Model.ApplyStart(CS_0024_003C_003E8__locals8.k1LExCeZCUX);
		State = CombatState.WaitingLoad;
		hlRgZAkW95P(delegate
		{
			CS_0024_003C_003E8__locals8.twhExw1HMWZ.ilhgUE9B7wf?.Invoke(CS_0024_003C_003E8__locals8.twhExw1HMWZ, new CombatStartedEvent
			{
				CmdId = 720897u,
				Start = CS_0024_003C_003E8__locals8.k1LExCeZCUX
			});
		});
		if (Options.AutoResLoad)
		{
			SendResLoad(ok: true);
		}
	}

	private void tshgZQ6glW4(byte[] P_0)
	{
		CallbackScope61_0 CS_0024_003C_003E8__locals6 = new CallbackScope61_0();
		CS_0024_003C_003E8__locals6.bnuExXJabY3 = this;
		CS_0024_003C_003E8__locals6.BPtExRSbbt7 = CombatCodec.DecodeResLoadedAck(P_0);
		hlRgZAkW95P(delegate
		{
			CS_0024_003C_003E8__locals6.bnuExXJabY3.ExQgUut1kee?.Invoke(CS_0024_003C_003E8__locals6.bnuExXJabY3, new CombatResourceLoadedEvent
			{
				CmdId = 720898u,
				Ack = CS_0024_003C_003E8__locals6.BPtExRSbbt7
			});
		});
		if (CS_0024_003C_003E8__locals6.BPtExRSbbt7.Code.Code < 0)
		{
			State = CombatState.WaitingCall;
		}
		else
		{
			State = (Options.NoAnimation ? CombatState.WaitingFight : CombatState.SpiritOut);
		}
	}

	private void hUTgZNF9Qcc(byte[] P_0)
	{
		CallbackScope62_0 CS_0024_003C_003E8__locals6 = new CallbackScope62_0();
		CS_0024_003C_003E8__locals6.YZgExN7FLiu = this;
		CS_0024_003C_003E8__locals6.ri1Ex2kR3UR = CombatCodec.DecodeFightAck(P_0);
		hlRgZAkW95P(delegate
		{
			CS_0024_003C_003E8__locals6.YZgExN7FLiu.fvfgUKAV4Oh?.Invoke(CS_0024_003C_003E8__locals6.YZgExN7FLiu, new CombatActionSelectedEvent
			{
				CmdId = 720899u,
				Ack = CS_0024_003C_003E8__locals6.ri1Ex2kR3UR
			});
		});
		if (CS_0024_003C_003E8__locals6.ri1Ex2kR3UR.Code.Code == 0)
		{
			State = CombatState.WaitingResult;
		}
		else
		{
			State = CombatState.WaitingFight;
		}
	}

	private void vm9gZ2mLOXY(byte[] P_0)
	{
		CallbackScope63_0 CS_0024_003C_003E8__locals11 = new CallbackScope63_0();
		CS_0024_003C_003E8__locals11.xHrExpQfHCt = this;
		CS_0024_003C_003E8__locals11.zWYExspwCir = CombatCodec.DecodeFightResult(P_0);
		Model.ApplyRound(CS_0024_003C_003E8__locals11.zWYExspwCir);
		State = CombatState.PlayResult;
		hlRgZAkW95P(delegate
		{
			CS_0024_003C_003E8__locals11.xHrExpQfHCt.ok5gUPI0aQl?.Invoke(CS_0024_003C_003E8__locals11.xHrExpQfHCt, new CombatRoundSettledEvent
			{
				CmdId = 720900u,
				Result = CS_0024_003C_003E8__locals11.zWYExspwCir,
				Model = CS_0024_003C_003E8__locals11.xHrExpQfHCt.Model
			});
		});
		CombatResultInfo combatResInfo = CS_0024_003C_003E8__locals11.zWYExspwCir.CombatResInfo;
		if (combatResInfo == null || combatResInfo.Finished == 0)
		{
			if (Options.AutoMovieEnd)
			{
				SendMovieEnd();
			}
			State = CombatState.WaitingFight;
			if (Options.AutoSkipAnimation)
			{
				hlRgZAkW95P(delegate
				{
					CS_0024_003C_003E8__locals11.xHrExpQfHCt.tJwgU60knRU?.Invoke(CS_0024_003C_003E8__locals11.xHrExpQfHCt, new CombatAllMovieEndedEvent
					{
						CmdId = 720900u,
						Flag = CS_0024_003C_003E8__locals11.zWYExspwCir.Round
					});
				});
			}
		}
		else
		{
			State = CombatState.PlayResultEnd;
			if (Options.NoAnimation)
			{
				State = CombatState.WaitingCall;
			}
		}
	}

	private void S0HgZ9ivCTa(byte[] P_0)
	{
		CallbackScope64_0 CS_0024_003C_003E8__locals7 = new CallbackScope64_0();
		CS_0024_003C_003E8__locals7.caiExAE6FjV = this;
		CS_0024_003C_003E8__locals7.B9wEx1o0pch = CombatCodec.DecodeReplaceSpirit(P_0);
		Model.ApplyReplaceSpirit(CS_0024_003C_003E8__locals7.B9wEx1o0pch);
		State = (Model.IsMine(CS_0024_003C_003E8__locals7.B9wEx1o0pch.Id) ? CombatState.PlayMyChangeSpirit : CombatState.PlayOtherChangeSpirit);
		hlRgZAkW95P(delegate
		{
			CS_0024_003C_003E8__locals7.caiExAE6FjV.CaFgUGV71L0?.Invoke(CS_0024_003C_003E8__locals7.caiExAE6FjV, new CombatSpiritSummonedEvent
			{
				CmdId = 720903u,
				Spirit = CS_0024_003C_003E8__locals7.B9wEx1o0pch
			});
		});
		if (Options.NoAnimation)
		{
			State = CombatState.WaitingFight;
		}
	}

	private void vyxgZkbImeM(byte[] P_0)
	{
		CallbackScope65_0 CS_0024_003C_003E8__locals6 = new CallbackScope65_0();
		CS_0024_003C_003E8__locals6.BNdExzXLt6G = this;
		CS_0024_003C_003E8__locals6.cvFEcbrUM9d = 0u;
		if (P_0.Length >= 4)
		{
			CS_0024_003C_003E8__locals6.cvFEcbrUM9d = new CombatReader(P_0).U32();
		}
		if (State == CombatState.PlayResult)
		{
			State = CombatState.PlayResultEnd;
		}
		hlRgZAkW95P(delegate
		{
			CS_0024_003C_003E8__locals6.BNdExzXLt6G.tJwgU60knRU?.Invoke(CS_0024_003C_003E8__locals6.BNdExzXLt6G, new CombatAllMovieEndedEvent
			{
				CmdId = 720904u,
				Flag = CS_0024_003C_003E8__locals6.cvFEcbrUM9d
			});
		});
	}

	private void FxlgZpUQOnU(byte[] P_0)
	{
		CallbackScope66_0 CS_0024_003C_003E8__locals5 = new CallbackScope66_0();
		CS_0024_003C_003E8__locals5.u5rEcgma9Od = this;
		CS_0024_003C_003E8__locals5.oKHEcHhPKZZ = CombatCodec.DecodeReplaceSkill(P_0);
		hlRgZAkW95P(delegate
		{
			CS_0024_003C_003E8__locals5.u5rEcgma9Od.CStgUo3itGg?.Invoke(CS_0024_003C_003E8__locals5.u5rEcgma9Od, CS_0024_003C_003E8__locals5.oKHEcHhPKZZ);
		});
	}

	private void RvrgZsZ6UxV(byte[] P_0)
	{
		CallbackScope67_0 CS_0024_003C_003E8__locals5 = new CallbackScope67_0();
		CS_0024_003C_003E8__locals5.BF4EcETbI11 = this;
		CS_0024_003C_003E8__locals5.yt8Ecue6unB = CombatCodec.DecodeSpiritUpgrade(P_0);
		hlRgZAkW95P(delegate
		{
			CS_0024_003C_003E8__locals5.BF4EcETbI11.rwLgUMdy3h5?.Invoke(CS_0024_003C_003E8__locals5.BF4EcETbI11, CS_0024_003C_003E8__locals5.yt8Ecue6unB);
		});
	}

	private void Qh6gZTgDZWZ(uint P_0, byte[] P_1)
	{
		Sent.Add((P_0, P_1));
		Sender?.Invoke(P_0, P_1);
	}

	private void hlRgZAkW95P(Action P_0)
	{
		fbngZfxWWUx.Enqueue(P_0);
		if (pZwgZzkEGpx)
		{
			return;
		}
		pZwgZzkEGpx = true;
		try
		{
			while (fbngZfxWWUx.Count > 0)
			{
				fbngZfxWWUx.Dequeue()();
			}
		}
		finally
		{
			pZwgZzkEGpx = false;
		}
	}

	static CombatSession()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
