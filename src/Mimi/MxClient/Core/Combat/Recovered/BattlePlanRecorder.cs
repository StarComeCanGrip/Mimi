using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Net;
using MxClient.Core.Pet;
using MxClient.Core.Sniff;

namespace MxClient.Core.Combat.Recovered;

internal sealed class BattlePlanRecorder : IDisposable
{
	private sealed class PendingBag : IEquatable<PendingBag>
	{
		[CompilerGenerated]
		private PlanOp JIq05m4mKvX;

		[CompilerGenerated]
		private long ptH05tvCIeo;

		[CompilerGenerated]
		private long b3W05wMP11b;

		[CompilerGenerated]
		private uint CBb05CHgc66;

		[CompilerGenerated]
		private Type ztc05nlX7v3
		{
			[CompilerGenerated]
			get
			{
				return typeof(PendingBag);
			}
		}

		public PendingBag(PlanOp P_0, long P_1, long P_2, uint P_3)
		{
			JIq05m4mKvX = P_0;
			ptH05tvCIeo = P_1;
			b3W05wMP11b = P_2;
			CBb05CHgc66 = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public PlanOp uXr05acQJ8X()
		{
			return JIq05m4mKvX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void lS4053FqZrL(PlanOp P_0)
		{
			JIq05m4mKvX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long R9n05ltCEOq()
		{
			return ptH05tvCIeo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void OjQ05IfudD7(long P_0)
		{
			ptH05tvCIeo = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long KSp05qO7rDp()
		{
			return b3W05wMP11b;
		}

		[SpecialName]
		[CompilerGenerated]
		public void yrR05vIDgpe(long P_0)
		{
			b3W05wMP11b = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint SOr05jFPIKQ()
		{
			return CBb05CHgc66;
		}

		[SpecialName]
		[CompilerGenerated]
		public void hMO05Zcrcq9(uint P_0)
		{
			CBb05CHgc66 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PendingBag");
			stringBuilder.Append(" { ");
			if (gsR05efuhbD(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool gsR05efuhbD(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Op = ");
			P_0.Append(uXr05acQJ8X());
			P_0.Append(", Sent = ");
			P_0.Append(R9n05ltCEOq().ToString());
			P_0.Append(", Order = ");
			P_0.Append(KSp05qO7rDp().ToString());
			P_0.Append(", Serial = ");
			P_0.Append(SOr05jFPIKQ().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(PendingBag? P_0, PendingBag? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(PendingBag? P_0, PendingBag? P_1)
		{
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(ztc05nlX7v3) * -1521134295 + EqualityComparer<PlanOp>.Default.GetHashCode(JIq05m4mKvX)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(ptH05tvCIeo)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(b3W05wMP11b)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(CBb05CHgc66);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as PendingBag);
		}

		[CompilerGenerated]
		public bool Equals(PendingBag? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && ztc05nlX7v3 == P_0.ztc05nlX7v3 && EqualityComparer<PlanOp>.Default.Equals(JIq05m4mKvX, P_0.JIq05m4mKvX) && EqualityComparer<long>.Default.Equals(ptH05tvCIeo, P_0.ptH05tvCIeo) && EqualityComparer<long>.Default.Equals(b3W05wMP11b, P_0.b3W05wMP11b))
				{
					return EqualityComparer<uint>.Default.Equals(CBb05CHgc66, P_0.CBb05CHgc66);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public PendingBag Ks705ilpLGa()
		{
			return new PendingBag(this);
		}

		[CompilerGenerated]
		private PendingBag(PendingBag P_0)
		{
			JIq05m4mKvX = P_0.JIq05m4mKvX;
			ptH05tvCIeo = P_0.ptH05tvCIeo;
			b3W05wMP11b = P_0.b3W05wMP11b;
			CBb05CHgc66 = P_0.CBb05CHgc66;
		}

		[CompilerGenerated]
		public void G3g05FN1nYJ(out PlanOp P_0, out long P_1, out long P_2, out uint P_3)
		{
			P_0 = uXr05acQJ8X();
			P_1 = R9n05ltCEOq();
			P_2 = KSp05qO7rDp();
			P_3 = SOr05jFPIKQ();
		}

		static PendingBag()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope29_0
	{
		public long Mq20LgXfyl2;

		static CallbackScope29_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope31_0
	{
		public long YsG0L0Q2o2e;

		static CallbackScope31_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope32_0
	{
		public PlanOp pk50LuFVjXR;

		static CallbackScope32_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public byte[] J9Z0LGqxpbQ;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope36_0
	{
		public BloodGiftChange qCx0Lo9ssIH;

		static CallbackScope36_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly BattleWatcher oiwfhXSQ8c;

	private readonly Func<bool> h0GfXFTwt4;

	private readonly uint DWVfRW0ejl;

	private readonly object xQEfQOX5Re;

	private readonly List<(long, PlanStep)> nrIfNGTIfE;

	private readonly Dictionary<uint, Queue<PendingBag>> U24f2ArcOB;

	private readonly List<PendingBag> SJGf9UM7iG;

	private readonly Dictionary<int, int> EotfkVOxgq;

	private TeamPet[] rKVfprp24E;

	private PlanOp? SdYfsOIurZ;

	private byte ASvfTq4PuI;

	private byte WlsfAipS6Y;

	private bool loYf1f6bTK;

	private uint zJpff37cnC;

	private long DJqfzrSIA2;

	private uint wwMzbFr7DB;

	private long cFAzySG124;

	private long B9Kzg7onW9;

	private bool bx1zHluofn;

	private bool f0oz07hhUA;

	private string? kKRzEMv2fI;

	public volatile bool Vv0zuPqybC;

	[CompilerGenerated]
	private readonly bool FdvzKdpSoR;

	[SpecialName]
	[CompilerGenerated]
	public bool aamfmX7Qeg()
	{
		return FdvzKdpSoR;
	}

	public BattlePlanRecorder(BattleWatcher P_0, Func<bool> P_1, bool P_2)
	{
		xQEfQOX5Re = new object();
		nrIfNGTIfE = new List<(long, PlanStep)>();
		U24f2ArcOB = new Dictionary<uint, Queue<PendingBag>>();
		SJGf9UM7iG = new List<PendingBag>();
		EotfkVOxgq = new Dictionary<int, int>();
		oiwfhXSQ8c = P_0;
		h0GfXFTwt4 = P_1;
		DWVfRW0ejl = P_0.MyUin;
		rKVfprp24E = P_0.TeamPetsSnapshot();
		Vv0zuPqybC = P_2;
		P_0.Tap.FrameSent += IKcfVP6iOB;
		P_0.FrameIn += xcBfI40UG6;
		FdvzKdpSoR = WinInetTap.SkYgGUXmPPW(pYYfqwTm5s);
	}

	[SpecialName]
	public bool a3NfwZdggN()
	{
		if (h0GfXFTwt4() && DWVfRW0ejl != 0)
		{
			return oiwfhXSQ8c.MyUin == DWVfRW0ejl;
		}
		return false;
	}

	public (PlanStep[], string?, bool) wjwfarSRAO()
	{
		lock (xQEfQOX5Re)
		{
			CallbackScope29_0 CS_0024_003C_003E8__locals3 = new CallbackScope29_0();
			qpqf3hqmPj();
			CS_0024_003C_003E8__locals3.Mq20LgXfyl2 = (from q in U24f2ArcOB.Values
				where q.Count != 0
				select q.Peek().KSp05qO7rDp()).Concat(SJGf9UM7iG.Select((PendingBag p) => p.KSp05qO7rDp())).DefaultIfEmpty(long.MaxValue).Min();
			PlanStep[] item = (from row in nrIfNGTIfE
				where row.Item1 < CS_0024_003C_003E8__locals3.Mq20LgXfyl2
				orderby row.Item1
				select row.Item2).ToArray();
			string item2 = kKRzEMv2fI;
			nrIfNGTIfE.RemoveAll(((long Order, PlanStep Step) row) => row.Order < CS_0024_003C_003E8__locals3.Mq20LgXfyl2);
			kKRzEMv2fI = null;
			return (item, item2, zJpff37cnC != 0 || bx1zHluofn || SJGf9UM7iG.Count != 0 || U24f2ArcOB.Values.Any((Queue<PendingBag> q) => q.Count != 0));
		}
	}

	public void Dispose()
	{
		oiwfhXSQ8c.Tap.FrameSent -= IKcfVP6iOB;
		oiwfhXSQ8c.FrameIn -= xcBfI40UG6;
		WinInetTap.SkYgGUXmPPW(null);
		lock (xQEfQOX5Re)
		{
			f0oz07hhUA = true;
		}
	}

	private void qpqf3hqmPj()
	{
		CallbackScope31_0 CS_0024_003C_003E8__locals5 = new CallbackScope31_0();
		CS_0024_003C_003E8__locals5.YsG0L0Q2o2e = Environment.TickCount64;
		if (SJGf9UM7iG.RemoveAll((PendingBag p) => CS_0024_003C_003E8__locals5.YsG0L0Q2o2e - p.R9n05ltCEOq() > 5000) > 0)
		{
			kKRzEMv2fI = "换技能缺少新的背包确认，本次未录入。";
		}
		if (bx1zHluofn && CS_0024_003C_003E8__locals5.YsG0L0Q2o2e - cFAzySG124 > 1500 && !oiwfhXSQ8c.InBattle)
		{
			bx1zHluofn = false;
			SdYfsOIurZ = null;
			kKRzEMv2fI = "本场离开战斗时没有结算回包，请重录该场。";
		}
		if (zJpff37cnC != 0 && CS_0024_003C_003E8__locals5.YsG0L0Q2o2e - DJqfzrSIA2 > 8000)
		{
			zJpff37cnC = 0u;
			kKRzEMv2fI = "开战回包超时，本次未录入。";
		}
		foreach (Queue<PendingBag> value in U24f2ArcOB.Values)
		{
			if (value.TryPeek(out var result) && CS_0024_003C_003E8__locals5.YsG0L0Q2o2e - result.R9n05ltCEOq() > 5000)
			{
				value.Clear();
				kKRzEMv2fI = "有背包操作未收到回执，本次未录入。";
			}
		}
	}

	private void IKcfVP6iOB(Adf.Frame P_0)
	{
		bool flag = P_0.Head.Uin != DWVfRW0ejl;
		if (!flag)
		{
			uint serial = P_0.Head.Serial;
			bool flag2 = ((serial == 1297630810 || serial == 1297633346) ? true : false);
			flag = flag2;
		}
		if (flag || !a3NfwZdggN())
		{
			return;
		}
		lock (xQEfQOX5Re)
		{
			CallbackScope32_0 CS_0024_003C_003E8__locals5 = new CallbackScope32_0();
			if (f0oz07hhUA)
			{
				return;
			}
			uint cmdId = P_0.Head.CmdId;
			byte[] body = P_0.Body;
			if (cmdId == 720897 && !oiwfhXSQ8c.InBattle)
			{
				if (CustomPlanWire.TryReadNpcStart(body, out zJpff37cnC))
				{
					DJqfzrSIA2 = Environment.TickCount64;
					kKRzEMv2fI = $"等待 BOSS {zJpff37cnC} 开战回包…";
				}
			}
			else if (cmdId == 720899 && bx1zHluofn && oiwfhXSQ8c.InBattle && body.Length == 6)
			{
				uint num = BinaryPrimitives.ReadUInt32BigEndian(body.AsSpan(2));
				ASvfTq4PuI = body[0];
				WlsfAipS6Y = body[1];
				loYf1f6bTK = false;
				EotfkVOxgq.TryGetValue(body[1], out var value);
				PlanOp sdYfsOIurZ;
				switch (body[0])
				{
				default:
					sdYfsOIurZ = null;
					break;
				case 4:
					if (num == 0)
					{
						sdYfsOIurZ = new PlanOp(PlanAction.Escape, 0, 0, 0u, 0u, 0u, 1, 0u, 0, 0);
						break;
					}
					goto default;
				case 2:
				{
					if (num < 1 || num > 6 || !EotfkVOxgq.TryGetValue((int)num, out var value2))
					{
						goto default;
					}
					sdYfsOIurZ = new PlanOp(PlanAction.Swap, (int)num, value2, 0u, 0u, 0u, 1, 0u, 0, 0);
					break;
				}
				case 3:
					if (value > 0 && PlanOp.IsMedicine(num))
					{
						sdYfsOIurZ = new PlanOp(PlanAction.Item, body[1], value, num, 0u, 0u, 1, 0u, 0, 0);
						break;
					}
					goto default;
				case 1:
					if (value > 0 && num != 0 && num <= 65535)
					{
						sdYfsOIurZ = new PlanOp(PlanAction.Skill, body[1], value, num, 0u, 0u, 1, 0u, 0, 0);
						break;
					}
					goto default;
				}
				SdYfsOIurZ = sdYfsOIurZ;
				if ((object)SdYfsOIurZ == null)
				{
					kKRzEMv2fI = "这一动作的格式尚未核实，未加入方案。";
				}
			}
			else
			{
				if (!Vv0zuPqybC || oiwfhXSQ8c.InBattle || oiwfhXSQ8c.MatchRequestAt != 0L || zJpff37cnC != 0 || bx1zHluofn)
				{
					return;
				}
				PlanOp sdYfsOIurZ;
				switch (cmdId)
				{
				case 720910u:
					sdYfsOIurZ = BagSkillWire.ReadRequest(body, rKVfprp24E);
					break;
				case 721029u:
				case 721030u:
					sdYfsOIurZ = EquipWire.dlRy1mQa4Hf(cmdId, body, rKVfprp24E);
					break;
				case 720908u:
					sdYfsOIurZ = MV5flDY2o2(body);
					break;
				case 720911u:
					sdYfsOIurZ = CustomPlanWire.ReadBagItem(body);
					break;
				default:
					sdYfsOIurZ = null;
					break;
				}
				CS_0024_003C_003E8__locals5.pk50LuFVjXR = sdYfsOIurZ;
				if ((object)CS_0024_003C_003E8__locals5.pk50LuFVjXR != null && rKVfprp24E.Any((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals5.pk50LuFVjXR.Slot && p.Species == CS_0024_003C_003E8__locals5.pk50LuFVjXR.Species))
				{
					if (!U24f2ArcOB.TryGetValue(cmdId, out var value3))
					{
						U24f2ArcOB.Add(cmdId, value3 = new Queue<PendingBag>());
					}
					value3.Enqueue(new PendingBag(CS_0024_003C_003E8__locals5.pk50LuFVjXR, Environment.TickCount64, ++B9Kzg7onW9, P_0.Head.Serial));
				}
			}
		}
	}

	private PlanOp? MV5flDY2o2(byte[] P_0)
	{
		CallbackScope33_0 CS_0024_003C_003E8__locals6 = new CallbackScope33_0();
		CS_0024_003C_003E8__locals6.J9Z0LGqxpbQ = P_0;
		if (CS_0024_003C_003E8__locals6.J9Z0LGqxpbQ.Length != 2 || CS_0024_003C_003E8__locals6.J9Z0LGqxpbQ[0] == CS_0024_003C_003E8__locals6.J9Z0LGqxpbQ[1])
		{
			return null;
		}
		TeamPet teamPet = rKVfprp24E.FirstOrDefault((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals6.J9Z0LGqxpbQ[0]);
		TeamPet teamPet2 = rKVfprp24E.FirstOrDefault((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals6.J9Z0LGqxpbQ[1]);
		if ((object)teamPet == null || (object)teamPet2 == null)
		{
			return null;
		}
		return new PlanOp(PlanAction.BagSwap, teamPet.Slot, teamPet.Species, (uint)teamPet2.Slot, (uint)teamPet2.Species, teamPet.CatchTime, 1, teamPet2.CatchTime, 0, 0);
	}

	private void xcBfI40UG6(Adf.Frame P_0)
	{
		if (!a3NfwZdggN() || P_0.Head.Uin != DWVfRW0ejl)
		{
			return;
		}
		lock (xQEfQOX5Re)
		{
			if (f0oz07hhUA)
			{
				return;
			}
			qpqf3hqmPj();
			try
			{
				uint cmdId = P_0.Head.CmdId;
				byte[] body = P_0.Body;
				PendingBag[] array2;
				int num;
				switch (cmdId)
				{
				case 720897u:
					if (zJpff37cnC != 0)
					{
						uint num2 = zJpff37cnC;
						zJpff37cnC = 0u;
						StartResponse startResponse = CombatCodec.DecodeStartResponse(body);
						if (startResponse.Code.Code != 0)
						{
							kKRzEMv2fI = "服务器拒绝开战，未录入。";
						}
						else
						{
							if (startResponse.CombatType != 2 || startResponse.RivalInfo.Id != num2 || startResponse.MyInfo.Id != DWVfRW0ejl)
							{
								return;
							}
							bx1zHluofn = true;
							cFAzySG124 = Environment.TickCount64;
							wwMzbFr7DB = 0u;
							SdYfsOIurZ = null;
							EotfkVOxgq.Clear();
							foreach (SpiritInfo spirit in startResponse.MyInfo.Spirits)
							{
								EotfkVOxgq[spirit.Index] = (int)spirit.Id;
							}
							nDffUXOgwc(new PlanOp(PlanAction.Start, 0, 0, num2, 0u, 0u, 1, 0u, 0, 0), $"对 BOSS {num2} 发起战斗");
							kKRzEMv2fI = $"正在录制 BOSS {num2}。";
						}
						return;
					}
					goto default;
				case 722458u:
				{
					List<TeamPet> list = TeamSnapshotCodec.Parse(body);
					if (list.Count <= 0 && !TeamSnapshotCodec.IsEmptySnapshot(body))
					{
						return;
					}
					rKVfprp24E = list.ToArray();
					List<PendingBag> sJGf9UM7iG = SJGf9UM7iG;
					Func<PendingBag, long> keySelector = (PendingBag p) => p.KSp05qO7rDp();
					PendingBag[] array = sJGf9UM7iG.OrderBy(keySelector).ToArray();
					array2 = array;
					num = 0;
					break;
				}
				default:
				{
					if (bdhfWXsEwI(cmdId, body, P_0.Head.Serial) || !bx1zHluofn)
					{
						return;
					}
					if (cmdId == 720899 && (object)SdYfsOIurZ != null && body.Length >= 4)
					{
						if (BinaryPrimitives.ReadInt32BigEndian(body) != 0)
						{
							SdYfsOIurZ = null;
							kKRzEMv2fI = "服务端拒绝了该动作，未录入。";
						}
						else if (body.Length >= 10)
						{
							FightAck fightAck = CombatCodec.DecodeFightAck(body);
							loYf1f6bTK = fightAck.ReqType == ASvfTq4PuI && fightAck.SpiritIndex == WlsfAipS6Y;
						}
						return;
					}
					if (cmdId == 720903)
					{
						PlanOp sdYfsOIurZ = SdYfsOIurZ;
						if ((object)sdYfsOIurZ != null && sdYfsOIurZ.Action == PlanAction.Swap)
						{
							ReplaceSpirit replaceSpirit = CombatCodec.DecodeReplaceSpirit(body);
							if (replaceSpirit.Id == DWVfRW0ejl && replaceSpirit.NewIndex == sdYfsOIurZ.Slot)
							{
								YBDfv7vLDX();
							}
							return;
						}
					}
					if (cmdId != 720900)
					{
						return;
					}
					FightResult fightResult = CombatCodec.DecodeFightResult(body);
					CombatResultInfo combatResInfo = fightResult.CombatResInfo;
					if (combatResInfo == null || (combatResInfo.Finished == 0 && fightResult.Round <= wwMzbFr7DB))
					{
						return;
					}
					wwMzbFr7DB = fightResult.Round;
					PlanOp sdYfsOIurZ2 = SdYfsOIurZ;
					bool flag = (object)sdYfsOIurZ2 != null && sdYfsOIurZ2.Action == PlanAction.Escape;
					if ((!flag || combatResInfo.Finished != 3) && (flag || !loYf1f6bTK))
					{
						if ((object)SdYfsOIurZ != null)
						{
							SdYfsOIurZ = null;
							kKRzEMv2fI = "本回合动作缺少对应回执，未录入。";
						}
					}
					else
					{
						YBDfv7vLDX();
					}
					if (combatResInfo.Finished != 0)
					{
						bx1zHluofn = false;
						if (!flag || combatResInfo.Finished != 3)
						{
							nDffUXOgwc(new PlanOp(PlanAction.Finish, 0, 0, combatResInfo.Finished, 0u, 0u, 1, 0u, 0, 0), "服务端确认战斗结束");
						}
						SdYfsOIurZ = null;
						kKRzEMv2fI = "本场已结算。可以继续录制背包操作。";
					}
					return;
				}
				}
				for (; num < array2.Length; num++)
				{
					PendingBag pendingBag = array2[num];
					if (BagSkillWire.MatchesAfter(pendingBag.uXr05acQJ8X(), rKVfprp24E))
					{
						nDffUXOgwc(pendingBag.uXr05acQJ8X(), A2rfZQJWpI(pendingBag.uXr05acQJ8X()), pendingBag.KSp05qO7rDp());
					}
					else
					{
						kKRzEMv2fI = "换技能后的宠物或技能与回执不符，本次未录入。";
					}
					SJGf9UM7iG.Remove(pendingBag);
				}
			}
			catch (CombatDecodeException)
			{
				kKRzEMv2fI = "有一条回包未能识别，未录入。";
			}
		}
	}

	private bool bdhfWXsEwI(uint P_0, byte[] P_1, uint P_2)
	{
		if (!U24f2ArcOB.TryGetValue(P_0, out var value) || !value.TryPeek(out var result))
		{
			return false;
		}
		if (P_0 != 720910 || result.SOr05jFPIKQ() == P_2)
		{
			value.Dequeue();
			PlanOp planOp = result.uXr05acQJ8X();
			List<TeamPet> list = ((P_0 == 720908) ? TeamSnapshotCodec.Parse(P_1) : null);
			bool flag;
			if (P_0 != 720910)
			{
				int num;
				switch (P_0)
				{
				case 721029u:
				case 721030u:
					num = (EquipWire.d9ny1tmLIJx(P_1) ? 1 : 0);
					break;
				default:
					num = ((list != null && CustomPlanWire.ConfirmsBagSwap(planOp, list)) ? 1 : 0);
					break;
				case 720911u:
					num = (CustomPlanWire.ConfirmsBagItem(planOp, P_1) ? 1 : 0);
					break;
				}
				flag = (byte)num != 0;
			}
			else
			{
				flag = BagSkillWire.ConfirmsReply(planOp, P_1);
			}
			if (!flag)
			{
				kKRzEMv2fI = "背包操作未收到成功回执，未录入。";
			}
			else
			{
				if (planOp.Action == PlanAction.BagSkill)
				{
					SJGf9UM7iG.Add(result);
				}
				else
				{
					nDffUXOgwc(planOp, A2rfZQJWpI(planOp), result.KSp05qO7rDp());
				}
				if (list != null)
				{
					rKVfprp24E = list.ToArray();
				}
			}
			return true;
		}
		return true;
	}

	private void pYYfqwTm5s(BloodGiftChange P_0)
	{
		CallbackScope36_0 CS_0024_003C_003E8__locals6 = new CallbackScope36_0();
		CS_0024_003C_003E8__locals6.qCx0Lo9ssIH = P_0;
		if (CS_0024_003C_003E8__locals6.qCx0Lo9ssIH.Uin != DWVfRW0ejl || !a3NfwZdggN() || !Vv0zuPqybC || oiwfhXSQ8c.InBattle || oiwfhXSQ8c.MatchRequestAt != 0)
		{
			return;
		}
		lock (xQEfQOX5Re)
		{
			if (!f0oz07hhUA && !bx1zHluofn)
			{
				TeamPet teamPet = rKVfprp24E.FirstOrDefault((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals6.qCx0Lo9ssIH.Slot && p.CatchTime != 0);
				if ((object)teamPet == null)
				{
					kKRzEMv2fI = "血脉操作已确认，但缺少对应宠物的背包数据。";
					return;
				}
				PlanOp planOp = new PlanOp(PlanAction.Blood, teamPet.Slot, teamPet.Species, CS_0024_003C_003E8__locals6.qCx0Lo9ssIH.Index, 0u, teamPet.CatchTime, 1, 0u, 0, 0);
				nDffUXOgwc(planOp, "【" + JSvfBPHTs6(teamPet.Species) + "】" + planOp.Kind + ((CS_0024_003C_003E8__locals6.qCx0Lo9ssIH.Index == 4) ? "" : $" {CS_0024_003C_003E8__locals6.qCx0Lo9ssIH.Index + 1}"));
			}
		}
	}

	private void YBDfv7vLDX()
	{
		PlanOp sdYfsOIurZ = SdYfsOIurZ;
		if ((object)sdYfsOIurZ != null)
		{
			SdYfsOIurZ = null;
			PlanOp p_ = sdYfsOIurZ;
			nDffUXOgwc(p_, sdYfsOIurZ.Action switch
			{
				PlanAction.Skill => $"{sdYfsOIurZ.Slot} 号宠物使用【{oiwfhXSQ8c.Catalog?.Skill((ushort)sdYfsOIurZ.Value)?.Name ?? $"技能 {sdYfsOIurZ.Value}"}】", 
				PlanAction.Item => $"{sdYfsOIurZ.Slot} 号宠物使用【{rTnfjUpHCb(sdYfsOIurZ.Value)}】", 
				PlanAction.Swap => $"换上 {sdYfsOIurZ.Slot} 号【{JSvfBPHTs6(sdYfsOIurZ.Species)}】", 
				_ => "本场逃跑", 
			});
		}
	}

	private string JSvfBPHTs6(int P_0)
	{
		object obj = oiwfhXSQ8c.Catalog?.Spirit((uint)P_0)?.Name;
		if (obj == null)
		{
			obj = $"宠物 {P_0}";
		}
		return (string)obj;
	}

	private string rTnfjUpHCb(uint P_0)
	{
		object obj = oiwfhXSQ8c.Catalog?.Item(P_0)?.Name;
		if (obj == null)
		{
			obj = $"药剂 {P_0}";
		}
		return (string)obj;
	}

	private string A2rfZQJWpI(PlanOp P_0)
	{
		return P_0.Action switch
		{
			PlanAction.BagItem => $"【{JSvfBPHTs6(P_0.Species)}】使用【{rTnfjUpHCb(P_0.Value)}】×{P_0.Count}", 
			PlanAction.BagSwap => $"{P_0.Slot} 号与 {P_0.Value} 号互换", 
			PlanAction.BagSkill => $"【{JSvfBPHTs6(P_0.Species)}】第{P_0.SkillSlot}技能：【{oiwfhXSQ8c.Catalog?.Skill((ushort)P_0.Extra)?.Name ?? P_0.Extra.ToString()}】→【{oiwfhXSQ8c.Catalog?.Skill((ushort)P_0.Value)?.Name ?? P_0.Value.ToString()}】", 
			_ => $"【{JSvfBPHTs6(P_0.Species)}】{P_0.Kind}【{EquipText.NameOf(P_0.Value) ?? $"装备 {P_0.Value}"}】", 
		};
	}

	private void nDffUXOgwc(PlanOp P_0, string P_1, long? P_2 = null)
	{
		nrIfNGTIfE.Add((P_2 ?? (++B9Kzg7onW9), P_0.ToStep(P_1)));
	}

	static BattlePlanRecorder()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
