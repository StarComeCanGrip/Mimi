using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Behavior.Recovered;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Diag;
using MxClient.Core.Diagnostics;
using MxClient.Core.Net;
using MxClient.Core.Net.Recovered;
using MxClient.Core.Pet;
using MxClient.Core.Pet.Recovered;
using MxClient.Core.Replay;
using MxClient.Core.Replay.Recovered;
using MxClient.Core.Server;
using MxClient.Core.Server.Recovered;
using MxClient.Startup;

namespace MxClient.Core.Sniff;

public sealed partial class BattleWatcher : IDisposable
{
	private struct EmergencyRequest(long P_0, long P_1, int P_2, uint P_3, int P_4, ushort P_5) : IEquatable<EmergencyRequest>
	{
		[CompilerGenerated]
		private long ioO0lSQu7Nt = P_0;

		[CompilerGenerated]
		private long Ayh0lx24Vna = P_1;

		[CompilerGenerated]
		private int BX20lcvcu24 = P_2;

		[CompilerGenerated]
		private uint LUm0lrZVJMx = P_3;

		[CompilerGenerated]
		private int kQV0l5q8Bph = P_4;

		[CompilerGenerated]
		private ushort K9H0lL5xU2D = P_5;

		[SpecialName]
		[CompilerGenerated]
		public long t4S0VTdC0p4()
		{
			return ioO0lSQu7Nt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sOY0VAjCQLZ(long P_0)
		{
			ioO0lSQu7Nt = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long Lyo0Vff921G()
		{
			return Ayh0lx24Vna;
		}

		[SpecialName]
		[CompilerGenerated]
		public void LT00Vzby3DN(long P_0)
		{
			Ayh0lx24Vna = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int t0Z0lyfX5kS()
		{
			return BX20lcvcu24;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PLj0lg8Et1N(int P_0)
		{
			BX20lcvcu24 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint uoV0l0Hfs7t()
		{
			return LUm0lrZVJMx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void lkO0lEtIyY9(uint P_0)
		{
			LUm0lrZVJMx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int g2V0lKD7IO0()
		{
			return kQV0l5q8Bph;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tbV0lPuT4Hq(int P_0)
		{
			kQV0l5q8Bph = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort SYJ0l6UDvRw()
		{
			return K9H0lL5xU2D;
		}

		[SpecialName]
		[CompilerGenerated]
		public void L2K0loPuFI5(ushort P_0)
		{
			K9H0lL5xU2D = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("EmergencyRequest");
			stringBuilder.Append(" { ");
			if (lfq0VpJm7r9(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool lfq0VpJm7r9(StringBuilder P_0)
		{
			P_0.Append("Token = ");
			P_0.Append(t4S0VTdC0p4().ToString());
			P_0.Append(", UiRequest = ");
			P_0.Append(Lyo0Vff921G().ToString());
			P_0.Append(", Battle = ");
			P_0.Append(t0Z0lyfX5kS().ToString());
			P_0.Append(", Round = ");
			P_0.Append(uoV0l0Hfs7t().ToString());
			P_0.Append(", Index = ");
			P_0.Append(g2V0lKD7IO0().ToString());
			P_0.Append(", Skill = ");
			P_0.Append(SYJ0l6UDvRw().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(EmergencyRequest P_0, EmergencyRequest P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(EmergencyRequest P_0, EmergencyRequest P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<long>.Default.GetHashCode(ioO0lSQu7Nt) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Ayh0lx24Vna)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(BX20lcvcu24)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(LUm0lrZVJMx)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(kQV0l5q8Bph)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(K9H0lL5xU2D);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is EmergencyRequest)
			{
				return Equals((EmergencyRequest)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(EmergencyRequest P_0)
		{
			if (EqualityComparer<long>.Default.Equals(ioO0lSQu7Nt, P_0.ioO0lSQu7Nt) && EqualityComparer<long>.Default.Equals(Ayh0lx24Vna, P_0.Ayh0lx24Vna) && EqualityComparer<int>.Default.Equals(BX20lcvcu24, P_0.BX20lcvcu24) && EqualityComparer<uint>.Default.Equals(LUm0lrZVJMx, P_0.LUm0lrZVJMx) && EqualityComparer<int>.Default.Equals(kQV0l5q8Bph, P_0.kQV0l5q8Bph))
			{
				return EqualityComparer<ushort>.Default.Equals(K9H0lL5xU2D, P_0.K9H0lL5xU2D);
			}
			return false;
		}

		[CompilerGenerated]
		public void VsR0Vs6qYyC(out long P_0, out long P_1, out int P_2, out uint P_3, out int P_4, out ushort P_5)
		{
			P_0 = t4S0VTdC0p4();
			P_1 = Lyo0Vff921G();
			P_2 = t0Z0lyfX5kS();
			P_3 = uoV0l0Hfs7t();
			P_4 = g2V0lKD7IO0();
			P_5 = SYJ0l6UDvRw();
		}

		static EmergencyRequest()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal struct EmergencyActionWindow(int P_0, uint P_1, bool P_2, bool P_3, bool P_4, uint P_5, uint P_6, uint P_7) : IEquatable<EmergencyActionWindow>
	{
		[CompilerGenerated]
		private int u3i0lCwh7gE = P_0;

		[CompilerGenerated]
		private uint bmm0lhllIXX = P_1;

		[CompilerGenerated]
		private bool k560lXlWEHl = P_2;

		[CompilerGenerated]
		private bool lHh0lR0A0Wj = P_3;

		[CompilerGenerated]
		private bool bOH0lQ2VrEk = P_4;

		[CompilerGenerated]
		private uint Xyu0lN7yPg2 = P_5;

		[CompilerGenerated]
		private uint nSt0l2hkb9e = P_6;

		[CompilerGenerated]
		private uint hQm0l9QCcs7 = P_7;

		[SpecialName]
		[CompilerGenerated]
		public int kA20lJhoZMg()
		{
			return u3i0lCwh7gE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XWh0lddc3gk(int P_0)
		{
			u3i0lCwh7gE = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint Jv20l46T4Dq()
		{
			return bmm0lhllIXX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void akC0lemhxxp(uint P_0)
		{
			bmm0lhllIXX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool icf0lFybBqF()
		{
			return k560lXlWEHl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void eTX0l7ky5Dp(bool P_0)
		{
			k560lXlWEHl = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool n0w0lahq6BY()
		{
			return lHh0lR0A0Wj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void F520l3o8spm(bool P_0)
		{
			lHh0lR0A0Wj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool rKc0llyhrIX()
		{
			return bOH0lQ2VrEk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Dgs0lIn9SgA(bool P_0)
		{
			bOH0lQ2VrEk = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint U5K0lqJWNVL()
		{
			return Xyu0lN7yPg2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Dp60lv4fEh7(uint P_0)
		{
			Xyu0lN7yPg2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint RXY0ljccm1q()
		{
			return nSt0l2hkb9e;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R8Q0lZIdeFL(uint P_0)
		{
			nSt0l2hkb9e = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint Cra0lmZ5BEk()
		{
			return hQm0l9QCcs7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Xa00lttUcjY(uint P_0)
		{
			hQm0l9QCcs7 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("EmergencyActionWindow");
			stringBuilder.Append(" { ");
			if (TE50lOcmgZA(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool TE50lOcmgZA(StringBuilder P_0)
		{
			P_0.Append("Battle = ");
			P_0.Append(kA20lJhoZMg().ToString());
			P_0.Append(", Round = ");
			P_0.Append(Jv20l46T4Dq().ToString());
			P_0.Append(", Ready = ");
			P_0.Append(icf0lFybBqF().ToString());
			P_0.Append(", ActionChosen = ");
			P_0.Append(n0w0lahq6BY().ToString());
			P_0.Append(", Allowed = ");
			P_0.Append(rKc0llyhrIX().ToString());
			P_0.Append(", Mine = ");
			P_0.Append(U5K0lqJWNVL().ToString());
			P_0.Append(", Rival = ");
			P_0.Append(RXY0ljccm1q().ToString());
			P_0.Append(", TargetSpecies = ");
			P_0.Append(Cra0lmZ5BEk().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(EmergencyActionWindow P_0, EmergencyActionWindow P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(EmergencyActionWindow P_0, EmergencyActionWindow P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((EqualityComparer<int>.Default.GetHashCode(u3i0lCwh7gE) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(bmm0lhllIXX)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(k560lXlWEHl)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(lHh0lR0A0Wj)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bOH0lQ2VrEk)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Xyu0lN7yPg2)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(nSt0l2hkb9e)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(hQm0l9QCcs7);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is EmergencyActionWindow)
			{
				return Equals((EmergencyActionWindow)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(EmergencyActionWindow P_0)
		{
			if (EqualityComparer<int>.Default.Equals(u3i0lCwh7gE, P_0.u3i0lCwh7gE) && EqualityComparer<uint>.Default.Equals(bmm0lhllIXX, P_0.bmm0lhllIXX) && EqualityComparer<bool>.Default.Equals(k560lXlWEHl, P_0.k560lXlWEHl) && EqualityComparer<bool>.Default.Equals(lHh0lR0A0Wj, P_0.lHh0lR0A0Wj) && EqualityComparer<bool>.Default.Equals(bOH0lQ2VrEk, P_0.bOH0lQ2VrEk) && EqualityComparer<uint>.Default.Equals(Xyu0lN7yPg2, P_0.Xyu0lN7yPg2) && EqualityComparer<uint>.Default.Equals(nSt0l2hkb9e, P_0.nSt0l2hkb9e))
			{
				return EqualityComparer<uint>.Default.Equals(hQm0l9QCcs7, P_0.hQm0l9QCcs7);
			}
			return false;
		}

		[CompilerGenerated]
		public void fCt0lDaahnZ(out int P_0, out uint P_1, out bool P_2, out bool P_3, out bool P_4, out uint P_5, out uint P_6, out uint P_7)
		{
			P_0 = kA20lJhoZMg();
			P_1 = Jv20l46T4Dq();
			P_2 = icf0lFybBqF();
			P_3 = n0w0lahq6BY();
			P_4 = rKc0llyhrIX();
			P_5 = U5K0lqJWNVL();
			P_6 = RXY0ljccm1q();
			P_7 = Cra0lmZ5BEk();
		}

		static EmergencyActionWindow()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class WatcherSubscription : IDisposable
	{
		private BattleWatcher? tXK0lpoXoiV;

		public WatcherSubscription(BattleWatcher P_0)
		{
			tXK0lpoXoiV = P_0;
		}

		public void Dispose()
		{
			BattleWatcher battleWatcher = Interlocked.Exchange(ref tXK0lpoXoiV, null);
			if (battleWatcher != null && Interlocked.Decrement(ref battleWatcher.XXqyCUkfnXH) == 0)
			{
				battleWatcher.OVpyCm3t4vh.Release();
			}
		}

		static WatcherSubscription()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal struct RivalVisualRepairTarget : IEquatable<RivalVisualRepairTarget>
	{
		[CompilerGenerated]
		private long H8H0I5JA4DX;

		[CompilerGenerated]
		private long M8O0ILTanX1;

		[CompilerGenerated]
		private long vc80I8dUKAs;

		[CompilerGenerated]
		private uint ETn0IOpMCDO;

		[CompilerGenerated]
		private uint lIv0IDmrqYT;

		[CompilerGenerated]
		private readonly int Apd0IJZ7EXa;

		[CompilerGenerated]
		private uint vRl0IdGllhs;

		public int Slot
		{
			[CompilerGenerated]
			get
			{
				return Apd0IJZ7EXa;
			}
			[CompilerGenerated]
			init
			{
				Apd0IJZ7EXa = value;
			}
		}

		public RivalVisualRepairTarget(long P_0, long P_1, long P_2, uint P_3, uint P_4, int P_5, uint P_6)
		{
			H8H0I5JA4DX = P_0;
			M8O0ILTanX1 = P_1;
			vc80I8dUKAs = P_2;
			ETn0IOpMCDO = P_3;
			lIv0IDmrqYT = P_4;
			Apd0IJZ7EXa = P_5;
			vRl0IdGllhs = P_6;
		}

		[SpecialName]
		[CompilerGenerated]
		public long Fkx0l1kvLRH()
		{
			return H8H0I5JA4DX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Wbj0lfVjaKm(long P_0)
		{
			H8H0I5JA4DX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long CpY0IbL8mbZ()
		{
			return M8O0ILTanX1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qrQ0IyRuSPG(long P_0)
		{
			M8O0ILTanX1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long OuF0IHDrMTr()
		{
			return vc80I8dUKAs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tZV0I04P3fs(long P_0)
		{
			vc80I8dUKAs = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint q5H0IuDe3dR()
		{
			return ETn0IOpMCDO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Xox0IKMY0J3(uint P_0)
		{
			ETn0IOpMCDO = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint pU80IGhhoEQ()
		{
			return lIv0IDmrqYT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void a9m0I67WjRn(uint P_0)
		{
			lIv0IDmrqYT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint P9Z0IxhlAwe()
		{
			return vRl0IdGllhs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void EXt0Ic7dcjH(uint P_0)
		{
			vRl0IdGllhs = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("RivalVisualRepairTarget");
			stringBuilder.Append(" { ");
			if (MOL0lT2eTP1(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool MOL0lT2eTP1(StringBuilder P_0)
		{
			P_0.Append("BattleAt = ");
			P_0.Append(Fkx0l1kvLRH().ToString());
			P_0.Append(", SceneRevision = ");
			P_0.Append(CpY0IbL8mbZ().ToString());
			P_0.Append(", SettledAt = ");
			P_0.Append(OuF0IHDrMTr().ToString());
			P_0.Append(", Round = ");
			P_0.Append(q5H0IuDe3dR().ToString());
			P_0.Append(", Rival = ");
			P_0.Append(pU80IGhhoEQ().ToString());
			P_0.Append(", Slot = ");
			P_0.Append(Slot.ToString());
			P_0.Append(", Species = ");
			P_0.Append(P9Z0IxhlAwe().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(RivalVisualRepairTarget P_0, RivalVisualRepairTarget P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(RivalVisualRepairTarget P_0, RivalVisualRepairTarget P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((EqualityComparer<long>.Default.GetHashCode(H8H0I5JA4DX) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(M8O0ILTanX1)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(vc80I8dUKAs)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(ETn0IOpMCDO)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(lIv0IDmrqYT)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Apd0IJZ7EXa)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(vRl0IdGllhs);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is RivalVisualRepairTarget)
			{
				return Equals((RivalVisualRepairTarget)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(RivalVisualRepairTarget P_0)
		{
			if (EqualityComparer<long>.Default.Equals(H8H0I5JA4DX, P_0.H8H0I5JA4DX) && EqualityComparer<long>.Default.Equals(M8O0ILTanX1, P_0.M8O0ILTanX1) && EqualityComparer<long>.Default.Equals(vc80I8dUKAs, P_0.vc80I8dUKAs) && EqualityComparer<uint>.Default.Equals(ETn0IOpMCDO, P_0.ETn0IOpMCDO) && EqualityComparer<uint>.Default.Equals(lIv0IDmrqYT, P_0.lIv0IDmrqYT) && EqualityComparer<int>.Default.Equals(Apd0IJZ7EXa, P_0.Apd0IJZ7EXa))
			{
				return EqualityComparer<uint>.Default.Equals(vRl0IdGllhs, P_0.vRl0IdGllhs);
			}
			return false;
		}

		[CompilerGenerated]
		public void gby0lAZJOpr(out long P_0, out long P_1, out long P_2, out uint P_3, out uint P_4, out int P_5, out uint P_6)
		{
			P_0 = Fkx0l1kvLRH();
			P_1 = CpY0IbL8mbZ();
			P_2 = OuF0IHDrMTr();
			P_3 = q5H0IuDe3dR();
			P_4 = pU80IGhhoEQ();
			P_5 = Slot;
			P_6 = P9Z0IxhlAwe();
		}

		static RivalVisualRepairTarget()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}





	[CompilerGenerated]
	private sealed class CallbackScope153_0
	{
		[StructLayout(LayoutKind.Auto)]
		internal struct AsyncCallbackStateMachine : IAsyncStateMachine
		{
			public int ClJK8aX1C5T;

			public AsyncTaskMethodBuilder BqhK8374cRF;

			public CallbackScope153_0 cmZK8Vag0xB;

			private CancellationTokenSource vqZK8lO8V1v;

			private long PykK8IREcU1;

			private QueryRank? hlMK8WuMqXj;

			private ConfiguredTaskAwaitable<QueryRank?>.ConfiguredTaskAwaiter qo6K8qIV8GU;

			private void MoveNext()
			{
				int num = ClJK8aX1C5T;
				CallbackScope153_0 callbackScope153_ = cmZK8Vag0xB;
				try
				{
					if (num != 0)
					{
						vqZK8lO8V1v = new CancellationTokenSource(220);
					}
					try
					{
						if (num != 0)
						{
							PykK8IREcU1 = Environment.TickCount64;
							hlMK8WuMqXj = null;
						}
						try
						{
							ConfiguredTaskAwaitable<QueryRank?>.ConfiguredTaskAwaiter awaiter;
							if (num != 0)
							{
								awaiter = callbackScope153_.nlX0IsJREbB.QueryCurrentOpponentRankAsync(callbackScope153_.sYl0ITxJyMO, vqZK8lO8V1v.Token).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = (ClJK8aX1C5T = 0);
									qo6K8qIV8GU = awaiter;
									BqhK8374cRF.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
							}
							else
							{
								awaiter = qo6K8qIV8GU;
								qo6K8qIV8GU = default(ConfiguredTaskAwaitable<QueryRank?>.ConfiguredTaskAwaiter);
								num = (ClJK8aX1C5T = -1);
							}
							QueryRank? result = awaiter.GetResult();
							hlMK8WuMqXj = result;
						}
						catch (OperationCanceledException)
						{
						}
						catch (Exception ex2)
						{
							VYhyUQLu0vq("异常 " + ex2.GetType().Name);
							goto end_IL_0035;
						}
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 3);
						defaultInterpolatedStringHandler.AppendLiteral("rival=");
						defaultInterpolatedStringHandler.AppendFormatted(callbackScope153_.sXG0IAixJ3W);
						defaultInterpolatedStringHandler.AppendLiteral(" rank=");
						defaultInterpolatedStringHandler.AppendFormatted((!hlMK8WuMqXj.HasValue) ? "无" : hlMK8WuMqXj.Value.RankLevel.ToString());
						defaultInterpolatedStringHandler.AppendLiteral(" ");
						defaultInterpolatedStringHandler.AppendLiteral("耗时=");
						defaultInterpolatedStringHandler = default(DefaultInterpolatedStringHandler);
						defaultInterpolatedStringHandler.AppendFormatted(Environment.TickCount64 - PykK8IREcU1);
						defaultInterpolatedStringHandler.AppendLiteral("ms");
						VYhyUQLu0vq(defaultInterpolatedStringHandler.ToStringAndClear());
						end_IL_0035:;
					}
					finally
					{
						if (num < 0 && vqZK8lO8V1v != null)
						{
							((IDisposable)vqZK8lO8V1v).Dispose();
						}
					}
				}
				catch (Exception exception)
				{
					ClJK8aX1C5T = -2;
					vqZK8lO8V1v = null;
					hlMK8WuMqXj = null;
					BqhK8374cRF.SetException(exception);
					return;
				}
				ClJK8aX1C5T = -2;
				vqZK8lO8V1v = null;
				hlMK8WuMqXj = null;
				BqhK8374cRF.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine P_0)
			{
				BqhK8374cRF.SetStateMachine(P_0);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
			{
				SetStateMachine(P_0);
			}

			static AsyncCallbackStateMachine()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		public BattleWatcher nlX0IsJREbB;

		public OpponentRankKey sYl0ITxJyMO;

		public uint sXG0IAixJ3W;

		static CallbackScope153_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope176_0
	{
		public List<string> rjR0I1yataW;
	}

	[CompilerGenerated]
	private sealed class CallbackScope189_0
	{
		public uint w8N0WHwneXD;

		static CallbackScope189_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope218_0
	{
		public int? z5d0WEkhjdK;

		public BattleWatcher Pdc0WugqYSN;

		public string NUu0WKFT61e;

		static CallbackScope218_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope341_0
	{
		public BattleWatcher jm10WGZqngk;

		public uint IWJ0W67yQAx;

		public uint EPW0WoTebMR;

		public byte[] xDw0WMiIElj;

		public int jJP0WS3fbEe;

		static CallbackScope341_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope398_0
	{
		public BattleWatcher rId0WcFkWiu;

		public bool mHu0Wr7mpYX;

		static CallbackScope398_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}


	[CompilerGenerated]
	private sealed class CallbackScope444_0
	{
		public TeamPet f6n0WtYib11;

		static CallbackScope444_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope485_0
	{
		public BattleWatcher ttk0WCQEHQV;

		public bool OW70Wh1f9He;

		static CallbackScope485_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope510_0
	{
		public BattleWatcher lrp0WA2nh72;

		public bool OfF0W19vh1p;

		static CallbackScope510_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope510_1
	{
		public Adf.Frame Tph0Wz0f1xe;

		public CallbackScope510_0 QBP0qbVc6TZ;

		static CallbackScope510_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope512_0
	{
		public BattleWatcher wdg0qgZ4sde;

		public uint OQj0qH0Vy48;

		public byte[] F790q04pgqh;

		static CallbackScope512_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope513_0
	{
		public CancellationToken qCm0qupuZQy;

		public BattleWatcher fcT0qKMvGYC;

		public uint kRg0qPiMtpq;

		public byte[] jij0qGOmU1e;

		public int zw30q6Zwboj;

		static CallbackScope513_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope533_0
	{


		public BattleWatcher fei0qSFviFO;

		public Adf.Frame YF80qxCrcY2;

		public uint blh0qcseBrN;

		static CallbackScope533_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope535_0
	{
		public PlayerProfile KiW0q55ETpn;

		static CallbackScope535_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope536_0
	{
		public byte[] j6v0q8Z2kId;

		static CallbackScope536_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}


	private readonly SocketTap _socketTap;

	private readonly BattleResponseTimeoutClassifier LnmywuX01rs;

	private readonly AdfSniffer W4FywKCsJTc;

	private readonly CombatModel jSnywPdjHxo;

	private readonly BattleEventRecorder UqhywG3sNBd;

	[CompilerGenerated]
	private readonly SharedQueryObservationCollector vcByw6nYVXo;

	private readonly CombatRules dKpywoERfBn;

	private readonly ConcurrentDictionary<uint, PlayerProfile> EugywMTtsUn;

	private readonly ConcurrentDictionary<uint, (ushort, long)> EyiywSwbF8h;

	private bool _hookActive;

	private static readonly bool kn3ywcCldQG;

	[CompilerGenerated]
	private Action<int>? uWhywrdToXQ;

	[CompilerGenerated]
	private CombatCatalog? NgUyw5r2Xgq;

	[CompilerGenerated]
	private readonly BattleBroadcast mWqywLrgcG3;

	private readonly object _stateLock;

	private bool _disposed;

	private BattleSnapshot? YebywDuE9PB;

	private long lMuywJZYaZS;

	private bool s2uywdLHTYm;

	private bool HnrywYrtMn5;

	[CompilerGenerated]
	private Action<BattleSnapshot>? PmGyw42f1pD;

	[CompilerGenerated]
	private readonly CombatModeFilter O6VywecB2gV;

	[CompilerGenerated]
	private Action<string>? usnywiJr8IL;

	[CompilerGenerated]
	private ushort j7qywFseqZT;

	[CompilerGenerated]
	private ushort I9Oyw74j4iM;

	[CompilerGenerated]
	private long MevywnlXUpm;

	private int ULvywawY4Si;

	[CompilerGenerated]
	private Action<ushort>? wOgyw3WaG6v;

	[CompilerGenerated]
	private Action<ushort, ushort>? J7LywVQZRGN;

	[CompilerGenerated]
	private long qcoywly2TF4;

	[CompilerGenerated]
	private long MQGywIVmfg3;

	[CompilerGenerated]
	private long KBRywWUIlgy;

	[CompilerGenerated]
	private long BsnywqMUEg7;

	[CompilerGenerated]
	private long QwZywvJUyUF;

	[CompilerGenerated]
	private int F9wywBT00fy;

	[CompilerGenerated]
	private long KsSywjvT8SA;

	[CompilerGenerated]
	private bool rsYywZK7LKW;

	[CompilerGenerated]
	private byte ahcywUClY7D;

	[CompilerGenerated]
	private uint qY7ywmDyfdh;

	[CompilerGenerated]
	private bool W86ywt5539S;

	[CompilerGenerated]
	private Action? J4uywwmfRMC;

	[CompilerGenerated]
	private long kiTywCGfTA9;

	private long _pendingSettledRankBattleStartedAt;

	private static readonly bool zQ7ywXaveXV;

	private static readonly bool fjRywRaQyVJ;

	private bool hP3ywNyhi6e;

	private long bC1yw2FOiKp;

	private int calyw9tQAkn;

	private static readonly bool udSywk9kQRS;

	[CompilerGenerated]
	private bool AsyywplpcdM;

	[CompilerGenerated]
	private Action<uint>? ijtywsLLBE7;

	[CompilerGenerated]
	private Action<uint, string, int>? ajvywTBM3AV;

	private bool KadywAbLidw;

	[CompilerGenerated]
	private bool onoyw13N7qo;

	private bool _hasLiveRankedOpponent;

	private readonly OpponentRankQueryGate _opponentRankQueryGate;

	private long k7GyCbb1onZ;

	private static readonly long QDJyCydSFZu;

	private readonly Queue<uint> _rivalRankQueue;

	private readonly Queue<(uint, long)> _sceneRankQueue;

	private long _lastRankQueryAt;

	private long _rankBudgetResetAt;

	private int _rankQueryBudget;

	private long _lastRankBackfillLogAt;

	private long OdXyCPNyEy2;

	private readonly Dictionary<uint, long> _rankQueryAttempts;

	private string GtoyC6yJfv1;

	private long SpqyCoptxrh;

	[CompilerGenerated]
	private long paqyCMMAxIc;

	[CompilerGenerated]
	private long W4RyCSj6Wkh;

	private readonly List<(uint, DelayReport)> A7YyCxhNWKB;

	[CompilerGenerated]
	private long a3JyCcEVBxc;

	[CompilerGenerated]
	private long VUoyCrEYxfe;

	[CompilerGenerated]
	private long TbZyC5ImaTq;

	[CompilerGenerated]
	private int V4WyCLghwrE;

	[CompilerGenerated]
	private string ov9yC8mlmQe;

	[CompilerGenerated]
	private long A9PyCO8GQxL;

	[CompilerGenerated]
	private long kLJyCDpJbhC;

	[CompilerGenerated]
	private long k2XyCJ33U3d;

	private bool Ow0yCdw8Fa8;

	[CompilerGenerated]
	private bool eWryCYfprmm;

	[CompilerGenerated]
	private bool AwQyC4hdB1f;

	[CompilerGenerated]
	private Action<string>? KUryCe668cA;

	private int jbeyCixJkqm;

	private int e4XyCFesvtF;

	private uint TBGyC7uI7ue;

	private bool YyYyCngwZlP;

	private uint? uPnyCaqUPuQ;

	private uint? U6FyC3OqeCI;

	private int Tt2yCVX1qMi;

	private uint? ivMyClKUo1w;

	private int hrZyCIJJLuL;

	private int AUeyCW4jT3j;

	private int fP9yCqKHdRH;

	private uint wvJyCvxJSHQ;

	private long ARFyCBRkagf;

	private EmergencyRequest P8hyCjwB2fH;

	private EmergencyRequest I5QyCZfsIVF;

	private int XXqyCUkfnXH;

	private readonly RoutineBattleOrigin OVpyCm3t4vh;

	private readonly RoutineBattleExecutionGuard b1fyCtHEtYp;

	[CompilerGenerated]
	private bool EBWyCwFlqDn;

	private long UtAyCCRrfn4;

	[CompilerGenerated]
	private Action<uint>? jWyyChfWx6b;

	[CompilerGenerated]
	private Action<uint, byte[]>? e1VyCXOgWFD;

	private byte[]? KriyCRql6uW;

	private (int, int) EfIyCQON66h;

	[CompilerGenerated]
	private readonly List<(int, int)> HP0yCNsJyB5;

	[CompilerGenerated]
	private readonly List<TeamPet> Ps4yC2gIpZX;

	private readonly object V4UyC92QbUG;

	private uint lLdyCkcfSVk;

	private long GOSyCpHwrsu;

	private long n29yCsky9C8;

	private DateTimeOffset lSqyCTL4L9T;

	private long zFoyCAYAIOY;

	[CompilerGenerated]
	private int PLNyC1Rka6V;

	[CompilerGenerated]
	private string TnryCfcXdEJ;

	[CompilerGenerated]
	private bool lVkyCz3SwcA;

	private readonly object oIHyhbfIQ0T;

	private bool SXUyhym2Meh;

	[CompilerGenerated]
	private bool rrFyhgnuvFd;

	[CompilerGenerated]
	private string VIhyhHLdwjx;

	private int xrdyh0HooAv;

	private int MHYyhEOsFCu;

	private long tSHyhugh5Yb;

	[CompilerGenerated]
	private ushort[]? yMnyhKviMm3;

	[CompilerGenerated]
	private long bpTyhPM8XoN;

	[CompilerGenerated]
	private Action<ushort[]>? mlcyhGOgTCT;

	public Action<string>? Log;

	private uint CmAyh66vOWd;

	private int BIyyhoFlpC1;

	[CompilerGenerated]
	private Action<uint, string>? wXWyhMNT1MV;

	[CompilerGenerated]
	private Action<Adf.Frame>? dKlyhSvAdX2;

	[CompilerGenerated]
	private Func<byte, uint, bool>? XjwyhxSA2jB;

	[CompilerGenerated]
	private long X3kyhcQH5LB;

	public CombatCatalog? Catalog
	{
		[CompilerGenerated]
		get
		{
			return NgUyw5r2Xgq;
		}
		[CompilerGenerated]
		private set
		{
			NgUyw5r2Xgq = value;
		}
	}

	public BattleBroadcast Broadcast
	{
		[CompilerGenerated]
		get
		{
			return mWqywLrgcG3;
		}
	}

	public BattleSnapshot? Snapshot => Volatile.Read(in YebywDuE9PB);

	public long SnapshotVersion => Volatile.Read(in lMuywJZYaZS);

	public CombatModeFilter Filter
	{
		[CompilerGenerated]
		get
		{
			return O6VywecB2gV;
		}
	}

	public ushort Scene
	{
		[CompilerGenerated]
		get
		{
			return j7qywFseqZT;
		}
		[CompilerGenerated]
		private set
		{
			j7qywFseqZT = value;
		}
	}

	public ushort SceneVersion
	{
		[CompilerGenerated]
		get
		{
			return I9Oyw74j4iM;
		}
		[CompilerGenerated]
		private set
		{
			I9Oyw74j4iM = value;
		}
	}

	public long SceneRevision
	{
		[CompilerGenerated]
		get
		{
			return MevywnlXUpm;
		}
		[CompilerGenerated]
		private set
		{
			MevywnlXUpm = value;
		}
	}

	public long RecoverOkAt
	{
		[CompilerGenerated]
		get
		{
			return qcoywly2TF4;
		}
		[CompilerGenerated]
		private set
		{
			qcoywly2TF4 = value;
		}
	}

	public long LastBattleAt
	{
		[CompilerGenerated]
		get
		{
			return MQGywIVmfg3;
		}
		[CompilerGenerated]
		private set
		{
			MQGywIVmfg3 = value;
		}
	}

	public long LastFrameAt
	{
		[CompilerGenerated]
		get
		{
			return KBRywWUIlgy;
		}
		[CompilerGenerated]
		private set
		{
			KBRywWUIlgy = value;
		}
	}

	public byte CurrentCombatType
	{
		get
		{
			if (!InBattle)
			{
				return LastCombatType;
			}
			return jSnywPdjHxo.State.CombatType;
		}
	}

	public long ActionAcks
	{
		[CompilerGenerated]
		get
		{
			return BsnywqMUEg7;
		}
		[CompilerGenerated]
		private set
		{
			BsnywqMUEg7 = value;
		}
	}

	public long ReadyAcks
	{
		[CompilerGenerated]
		get
		{
			return QwZywvJUyUF;
		}
		[CompilerGenerated]
		private set
		{
			QwZywvJUyUF = value;
		}
	}

	public int LastActionCode
	{
		[CompilerGenerated]
		get
		{
			return F9wywBT00fy;
		}
		[CompilerGenerated]
		private set
		{
			F9wywBT00fy = value;
		}
	}

	public long HealOkAt
	{
		[CompilerGenerated]
		get
		{
			return KsSywjvT8SA;
		}
		[CompilerGenerated]
		private set
		{
			KsSywjvT8SA = value;
		}
	}

	public int MyControlTurns => jSnywPdjHxo.State.MyActive?.Guard.Turns ?? 0;

	public int RivalControlTurns => jSnywPdjHxo.State.RivalActive?.Guard.Turns ?? 0;

	public bool LastBattleWild
	{
		[CompilerGenerated]
		get
		{
			return rsYywZK7LKW;
		}
		[CompilerGenerated]
		private set
		{
			rsYywZK7LKW = value;
		}
	}

	public byte LastCombatType
	{
		[CompilerGenerated]
		get
		{
			return ahcywUClY7D;
		}
		[CompilerGenerated]
		private set
		{
			ahcywUClY7D = value;
		}
	}

	public uint LastRivalId
	{
		[CompilerGenerated]
		get
		{
			return qY7ywmDyfdh;
		}
		[CompilerGenerated]
		private set
		{
			qY7ywmDyfdh = value;
		}
	}

	public bool LastBattleByRoutine
	{
		[CompilerGenerated]
		get
		{
			return W86ywt5539S;
		}
		[CompilerGenerated]
		private set
		{
			W86ywt5539S = value;
		}
	}

	public long BattleEndedAt
	{
		[CompilerGenerated]
		get
		{
			return kiTywCGfTA9;
		}
		[CompilerGenerated]
		private set
		{
			kiTywCGfTA9 = value;
		}
	}

	public bool AvoidBlacklistedLadder
	{
		[CompilerGenerated]
		get
		{
			return AsyywplpcdM;
		}
		[CompilerGenerated]
		set
		{
			AsyywplpcdM = value;
		}
	}

	public bool AbandonThisBattle => KadywAbLidw;

	public bool PreferPreBattleRank
	{
		[CompilerGenerated]
		get
		{
			return onoyw13N7qo;
		}
		[CompilerGenerated]
		set
		{
			onoyw13N7qo = value;
		}
	}

	public long ServerBattleClosedAt
	{
		[CompilerGenerated]
		get
		{
			return paqyCMMAxIc;
		}
		[CompilerGenerated]
		private set
		{
			paqyCMMAxIc = value;
		}
	}

	public long SettledRoutineBattle
	{
		[CompilerGenerated]
		get
		{
			return W4RyCSj6Wkh;
		}
		[CompilerGenerated]
		private set
		{
			W4RyCSj6Wkh = value;
		}
	}

	public long BattleStartedAt
	{
		[CompilerGenerated]
		get
		{
			return a3JyCcEVBxc;
		}
		[CompilerGenerated]
		private set
		{
			a3JyCcEVBxc = value;
		}
	}

	public long MyActedAt
	{
		[CompilerGenerated]
		get
		{
			return VUoyCrEYxfe;
		}
		[CompilerGenerated]
		private set
		{
			VUoyCrEYxfe = value;
		}
	}

	public long RoundResolvedAt
	{
		[CompilerGenerated]
		get
		{
			return TbZyC5ImaTq;
		}
		[CompilerGenerated]
		private set
		{
			TbZyC5ImaTq = value;
		}
	}

	public int LastStartCode
	{
		[CompilerGenerated]
		get
		{
			return V4WyCLghwrE;
		}
		[CompilerGenerated]
		private set
		{
			V4WyCLghwrE = value;
		}
	}

	public string LastStartMessage
	{
		[CompilerGenerated]
		get
		{
			return ov9yC8mlmQe;
		}
		[CompilerGenerated]
		private set
		{
			ov9yC8mlmQe = value;
		}
	}

	public long LastStartReplyAt
	{
		[CompilerGenerated]
		get
		{
			return A9PyCO8GQxL;
		}
		[CompilerGenerated]
		private set
		{
			A9PyCO8GQxL = value;
		}
	}

	public bool StartRefusedRecently
	{
		get
		{
			if (LastStartCode != 0)
			{
				return Environment.TickCount64 - LastStartReplyAt < 60000;
			}
			return false;
		}
	}

	public bool ServerBattleStuck
	{
		get
		{
			if (!InBattle && StartRefusedRecently && ServerBattleClosedAt < LastStartReplyAt)
			{
				return BattleRecovery.LooksStuckInBattle(LastStartCode, LastStartMessage);
			}
			return false;
		}
	}

	public long LastInjectAt
	{
		[CompilerGenerated]
		get
		{
			return kLJyCDpJbhC;
		}
		[CompilerGenerated]
		private set
		{
			kLJyCDpJbhC = value;
		}
	}

	public long MatchRequestAt
	{
		[CompilerGenerated]
		get
		{
			return k2XyCJ33U3d;
		}
		[CompilerGenerated]
		private set
		{
			_intimacyMatch = default;
			k2XyCJ33U3d = value;
		}
	}

	public bool CardProbeEnabled
	{
		[CompilerGenerated]
		get
		{
			return eWryCYfprmm;
		}
		[CompilerGenerated]
		set
		{
			eWryCYfprmm = value;
		}
	}

	public bool RecordFrames
	{
		[CompilerGenerated]
		get
		{
			return AwQyC4hdB1f;
		}
		[CompilerGenerated]
		set
		{
			AwQyC4hdB1f = value;
		}
	}

	public bool RoutineBattleLease => Volatile.Read(in XXqyCUkfnXH) > 0;

	public bool NativeOpeningPending
	{
		get
		{
			lock (_stateLock)
			{
				return OVpyCm3t4vh.NativeOpeningPending;
			}
		}
	}

	public bool NativeBattlePresentationProtected
	{
		get
		{
			lock (_stateLock)
			{
				return jLKytX7gMjn();
			}
		}
	}

	public bool CurrentBattleByRoutine
	{
		[CompilerGenerated]
		get
		{
			return EBWyCwFlqDn;
		}
		[CompilerGenerated]
		private set
		{
			EBWyCwFlqDn = value;
		}
	}

	public long BlockedBattleInjects => Interlocked.Read(in UtAyCCRrfn4);

	public byte? ForceCanCombat
	{
		get
		{
			return _socketTap.ForceCanCombat;
		}
		set
		{
			_socketTap.ForceCanCombat = value;
		}
	}

	public RemodelConfig? Remodel
	{
		get
		{
			return _socketTap.Remodel;
		}
		set
		{
			_socketTap.Remodel = value;
		}
	}

	public byte[]? SelfRoleRecord => Volatile.Read(in KriyCRql6uW);

	public bool ReplayInGameReady
	{
		get
		{
			if (_hookActive && _socketTap.LastUin != 0)
			{
				return _socketTap.CanInject;
			}
			return false;
		}
	}

	public uint MyUin => _socketTap.LastUin;

	public bool ReplayActive
	{
		get
		{
			return _socketTap.ReplayActive;
		}
		set
		{
			_socketTap.ReplayActive = value;
			LnmywuX01rs.A1yHqGprbJr();
			if (!value)
			{
				_socketTap.ReplayClear();
			}
		}
	}

	public int ReplayPending => _socketTap.ReplayPending;

	public int ReplayPings => Volatile.Read(in _socketTap.ReplayPings);

	public int PendingInbound => _socketTap.PendingInboundCount;

	public List<(int Index, int Species)> Team
	{
		[CompilerGenerated]
		get
		{
			return HP0yCNsJyB5;
		}
	}

	public List<TeamPet> TeamPets
	{
		[CompilerGenerated]
		get
		{
			return Ps4yC2gIpZX;
		}
	}

	public long TeamSnapshotRevision => Interlocked.Read(in GOSyCpHwrsu);

	public int Room
	{
		[CompilerGenerated]
		get
		{
			return PLNyC1Rka6V;
		}
		[CompilerGenerated]
		private set
		{
			PLNyC1Rka6V = value;
		}
	}

	public string MyNickname
	{
		[CompilerGenerated]
		get
		{
			return TnryCfcXdEJ;
		}
		[CompilerGenerated]
		private set
		{
			TnryCfcXdEJ = value;
		}
	}

	public bool SceneReady
	{
		[CompilerGenerated]
		get
		{
			return lVkyCz3SwcA;
		}
		[CompilerGenerated]
		private set
		{
			lVkyCz3SwcA = value;
		}
	}

	public bool CanInject
	{
		get
		{
			if (SceneReady)
			{
				return _socketTap.CanInject;
			}
			return false;
		}
	}

	public string InjectDiag => _socketTap.Diag;

	public bool IdleForInject => _socketTap.IdleMs >= 150;

	public int RealIsVip => _socketTap.RealIsVip;

	public int RoutineMutedFrames => _socketTap.RoutineMutedFrames;

	public bool SceneForgeActive => _socketTap.SceneForge?.Enabled ?? false;

	public string SceneForgeDiag
	{
		get
		{
			SceneReplyForge sceneForge = _socketTap.SceneForge;
			if (sceneForge == null)
			{
				return "relay=off";
			}
			return sceneForge.Diag;
		}
	}

	public CombatModel Model => jSnywPdjHxo;

	public SocketTap Tap => _socketTap;

	public bool InBattle
	{
		[CompilerGenerated]
		get
		{
			return rrFyhgnuvFd;
		}
		[CompilerGenerated]
		private set
		{
			rrFyhgnuvFd = value;
		}
	}

	public string LastError
	{
		[CompilerGenerated]
		get
		{
			return VIhyhHLdwjx;
		}
		[CompilerGenerated]
		private set
		{
			VIhyhHLdwjx = value;
		}
	}

	public long Frames
	{
		get
		{
			if (!_hookActive)
			{
				return W4FywKCsJTc.Frames;
			}
			return _socketTap.Frames;
		}
	}

	public long Packets
	{
		get
		{
			if (!_hookActive)
			{
				return W4FywKCsJTc.Packets;
			}
			return _socketTap.Bytes;
		}
	}

	public bool TapHooked => _hookActive;

	public string TapModule => _socketTap.ModuleName;

	public bool ResistRelayRunning => _socketTap.RelayRunning;

	public bool SwapFixEnabled
	{
		get
		{
			return _socketTap.SwapFixEnabled;
		}
		set
		{
			_socketTap.SwapFixEnabled = value;
		}
	}

	public long SwapFixHits => Interlocked.Read(in _socketTap.SwapFixHits);

	public ushort[]? LastTalent
	{
		[CompilerGenerated]
		get
		{
			return yMnyhKviMm3;
		}
		[CompilerGenerated]
		private set
		{
			yMnyhKviMm3 = value;
		}
	}

	public long LastTalentAt
	{
		[CompilerGenerated]
		get
		{
			return bpTyhPM8XoN;
		}
		[CompilerGenerated]
		private set
		{
			bpTyhPM8XoN = value;
		}
	}

	public Func<byte, uint, bool>? RecordFilter
	{
		[CompilerGenerated]
		get
		{
			return XjwyhxSA2jB;
		}
		[CompilerGenerated]
		set
		{
			XjwyhxSA2jB = value;
		}
	}

	public long LastSceneFrameAt
	{
		[CompilerGenerated]
		get
		{
			return X3kyhcQH5LB;
		}
		[CompilerGenerated]
		private set
		{
			X3kyhcQH5LB = value;
		}
	}

	public event Action<int>? VipStatusKnown
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = uWhywrdToXQ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref uWhywrdToXQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = uWhywrdToXQ;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref uWhywrdToXQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleSnapshot>? SnapshotChanged
	{
		[CompilerGenerated]
		add
		{
			Action<BattleSnapshot> action = PmGyw42f1pD;
			Action<BattleSnapshot> action2;
			do
			{
				action2 = action;
				Action<BattleSnapshot> value2 = (Action<BattleSnapshot>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref PmGyw42f1pD, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleSnapshot> action = PmGyw42f1pD;
			Action<BattleSnapshot> action2;
			do
			{
				action2 = action;
				Action<BattleSnapshot> value2 = (Action<BattleSnapshot>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref PmGyw42f1pD, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? Notice
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = usnywiJr8IL;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref usnywiJr8IL, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = usnywiJr8IL;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref usnywiJr8IL, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ushort>? SceneChanged
	{
		[CompilerGenerated]
		add
		{
			Action<ushort> action = wOgyw3WaG6v;
			Action<ushort> action2;
			do
			{
				action2 = action;
				Action<ushort> value2 = (Action<ushort>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref wOgyw3WaG6v, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ushort> action = wOgyw3WaG6v;
			Action<ushort> action2;
			do
			{
				action2 = action;
				Action<ushort> value2 = (Action<ushort>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref wOgyw3WaG6v, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ushort, ushort>? SceneRequested
	{
		[CompilerGenerated]
		add
		{
			Action<ushort, ushort> action = J7LywVQZRGN;
			Action<ushort, ushort> action2;
			do
			{
				action2 = action;
				Action<ushort, ushort> value2 = (Action<ushort, ushort>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref J7LywVQZRGN, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ushort, ushort> action = J7LywVQZRGN;
			Action<ushort, ushort> action2;
			do
			{
				action2 = action;
				Action<ushort, ushort> value2 = (Action<ushort, ushort>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref J7LywVQZRGN, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? VipHealRejected
	{
		[CompilerGenerated]
		add
		{
			Action action = J4uywwmfRMC;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref J4uywwmfRMC, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = J4uywwmfRMC;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref J4uywwmfRMC, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<uint>? BlacklistedLadderSkipped
	{
		[CompilerGenerated]
		add
		{
			Action<uint> action = ijtywsLLBE7;
			Action<uint> action2;
			do
			{
				action2 = action;
				Action<uint> value2 = (Action<uint>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ijtywsLLBE7, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<uint> action = ijtywsLLBE7;
			Action<uint> action2;
			do
			{
				action2 = action;
				Action<uint> value2 = (Action<uint>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ijtywsLLBE7, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<uint, string, int>? BlacklistQuotaExhausted
	{
		[CompilerGenerated]
		add
		{
			Action<uint, string, int> action = ajvywTBM3AV;
			Action<uint, string, int> action2;
			do
			{
				action2 = action;
				Action<uint, string, int> value2 = (Action<uint, string, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ajvywTBM3AV, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<uint, string, int> action = ajvywTBM3AV;
			Action<uint, string, int> action2;
			do
			{
				action2 = action;
				Action<uint, string, int> value2 = (Action<uint, string, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ajvywTBM3AV, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? EmergencyDetected
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = KUryCe668cA;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref KUryCe668cA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = KUryCe668cA;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref KUryCe668cA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<uint>? ReplayClientFrame
	{
		[CompilerGenerated]
		add
		{
			Action<uint> action = jWyyChfWx6b;
			Action<uint> action2;
			do
			{
				action2 = action;
				Action<uint> value2 = (Action<uint>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref jWyyChfWx6b, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<uint> action = jWyyChfWx6b;
			Action<uint> action2;
			do
			{
				action2 = action;
				Action<uint> value2 = (Action<uint>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref jWyyChfWx6b, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<uint, byte[]>? ReplayClientFrameBody
	{
		[CompilerGenerated]
		add
		{
			Action<uint, byte[]> action = e1VyCXOgWFD;
			Action<uint, byte[]> action2;
			do
			{
				action2 = action;
				Action<uint, byte[]> value2 = (Action<uint, byte[]>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref e1VyCXOgWFD, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<uint, byte[]> action = e1VyCXOgWFD;
			Action<uint, byte[]> action2;
			do
			{
				action2 = action;
				Action<uint, byte[]> value2 = (Action<uint, byte[]>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref e1VyCXOgWFD, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ushort[]>? TalentRefreshed
	{
		[CompilerGenerated]
		add
		{
			Action<ushort[]> action = mlcyhGOgTCT;
			Action<ushort[]> action2;
			do
			{
				action2 = action;
				Action<ushort[]> value2 = (Action<ushort[]>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref mlcyhGOgTCT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ushort[]> action = mlcyhGOgTCT;
			Action<ushort[]> action2;
			do
			{
				action2 = action;
				Action<ushort[]> value2 = (Action<ushort[]>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref mlcyhGOgTCT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<uint, string>? QqMismatch
	{
		[CompilerGenerated]
		add
		{
			Action<uint, string> action = wXWyhMNT1MV;
			Action<uint, string> action2;
			do
			{
				action2 = action;
				Action<uint, string> value2 = (Action<uint, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref wXWyhMNT1MV, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<uint, string> action = wXWyhMNT1MV;
			Action<uint, string> action2;
			do
			{
				action2 = action;
				Action<uint, string> value2 = (Action<uint, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref wXWyhMNT1MV, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Adf.Frame>? FrameIn
	{
		[CompilerGenerated]
		add
		{
			Action<Adf.Frame> action = dKlyhSvAdX2;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref dKlyhSvAdX2, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Adf.Frame> action = dKlyhSvAdX2;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref dKlyhSvAdX2, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	internal SharedNumericEnum KfSyUmrFNSE(bool P_0)
	{
		return LnmywuX01rs.ABkHq6T7FRj(P_0, !P_0 && _socketTap.mjPyhXUoxrj(), InBattle, Environment.TickCount64);
	}

	[SpecialName]
	[CompilerGenerated]
	internal SharedQueryObservationCollector GetQueryObservations()
	{
		return vcByw6nYVXo;
	}

	public BattleWatcher()
	{
		_socketTap = new SocketTap();
		LnmywuX01rs = new BattleResponseTimeoutClassifier();
		W4FywKCsJTc = new AdfSniffer();
		jSnywPdjHxo = new CombatModel();
		UqhywG3sNBd = new BattleEventRecorder();
		vcByw6nYVXo = new SharedQueryObservationCollector();
		EugywMTtsUn = new ConcurrentDictionary<uint, PlayerProfile>();
		EyiywSwbF8h = new ConcurrentDictionary<uint, (ushort, long)>();
		mWqywLrgcG3 = new BattleBroadcast();
		_stateLock = new object();
		O6VywecB2gV = new CombatModeFilter();
		AsyywplpcdM = true;
		onoyw13N7qo = true;
		_opponentRankQueryGate = new OpponentRankQueryGate();
		_rivalRankQueue = new Queue<uint>();
		_sceneRankQueue = new Queue<(uint, long)>();
		_rankQueryBudget = 30;
		_rankQueryAttempts = new Dictionary<uint, long>();
		GtoyC6yJfv1 = "";
		SpqyCoptxrh = -1L;
		A7YyCxhNWKB = new List<(uint, DelayReport)>();
		ov9yC8mlmQe = "";
		eWryCYfprmm = true;
		AwQyC4hdB1f = true;
		AUeyCW4jT3j = -1;
		fP9yCqKHdRH = -1;
		OVpyCm3t4vh = new RoutineBattleOrigin();
		b1fyCtHEtYp = new RoutineBattleExecutionGuard();
		HP0yCNsJyB5 = new List<(int, int)>();
		Ps4yC2gIpZX = new List<TeamPet>();
		V4UyC92QbUG = new object();
		TnryCfcXdEJ = "";
		oIHyhbfIQ0T = new object();
		VIhyhHLdwjx = "";
		dKpywoERfBn = new CombatRules(jSnywPdjHxo);
		_socketTap.RealVipKnown += delegate(int P_0)
		{
			uWhywrdToXQ?.Invoke(P_0);
		};
	}

	public bool NoReplySinceInject(int silentMs)
	{
		if (InBattle && LastInjectAt != 0L && LastFrameAt < LastInjectAt)
		{
			return Environment.TickCount64 - LastInjectAt >= silentMs;
		}
		return false;
	}

	public bool BattleSilent(int silentMs)
	{
		if (InBattle)
		{
			return Environment.TickCount64 - LastFrameAt > silentMs;
		}
		return false;
	}

	public BudState BudOf(bool mine, int index)
	{
		return dKpywoERfBn.BudOf(mine, index);
	}

	public string GangQiLabel(bool mine, int index)
	{
		return dKpywoERfBn.GangQiLabel(mine, index);
	}

	public int LayerOf(bool mine, int index)
	{
		return dKpywoERfBn.LayerOf(mine, index);
	}

	private static void kQwyUt57igo(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_avoid.log"), $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private static void vHOyUwWkMXo(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_ladder_count.log"), $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private static void rexyUCgYmaK(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_avoid.log"), $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private static void OBGyUhRLPLi(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_fast_ready.log"), $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private void JFDyUXHaen0()
	{
		if (!udSywk9kQRS || !zQ7ywXaveXV || !CurrentBattleByRoutine || !RoutineBattleLease)
			return;
		long startedAt = BattleStartedAt;
		long scheduledAt = Environment.TickCount64;
		OBGyUhRLPLi("开战包已到，150ms 后替客户端发 0x0B0002");
		Task.Run(async () =>
		{
			await Task.Delay(150);
			try
			{
				Lqxym1OfrsU(delegate
				{
					if (InBattle && CanInject && !_socketTap.ReplayActive && BattleStartedAt == startedAt && CurrentBattleByRoutine && RoutineBattleLease)
					{
						uint rivalUin = jSnywPdjHxo.RivalUin;
						_socketTap.tXQyX2ABgMF(P_0: false);
						KadywAbLidw = false;
						if (AvoidBlacklistedLadder && rivalUin != 0 && SharedBlacklist.Contains(rivalUin))
						{
							if (!BlacklistAvoidanceQuota.TryTake(out var usedAfter, out var limit))
							{
								rexyUCgYmaK($"避开 rival={rivalUin} 被每日配额拦住（已用 {usedAfter}/{limit}）→ 本局正常进行");
								Log?.Invoke($"天梯遇到屏蔽玩家 {rivalUin}，但今天已避让 {usedAfter}/{limit} 次，为避免禁赛本局正常进行");
								SharedBlacklist.TryDescribe(rivalUin, out var kind, out var reports);
								try
								{
									ajvywTBM3AV?.Invoke(rivalUin, kind, reports);
								}
								catch
								{
								}
							}
							else
							{
								KadywAbLidw = true;
								rexyUCgYmaK($"避开 rival={rivalUin} 依据=shared → 照常就绪但不出招（等作废）");
								Log?.Invoke($"天梯避开：对手 {rivalUin} 在屏蔽名单，本局放弃（不出招）");
								try
								{
									ijtywsLLBE7?.Invoke(rivalUin);
								}
								catch
								{
								}
							}
						}
						OkFyURVnQTF(rivalUin);
						bC1yw2FOiKp = Environment.TickCount64;
						bool flag = InjectRoutine(720898u, new byte[4]);
						OBGyUhRLPLi($"0x0B0002 -> {(flag ? "已发" : "被拦")} 距开战 {Environment.TickCount64 - scheduledAt}ms");
					}
					else
					{
						OBGyUhRLPLi($"跳过：inBattle={InBattle} canInject={CanInject}");
					}
				});
			}
			catch (Exception ex)
			{
				OBGyUhRLPLi("异常 " + ex.GetType().Name);
			}
		});
	}

	private void OkFyURVnQTF(uint P_0)
	{
		CallbackScope153_0 CS_0024_003C_003E8__locals6 = new CallbackScope153_0();
		CS_0024_003C_003E8__locals6.nlX0IsJREbB = this;
		CS_0024_003C_003E8__locals6.sXG0IAixJ3W = P_0;
		if (!PreferPreBattleRank || CS_0024_003C_003E8__locals6.sXG0IAixJ3W == 0 || !_hasLiveRankedOpponent || !CanInject)
		{
			return;
		}
		try
		{
			if (GetQueryObservations().GetCachedRank(MyUin, CS_0024_003C_003E8__locals6.sXG0IAixJ3W, Environment.TickCount64).HasValue)
			{
				return;
			}
		}
		catch
		{
		}
		CS_0024_003C_003E8__locals6.sYl0ITxJyMO = GetCurrentOpponentRankKey();
		Task.Run([AsyncStateMachine(typeof(CallbackScope153_0.AsyncCallbackStateMachine))] () =>
		{
			CallbackScope153_0.AsyncCallbackStateMachine stateMachine = default(CallbackScope153_0.AsyncCallbackStateMachine);
			stateMachine.BqhK8374cRF = AsyncTaskMethodBuilder.Create();
			stateMachine.cmZK8Vag0xB = CS_0024_003C_003E8__locals6;
			stateMachine.ClJK8aX1C5T = -1;
			stateMachine.BqhK8374cRF.Start(ref stateMachine);
			return stateMachine.BqhK8374cRF.Task;
		});
	}

	private static void VYhyUQLu0vq(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_prebattle_rank.log"), $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private static void AKdyUNqPAhO(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_load_probe.log"), $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private void W4OyU2xNvnX()
	{
		if (fjRywRaQyVJ)
		{
			hP3ywNyhi6e = false;
			calyw9tQAkn = 0;
			if (bC1yw2FOiKp == 0)
			{
				bC1yw2FOiKp = Environment.TickCount64;
			}
			AKdyUNqPAhO("我方 0x0B0002 已发，6 秒后探针（若仍无回包）");
			Task.Run(ObserveDelayedLoadAsync);
		}
	}

	private void w79yU9k6qV7()
	{
		if (!hP3ywNyhi6e && calyw9tQAkn == 0)
		{
			calyw9tQAkn = 2;
			AKdyUNqPAhO($"仅观察加载等待：inBattle={InBattle} routine={CurrentBattleByRoutine}；不发送动作");
		}
	}

	internal void rRkyUkX9J6L()
	{
		try
		{
			BattleSnapshot snapshot = Snapshot;
			if (snapshot == null || snapshot.Version == SpqyCoptxrh)
			{
				return;
			}
			SpqyCoptxrh = snapshot.Version;
			CallbackScope176_0 P_ = new CallbackScope176_0
			{
				rjR0I1yataW = new List<string>()
			};
			bFfytSVwDE2("我方", snapshot.State.MySpirits, ref P_);
			bFfytSVwDE2("对方", snapshot.State.RivalSpirits, ref P_);
			string text = string.Join("\n", P_.rjR0I1yataW);
			if (!(text == GtoyC6yJfv1))
			{
				GtoyC6yJfv1 = text;
				if (P_.rjR0I1yataW.Count != 0)
				{
					ClientTraceLogs.gRygxTKR8Da($"{DateTime.Now:HH:mm:ss.fff} round={snapshot.State.Round}{Environment.NewLine}" + string.Join(Environment.NewLine, P_.rjR0I1yataW) + Environment.NewLine);
				}
			}
		}
		catch
		{
		}
	}

	private static void TraceRankBackfill(string P_0)
	{
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_backfill.log"), $"{DateTime.Now:HH:mm:ss.fff} {P_0}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private void EnqueueRivalRankQuery(uint P_0)
	{
		if (P_0 != 0 && !_rivalRankQueue.Contains(P_0))
		{
			if (_rivalRankQueue.Count >= 32)
			{
				_rivalRankQueue.Dequeue();
			}
			_rivalRankQueue.Enqueue(P_0);
		}
	}

	internal DelayReport[] Q97yUA6jd7N(uint P_0)
	{
		CallbackScope189_0 CS_0024_003C_003E8__locals3 = new CallbackScope189_0();
		CS_0024_003C_003E8__locals3.w8N0WHwneXD = P_0;
		if (CS_0024_003C_003E8__locals3.w8N0WHwneXD == 0)
		{
			return Array.Empty<DelayReport>();
		}
		lock (_stateLock)
		{
			return (from entry in A7YyCxhNWKB
				where entry.Item1 == CS_0024_003C_003E8__locals3.w8N0WHwneXD
				select entry.Item2).ToArray();
		}
	}

	public void ForceEndBattle(string reason, int? expectedGeneration = null)
	{
		CallbackScope218_0 CS_0024_003C_003E8__locals13 = new CallbackScope218_0();
		CS_0024_003C_003E8__locals13.z5d0WEkhjdK = expectedGeneration;
		CS_0024_003C_003E8__locals13.Pdc0WugqYSN = this;
		CS_0024_003C_003E8__locals13.NUu0WKFT61e = reason;
		if (!InBattle)
		{
			return;
		}
		Lqxym1OfrsU(delegate
		{
			if (!CS_0024_003C_003E8__locals13.z5d0WEkhjdK.HasValue || CS_0024_003C_003E8__locals13.Pdc0WugqYSN.Broadcast.Generation == CS_0024_003C_003E8__locals13.z5d0WEkhjdK.Value)
			{
				CS_0024_003C_003E8__locals13.Pdc0WugqYSN.InBattle = false;
				CS_0024_003C_003E8__locals13.Pdc0WugqYSN.GetQueryObservations().MRxyQiYLJcy();
				CS_0024_003C_003E8__locals13.Pdc0WugqYSN.dKpywoERfBn.Delay.Stop();
				CS_0024_003C_003E8__locals13.Pdc0WugqYSN.BattleEndedAt = Environment.TickCount64;
				CS_0024_003C_003E8__locals13.Pdc0WugqYSN.Log?.Invoke("battle force-end: " + CS_0024_003C_003E8__locals13.NUu0WKFT61e);
				CS_0024_003C_003E8__locals13.Pdc0WugqYSN.s2uywdLHTYm = true;
			}
		});
	}

	internal bool CanContinueMatch(uint account, bool elementMode)
	{
		lock (_stateLock)
		{
			if (account == 0 || account != MyUin || !SceneReady || InBattle || Ow0yCdw8Fa8 ||
				ServerBattleStuck || ReplayActive || RoutineBattleLease)
				return false;

			return elementMode || !_socketTap.zVayX32KjZo();
		}
	}

	internal EmergencyActionWindow? qE8yUfep33I(int P_0, ushort P_1, int P_2 = 0)
	{
		lock (_stateLock)
		{
			bool flag = _disposed || !InBattle || !SceneReady || jSnywPdjHxo.Finished != 0 || _socketTap.ReplayActive || CurrentBattleByRoutine || RoutineBattleLease || jSnywPdjHxo.MyActiveIndex != P_0;
			if (!flag)
			{
				bool flag2 = ((P_0 < 1 || P_0 > 6) ? true : false);
				flag = flag2;
			}
			uint p_;
			if (!flag)
			{
				SpiritState myActive = jSnywPdjHxo.MyActive;
				if (myActive != null && myActive.Hp > 0 && !myActive.Died)
				{
					p_ = 0u;
					if (P_2 != 0)
					{
						if (P_2 >= 1 && P_2 <= 6 && 0 == 0 && P_2 != P_0)
						{
							SpiritState spiritState = CombatModel.Find(jSnywPdjHxo.MySpirits, P_2);
							if (spiritState != null && spiritState.Id != 0 && spiritState.Hp > 0 && !spiritState.Died)
							{
								p_ = spiritState.Id;
								goto IL_01be;
							}
						}
						return null;
					}
					if (P_1 != 0 && myActive.SkillIds.Contains(P_1))
					{
						goto IL_01be;
					}
					return null;
				}
			}
			return null;
			IL_01be:
			return new EmergencyActionWindow(Broadcast.Generation, jSnywPdjHxo.Round, YyYyCngwZlP && TBGyC7uI7ue == jSnywPdjHxo.Round, uPnyCaqUPuQ == jSnywPdjHxo.Round, (P_2 == 0) ? jSnywPdjHxo.State.Bar.CanAttack : jSnywPdjHxo.State.Bar.CanChangeSpirit, jSnywPdjHxo.MyUin, jSnywPdjHxo.RivalUin, p_);
		}
	}

	public bool InjectRaw(uint cmd, byte[] body, uint serial = 0u, string origin = "raw")
	{
		lock (_stateLock)
		{
			if (!BattlePacketPolicy.RoutineMaySend(cmd, InBattle, nA2ytN8a8YU(), OVpyCm3t4vh.NativeOpeningPending))
			{
				HVMym8r3kMw(cmd);
				return false;
			}
			if (RoutineBattleOrigin.IsOpening(cmd))
			{
				OVpyCm3t4vh.NativeOpening(cmd);
			}
			return m1MyUzcGdUP(cmd, body, serial, origin);
		}
	}

	private bool m1MyUzcGdUP(uint P_0, byte[] P_1, uint P_2, string P_3)
	{
		bool flag = _socketTap.Inject(P_0, P_1, P_2, sceneOnly: false, P_3);
		if (flag)
		{
			LastInjectAt = Environment.TickCount64;
			if (P_0 == 720897)
			{
				Ow0yCdw8Fa8 = true;
				MatchRequestAt = LastInjectAt;
			}
		}
		return flag;
	}

	internal string FVAymbc6dCD(int P_0, ushort P_1, BattleSnapshot P_2, long P_3 = 0L)
	{
		string result;
		lock (_stateLock)
		{
			EmergencyRequest p_ = iIUymGGAnvX(P_0, P_1, P_3);
			if (JBAymy4eBfM())
			{
				if (!P_2.InBattle || P_2.BroadcastGeneration != p_.t0Z0lyfX5kS() || P_2.State.Round != p_.uoV0l0Hfs7t())
				{
					result = Fd4ym6PNR18(p_, "对局或回合已变化，本次未提交，请确认后重新点击");
				}
				else if (jSnywPdjHxo.MyActiveIndex == P_0)
				{
					uint p_2 = p_.uoV0l0Hfs7t();
					OhXymgxsL8S(p_2, P_0);
					SpiritState spiritState = CombatModel.Find(jSnywPdjHxo.MySpirits, P_0);
					result = ((spiritState == null || spiritState.Id == 0 || spiritState.Hp <= 0 || spiritState.Died || P_1 == 0 || !spiritState.SkillIds.Contains(P_1)) ? Fd4ym6PNR18(p_, "所选宠物或技能当前不可用") : b0LymSker7b(p_));
				}
				else
				{
					result = Fd4ym6PNR18(p_, "请先点换宠，确认目标上场后再点技能");
				}
			}
			else
			{
				result = Fd4ym6PNR18(p_, "当前无法应急出招");
			}
		}
		return result;
	}

	private bool JBAymy4eBfM()
	{
		if (!_disposed && InBattle && CanInject && !CurrentBattleByRoutine && !RoutineBattleLease)
		{
			return !_socketTap.ReplayActive;
		}
		return false;
	}

	private bool OhXymgxsL8S(uint P_0, int P_1)
	{
		if (YyYyCngwZlP && AUeyCW4jT3j == Broadcast.Generation && ivMyClKUo1w == P_0 && jSnywPdjHxo.Round == P_0 && U6FyC3OqeCI != P_0 && hrZyCIJJLuL == P_1 && Tt2yCVX1qMi == P_1 && jSnywPdjHxo.MyActiveIndex == P_1)
		{
			return jSnywPdjHxo.State.Bar.CanAttack;
		}
		return false;
	}

	private bool QDcymH1eWgy(EmergencyRequest P_0)
	{
		if (P_0.t4S0VTdC0p4() == ARFyCBRkagf && P_0.t0Z0lyfX5kS() == Broadcast.Generation)
		{
			return P_0.uoV0l0Hfs7t() == jSnywPdjHxo.Round;
		}
		return false;
	}

	private bool a1Iym0kZPbL(uint P_0, bool P_1)
	{
		if (YyYyCngwZlP)
		{
			return P_0 == TBGyC7uI7ue || P_1;
		}
		return false;
	}

	private void tTBymEdkVqA(uint P_0, int P_1)
	{
		uPnyCaqUPuQ = P_0;
		Tt2yCVX1qMi = 0;
		AUeyCW4jT3j = Broadcast.Generation;
		ivMyClKUo1w = P_0;
		hrZyCIJJLuL = P_1;
	}

	private void K1pymuqHb0E()
	{
		ivMyClKUo1w = null;
		hrZyCIJJLuL = 0;
		AUeyCW4jT3j = -1;
	}

	private void oFTymKIPZwy(bool P_0)
	{
		fP9yCqKHdRH = Broadcast.Generation;
		wvJyCvxJSHQ = jSnywPdjHxo.Round;
		ARFyCBRkagf++;
		uPnyCaqUPuQ = (U6FyC3OqeCI = null);
		Tt2yCVX1qMi = 0;
		P8hyCjwB2fH = (I5QyCZfsIVF = default(EmergencyRequest));
		K1pymuqHb0E();
		if (P_0)
		{
			YyYyCngwZlP = false;
			TBGyC7uI7ue = 0u;
		}
	}

	private void Pu9ymPjTGBI()
	{
		if (fP9yCqKHdRH == Broadcast.Generation)
		{
			if (wvJyCvxJSHQ != jSnywPdjHxo.Round)
			{
				oFTymKIPZwy(P_0: false);
			}
		}
		else
		{
			oFTymKIPZwy(P_0: true);
		}
	}

	private EmergencyRequest iIUymGGAnvX(int P_0, ushort P_1, long P_2)
	{
		Pu9ymPjTGBI();
		EmergencyRequest emergencyRequest = (P8hyCjwB2fH = new EmergencyRequest(++ARFyCBRkagf, P_2, Broadcast.Generation, jSnywPdjHxo.Round, P_0, P_1));
		CsfymoiGiO5("request", emergencyRequest);
		return emergencyRequest;
	}

	private string Fd4ym6PNR18(EmergencyRequest P_0, string P_1)
	{
		CsfymoiGiO5("result", P_0, P_1);
		return P_1;
	}

	private void CsfymoiGiO5(string phase, EmergencyRequest P_1, string? P_2 = null, byte? P_3 = null, int? P_4 = null, FightAck? P_5 = null, int? P_6 = null)
	{
		try
		{
			BattleEventRecorder uqhywG3sNBd = UqhywG3sNBd;
			CombatModel p_ = jSnywPdjHxo;
			(string, object) tuple = ("phase", phase);
			(string, object) tuple2 = ("generation", Broadcast.Generation);
			(string, object) tuple3 = ("token", P_1.t4S0VTdC0p4());
			(string, object) tuple4 = ("currentToken", ARFyCBRkagf);
			(string, object) tuple5 = ("uiRequest", P_1.Lyo0Vff921G());
			(string, object) tuple6 = ("requestGeneration", P_1.t0Z0lyfX5kS());
			(string, object) tuple7 = ("requestRound", P_1.uoV0l0Hfs7t());
			(string, object) tuple8 = ("slot", P_1.g2V0lKD7IO0());
			(string, object) tuple9 = ("skill", P_1.SYJ0l6UDvRw());
			(string, object) tuple10 = ("type", P_3);
			(string, object) tuple11 = ("inBattle", InBattle);
			(string, object) tuple12 = ("canInject", CanInject);
			(string, object) tuple13 = ("sceneReady", SceneReady);
			(string, object) tuple14 = ("routine", CurrentBattleByRoutine);
			(string, object) tuple15 = ("lease", RoutineBattleLease);
			(string, object) tuple16 = ("replay", _socketTap.ReplayActive);
			(string, object) tuple17 = ("readySeen", YyYyCngwZlP);
			(string, object) tuple18 = ("readyRound", TBGyC7uI7ue);
			(string, object) tuple19 = ("submittedRound", uPnyCaqUPuQ);
			(string, object) tuple20 = ("skillSubmittedRound", U6FyC3OqeCI);
			(string, object) tuple21 = ("active", jSnywPdjHxo.MyActiveIndex);
			(string, object) tuple22 = ("bar", jSnywPdjHxo.State.Bar.Raw);
			(string, object) tuple23 = ("confirmed", Tt2yCVX1qMi);
			(string, object) tuple24 = ("followupRound", ivMyClKUo1w);
			(string, object) tuple25 = ("followupSlot", hrZyCIJJLuL);
			(string, object) tuple26 = ("result", P_2);
			(string, object) tuple27 = ("code", P_4);
			(string, object) tuple28 = ("ackType", P_5?.ReqType);
			(string, object) tuple29 = ("ackIndex", P_5?.SpiritIndex);
			(string, object) tuple30 = ("ackSkillSlot", P_5?.SkillIndex);
			(string, object) tuple31 = ("ackPp", P_5?.PpLeft);
			(string, object) tuple32 = ("ackPaired", false);
			(string, object) tuple33 = ("observedIndex", P_6);
			bool flag = ((phase == "sent" || phase == "native_sent") ? true : false);
			uqhywG3sNBd.AhLgSDL2DLM(p_, ExceptionDiagnostics.SFPgxqJyY4E(tuple, tuple2, tuple3, tuple4, tuple5, tuple6, tuple7, tuple8, tuple9, tuple10, tuple11, tuple12, tuple13, tuple14, tuple15, tuple16, tuple17, tuple18, tuple19, tuple20, tuple21, tuple22, tuple23, tuple24, tuple25, tuple26, tuple27, tuple28, tuple29, tuple30, tuple31, tuple32, tuple33, ("localWriteOnly", flag)));
		}
		catch
		{
		}
	}

	internal string IlJymM1bSSa(int P_0, long P_1 = 0L)
	{
		lock (_stateLock)
		{
			EmergencyRequest emergencyRequest = iIUymGGAnvX(P_0, 0, P_1);
			if (!JBAymy4eBfM())
			{
				return Fd4ym6PNR18(emergencyRequest, "当前无法应急换宠");
			}
			uint round = jSnywPdjHxo.Round;
			if (uPnyCaqUPuQ == round)
			{
				return Fd4ym6PNR18(emergencyRequest, "本回合已提交应急操作，请等待游戏确认");
			}
			int myActiveIndex = jSnywPdjHxo.MyActiveIndex;
			if (myActiveIndex >= 1 && myActiveIndex <= 6 && jSnywPdjHxo.State.Bar.CanChangeSpirit)
			{
				if (P_0 >= 1 && P_0 <= 6 && 0 == 0 && P_0 != myActiveIndex)
				{
					SpiritState spiritState = CombatModel.Find(jSnywPdjHxo.MySpirits, P_0);
					if (spiritState != null && spiritState.Id != 0 && spiritState.Hp > 0 && !spiritState.Died)
					{
						if (nbHymrL8M7x(2, myActiveIndex, (uint)P_0))
						{
							tTBymEdkVqA(round, P_0);
							I5QyCZfsIVF = emergencyRequest;
							CsfymoiGiO5("sent", emergencyRequest, null, (byte)2);
							Log?.Invoke($"emergency swap from={myActiveIndex} to={P_0} round={round + 1} playback=client");
							return Fd4ym6PNR18(emergencyRequest, $"已发送换上 {P_0} 号宠物的请求，等待游戏确认");
						}
						return Fd4ym6PNR18(emergencyRequest, "换宠请求发送失败，可重试");
					}
				}
				return Fd4ym6PNR18(emergencyRequest, "请选择存活的后排宠物");
			}
			return Fd4ym6PNR18(emergencyRequest, "当前无法换宠");
		}
	}

	private string b0LymSker7b(EmergencyRequest P_0)
	{
		if (!QDcymH1eWgy(P_0))
		{
			return Fd4ym6PNR18(P_0, "请求已替代或回合已变化，本次未提交");
		}
		if (!nbHymrL8M7x(1, P_0.g2V0lKD7IO0(), P_0.SYJ0l6UDvRw()))
		{
			return Fd4ym6PNR18(P_0, (uPnyCaqUPuQ == P_0.uoV0l0Hfs7t()) ? "换宠请求已发送，补招发送失败，可人工重试" : "技能发送失败，可重试");
		}
		V4Lymx22jlQ(P_0.uoV0l0Hfs7t());
		dKpywoERfBn.SpiritLure.NoteRequestedUse((byte)P_0.g2V0lKD7IO0(), P_0.SYJ0l6UDvRw());
		dKpywoERfBn.Morpheus.NoteRequestedUse((byte)P_0.g2V0lKD7IO0(), P_0.SYJ0l6UDvRw());
		I5QyCZfsIVF = P_0;
		CsfymoiGiO5("sent", P_0, null, (byte)1);
		Log?.Invoke($"emergency skill pet={P_0.g2V0lKD7IO0()} skill=0x{P_0.SYJ0l6UDvRw():X} round={P_0.uoV0l0Hfs7t() + 1} playback=client");
		return Fd4ym6PNR18(P_0, "技能请求已发送，等待游戏结算（不代表服务端已接受）");
	}

	private void V4Lymx22jlQ(uint P_0)
	{
		uPnyCaqUPuQ = (U6FyC3OqeCI = P_0);
		K1pymuqHb0E();
	}

	private void QVtymcvGue6(int P_0, uint P_1)
	{
		if (InBattle && !CurrentBattleByRoutine && !RoutineBattleLease && !_socketTap.ReplayActive)
		{
			Pu9ymPjTGBI();
			ARFyCBRkagf++;
			V4Lymx22jlQ(jSnywPdjHxo.Round);
			EmergencyRequest emergencyRequest = new EmergencyRequest(ARFyCBRkagf, 0L, Broadcast.Generation, jSnywPdjHxo.Round, P_0, (ushort)((P_1 <= 65535) ? ((ushort)P_1) : 0));
			P8hyCjwB2fH = (I5QyCZfsIVF = emergencyRequest);
			CsfymoiGiO5("native_sent", emergencyRequest, "normal_game_request", (byte)1);
		}
	}

	private bool nbHymrL8M7x(byte P_0, int P_1, uint P_2)
	{
		bool flag = !JBAymy4eBfM();
		if (!flag)
		{
			bool flag2 = (uint)(P_0 - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return false;
		}
		byte[] p_ = CombatCodec.EncodeReqFight(P_0, (byte)P_1, P_2);
		return m1MyUzcGdUP(720899u, p_, 1297630810u, "manual_emergency");
	}

	internal bool z2eym50wUFa(uint P_0, byte[] P_1, uint P_2)
	{
		bool result = false;
		lock (_stateLock)
		{
			int num = ((P_0 == 720899 && P_1.Length == 6 && P_1[0] == 4) ? 1 : 0);
			int num2;
			if (P_0 == 720899 && P_1.Length == 6 && P_1[0] == 2)
			{
				byte b = P_1[1];
				if (b >= 1 && b <= 6 && P_1[2] == 0 && P_1[3] == 0 && P_1[4] == 0)
				{
					b = P_1[5];
					num2 = ((b >= 1 && b <= 6) ? 1 : 0);
					goto IL_00e2;
				}
			}
			num2 = 0;
			goto IL_00e2;
			IL_00e2:
			bool flag = (byte)num2 != 0;
			result = (num != 0 || flag || P_0 == 720902) && (!InBattle || RoutineAutoEscape.MayEscape(CurrentBattleByRoutine, CurrentCombatType)) && m1MyUzcGdUP(P_0, P_1, P_2, "recovery");
		}
		return result;
	}

	[SpecialName]
	private bool jLKytX7gMjn()
	{
		return b1fyCtHEtYp.PpDHM6uZn4T(new RoutineBattleStamp(BattleStartedAt, Broadcast.Generation, jSnywPdjHxo.MyUin), InBattle, _socketTap.ReplayActive);
	}

	private void g6UymLGDkEZ(string P_0)
	{
		if (Interlocked.Exchange(ref _socketTap.RoutineMuteUntil, 0L) > Environment.TickCount64)
		{
			ExceptionDiagnostics.neggxWHy6IB("routine_presentation_released", ExceptionDiagnostics.SFPgxqJyY4E(("reason", P_0), ("generation", Broadcast.Generation), ("inBattle", InBattle), ("mutedFrames", _socketTap.RoutineMutedFrames)));
		}
	}

	[SpecialName]
	private bool nA2ytN8a8YU()
	{
		if (RoutineBattleLease)
		{
			if (InBattle)
			{
				return CurrentBattleByRoutine;
			}
			return true;
		}
		return false;
	}

	public IDisposable TakeRoutineBattleLease()
	{
		Interlocked.Increment(ref XXqyCUkfnXH);
		return new WatcherSubscription(this);
	}

	public bool InjectRoutine(uint cmd, byte[] body, uint serial = 0u)
	{
		bool flag;
		lock (_stateLock)
		{
			flag = KadywAbLidw;
			if (flag)
			{
				bool flag2 = ((cmd == 720899 || cmd == 720902) ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				if (!BattlePacketPolicy.RoutineMaySend(cmd, InBattle, nA2ytN8a8YU(), OVpyCm3t4vh.NativeOpeningPending))
				{
					HVMym8r3kMw(cmd);
					flag = false;
				}
				else if (!InBattle || !RoutineBattleOrigin.IsOpening(cmd))
				{
					long num = tNcymO3lcdk(cmd, body);
					if (RoutineBattleOrigin.IsOpening(cmd) && num == 0)
					{
						HVMym8r3kMw(cmd);
						flag = false;
					}
					else
					{
						bool flag3 = m1MyUzcGdUP(cmd, body, serial, "routine");
						if (!flag3)
						{
							OVpyCm3t4vh.Failed(num);
						}
						flag = flag3;
					}
				}
				else
				{
					HVMym8r3kMw(cmd);
					flag = false;
				}
			}
			else
			{
				kQwyUt57igo($"本局已放弃，拦下发帧 0x{cmd:X6}");
				flag = false;
			}
		}
		return flag;
	}

	public bool InjectRoutineFrame(byte[] frame)
	{
		lock (_stateLock)
		{
			if (EO5ymJwVxre(frame))
			{
				uint num = BinaryPrimitives.ReadUInt32BigEndian(frame.AsSpan(4));
				if (!BattlePacketPolicy.RoutineMaySend(num, InBattle, nA2ytN8a8YU(), OVpyCm3t4vh.NativeOpeningPending))
				{
					HVMym8r3kMw(num);
					return false;
				}
				long num2 = tNcymO3lcdk(num, frame.AsSpan(20));
				if (RoutineBattleOrigin.IsOpening(num) && num2 == 0)
				{
					HVMym8r3kMw(num);
					return false;
				}
				bool flag = t4kymdBIEam(frame, "routine_frame");
				if (!flag)
				{
					OVpyCm3t4vh.Failed(num2);
				}
				return flag;
			}
			return false;
		}
	}

	private void HVMym8r3kMw(uint P_0, string? P_1 = null)
	{
		Interlocked.Increment(ref UtAyCCRrfn4);
		string text = P_1 ?? BattlePacketPolicy.Why(P_0, InBattle, nA2ytN8a8YU(), OVpyCm3t4vh.NativeOpeningPending);
		Log?.Invoke("battle-inject blocked: " + text);
		try
		{
			File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_battle.log"), DateTime.Now.ToString("HH:mm:ss.fff ") + "battle-inject blocked: " + text + Environment.NewLine);
		}
		catch
		{
		}
	}

	private long tNcymO3lcdk(uint P_0, ReadOnlySpan<byte> P_1)
	{
		byte b = (byte)(P_0 switch
		{
			722514u => 21u, 
			722201u => 17u, 
			_ => 0u, 
		});
		byte b2 = b;
		uint rival = 0u;
		if (P_0 == 720897 && P_1.Length == 9)
		{
			b2 = P_1[0];
			rival = BinaryPrimitives.ReadUInt32BigEndian(P_1.Slice(1, P_1.Length - 1));
		}
		if (!RoutineBattleOrigin.IsOpening(P_0) || b2 == 0)
		{
			return 0L;
		}
		return OVpyCm3t4vh.RoutineOpening(P_0, RoutineBattleLease, b2, rival, MyUin);
	}

	internal bool AO2ymDGmeBl(byte[] P_0, uint P_1, RoutineBattleStamp P_2)
	{
		bool result;
		lock (_stateLock)
		{
			RoutineBattleStamp p_ = new RoutineBattleStamp(BattleStartedAt, Broadcast.Generation, MyUin);
			if (!_disposed && CanInject && P_0.Length == 6 && RoutineEscapeEligibility.cllHoR3eZrh(P_2, p_, InBattle, RoutineBattleLease, CurrentBattleByRoutine, CurrentCombatType, _socketTap.ReplayActive, OVpyCm3t4vh.NativeOpeningPending))
			{
				result = InjectRoutine(720899u, P_0, P_1) && InjectRoutine(720902u, CombatCodec.EncodeMovieEnd(), P_1);
			}
			else
			{
				HVMym8r3kMw(720899u, "例程原局身份已变化或连接不可用，不发送旧动作/动画结束");
				result = false;
			}
		}
		return result;
	}

	public bool InjectBatch(IReadOnlyList<(uint Cmd, byte[] Body, uint Serial)> frames)
	{
		lock (_stateLock)
		{
			foreach (var frame in frames)
			{
				if (!BattlePacketPolicy.RoutineMaySend(frame.Cmd, InBattle, nA2ytN8a8YU(), OVpyCm3t4vh.NativeOpeningPending))
				{
					HVMym8r3kMw(frame.Cmd);
					return false;
				}
			}
			foreach (var frame2 in frames)
			{
				if (RoutineBattleOrigin.IsOpening(frame2.Cmd))
				{
					OVpyCm3t4vh.NativeOpening(frame2.Cmd);
				}
			}
			return _socketTap.InjectBatch(frames);
		}
	}

	private static bool EO5ymJwVxre(byte[]? P_0)
	{
		if (P_0 != null && P_0.Length >= 20 && P_0[0] == 149 && P_0[1] == 39)
		{
			return P_0.Length == 20 + BinaryPrimitives.ReadUInt16BigEndian(P_0.AsSpan(18));
		}
		return false;
	}

	public bool InjectFrame(byte[] frame, string origin = "frame")
	{
		lock (_stateLock)
		{
			if (!EO5ymJwVxre(frame))
			{
				return false;
			}
			uint num = BinaryPrimitives.ReadUInt32BigEndian(frame.AsSpan(4));
			if (!BattlePacketPolicy.RoutineMaySend(num, InBattle, nA2ytN8a8YU(), OVpyCm3t4vh.NativeOpeningPending))
			{
				HVMym8r3kMw(num);
				return false;
			}
			if (RoutineBattleOrigin.IsOpening(num))
			{
				OVpyCm3t4vh.NativeOpening(num);
			}
			return t4kymdBIEam(frame, origin);
		}
	}

	private bool t4kymdBIEam(byte[] P_0, string P_1)
	{
		bool flag = _socketTap.InjectFrameBytes(P_0, P_1);
		if (flag)
		{
			LastInjectAt = Environment.TickCount64;
		}
		return flag;
	}

	public bool TryAllRecover()
	{
		return _socketTap.InjectAllRecover();
	}

	internal RivalVisualRepairTarget? wIYymYLlyF5(long P_0)
	{
		if (!Monitor.TryEnter(_stateLock))
		{
			return null;
		}
		try
		{
			int num;
			if (InBattle && jSnywPdjHxo.State.CombatType == 17 && jLKytX7gMjn() && !CurrentBattleByRoutine)
			{
				if (RoutineBattleLease)
				{
					num = 1;
				}
				else
				{
					if (_socketTap.ReplayActive || jSnywPdjHxo.Round == 0)
					{
						goto IL_0101;
					}
					num = ((RoundResolvedAt <= BattleStartedAt) ? 1 : 0);
				}
				goto IL_022d;
			}
			goto IL_0101;
			IL_022d:
			bool flag = (byte)num != 0;
			if (!flag)
			{
				long num2 = P_0 - RoundResolvedAt;
				bool flag2 = ((num2 < 15000 || num2 > 60000) ? true : false);
				flag = flag2;
			}
			if (!flag && jSnywPdjHxo.RivalUin != 0 && jSnywPdjHxo.RivalUin != jSnywPdjHxo.MyUin)
			{
				SpiritState rivalActive = jSnywPdjHxo.RivalActive;
				if (rivalActive != null)
				{
					int index = rivalActive.Index;
					if (index >= 1)
					{
						index = 0;
						if (index <= 6 && rivalActive.Id != 0 && rivalActive.Hp > 0 && rivalActive.MaxHp > 0)
						{
							return new RivalVisualRepairTarget(BattleStartedAt, SceneRevision, RoundResolvedAt, jSnywPdjHxo.Round, jSnywPdjHxo.RivalUin, rivalActive.Index, rivalActive.Id);
						}
					}
				}
			}
			return null;
			IL_0101:
			num = 1;
			goto IL_022d;
		}
		finally
		{
			Monitor.Exit(_stateLock);
		}
	}

	internal BattlePlaybackObservation? lplym4wp7JR(long P_0)
	{
		if (!Monitor.TryEnter(_stateLock))
		{
			return null;
		}
		try
		{
			return _socketTap.ReplayActive ? ((BattlePlaybackObservation?)null) : UqhywG3sNBd.pBjgSejgu5t(P_0);
		}
		finally
		{
			Monitor.Exit(_stateLock);
		}
	}

	internal bool AUYymetvZ6l()
	{
		lock (_stateLock)
		{
			if (ReplayInGameReady && !InBattle && MatchRequestAt == 0 && !RoutineBattleLease && !_socketTap.ReplayActive)
			{
				ReplayActive = true;
				return true;
			}
			return false;
		}
	}

	public int ReplayEnqueue(uint cmd, byte[] body, uint serial)
	{
		CallbackScope341_0 CS_0024_003C_003E8__locals17 = new CallbackScope341_0();
		CS_0024_003C_003E8__locals17.jm10WGZqngk = this;
		CS_0024_003C_003E8__locals17.IWJ0W67yQAx = cmd;
		CS_0024_003C_003E8__locals17.EPW0WoTebMR = serial;
		CS_0024_003C_003E8__locals17.xDw0WMiIElj = body;
		CS_0024_003C_003E8__locals17.jJP0WS3fbEe = -1;
		Lqxym1OfrsU(delegate
		{
			if (CS_0024_003C_003E8__locals17.jm10WGZqngk._socketTap.ReplayActive)
			{
				CS_0024_003C_003E8__locals17.jm10WGZqngk._socketTap.ReplayEnqueue(Adf.Create(CS_0024_003C_003E8__locals17.IWJ0W67yQAx, CS_0024_003C_003E8__locals17.jm10WGZqngk._socketTap.LastUin, CS_0024_003C_003E8__locals17.EPW0WoTebMR, CS_0024_003C_003E8__locals17.xDw0WMiIElj, 0).ToBytes());
				CS_0024_003C_003E8__locals17.jm10WGZqngk.VmwytPTlwKc(CS_0024_003C_003E8__locals17.IWJ0W67yQAx, CS_0024_003C_003E8__locals17.xDw0WMiIElj);
				CS_0024_003C_003E8__locals17.jJP0WS3fbEe = CS_0024_003C_003E8__locals17.jm10WGZqngk.Broadcast.Generation;
			}
		});
		return CS_0024_003C_003E8__locals17.jJP0WS3fbEe;
	}

	public bool ReplayPing()
	{
		return _socketTap.ReplayPing();
	}

	internal bool Vtjymijj1bM(ushort P_0, int P_1)
	{
		lock (_stateLock)
		{
			if (!InBattle && !_socketTap.ReplayActive && Broadcast.Generation == P_1)
			{
				return TryJumpNow(P_0);
			}
			return false;
		}
	}

	public void QueueInbound(byte[] frame)
	{
		_socketTap.QueueInbound(frame);
	}

	public bool RequestRoleListRefresh()
	{
		if (InBattle || !SceneReady || Scene == 0)
		{
			return false;
		}
		return _socketTap.RequestRoleList(Scene);
	}

	public bool HealPet(int species, int idx, byte type = 2, uint item = 0u)
	{
		bool flag = _socketTap.InjectHealPet(species, idx, type, item);
		if (flag)
		{
			EfIyCQON66h = (species, idx);
		}
		return flag;
	}

	internal bool lriymFYj2K1(uint P_0, int P_1, int P_2)
	{
		lock (_stateLock)
		{
			if (P_0 != 0 && MyUin == P_0 && !InBattle && MatchRequestAt == 0L && !OVpyCm3t4vh.NativeOpeningPending && !_socketTap.ReplayActive && SceneReady && Scene == 57)
			{
				return HealPet(P_1, P_2, 2);
			}
			return false;
		}
	}

	internal bool gENym7d6emc(uint P_0)
	{
		bool result;
		lock (_stateLock)
		{
			result = P_0 != 0 && MyUin == P_0 && !InBattle && MatchRequestAt == 0L && !OVpyCm3t4vh.NativeOpeningPending && !_socketTap.ReplayActive && SceneReady && JumpRaw(57);
		}
		return result;
	}

	internal BattleNavigationState lXVymnYf2Kc()
	{
		lock (_stateLock)
		{
			return lnAyma6Dbc6();
		}
	}

	private BattleNavigationState lnAyma6Dbc6()
	{
		return new BattleNavigationState(MyUin, Room, ULvywawY4Si, Broadcast.Generation, Scene, SceneReady, InBattle, MatchRequestAt != 0, LastBattleWild && !LastBattleByRoutine, !InBattle && BattleEndedAt != 0L && jSnywPdjHxo.Finished != 0);
	}

	internal bool XGkym3snZne(BattleNavigationState P_0, ushort P_1)
	{
		lock (_stateLock)
		{
			if (!_disposed && !_socketTap.ReplayActive && !RoutineBattleLease && CanInject && IdleForInject && P_1 != 0 && lnAyma6Dbc6().r9JHVhtihdW(P_0))
			{
				DisarmSceneHijack();
				return TryJumpNow(P_1);
			}
			return false;
		}
	}

	[SpecialName]
	internal long hF2yt9mlWkJ()
	{
		return Interlocked.Read(in n29yCsky9C8);
	}

	[SpecialName]
	internal long xbMytpcI8fi()
	{
		return Interlocked.Read(in zFoyCAYAIOY);
	}

	public (int Index, int Species)[] TeamSnapshot()
	{
		lock (V4UyC92QbUG)
		{
			return Team.ToArray();
		}
	}

	public TeamPet[] TeamPetsSnapshot()
	{
		lock (V4UyC92QbUG)
		{
			return TeamPets.ToArray();
		}
	}

	internal TeamPet[]? MlpymVZu67L(uint P_0)
	{
		lock (V4UyC92QbUG)
		{
			return (P_0 != 0 && lLdyCkcfSVk == P_0) ? TeamPets.ToArray() : null;
		}
	}

	internal TeamObservation? GVsyml5MgmQ(uint P_0)
	{
		lock (V4UyC92QbUG)
		{
			return (P_0 != 0 && lLdyCkcfSVk == P_0 && lSqyCTL4L9T != default(DateTimeOffset)) ? new TeamObservation(P_0, n29yCsky9C8, lSqyCTL4L9T, TeamPets.ToArray()) : null;
		}
	}

	private static bool yOhymIhGbNJ(TeamPet P_0)
	{
		if (!P_0.PanelAttack.HasValue && !P_0.PanelDefense.HasValue && !P_0.PanelMagic.HasValue && !P_0.PanelMagicDefense.HasValue)
		{
			return P_0.PanelSpeed.HasValue;
		}
		return true;
	}

	private static TeamPet Tc6ymWMcw5w(TeamPet P_0)
	{
		TeamPet teamPet = P_0.Clone();
		teamPet.PanelAttack = null;
		teamPet.PanelDefense = null;
		teamPet.PanelMagic = null;
		teamPet.PanelMagicDefense = null;
		teamPet.PanelSpeed = null;
		return teamPet;
	}

	private void QBaymqK2fVL(uint P_0)
	{
		lock (V4UyC92QbUG)
		{
			if (P_0 == 0 || lLdyCkcfSVk != P_0)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < TeamPets.Count; i++)
			{
				if (yOhymIhGbNJ(TeamPets[i]))
				{
					TeamPets[i] = Tc6ymWMcw5w(TeamPets[i]);
					flag = true;
				}
			}
			if (flag)
			{
				Interlocked.Increment(ref n29yCsky9C8);
			}
		}
	}

	public bool UseItemOnPet(int species, int idx, uint itemId)
	{
		return _socketTap.InjectUseItem(species, idx, itemId);
	}

	public void SetCombatMode(bool on, bool preserveOfficialGuide = true)
	{
		Filter.PreserveOfficialGuide = preserveOfficialGuide;
		_socketTap.ActivityPushStub = (on ? Filter.ActivityBody : null);
		_socketTap.NewsStub = (on ? CombatModeFilter.NewsBlockedBody : null);
		_socketTap.ActivityStub = (on ? CombatModeWire.EmptyActivity : null);
		_socketTap.TaskStub = (on ? CombatModeFilter.TaskProbeBody : null);
		_socketTap.TaskListStub = (on ? Array.Empty<byte>() : null);
	}

	public void ResetScene()
	{
		Lqxym1OfrsU(HgCymvie3t3);
	}

	private void HgCymvie3t3()
	{
		LnmywuX01rs.A1yHqGprbJr();
		ULvywawY4Si++;
		OVpyCm3t4vh.Clear();
		b1fyCtHEtYp.bcAHMoj5m7r();
		_socketTap.sSIyhnKMiJj();
		lock (V4UyC92QbUG)
		{
			lLdyCkcfSVk = 0u;
			lSqyCTL4L9T = default(DateTimeOffset);
			Interlocked.Increment(ref n29yCsky9C8);
		}
		GetQueryObservations().j6XyQe1Kx5o();
		_lastOwnRankQueryAccount = 0;
		_lastElementSettlementAt = 0;
		_rivalRankQueue.Clear();
		_sceneRankQueue.Clear();
		dKpywoERfBn.Delay.Stop();
		Scene = 0;
		SceneRevision++;
		SceneReady = false;
		MatchRequestAt = 0L;
		Ow0yCdw8Fa8 = false;
		BattleEndedAt = 0L;
		_pendingSettledRankBattleStartedAt = 0L;
		_hasLiveRankedOpponent = false;
		jSnywPdjHxo.State.LastRivalSkillId = 0u;
		jSnywPdjHxo.State.RivalTurnAction = default(RivalTurnAction);
		LastBattleWild = false;
		s2uywdLHTYm = true;
		_socketTap.ClearSceneSocket();
	}

	internal bool uIeymBitmcH()
	{
		CallbackScope398_0 CS_0024_003C_003E8__locals11 = new CallbackScope398_0();
		CS_0024_003C_003E8__locals11.rId0WcFkWiu = this;
		CS_0024_003C_003E8__locals11.mHu0Wr7mpYX = false;
		Lqxym1OfrsU(delegate
		{
			if (CS_0024_003C_003E8__locals11.rId0WcFkWiu.CanInject && !CS_0024_003C_003E8__locals11.rId0WcFkWiu.InBattle && CS_0024_003C_003E8__locals11.rId0WcFkWiu.MatchRequestAt == 0L && !CS_0024_003C_003E8__locals11.rId0WcFkWiu.RoutineBattleLease && !CS_0024_003C_003E8__locals11.rId0WcFkWiu._socketTap.ReplayActive && CS_0024_003C_003E8__locals11.rId0WcFkWiu._socketTap.A0cyhQmNbFB())
			{
				CS_0024_003C_003E8__locals11.rId0WcFkWiu.HgCymvie3t3();
				CS_0024_003C_003E8__locals11.mHu0Wr7mpYX = true;
			}
		});
		return CS_0024_003C_003E8__locals11.mHu0Wr7mpYX;
	}

	public bool JumpRaw(ushort to, ushort? sceneVersion = null)
	{
		if (SceneReady && Scene != 0 && !((!sceneVersion.HasValue) ? (Scene == to) : InBattle))
		{
			_socketTap.SuppressSceneArrival(0, 0);
			return _socketTap.InjectSceneChange(Scene, to, sceneVersion);
		}
		return false;
	}

	public void SetVipImitation(bool on)
	{
		_socketTap.VipImitation = on;
		_socketTap.VipHealFix = on;
	}

	public void ArmSceneHijack(ushort target)
	{
		lock (oIHyhbfIQ0T)
		{
			if (!SXUyhym2Meh)
			{
				_socketTap.SceneHijackTarget = target;
			}
		}
	}

	public void PauseTheaterSceneRouting()
	{
		lock (oIHyhbfIQ0T)
		{
			SXUyhym2Meh = true;
			_socketTap.SceneHijackTarget = 0;
			_socketTap.SceneForge?.Disarm();
		}
	}

	public void ResumeTheaterSceneRouting()
	{
		lock (oIHyhbfIQ0T)
		{
			SXUyhym2Meh = false;
		}
	}

	public void MuteRoutineBattle(bool on, bool tail = true)
	{
		lock (_stateLock)
		{
			if (jLKytX7gMjn())
			{
				g6UymLGDkEZ("old_routine_mute_refused");
			}
			else
			{
				Interlocked.Exchange(ref _socketTap.RoutineMuteUntil, on ? long.MaxValue : (tail ? (Environment.TickCount64 + 1000) : 0));
			}
		}
	}

	[SpecialName]
	internal long Jbdytfud9XK()
	{
		return Interlocked.Read(in _socketTap.RoutineMuteUntil);
	}

	public bool SendRecruitChat(uint toQq, string text)
	{
		if (InBattle || toQq == 0 || !SceneReady)
		{
			return false;
		}
		int num = 0;
		while (!IdleForInject)
		{
			Thread.Sleep(40);
			num++;
			if (num >= 10)
			{
				break;
			}
		}
		Interlocked.Increment(ref _socketTap.PendingChatAcks);
		Interlocked.Exchange(ref _socketTap.LastChatInjectAt, Environment.TickCount64);
		bool flag = _socketTap.Inject(205913u, RecruitWire.ChatBody(toQq, text), 0u);
		if (!flag)
		{
			Interlocked.Decrement(ref _socketTap.PendingChatAcks);
		}
		Log?.Invoke($"recruit send to={toQq} text={text} ok={flag}");
		return flag;
	}

	public void SetAnimBlock(int mask)
	{
		_socketTap.AnimBlock = mask;
	}

	public void DisarmSceneHijack()
	{
		_socketTap.SceneHijackTarget = 0;
	}

	public bool ArmSceneForge(ushort target)
	{
		lock (oIHyhbfIQ0T)
		{
			return !SXUyhym2Meh && e52ymjNcNKf(target);
		}
	}

	private bool e52ymjNcNKf(ushort P_0)
	{
		SceneReplyForge sceneForge = _socketTap.SceneForge;
		if (sceneForge == null || !_socketTap.GameRelayActive)
		{
			return false;
		}
		sceneForge.InBattle = () => InBattle;
		sceneForge.TargetScene = P_0;
		sceneForge.Enabled = P_0 != 0;
		sceneForge.Refused = delegate(ushort value, uint value2)
		{
			usnywiJr8IL?.Invoke($"剧院免时：服务端拒绝「场景 {value} → 144」（code={value2}），先走到别的图再点");
		};
		Log?.Invoke("scene-forge arm=" + sceneForge.Enabled + " target=" + P_0 + " " + sceneForge.Diag);
		return sceneForge.Enabled;
	}

	public void DisarmSceneForge()
	{
		_socketTap.SceneForge?.Disarm();
	}

	public bool TryJumpNow(ushort to, bool keepCurrentScene = false, ushort? sceneVersion = null)
	{
		if (!SceneReady || Scene == 0 || Scene == to || !IdleForInject)
		{
			return false;
		}
		_socketTap.SceneHijackTarget = to;
		if (!keepCurrentScene)
		{
			_socketTap.SuppressSceneArrival(0, 0);
		}
		else
		{
			_socketTap.SuppressSceneArrival(to, 20000);
		}
		if (!_socketTap.InjectSceneChange(Scene, to, sceneVersion))
		{
			_socketTap.SuppressSceneArrival(0, 0);
			_socketTap.SceneHijackTarget = 0;
			return false;
		}
		return true;
	}

	public bool RequestBag()
	{
		return _socketTap.Inject(720906u, Array.Empty<byte>(), 0u);
	}

	private long _nextTeamSpeedAttemptMs;
	private uint _teamSpeedRequestAccount;

	internal void RefreshTeamSpeedsIfNeeded()
	{
		lock (_stateLock)
		{
			uint account = MyUin;
			if (account == 0 || _disposed || !_hookActive || !SceneReady || !CanInject || !IdleForInject
				|| InBattle || MatchRequestAt != 0 || RoutineBattleLease || ServerBattleStuck || _socketTap.ReplayActive)
				return;

			long now = Environment.TickCount64;
			if (_teamSpeedRequestAccount == account && now < _nextTeamSpeedAttemptMs)
				return;

			lock (V4UyC92QbUG)
			{
				if (lLdyCkcfSVk == account && DateTimeOffset.UtcNow - lSqyCTL4L9T < TimeSpan.FromMinutes(4)
					&& TeamPets.TrueForAll(pet => pet.PanelSpeed is > 0))
					return;
			}

			_teamSpeedRequestAccount = account;
			_nextTeamSpeedAttemptMs = now + 15_000;
			RequestTeam();
		}
	}

	public bool RequestTeam()
	{
		return _socketTap.Inject(722458u, new byte[4], 0u);
	}

	private OpponentRankKey GetCurrentOpponentRankKey()
	{
		return new OpponentRankKey(MyUin, jSnywPdjHxo.RivalUin, jSnywPdjHxo.State.CombatType, Broadcast.Generation, jSnywPdjHxo.State.StartedAt);
	}


	internal async Task PrewarmLadderAsync()
	{
		long now = Environment.TickCount64;
		if (k7GyCbb1onZ != 0 && now - k7GyCbb1onZ < QDJyCydSFZu)
			return;
		if (_disposed || !_hookActive || _socketTap.ReplayActive || InBattle || MatchRequestAt != 0 || RoutineBattleLease || !CanInject || !SceneReady || !IdleForInject)
		{
			if (now - OdXyCPNyEy2 >= 30000)
			{
				OdXyCPNyEy2 = now;
				TraceRankBackfill($"board-skip hooked={_hookActive} replay={_socketTap.ReplayActive} inBattle={InBattle} match={MatchRequestAt != 0} lease={RoutineBattleLease} canInject={CanInject} scene={SceneReady} idle={_socketTap.IdleMs}ms");
			}
			return;
		}
		if (!GetQueryObservations().KuLyQ75EctR(now))
		{
			if (now - OdXyCPNyEy2 >= 30000)
			{
				OdXyCPNyEy2 = now;
				TraceRankBackfill("board-skip 榜单查询被退避挡住（60 秒内已收到过回包，或半小时内空回包）");
			}
			return;
		}
		k7GyCbb1onZ = now;
		try
		{
			QueryLadder[] result = await QueryLadderAsync(default(CancellationToken)).ConfigureAwait(false);
			TraceRankBackfill(result.Length == 0 ? "board 天梯榜空回包（这个号本赛季可能没排位，30 分钟内不再试）" : $"board 天梯榜 {result.Length} 条，带段位 {result.Count(r => r.RankLevel.HasValue)} 条（整榜上报）");
			Log?.Invoke($"天梯榜预取：{result.Length} 条，其中带段位 {result.Count(r => r.RankLevel.HasValue)} 条");
		}
		catch (Exception ex)
		{
			k7GyCbb1onZ = 0;
			Log?.Invoke("天梯榜预取失败：" + ex.GetType().Name);
		}
	}

	internal bool F1WymXkVj0G(uint P_0, uint P_1, long P_2, long P_3, HuiyingProfileCollector P_4, out bool P_5, out long P_6)
	{
		P_5 = false;
		P_6 = 0L;
		if (P_1 <= 720929)
		{
			if (P_1 != 196629 && P_1 != 720929)
			{
				goto IL_0053;
			}
		}
		else if (P_1 != 720999 && P_1 != 722458)
		{
			goto IL_0053;
		}
		bool flag = true;
		goto IL_005b;
		IL_0053:
		flag = false;
		goto IL_005b;
		IL_005b:
		if (flag)
		{
			lock (_stateLock)
			{
				if (!_disposed && _hookActive && SceneReady && CanInject && !InBattle && MatchRequestAt == 0 && !RoutineBattleLease && !_socketTap.ReplayActive && !ServerBattleStuck && IdleForInject && P_0 != 0 && MyUin == P_0 && _socketTap.LastUin == P_0 && SceneRevision == P_2 && BattleStartedAt == P_3)
				{
					byte[] array = new byte[4];
					if ((P_1 == 196629 || P_1 == 720929) ? true : false)
					{
						BinaryPrimitives.WriteUInt32BigEndian(array, P_0);
					}
					if (P_1 == 720999 && !P_4.pIHypln1WtY(P_0, out P_6))
					{
						return false;
					}
					P_5 = true;
					return _socketTap.Inject(P_1, array, (P_1 != 720999) ? NextQuerySerial() : 0u, sceneOnly: true);
				}
				return false;
			}
		}
		return false;
	}

	public bool SwapBagSlots(byte[] body)
	{
		lock (_stateLock)
		{
			return !InBattle && CanInject && InjectRaw(720908u, body);
		}
	}

	internal bool iVNymkWln0k(uint P_0, byte[] P_1, uint P_2, uint P_3, long P_4, long P_5, TeamPet? expected, long P_7)
	{
		CallbackScope444_0 CS_0024_003C_003E8__locals7 = new CallbackScope444_0();
		CS_0024_003C_003E8__locals7.f6n0WtYib11 = expected;
		bool result;
		lock (_stateLock)
		{
			if (CanInject && !InBattle && MatchRequestAt == 0L && !ServerBattleStuck && !RoutineBattleLease && !_socketTap.ReplayActive && MyUin == P_3 && SceneRevision == P_4 && BattleStartedAt == P_5)
			{
				if ((object)CS_0024_003C_003E8__locals7.f6n0WtYib11 != null)
				{
					lock (V4UyC92QbUG)
					{
						if (xbMytpcI8fi() == P_7 && TeamPets.Any((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals7.f6n0WtYib11.Slot && p.Species == CS_0024_003C_003E8__locals7.f6n0WtYib11.Species && p.CatchTime == CS_0024_003C_003E8__locals7.f6n0WtYib11.CatchTime && p.EffortAvailable == CS_0024_003C_003E8__locals7.f6n0WtYib11.EffortAvailable && p.Efforts.SequenceEqual(CS_0024_003C_003E8__locals7.f6n0WtYib11.Efforts)))
						{
							goto end_IL_00b4;
						}
						result = false;
						goto end_IL_0028;
						end_IL_00b4:;
					}
				}
				result = InjectRaw(P_0, P_1, P_2);
			}
			else
			{
				result = false;
			}
			end_IL_0028:;
		}
		return result;
	}

	internal bool BenympR1YAP(uint P_0, byte[] P_1, uint P_2)
	{
		bool result;
		lock (_stateLock)
		{
			result = !InBattle && MatchRequestAt == 0L && CanInject && ((P_0 != 720910) ? InjectRoutine(P_0, P_1, P_2) : (SceneReady && !ServerBattleStuck && RoutineBattleLease && !_socketTap.ReplayActive && MyUin != 0 && _socketTap.LastUin == MyUin && _socketTap.Inject(P_0, P_1, P_2, sceneOnly: true)));
		}
		return result;
	}

	internal bool KAJymsUXBRs(uint P_0, HuiyingProfileCollector P_1, out long P_2)
	{
		P_2 = 0L;
		lock (_stateLock)
		{
			if (!_disposed && _hookActive && SceneReady && CanInject && !InBattle && MatchRequestAt == 0 && RoutineBattleLease && !_socketTap.ReplayActive && !ServerBattleStuck && P_0 != 0 && MyUin == P_0 && _socketTap.LastUin == P_0)
			{
				byte[] body = new byte[4];
				if (P_1.pIHypln1WtY(P_0, out P_2))
				{
					return _socketTap.Inject(720999u, body, 0u, sceneOnly: true);
				}
				return false;
			}
			return false;
		}
	}

	public void KeepClientScene(ushort scene, int ms = 120000)
	{
		if (scene != 0)
		{
			_socketTap.SuppressSceneArrival(scene, ms);
		}
	}

	public bool JumpSilent(ushort to)
	{
		if (SceneReady && Scene != 0 && Scene != to)
		{
			for (int i = 0; i < 10; i++)
			{
				if (IdleForInject)
				{
					break;
				}
				Thread.Sleep(40);
			}
			bool flag = TryJumpNow(to, keepCurrentScene: true);
			if (flag)
			{
				KeepClientScene(to);
			}
			return flag;
		}
		return false;
	}

	public bool StartWildBattle(uint rivalId)
	{
		if (!InBattle)
		{
			return _socketTap.StartWildBattle(rivalId);
		}
		return false;
	}

	public bool SendBattleReady()
	{
		return _socketTap.SendBattleReady();
	}

	public bool InjectChangeScene(ushort to)
	{
		if (SceneReady && Scene != 0)
		{
			_socketTap.SuppressSceneArrival(to, 20000);
			if (_socketTap.InjectSceneChange(Scene, to))
			{
				return true;
			}
			_socketTap.SuppressSceneArrival(0, 0);
			return false;
		}
		return false;
	}

	private void ObserveTeamSnapshot(byte[] body, uint account)
	{
		try
		{
			List<TeamPet> pets = TeamSnapshotCodec.Parse(body);
			Log?.Invoke($"team-snapshot len={body.Length} count={((body.Length > 8) ? body[8] : (-1))} parsed={pets.Count}");
			if (pets.Count == 0 && !TeamSnapshotCodec.IsEmptySnapshot(body))
			{
				return;
			}
			lock (V4UyC92QbUG)
			{
				Team.Clear();
				foreach (TeamPet item in pets)
				{
					Team.Add((item.Slot - 1, item.Species));
				}
				TeamPets.Clear();
				TeamPets.AddRange(pets);
				lLdyCkcfSVk = account;
				lSqyCTL4L9T = DateTimeOffset.UtcNow;
				Interlocked.Increment(ref GOSyCpHwrsu);
				Interlocked.Increment(ref n29yCsky9C8);
			}

			if (InBattle && account != 0 && account == jSnywPdjHxo.MyUin && !_socketTap.ReplayActive)
			{
				OwnBattlePanelEvidence.UpdateSpeeds(jSnywPdjHxo, pets);
				s2uywdLHTYm = true;
			}
		}
		catch
		{
		}
	}

	private void N4mymAOwkSa(ushort P_0, bool P_1, ushort P_2 = 0, uint P_3 = 0u)
	{
		if (P_0 == 0)
		{
			return;
		}
		if (P_0 != Scene || P_2 != 0)
		{
			SceneVersion = P_2;
		}
		SceneRevision++;
		if (P_0 != Scene)
		{
			_sceneRankQueue.Clear();
			if (P_1 && InBattle)
			{
				ExceptionDiagnostics.neggxWHy6IB("battle_scene_interruption", ExceptionDiagnostics.SFPgxqJyY4E(("sourceCommand", P_3), ("previousScene", Scene), ("nextScene", P_0), ("generation", Broadcast.Generation), ("round", jSnywPdjHxo.Round), ("byRoutine", CurrentBattleByRoutine), ("nativePresentationProtected", jLKytX7gMjn()), ("mutedFrames", _socketTap.RoutineMutedFrames)));
				UqhywG3sNBd.zRugS7j0jrZ(jSnywPdjHxo.Round);
			}
			GetQueryObservations().MRxyQiYLJcy();
			Scene = P_0;
			InBattle = false;
			dKpywoERfBn.Delay.Stop();
			LastBattleAt = 0L;
			if (_socketTap.SceneHijackTarget != 0 && P_0 == _socketTap.SceneHijackTarget)
			{
				_socketTap.SceneHijackTarget = 0;
				usnywiJr8IL?.Invoke("剧院免时：已到达 144 大剧院");
			}
			s2uywdLHTYm = true;
			wOgyw3WaG6v?.Invoke(P_0);
		}
	}

	public string NicknameOf(uint uin)
	{
		if (uin == 0 || !EugywMTtsUn.TryGetValue(uin, out var value))
		{
			return "";
		}
		return value.Nickname;
	}

	public PlayerProfile? Mark(uint uin)
	{
		if (uin == 0 || !EugywMTtsUn.TryGetValue(uin, out var value))
		{
			return null;
		}
		return value;
	}

	public IReadOnlyList<PlayerProfile> SeenInScene(ushort scene, long withinMs)
	{
		long tickCount = Environment.TickCount64;
		List<PlayerProfile> list = new List<PlayerProfile>();
		foreach (KeyValuePair<uint, (ushort, long)> item in EyiywSwbF8h)
		{
			if (item.Value.Item1 == scene && tickCount - item.Value.Item2 <= withinMs && EugywMTtsUn.TryGetValue(item.Key, out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	private void Lqxym1OfrsU(Action P_0, bool P_1 = false)
	{
		BattleSnapshot battleSnapshot = null;
		lock (_stateLock)
		{
			P_0();
			weMymfOhojy();
			if (P_1)
			{
				s2uywdLHTYm = true;
			}
			if (s2uywdLHTYm)
			{
				s2uywdLHTYm = false;
				bool hnrywYrtMn = HnrywYrtMn5;
				HnrywYrtMn5 = false;
				BattleSnapshot battleSnapshot2 = BattleSnapshotBuilder.Capture(version: ++lMuywJZYaZS, model: jSnywPdjHxo, rules: dKpywoERfBn, broadcast: Broadcast, inBattle: InBattle, nowMs: Environment.TickCount64, trainerLevelOf: Fd6ymzgpEDq, urgent: hnrywYrtMn, ladderRankOf: GetCachedRankLevel, elementRankOf: GetCachedMaxStarLabel, liveRankedOpponent: _hasLiveRankedOpponent);
				Volatile.Write(ref YebywDuE9PB, battleSnapshot2);
				battleSnapshot = battleSnapshot2;
			}
		}
		if (battleSnapshot == null)
		{
			return;
		}
		try
		{
			PmGyw42f1pD?.Invoke(battleSnapshot);
		}
		catch
		{
		}
	}

	public void SetResistSwapRefresh(bool enabled)
	{
		_socketTap.ResistSwapRefreshEnabled = enabled;
	}

	public void SetDeathDedup(bool enabled)
	{
		jSnywPdjHxo.DedupDeath = enabled;
	}

	public void SetDelayDetection(bool enabled)
	{
		CallbackScope485_0 CS_0024_003C_003E8__locals6 = new CallbackScope485_0();
		CS_0024_003C_003E8__locals6.ttk0WCQEHQV = this;
		CS_0024_003C_003E8__locals6.OW70Wh1f9He = enabled;
		if (dKpywoERfBn.Delay.Enabled != CS_0024_003C_003E8__locals6.OW70Wh1f9He)
		{
			Lqxym1OfrsU(delegate
			{
				CS_0024_003C_003E8__locals6.ttk0WCQEHQV.dKpywoERfBn.Delay.Enabled = CS_0024_003C_003E8__locals6.OW70Wh1f9He;
				CS_0024_003C_003E8__locals6.ttk0WCQEHQV.s2uywdLHTYm = true;
			});
		}
	}

	public bool TryTakeThreadNotice(out string notice)
	{
		return _socketTap.TryTakeThreadNotice(out notice);
	}

	private void weMymfOhojy()
	{
		if (InBattle && !_socketTap.ReplayActive && jSnywPdjHxo.MyUin != 0 && jSnywPdjHxo.MySpirits.Count != 0 && jSnywPdjHxo.MyActiveIndex > 0)
		{
			int myActiveIndex = jSnywPdjHxo.MyActiveIndex;
			SwapFixView swapFixView = Volatile.Read(in _socketTap.SwapFixState);
			int num = (((object)swapFixView != null && swapFixView.Account == jSnywPdjHxo.MyUin && swapFixView.Connection == _socketTap.uuMyXvoawtn() && swapFixView.BattleStartedAt == BattleStartedAt) ? ((swapFixView.Generation == Broadcast.Generation) ? 1 : 0) : 0);
			bool flag = (byte)num != 0;
			bool flag2 = SwapFix.MatchesRoster(swapFixView, jSnywPdjHxo.MySpirits, jSnywPdjHxo.MyUin, _socketTap.uuMyXvoawtn(), BattleStartedAt, Broadcast.Generation);
			if (myActiveIndex == xrdyh0HooAv && flag2)
			{
				return;
			}
			if (!(myActiveIndex == xrdyh0HooAv && flag))
			{
				MHYyhEOsFCu = (flag ? xrdyh0HooAv : 0);
				xrdyh0HooAv = myActiveIndex;
				tSHyhugh5Yb = Environment.TickCount64;
				_socketTap.ResetSwapFixNotice();
			}
			int val = 0;
			foreach (SpiritState mySpirit in jSnywPdjHxo.MySpirits)
			{
				val = Math.Max(val, mySpirit.Index);
			}
			ushort[][] array = new ushort[Math.Min(val, 16) + 1][];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Array.Empty<ushort>();
			}
			foreach (SpiritState mySpirit2 in jSnywPdjHxo.MySpirits)
			{
				if (mySpirit2.Index > 0 && mySpirit2.Index < array.Length)
				{
					array[mySpirit2.Index] = (ushort[])mySpirit2.SkillIds.Clone();
				}
			}
			Volatile.Write(ref _socketTap.SwapFixState, new SwapFixView(xrdyh0HooAv, MHYyhEOsFCu, tSHyhugh5Yb, array, jSnywPdjHxo.MyUin, _socketTap.uuMyXvoawtn(), BattleStartedAt, Broadcast.Generation));
		}
		else
		{
			if ((object)_socketTap.SwapFixState != null)
			{
				Volatile.Write(ref _socketTap.SwapFixState, null);
			}
			xrdyh0HooAv = (MHYyhEOsFCu = 0);
		}
	}

	public void Republish()
	{
		Lqxym1OfrsU(delegate
		{
		}, P_1: true);
	}

	private int Fd6ymzgpEDq(uint P_0)
	{
		if (P_0 == 0 || !EugywMTtsUn.TryGetValue(P_0, out var value))
		{
			return 0;
		}
		return value.TrainerLevel;
	}

	private int? GetCachedRankLevel(uint P_0)
	{
		return GetQueryObservations().GetCachedRankLevel(jSnywPdjHxo.MyUin, P_0, BattleStartedAt);
	}

	private string? GetCachedMaxStarLabel(uint P_0)
	{
		QueryStar? queryStar = GetQueryObservations().GetCachedRank(jSnywPdjHxo.MyUin, P_0, BattleStartedAt)?.MaxStar;
		if (queryStar.HasValue)
		{
			QueryStar valueOrDefault = queryStar.GetValueOrDefault();
			if (valueOrDefault.IsValid())
			{
				return valueOrDefault.Label();
			}
		}
		return null;
	}

	public void AttachCatalog(CombatCatalog? catalog)
	{
		Catalog = catalog;
		jSnywPdjHxo.IsChangeSkill = delegate(uint P_0)
		{
			CombatSkill combatSkill = Catalog?.Skill(P_0);
			return combatSkill != null && combatSkill.DamageType == 3;
		};
		jSnywPdjHxo.IsPowerSkill = delegate(uint P_0)
		{
			CombatSkill combatSkill = Catalog?.Skill(P_0);
			return combatSkill != null && combatSkill.PowerValue > 0;
		};
	}

	public bool Start()
	{
		CallbackScope510_0 CS_0024_003C_003E8__locals22 = new CallbackScope510_0();
		CS_0024_003C_003E8__locals22.lrp0WA2nh72 = this;
		GameData.EnsureInitialized();
		AttachCatalog(GameData.Current);
		if (Catalog == null)
		{
			LastError = "catalog: " + GameData.StatusText;
		}
		CS_0024_003C_003E8__locals22.OfF0W19vh1p = Environment.GetEnvironmentVariable("TIANJI_PP_TRACE") == "1" || Environment.GetEnvironmentVariable("TIANJI_BATTLE_TRACE") == "1";
		CombatModel.PpTrace = delegate(string s)
		{
			CS_0024_003C_003E8__locals22.lrp0WA2nh72.Log?.Invoke("pp-trace " + s);
			if (!CS_0024_003C_003E8__locals22.OfF0W19vh1p)
			{
				return;
			}
			try
			{
				ClientTraceLogs.x4GgxA4HCIs(DateTime.Now.ToString("HH:mm:ss.fff") + " " + s + Environment.NewLine);
			}
			catch
			{
			}
		};
		CombatModel.StageTrace = delegate(string s)
		{
			CS_0024_003C_003E8__locals22.lrp0WA2nh72.Log?.Invoke("stage-trace " + s);
		};
		CombatModel.HpTrace = delegate(string s)
		{
			CS_0024_003C_003E8__locals22.lrp0WA2nh72.Log?.Invoke("hp-trace " + s);
		};
		dKpywoERfBn.Blood.Trace = delegate(string s)
		{
			CS_0024_003C_003E8__locals22.lrp0WA2nh72.Log?.Invoke(s);
		};
		_socketTap.Frame += OnIntimacyMatchReply;
		_socketTap.Frame += bQLytuSYU1U;
		_socketTap.FrameSent += delegate(Adf.Frame frame)
		{
			if (!CS_0024_003C_003E8__locals22.lrp0WA2nh72._socketTap.ReplayActive)
			{
				CS_0024_003C_003E8__locals22.lrp0WA2nh72.GetQueryObservations().ObserveClientFrame(frame);
			}
		};
		_socketTap.FrameSent += delegate(Adf.Frame frame)
		{
			CallbackScope510_1 CS_0024_003C_003E8__locals121 = new CallbackScope510_1();
			CS_0024_003C_003E8__locals121.QBP0qbVc6TZ = CS_0024_003C_003E8__locals22;
			CS_0024_003C_003E8__locals121.Tph0Wz0f1xe = frame;
			CS_0024_003C_003E8__locals22.lrp0WA2nh72.Lqxym1OfrsU(delegate
			{
				bool flag = !CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.ReplayActive;
				bool flag2;
				if (flag)
				{
					uint cmdId = CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId;
					if (cmdId <= 720911)
					{
						if (cmdId != 720908 && cmdId != 720911)
						{
							goto IL_009f;
						}
					}
					else if (cmdId - 720915 > 1 && cmdId != 721000)
					{
						goto IL_009f;
					}
					flag2 = true;
					goto IL_00a3;
				}
				goto IL_00ad;
				IL_009f:
				flag2 = false;
				goto IL_00a3;
				IL_00a3:
				flag = flag2;
				goto IL_00ad;
				IL_00ad:
				if (flag)
				{
					Interlocked.Increment(ref CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.zFoyCAYAIOY);
				}
				BattleRecorder.Frame(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId, CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body, sent: true, CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.Uin, CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.Serial);
				BattleActionRequestDiagnostics.oZGgMjYYeEX(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe);
				if (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId == 720898)
				{
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.W4OyU2xNvnX();
				}
				if (CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.InBattle && !CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.ReplayActive)
				{
					if (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId != 720898)
					{
						if (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId == 720902)
						{
							long tickCount = Environment.TickCount64;
							CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.UqhywG3sNBd.NyPgS4hSI2Z(BattlePlaybackMilestones.MovieEndSent, tickCount);
							CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.UqhywG3sNBd.OVogSYvYLeA(tickCount);
						}
					}
					else
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.UqhywG3sNBd.NyPgS4hSI2Z(BattlePlaybackMilestones.ResourceSent, Environment.TickCount64, (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body.Length >= 4) ? new long?(BinaryPrimitives.ReadUInt32BigEndian(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body)) : ((long?)null));
					}
				}
				if (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId == 720899 && CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body.Length >= 6 && CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[0] == 1)
				{
					uint num = (uint)((CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[2] << 24) | (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[3] << 16) | (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[4] << 8) | CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[5]);
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.jSnywPdjHxo.NoteSkillSent(num, CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[1], CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.ReplayActive);
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.QVtymcvGue6(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[1], num);
					if (CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.InBattle && !CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.ReplayActive)
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.dKpywoERfBn.SpiritLure.NoteRequestedUse(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[1], num);
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.dKpywoERfBn.Satiety.NoteRequestedUse(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[1], num);
						if (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.Serial != 1297630810)
						{
							CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.dKpywoERfBn.Morpheus.NoteRequestedUse(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[1], num);
						}
					}
					if (CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.InBattle && !CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.ReplayActive)
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.UqhywG3sNBd.BIpgSOgEaWg(CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.jSnywPdjHxo, CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[1], num);
					}
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.s2uywdLHTYm = true;
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.HnrywYrtMn5 = true;
				}
				if (RoutineBattleOrigin.IsOpening(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId) && (!CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.ReplayActive || !InGameReplay.DropOutgoing(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId)))
				{
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.ObserveIntimacyMatchRequest(frame.Head.CmdId, frame.Head.Uin, Environment.TickCount64);
					if (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId == 720897)
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.Ow0yCdw8Fa8 = true;
					}
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.OVpyCm3t4vh.NativeOpening(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId);
					if (!CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.ReplayActive)
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.b1fyCtHEtYp.bJ7HMKGSLD4(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.Uin);
						if (CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.jLKytX7gMjn())
						{
							CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.g6UymLGDkEZ("native_opening_observed");
						}
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.s2uywdLHTYm = (CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.HnrywYrtMn5 = true);
					}
				}
				flag = !CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.InBattle;
				if (flag)
				{
					uint cmdId = CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId;
					flag2 = ((cmdId == 722199 || cmdId == 722515 || cmdId == 722543) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.ObserveIntimacyMatchCancel(frame.Head.CmdId, frame.Head.Uin);
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.OVpyCm3t4vh.Release();
				}
				if (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId == 720920 && CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.Serial != 1297630810 && CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.RealIsVip != 1 && !CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.InBattle)
				{
					Interlocked.Exchange(ref CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.PendingFakeVipHealAt, Environment.TickCount64);
					bool flag3 = CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.VipImitation && CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.RealIsVip == 0;
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.Log?.Invoke($"vip-heal: client 0xB0018 realVip={CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.RealIsVip} imit={CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72._socketTap.VipImitation} → fake reply pending heal={flag3}");
					if (flag3)
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.J4uywwmfRMC?.Invoke();
					}
				}
				switch (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId)
				{
				case 720901u:
				case 720910u:
				case 720911u:
				case 720914u:
				case 720916u:
					flag = true;
					break;
				default:
					flag = false;
					break;
				}
				if (flag)
				{
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.Log?.Invoke($"wire-sent cmd=0x{CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId:X6} len={CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body.Length} hex={Convert.ToHexString(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body)}");
				}
				if (CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Head.CmdId == 720899 && CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body.Length >= 6)
				{
					int num2 = CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[0];
					int value = CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[1];
					int value2 = CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body[5];
					if (num2 != 1 || !CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.InBattle || CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.ReplayActive || CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.RoutineBattleLease || CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.CurrentBattleByRoutine)
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.LnmywuX01rs.A1yHqGprbJr();
					}
					else
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.LnmywuX01rs.b66HqPWTVwE(Environment.TickCount64);
					}
					if (CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.InBattle)
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.MyActedAt = Environment.TickCount64;
					}
					CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.Log?.Invoke($"action-sent type={num2} idx={value} to={value2} len={CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body.Length} hex={Convert.ToHexString(CS_0024_003C_003E8__locals121.Tph0Wz0f1xe.Body)}");
					if (num2 == 2)
					{
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.jbeyCixJkqm = value;
						CS_0024_003C_003E8__locals121.QBP0qbVc6TZ.lrp0WA2nh72.e4XyCFesvtF = value2;
					}
				}
			});
		};
		_socketTap.FrameSent += delegate(Adf.Frame frame)
		{
			if (!CS_0024_003C_003E8__locals22.lrp0WA2nh72._socketTap.ReplayActive)
			{
				return;
			}
			try
			{
				CS_0024_003C_003E8__locals22.lrp0WA2nh72.jWyyChfWx6b?.Invoke(frame.Head.CmdId);
			}
			catch
			{
			}
			try
			{
				CS_0024_003C_003E8__locals22.lrp0WA2nh72.e1VyCXOgWFD?.Invoke(frame.Head.CmdId, frame.Body);
			}
			catch
			{
			}
		};
		_socketTap.FrameSent += delegate(Adf.Frame frame)
		{
			if (frame.Head.CmdId == 196612 && frame.Body.Length >= 4)
			{
				ushort arg = (ushort)((frame.Body[0] << 8) | frame.Body[1]);
				ushort num = (ushort)((frame.Body[2] << 8) | frame.Body[3]);
				if (num != 0)
				{
					try
					{
						CS_0024_003C_003E8__locals22.lrp0WA2nh72.J7LywVQZRGN?.Invoke(arg, num);
					}
					catch
					{
					}
				}
			}
		};
		_socketTap.FrameFrom += delegate(nint socket, Adf.Frame frame)
		{
			CS_0024_003C_003E8__locals22.lrp0WA2nh72._socketTap.tZdyh7SpwA6(socket, frame);
			if (frame.Head.CmdId == 196612 || frame.Head.CmdId == 196613 || frame.Head.CmdId == 196609 || frame.Head.CmdId == 196611)
			{
				CS_0024_003C_003E8__locals22.lrp0WA2nh72._socketTap.RememberSceneSocket(socket);
			}
			uint cmdId = frame.Head.CmdId;
			if ((cmdId == 720897 || cmdId == 720900 || cmdId - 720903 <= 1) ? true : false)
			{
				CS_0024_003C_003E8__locals22.lrp0WA2nh72._socketTap.RememberBattleSocket(socket);
			}
		};
		_socketTap.Filter = Filter;
		_socketTap.Notice = delegate(string s)
		{
			CS_0024_003C_003E8__locals22.lrp0WA2nh72.usnywiJr8IL?.Invoke(s);
		};
		if (Environment.GetEnvironmentVariable("TIANJI_TAP_OFF") == "1")
		{
			_hookActive = false;
			Log?.Invoke("socket-tap disabled by TIANJI_TAP_OFF=1");
			return false;
		}
		_hookActive = _socketTap.TryHook();
		Log?.Invoke("socket-tap hooked=" + _hookActive + " module=" + _socketTap.ModuleName + " err=" + _socketTap.LastError);
		return _hookActive;
	}

	public bool AttachFlash()
	{
		if (Environment.GetEnvironmentVariable("TIANJI_TAP_OFF") == "1")
		{
			return false;
		}
		if (_hookActive)
		{
			return true;
		}
		_hookActive = _socketTap.TryHook();
		Log?.Invoke("socket-tap retry hooked=" + _hookActive + " module=" + _socketTap.ModuleName + " err=" + _socketTap.LastError);
		if (_hookActive)
		{
			return true;
		}
		W4FywKCsJTc.Log = delegate(string P_0)
		{
			Log?.Invoke(P_0);
		};
		W4FywKCsJTc.Frame += bQLytuSYU1U;
		bool flag = W4FywKCsJTc.Start();
		Log?.Invoke("npcap fallback=" + flag + " err=" + W4FywKCsJTc.LastError);
		if (!flag)
		{
			LastError = W4FywKCsJTc.LastError;
		}
		return flag;
	}

	public void FeedRaw(uint cmd, byte[] body)
	{
		CallbackScope512_0 CS_0024_003C_003E8__locals6 = new CallbackScope512_0();
		CS_0024_003C_003E8__locals6.wdg0qgZ4sde = this;
		CS_0024_003C_003E8__locals6.OQj0qH0Vy48 = cmd;
		CS_0024_003C_003E8__locals6.F790q04pgqh = body;
		Lqxym1OfrsU(delegate
		{
			try
			{
				CS_0024_003C_003E8__locals6.wdg0qgZ4sde.VmwytPTlwKc(CS_0024_003C_003E8__locals6.OQj0qH0Vy48, CS_0024_003C_003E8__locals6.F790q04pgqh);
			}
			catch
			{
			}
		});
	}

	internal int U6CytgbsaJ9(uint P_0, byte[] P_1, CancellationToken P_2)
	{
		CallbackScope513_0 CS_0024_003C_003E8__locals12 = new CallbackScope513_0();
		CS_0024_003C_003E8__locals12.qCm0qupuZQy = P_2;
		CS_0024_003C_003E8__locals12.fcT0qKMvGYC = this;
		CS_0024_003C_003E8__locals12.kRg0qPiMtpq = P_0;
		CS_0024_003C_003E8__locals12.jij0qGOmU1e = P_1;
		CS_0024_003C_003E8__locals12.zw30q6Zwboj = -1;
		Lqxym1OfrsU(delegate
		{
			if (!CS_0024_003C_003E8__locals12.qCm0qupuZQy.IsCancellationRequested)
			{
				CS_0024_003C_003E8__locals12.fcT0qKMvGYC.VmwytPTlwKc(CS_0024_003C_003E8__locals12.kRg0qPiMtpq, CS_0024_003C_003E8__locals12.jij0qGOmU1e);
				CS_0024_003C_003E8__locals12.zw30q6Zwboj = CS_0024_003C_003E8__locals12.fcT0qKMvGYC.Broadcast.Generation;
			}
		});
		return CS_0024_003C_003E8__locals12.zw30q6Zwboj;
	}

	private void jKhytHT1HHE(uint P_0)
	{
		if (P_0 < 10000 || (ulong)P_0 > 4300000000uL)
		{
			return;
		}
		if (P_0 == CmAyh66vOWd)
		{
			BIyyhoFlpC1++;
			if (BIyyhoFlpC1 == 5 && ApplicationStartup.GetConfig().EnforceQqMatch)
			{
				string qq = MimiIdentity.Qq;
				if (!string.IsNullOrWhiteSpace(qq) && uint.TryParse(qq, out var result) && result != P_0)
				{
					wXWyhMNT1MV?.Invoke(P_0, qq);
				}
			}
		}
		else
		{
			CmAyh66vOWd = P_0;
			BIyyhoFlpC1 = 1;
		}
	}

	private bool pTfyt02hAbC(byte[] P_0, out uint P_1, out bool P_2)
	{
		P_1 = 0u;
		P_2 = false;
		Func<byte, uint, bool> recordFilter = RecordFilter;
		try
		{
			StartResponse startResponse = CombatCodec.DecodeStartResponse(P_0);
			P_1 = startResponse.MyInfo.Id;
			P_2 = RecordPolicy.IsPlayer(startResponse.CombatType, startResponse.RivalInfo.Id);
			if (startResponse.Code.Code == 0 && !startResponse.IsEmptySuccess)
			{
				return recordFilter?.Invoke(startResponse.CombatType, startResponse.RivalInfo.Id) ?? RecordPolicy.IsPlayer(startResponse.CombatType, startResponse.RivalInfo.Id);
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static bool knZytED8Ta6(byte[] P_0)
	{
		int num = 4;
		while (true)
		{
			if (num + 3 >= P_0.Length)
			{
				return false;
			}
			if (P_0[num] == 188 && P_0[num + 1] == 211 && P_0[num + 2] == 212 && P_0[num + 3] == 216)
			{
				break;
			}
			num++;
		}
		return true;
	}

	private void bQLytuSYU1U(Adf.Frame P_0)
	{
		long? num = null;
		uint num2 = 0u;
		int readyMs = 0;
		int elapsedMs = 0;
		string text = null;
		uint P_1 = 0u;
		bool P_2 = false;
		long num3 = 0L;
		string replyHex = null;
		string replyText = null;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default(DefaultInterpolatedStringHandler);
		long? sinceReadyMs = null;
		while (true)
		{
			CallbackScope533_0 CS_0024_003C_003E8__locals74 = new CallbackScope533_0();
			while (true)
			{
				CS_0024_003C_003E8__locals74.fei0qSFviFO = this;
				CS_0024_003C_003E8__locals74.YF80qxCrcY2 = P_0;
				while (true)
				{
					jKhytHT1HHE(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.Uin);
					Adf.Head head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
					while (true)
					{
						uint cmdId = head.CmdId;
						while (true)
						{
							IL_00c0:
							if (cmdId - 196611 > 2 && cmdId != 196621)
							{
								goto IL_00e4;
							}
							goto IL_00fa;
							IL_00e4:
							if (cmdId == 196741)
							{
								goto IL_00fa;
							}
							bool flag = false;
							goto IL_0104;
							IL_00fa:
							flag = true;
							goto IL_0104;
							IL_0104:
							while (true)
							{
								IL_0104_2:
								if (!flag)
								{
									goto IL_0ef5;
								}
								goto IL_0eff;
								IL_0eff:
								LastSceneFrameAt = Environment.TickCount64;
								goto IL_0ef5;
								IL_0ef5:
								while (true)
								{
									IL_0ef5_2:
									int num4 = 32;
									while (true)
									{
										int num5 = num4;
										while (true)
										{
											int num8;
											long? num7;
											switch (num5)
											{
											case 55:
												break;
											case 46:
												goto IL_00c0;
											case 48:
												goto IL_00e4;
											case 58:
												goto IL_00fa;
											case 31:
												goto IL_0104_2;
											case 2:
												defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body.Length);
												defaultInterpolatedStringHandler.AppendLiteral(" hex=");
												defaultInterpolatedStringHandler.AppendFormatted(Convert.ToHexString(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body, 0, Math.Min(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body.Length, 24)));
												goto case 54;
											case 53:
												num8 = (int)Math.Min(600000L, Environment.TickCount64 - bC1yw2FOiKp);
												goto IL_0ea1;
											case 49:
												num = null;
												goto case 4;
											case 40:
												BattleRecorder.Frame(head.CmdId, CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body, sent: false, CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.Uin, CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.Serial);
												goto case 68;
											case 28:
												SharedBlacklist.ReportAbandonAsync(num2, MyUin, readyMs, elapsedMs, 0, CancellationToken.None);
												Log?.Invoke($"卡加载：对手 {num2} 已加入黑名单（下次直接拒挑战）" + ((text == null) ? "" : ("；举报证据：" + text)));
												goto case 66;
											case 29:
												defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
												goto case 69;
											case 14:
												OBGyUhRLPLi(defaultInterpolatedStringHandler.ToStringAndClear());
												goto case 11;
											case 22:
												head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
												goto case 52;
											case 66:
												head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
												goto case 37;
											case 3:
												SharedBlacklist.ReportAsync(num2, "stall", CancellationToken.None);
												goto case 30;
											case 13:
												if (CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body.Length < 8)
												{
													goto case 66;
												}
												goto case 70;
											case 23:
												head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
												goto case 40;
											case 42:
												if (head.CmdId == 720898)
												{
													goto case 38;
												}
												goto case 11;
											case 9:
												if (!_socketTap.ReplayActive)
												{
													goto case 22;
												}
												goto case 68;
											case 24:
												head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
												goto case 15;
											case 10:
												defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body.Length);
												defaultInterpolatedStringHandler.AppendLiteral(" hex=");
												goto case 25;
											case 45:
												if (head.CmdId == 720899)
												{
													goto case 44;
												}
												goto case 27;
											case 34:
												Lqxym1OfrsU(delegate
												{
													if (CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.CmdId == 722197 && !CS_0024_003C_003E8__locals74.fei0qSFviFO._socketTap.ReplayActive && CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.Uin == CS_0024_003C_003E8__locals74.fei0qSFviFO.jSnywPdjHxo.MyUin && CS_0024_003C_003E8__locals74.fei0qSFviFO.jSnywPdjHxo.State.CombatType == 17 && CS_0024_003C_003E8__locals74.fei0qSFviFO.GetQueryObservations().GetCachedRankLevel(CS_0024_003C_003E8__locals74.fei0qSFviFO.jSnywPdjHxo.MyUin, CS_0024_003C_003E8__locals74.fei0qSFviFO.jSnywPdjHxo.RivalUin, CS_0024_003C_003E8__locals74.fei0qSFviFO.BattleStartedAt).HasValue)
													{
														CS_0024_003C_003E8__locals74.fei0qSFviFO.s2uywdLHTYm = (CS_0024_003C_003E8__locals74.fei0qSFviFO.HnrywYrtMn5 = true);
													}
													bool flag2 = CS_0024_003C_003E8__locals74.blh0qcseBrN != 0;
													if (flag2)
													{
														byte combatType = CS_0024_003C_003E8__locals74.fei0qSFviFO.jSnywPdjHxo.State.CombatType;
														bool flag3 = ((combatType == 17 || combatType == 21) ? true : false);
														flag2 = flag3;
													}
													if (flag2 && (CS_0024_003C_003E8__locals74.blh0qcseBrN == CS_0024_003C_003E8__locals74.fei0qSFviFO.jSnywPdjHxo.MyUin || CS_0024_003C_003E8__locals74.blh0qcseBrN == CS_0024_003C_003E8__locals74.fei0qSFviFO.jSnywPdjHxo.RivalUin))
													{
														CS_0024_003C_003E8__locals74.fei0qSFviFO.s2uywdLHTYm = true;
														CS_0024_003C_003E8__locals74.fei0qSFviFO.HnrywYrtMn5 = true;
													}
													try
													{
														bool flag4 = !CS_0024_003C_003E8__locals74.fei0qSFviFO._socketTap.ReplayActive;
														CS_0024_003C_003E8__locals74.fei0qSFviFO.VmwytPTlwKc(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.CmdId, CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body, flag4, flag4 ? CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.Uin : 0u);
													}
													catch (Exception ex2)
													{
														if (!CS_0024_003C_003E8__locals74.fei0qSFviFO._socketTap.ReplayActive)
														{
															CS_0024_003C_003E8__locals74.fei0qSFviFO.UqhywG3sNBd.mXNgSn7iXqt(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.CmdId, ex2);
														}
														CS_0024_003C_003E8__locals74.fei0qSFviFO.LastError = ex2.Message;
														CS_0024_003C_003E8__locals74.fei0qSFviFO.Log?.Invoke("frame 0x" + CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.CmdId.ToString("X6") + " decode failed: " + ex2.Message);
													}
												});
												return;
											case 30:
												if (bC1yw2FOiKp != 0)
												{
													goto case 53;
												}
												num8 = 0;
												goto IL_0ea1;
											case 51:
												Log?.Invoke($"卡加载回执：本局我方已放弃避让，不记对手 {num2} 到黑名单");
												goto case 66;
											case 52:
												if (head.CmdId != 720897)
												{
													goto case 23;
												}
												goto case 64;
											case 44:
												if (!fjRywRaQyVJ || calyw9tQAkn != 1)
												{
													goto case 27;
												}
												goto case 56;
											case 64:
												if (!pTfyt02hAbC(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body, out P_1, out P_2))
												{
													goto case 23;
												}
												goto case 8;
											case 70:
												if (CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body[0] != byte.MaxValue || !knZytED8Ta6(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body))
												{
													goto case 66;
												}
												num2 = jSnywPdjHxo.RivalUin;
												goto case 47;
											case 36:
												if (BattleStartedAt <= 0)
												{
													goto IL_0ee5;
												}
												readyMs = (int)Math.Min(600000L, Math.Max(0L, bC1yw2FOiKp - BattleStartedAt));
												goto case 28;
											case 38:
												if (udSywk9kQRS)
												{
													goto case 5;
												}
												goto case 11;
											case 67:
												try
												{
													File.AppendAllText(Path.Combine(Path.GetTempPath(), "mx_tap.jsonl"), "{\"cmd\":\"0x" + CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.CmdId.ToString("X6") + "\",\"hex\":\"" + Convert.ToHexString(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body) + "\"}" + Environment.NewLine);
												}
												catch
												{
												}
												goto case 34;
											case 15:
												if (head.CmdId != 720897)
												{
													goto IL_0ebf;
												}
												goto case 16;
											case 50:
												if (!InBattle || num3 <= 0 || num3 < BattleStartedAt)
												{
													goto case 49;
												}
												num7 = Environment.TickCount64 - num3;
												goto IL_0e98;
											case 26:
												replyHex = Convert.ToHexString(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body, 0, Math.Min(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body.Length, 24));
												replyText = "未能读取回执文字";
												goto case 65;
											case 60:
												defaultInterpolatedStringHandler.AppendLiteral("收到 0x0B0002 回包 len=");
												goto case 10;
											case 17:
												if (head.CmdId != 722197)
												{
													goto case 57;
												}
												goto case 18;
											case 1:
											case 7:
												head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
												goto case 45;
											case 12:
												defaultInterpolatedStringHandler.AppendLiteral(" hex=");
												goto case 59;
											case 27:
												if (RecordFrames)
												{
													goto case 9;
												}
												goto case 68;
											case 25:
												defaultInterpolatedStringHandler.AppendFormatted(Convert.ToHexString(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body, 0, Math.Min(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body.Length, 12)));
												goto case 14;
											case 56:
												defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
												defaultInterpolatedStringHandler.AppendLiteral("探针回包 0x0B0003 len=");
												defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body.Length);
												goto case 12;
											case 54:
												AKdyUNqPAhO(defaultInterpolatedStringHandler.ToStringAndClear());
												goto case 1;
											case 61:
												hP3ywNyhi6e = true;
												goto case 29;
											case 78:
												readyMs = 0;
												goto case 28;
											case 59:
												defaultInterpolatedStringHandler.AppendFormatted(Convert.ToHexString(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body, 0, Math.Min(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body.Length, 24)));
												AKdyUNqPAhO(defaultInterpolatedStringHandler.ToStringAndClear());
												goto case 27;
											case 32:
												try
												{
													dKlyhSvAdX2?.Invoke(CS_0024_003C_003E8__locals74.YF80qxCrcY2);
												}
												catch
												{
												}
												CS_0024_003C_003E8__locals74.blh0qcseBrN = 0u;
												goto case 33;
											case 21:
												if (!_socketTap.ReplayActive)
												{
													goto case 41;
												}
												goto case 35;
											case 68:
												if (!kn3ywcCldQG)
												{
													goto case 34;
												}
												goto case 67;
											case 4:
												num7 = num;
												goto IL_0e98;
											case 47:
												if (!KadywAbLidw)
												{
													if (num2 == 0)
													{
														goto case 66;
													}
													BattleChallengeBlacklist.Add(num2, "卡加载");
													num3 = UqhywG3sNBd.uadgSjXJS4k();
													goto case 50;
												}
												goto case 51;
											case 41:
												try
												{
													CS_0024_003C_003E8__locals74.blh0qcseBrN = GetQueryObservations().ObserveServerFrame(CS_0024_003C_003E8__locals74.YF80qxCrcY2);
												}
												catch
												{
												}
												goto case 35;
											case 33:
												if (_hookActive)
												{
													goto case 21;
												}
												goto case 35;
											case 35:
												head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
												goto case 17;
											case 0:
												if (head.CmdId != 720898 || !fjRywRaQyVJ)
												{
													goto case 1;
												}
												goto case 61;
											case 16:
												Task.Run(async () =>
												{
													try
													{
														await Task.Delay(40).ConfigureAwait(false);
														CS_0024_003C_003E8__locals74.fei0qSFviFO.OkFyURVnQTF(CS_0024_003C_003E8__locals74.fei0qSFviFO.jSnywPdjHxo.RivalUin);
													}
													catch
													{
													}
												});
												goto IL_0ebf;
											case 57:
												head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
												goto case 43;
											case 5:
												defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
												goto case 60;
											case 69:
												defaultInterpolatedStringHandler.AppendLiteral("收到 0x0B0002 回包 len=");
												goto case 2;
											case 43:
												if (head.CmdId != 720898)
												{
													goto case 66;
												}
												goto case 13;
											case 65:
												try
												{
													replyText = CombatCodec.DecodeResLoadedAck(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body).Code.Message;
												}
												catch (CombatDecodeException)
												{
												}
												goto case 6;
											case 37:
												if (head.CmdId == 722196)
												{
													try
													{
														LadderProfile? ladderProfile = GameDirectoryClient.lEVyjeXq66i(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body);
														if (ladderProfile.HasValue)
														{
															LadderProfile valueOrDefault = ladderProfile.GetValueOrDefault();
															vHOyUwWkMXo($"leftPlayTimes={valueOrDefault.LeftPlayTimes} 胜点={valueOrDefault.WinPoint} 总场={valueOrDefault.AllNums} 段位={valueOrDefault.RankLevel}");
														}
													}
													catch
													{
													}
												}
												goto case 24;
											case 11:
											case 62:
												head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
												goto case 0;
											case 8:
												BattleRecorder.EnsureStarted("battle", P_1, P_2);
												goto case 23;
											case 18:
												try
												{
													QueryLadder[] array = GameDirectoryClient.EQayjYGLOhE(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Body);
													int num6 = -1;
													for (int i = 0; i < array.Length; i++)
													{
														if (array[i].Uin == CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.Uin)
														{
															num6 = i;
															break;
														}
													}
													Action<string> log = Log;
													if (log != null)
													{
														string obj3;
														if (num6 < 0)
														{
															defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
															defaultInterpolatedStringHandler.AppendLiteral("board-recv ser=0x");
															defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.Serial, "X8");
															defaultInterpolatedStringHandler.AppendLiteral(" rows=");
															defaultInterpolatedStringHandler.AppendFormatted(array.Length);
															defaultInterpolatedStringHandler.AppendLiteral(" self=不在榜内");
															obj3 = defaultInterpolatedStringHandler.ToStringAndClear();
														}
														else
														{
															defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 4);
															defaultInterpolatedStringHandler.AppendLiteral("board-recv ser=0x");
															defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head.Serial, "X8");
															defaultInterpolatedStringHandler.AppendLiteral(" rows=");
															defaultInterpolatedStringHandler.AppendFormatted(array.Length);
															defaultInterpolatedStringHandler.AppendLiteral(" ");
															defaultInterpolatedStringHandler.AppendLiteral("self=#");
															defaultInterpolatedStringHandler.AppendFormatted(array[num6].Rank);
															defaultInterpolatedStringHandler.AppendLiteral(" lvl=");
															defaultInterpolatedStringHandler.AppendFormatted(array[num6].RankLevel?.ToString() ?? "-");
															obj3 = defaultInterpolatedStringHandler.ToStringAndClear();
														}
														log(obj3);
													}
												}
												catch
												{
												}
												goto case 57;
											case 6:
												text = StallReport.Record(num2, jSnywPdjHxo.RivalName ?? "", sinceReadyMs, replyHex, replyText);
												goto case 3;
											case 1059:
												continue;
											default:
												goto IL_0ef5_2;
											case 63:
												goto IL_0eff;
											case 71:
												goto end_IL_00b2;
											case 19:
												goto end_IL_0f34;
											case 20:
												goto end_IL_0f40;
												IL_0e98:
												sinceReadyMs = num7;
												goto case 26;
												IL_0ea1:
												elapsedMs = num8;
												if (bC1yw2FOiKp > 0)
												{
													goto case 36;
												}
												goto case 78;
												IL_0ebf:
												head = CS_0024_003C_003E8__locals74.YF80qxCrcY2.Head;
												goto case 42;
											}
											break;
										}
										break;
										IL_0ee5:
										num4 = 78;
									}
									break;
								}
								break;
							}
							break;
						}
						continue;
						end_IL_00b2:
						break;
					}
					continue;
					end_IL_0f34:
					break;
				}
				continue;
				end_IL_0f40:
				break;
			}
		}
	}

	public IReadOnlyList<(uint Uin, string Kind, int Reports)> BlacklistedInScene(int withinSeconds = 300)
	{
		List<(uint, string, int)> list = new List<(uint, string, int)>();
		long tickCount = Environment.TickCount64;
		ushort scene = Scene;
		if (scene == 0)
		{
			return list;
		}
		foreach (KeyValuePair<uint, (ushort, long)> item in EyiywSwbF8h)
		{
			if (item.Value.Item1 == scene && tickCount - item.Value.Item2 <= (long)withinSeconds * 1000L && SharedBlacklist.Contains(item.Key))
			{
				SharedBlacklist.TryDescribe(item.Key, out var kind, out var reports);
				list.Add((item.Key, kind, reports));
			}
		}
		return list;
	}

	private void WfRytK6VOHI(PlayerProfile P_0, bool P_1)
	{
		CallbackScope535_0 CS_0024_003C_003E8__locals22 = new CallbackScope535_0();
		CS_0024_003C_003E8__locals22.KiW0q55ETpn = P_0;
		if (CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin == 0)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin == jSnywPdjHxo.MyUin)
		{
			MyNickname = CS_0024_003C_003E8__locals22.KiW0q55ETpn.Nickname;
		}
		PlayerProfile value;
		bool flag = EugywMTtsUn.TryGetValue(CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin, out value);
		EugywMTtsUn[CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin] = CS_0024_003C_003E8__locals22.KiW0q55ETpn;
		EyiywSwbF8h[CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin] = (Scene, Environment.TickCount64);
		if (P_1 && _hookActive)
		{
			GetQueryObservations().exLyQW4j51p(CS_0024_003C_003E8__locals22.KiW0q55ETpn, MyUin);
			if (!InBattle && SceneReady && CS_0024_003C_003E8__locals22.KiW0q55ETpn.Source == "0x03000D" && CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin != MyUin && !_sceneRankQueue.Any<(uint, long)>(((uint Uin, long SeenAt) candidate) => candidate.Uin == CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin))
			{
				if (_sceneRankQueue.Count >= 32)
				{
					_sceneRankQueue.Dequeue();
				}
				_sceneRankQueue.Enqueue((CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin, Environment.TickCount64));
			}
		}
		if ((!flag || value.TrainerLevel != CS_0024_003C_003E8__locals22.KiW0q55ETpn.TrainerLevel || !(value.Nickname == CS_0024_003C_003E8__locals22.KiW0q55ETpn.Nickname)) && (CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin == jSnywPdjHxo.MyUin || CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin == jSnywPdjHxo.RivalUin))
		{
			Log?.Invoke("mark " + CS_0024_003C_003E8__locals22.KiW0q55ETpn.Nickname + "(" + CS_0024_003C_003E8__locals22.KiW0q55ETpn.Uin + ") trainer=" + CS_0024_003C_003E8__locals22.KiW0q55ETpn.TrainerLevel + " [" + TrainerRank.Text(CS_0024_003C_003E8__locals22.KiW0q55ETpn.TrainerLevel) + "] src=" + CS_0024_003C_003E8__locals22.KiW0q55ETpn.Source);
			s2uywdLHTYm = true;
		}
	}

	private void VmwytPTlwKc(uint P_0, byte[] P_1, bool P_2 = false, uint P_3 = 0u)
	{
		CallbackScope536_0 CS_0024_003C_003E8__locals61 = new CallbackScope536_0();
		CS_0024_003C_003E8__locals61.j6v0q8Z2kId = P_1;
		LastFrameAt = Environment.TickCount64;
		bool flag = P_2;
		if (flag)
		{
			int num = ((P_0 == 720897 || P_0 == 720900 || P_0 - 720903 <= 1) ? 1 : ((P_0 == 720899 && CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length >= 4 && BinaryPrimitives.ReadInt32BigEndian(CS_0024_003C_003E8__locals61.j6v0q8Z2kId) != 0) ? 1 : 0));
			flag = (byte)num != 0;
		}
		if (flag)
		{
			LnmywuX01rs.A1yHqGprbJr();
		}
		if (P_0 > 720916)
		{
			switch (P_0)
			{
			default:
				return;
			case 720927u:
				QBaymqK2fVL(P_3);
				return;
			case 720920u:
				if (Environment.TickCount64 - Interlocked.Read(in _socketTap.VipHealFakedAt) >= 1500)
				{
					if (CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length >= 4 && CS_0024_003C_003E8__locals61.j6v0q8Z2kId[0] == 0 && CS_0024_003C_003E8__locals61.j6v0q8Z2kId[1] == 0 && CS_0024_003C_003E8__locals61.j6v0q8Z2kId[2] == 0 && CS_0024_003C_003E8__locals61.j6v0q8Z2kId[3] == 0)
					{
						RecoverOkAt = Environment.TickCount64;
						if (jSnywPdjHxo.NoteAllHealed() > 0)
						{
							s2uywdLHTYm = true;
							HnrywYrtMn5 = true;
						}
					}
				}
				else
				{
					Interlocked.Exchange(ref _socketTap.VipHealFakedAt, 0L);
					J4uywwmfRMC?.Invoke();
				}
				return;
			case 720994u:
			{
				if (CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length < 6)
				{
					return;
				}
				ushort[] array = new ushort[6];
				int num2 = CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length - 6;
				for (int i = 0; i < 6; i++)
				{
					array[i] = CS_0024_003C_003E8__locals61.j6v0q8Z2kId[num2 + i];
				}
				if (CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length == 37 && array.All((ushort t) => t <= 31))
				{
					lock (V4UyC92QbUG)
					{
						int num3 = TeamPets.FindIndex((TeamPet p) => p.Slot == CS_0024_003C_003E8__locals61.j6v0q8Z2kId[0]);
						if (P_3 != 0 && lLdyCkcfSVk == P_3 && num3 >= 0)
						{
							TeamPet teamPet = TeamPets[num3];
							bool flag2 = teamPet.Talents.SequenceEqual(CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Skip(num2 - 6).Take(6).Select((Func<byte, ushort>)((byte result) => result)));
							if (flag2 || yOhymIhGbNJ(teamPet))
							{
								List<TeamPet> teamPets = TeamPets;
								TeamPet teamPet2;
								if (!flag2)
								{
									teamPet2 = teamPet;
								}
								else
								{
									teamPet2 = teamPet.Clone();
									teamPet2.Talents = array;
								}
								teamPets[num3] = Tc6ymWMcw5w(teamPet2);
								Interlocked.Increment(ref n29yCsky9C8);
							}
						}
					}
				}
				LastTalent = array;
				LastTalentAt = Environment.TickCount64;
				mlcyhGOgTCT?.Invoke(array);
				Log?.Invoke("talent push " + string.Join(",", array));
				s2uywdLHTYm = true;
				return;
			}
			case 721000u:
			{
				ReturnCode returnCode = EffortAllocationPlanner.CjEy1F9PcR9(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
				if ((object)returnCode != null && returnCode.Code == 0)
				{
					QBaymqK2fVL(P_3);
				}
				return;
			}
			case 721029u:
			case 721030u:
				if (EquipWire.d9ny1tmLIJx(CS_0024_003C_003E8__locals61.j6v0q8Z2kId))
				{
					QBaymqK2fVL(P_3);
				}
				return;
			case 722458u:
				break;
			}
		}
		else
		{
			if (P_0 <= 196621)
			{
				switch (P_0)
				{
				case 196611u:
				{
					byte[] array2 = InGameReplay.SelfRecord(CS_0024_003C_003E8__locals61.j6v0q8Z2kId, _socketTap.LastUin);
					if (array2 != null)
					{
						Volatile.Write(ref KriyCRql6uW, array2);
					}
					ushort num6 = LiveProto.SceneOf(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
					if (num6 == 0)
					{
						break;
					}
					N4mymAOwkSa(num6, P_2, 0, P_0);
					SceneReady = true;
					{
						foreach (PlayerProfile item in PlayerMarkCodec.DecodeRoleList(CS_0024_003C_003E8__locals61.j6v0q8Z2kId))
						{
							WfRytK6VOHI(item, P_2);
						}
						break;
					}
				}
				case 196612u:
				{
					ushort num5 = LiveProto.SceneOf(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
					if (num5 != 0)
					{
						N4mymAOwkSa(num5, P_2, LiveProto.SceneVersionOf(CS_0024_003C_003E8__locals61.j6v0q8Z2kId), P_0);
						SceneReady = true;
					}
					break;
				}
				case 196609u:
					Room = LiveProto.LoginRoomRoom(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
					break;
				case 196613u:
					if (CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length >= 2)
					{
						ushort num4 = (ushort)((CS_0024_003C_003E8__locals61.j6v0q8Z2kId[0] << 8) | CS_0024_003C_003E8__locals61.j6v0q8Z2kId[1]);
						if (num4 != 0)
						{
							N4mymAOwkSa(num4, P_2, 0, P_0);
							SceneReady = true;
						}
					}
					break;
				case 196621u:
				{
					PlayerProfile playerProfile = PlayerMarkCodec.DecodeRoleData(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
					if (playerProfile != null)
					{
						WfRytK6VOHI(playerProfile, P_2);
					}
					break;
				}
				}
				return;
			}
			StartResponse startResponse;
			bool flag5;
			bool flag3;
			switch (P_0)
			{
			case 720897u:
			{
				bool inBattle = InBattle;
				long p_7 = b1fyCtHEtYp.GEsHMMhQibX();
				startResponse = CombatCodec.DecodeStartResponse(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
				if (startResponse.IsEmptySuccess)
				{
					if (P_2)
					{
						BattleEventRecorder.qL4gS8VNKHY(InBattle, CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length);
					}
					return;
				}
				LastStartCode = startResponse.Code.Code;
				LastStartMessage = startResponse.Code.Message;
				LastStartReplyAt = Environment.TickCount64;
				MatchRequestAt = 0L;
				Ow0yCdw8Fa8 = false;
				if (startResponse.Code.Code == 0)
				{
					CombatRound.Start(jSnywPdjHxo, dKpywoERfBn, Broadcast, startResponse, Catalog);
					TeamObservation teamObservation = GVsyml5MgmQ(jSnywPdjHxo.MyUin);
					if ((object)teamObservation != null)
					{
						dKpywoERfBn.Computation.SetOwnEvidence(teamObservation.NqRyUikYbS1(), teamObservation.ohvyUWYJm97(), teamObservation.arWyUVLqDnu().ToUnixTimeMilliseconds(), DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
					}
					LastBattleWild = RecoveryPolicy.IsWildBattle(startResponse.CombatType, startResponse.RivalInfo.Id);
					LastCombatType = startResponse.CombatType;
					LastRivalId = startResponse.RivalInfo.Id;
					CurrentBattleByRoutine = OVpyCm3t4vh.Consume(RoutineBattleLease, startResponse.CombatType, startResponse.RivalInfo.Id, startResponse.MyInfo.Id) && ((zQ7ywXaveXV && startResponse.CombatType == 17) || !RecordPolicy.IsPlayer(startResponse.CombatType, startResponse.RivalInfo.Id));
					if (RoutineBattleLease && !CurrentBattleByRoutine)
					{
						Log?.Invoke($"routine lease: battle type={startResponse.CombatType} rival={startResponse.RivalInfo.Id} is NOT the routine's → routine frames blocked");
					}
					LastBattleByRoutine = CurrentBattleByRoutine;
					if (RecordFrames && _hookActive && P_2 && (RecordFilter?.Invoke(startResponse.CombatType, startResponse.RivalInfo.Id) ?? RecordPolicy.IsPlayer(startResponse.CombatType, startResponse.RivalInfo.Id)))
					{
						BattleRecorder.Start($"b{startResponse.CombatType}-{startResponse.RivalInfo.Id:X}", startResponse.MyInfo.Id, RecordPolicy.IsPlayer(startResponse.CombatType, startResponse.RivalInfo.Id));
					}
					if (CurrentBattleByRoutine)
					{
						dKpywoERfBn.Delay.Stop();
					}
					if (!(_hookActive && P_2) || CurrentBattleByRoutine)
					{
						GetQueryObservations().MRxyQiYLJcy();
					}
					else
					{
						GetQueryObservations().A92yQvKAxmw(startResponse, MyUin, dKpywoERfBn.Delay.Snapshot.Active);
					}
					InBattle = true;
					oFTymKIPZwy(P_0: true);
					BattleStartedAt = Environment.TickCount64;
					if (P_2 && b1fyCtHEtYp.U32HMPS6Ym8(p_7, new RoutineBattleStamp(BattleStartedAt, Broadcast.Generation, startResponse.MyInfo.Id), P_3, inBattle, CurrentBattleByRoutine, _socketTap.ReplayActive, startResponse.CombatType))
					{
						g6UymLGDkEZ("native_battle_confirmed");
					}
					MyActedAt = 0L;
					RoundResolvedAt = 0L;
					MatchRequestAt = 0L;
					BattleEndedAt = 0L;
					_pendingSettledRankBattleStartedAt = 0L;
					flag = _hookActive && P_2;
					if (flag)
					{
						byte combatType = startResponse.CombatType;
						flag3 = ((combatType == 17 || combatType == 21) ? true : false);
						flag = flag3;
					}
					flag5 = flag;
					if (flag5)
					{
						byte type = startResponse.RivalInfo.Type;
						if ((uint)type > 9u)
						{
							if (type != 17 && type != 21)
							{
								goto IL_0c7d;
							}
						}
						else if (type != 3 && type != 9)
						{
							goto IL_0c7d;
						}
						flag3 = true;
						goto IL_1b81;
					}
					goto IL_1b88;
				}
				OVpyCm3t4vh.Release();
				if (P_2 && !_socketTap.ReplayActive)
				{
					b1fyCtHEtYp.jomHMG3hVVn(p_7, P_3);
				}
				if (P_2)
				{
					BattleEventRecorder.n7agSLBl7N8(startResponse.Code.Code);
				}
				Log?.Invoke($"start refused code=0x{startResponse.Code.Code:X} msg={startResponse.Code.Message}");
				s2uywdLHTYm = true;
				return;
			}
			case 720898u:
				if (InBattle)
				{
					int code = CombatCodec.DecodeResLoadedAck(CS_0024_003C_003E8__locals61.j6v0q8Z2kId).Code.Code;
					long tickCount = Environment.TickCount64;
					if (P_2)
					{
						UqhywG3sNBd.NyPgS4hSI2Z(BattlePlaybackMilestones.ResourceAck, tickCount, code);
					}
					if (code == 0)
					{
						HnrywYrtMn5 |= CombatRound.Ready(jSnywPdjHxo, dKpywoERfBn, Broadcast, Catalog, tickCount);
						s2uywdLHTYm = true;
					}
				}
				ReadyAcks++;
				LastBattleAt = Environment.TickCount64;
				return;
			default:
				return;
			case 720899u:
				if (InBattle)
				{
					try
					{
						CombatCodec.DecodeResLoadedAck(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
						dKpywoERfBn.Delay.ActionAck(Environment.TickCount64);
						s2uywdLHTYm = true;
					}
					catch (CombatDecodeException)
					{
					}
				}
				if (CardProbeEnabled && CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length >= 8)
				{
					int num8 = CS_0024_003C_003E8__locals61.j6v0q8Z2kId[6];
					int value = CS_0024_003C_003E8__locals61.j6v0q8Z2kId[7];
					int value2 = ((CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length > 8) ? CS_0024_003C_003E8__locals61.j6v0q8Z2kId[8] : 0);
					int value3 = ((CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length > 9) ? CS_0024_003C_003E8__locals61.j6v0q8Z2kId[9] : 0);
					int myActiveIndex = jSnywPdjHxo.MyActiveIndex;
					Log?.Invoke($"card-probe len={CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length} hex={Convert.ToHexString(CS_0024_003C_003E8__locals61.j6v0q8Z2kId)} type={num8} idx={value} active={myActiveIndex} tail={value2:X2}{value3:X2}" + ((num8 == 2 && e4XyCFesvtF != 0) ? $"  swap-ack(old) req={jbeyCixJkqm}->{e4XyCFesvtF}" : ""));
				}
				if (CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length >= 4)
				{
					int num9 = (LastActionCode = (CS_0024_003C_003E8__locals61.j6v0q8Z2kId[0] << 24) | (CS_0024_003C_003E8__locals61.j6v0q8Z2kId[1] << 16) | (CS_0024_003C_003E8__locals61.j6v0q8Z2kId[2] << 8) | CS_0024_003C_003E8__locals61.j6v0q8Z2kId[3]);
					int num11 = num9;
					if (num11 != 0)
					{
						if (P_2 && InBattle)
						{
							UqhywG3sNBd.aDKgSJltmO3(jSnywPdjHxo, num11, null, P_3: false);
							EmergencyRequest i5QyCZfsIVF = I5QyCZfsIVF;
							int? p_ = num11;
							CsfymoiGiO5("ack", i5QyCZfsIVF, "unpaired_rejection", null, p_);
						}
					}
					else
					{
						ActionAcks++;
						try
						{
							FightAck fightAck = CombatCodec.DecodeFightAck(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
							bool flag4 = jSnywPdjHxo.NoteActionAck(fightAck.ReqType, fightAck.SpiritIndex, fightAck.SkillIndex, fightAck.PpLeft);
							if (flag4 && InBattle && !_socketTap.ReplayActive)
							{
								dKpywoERfBn.SpiritLure.NoteConfirmedUse(fightAck.SpiritIndex, fightAck.SkillIndex, fightAck.PpLeft);
								dKpywoERfBn.Morpheus.NoteConfirmedUse(fightAck.SpiritIndex, fightAck.SkillIndex, fightAck.PpLeft);
							}
							if (flag4)
							{
								s2uywdLHTYm = true;
								HnrywYrtMn5 = true;
							}
							if (P_2 && InBattle)
							{
								UqhywG3sNBd.aDKgSJltmO3(jSnywPdjHxo, num11, fightAck, flag4);
								EmergencyRequest i5QyCZfsIVF2 = I5QyCZfsIVF;
								int? p_2 = num11;
								FightAck p_3 = fightAck;
								CsfymoiGiO5("ack", i5QyCZfsIVF2, null, null, p_2, p_3);
							}
						}
						catch
						{
							if (P_2 && InBattle)
							{
								EmergencyRequest i5QyCZfsIVF3 = I5QyCZfsIVF;
								int? p_4 = num11;
								CsfymoiGiO5("ack", i5QyCZfsIVF3, "decode_incomplete", null, p_4);
							}
						}
					}
				}
				else
				{
					ActionAcks++;
				}
				LastBattleAt = Environment.TickCount64;
				return;
			case 720903u:
			{
				if (!InBattle)
				{
					return;
				}
				ReplaceSpirit replaceSpirit = CombatCodec.DecodeReplaceSpirit(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
				CombatRound.Switch(jSnywPdjHxo, dKpywoERfBn, Broadcast, replaceSpirit, Catalog);
				Pu9ymPjTGBI();
				if (jSnywPdjHxo.IsMine(replaceSpirit.Id))
				{
					if (hrZyCIJJLuL != 0 && hrZyCIJJLuL != replaceSpirit.NewIndex)
					{
						ARFyCBRkagf++;
						K1pymuqHb0E();
					}
					Tt2yCVX1qMi = replaceSpirit.NewIndex;
				}
				LastBattleAt = Environment.TickCount64;
				RoundResolvedAt = LastBattleAt;
				if (P_2)
				{
					UqhywG3sNBd.FIJgSdCg171(jSnywPdjHxo, replaceSpirit);
					EmergencyRequest p8hyCjwB2fH = P8hyCjwB2fH;
					string p_5 = (jSnywPdjHxo.IsMine(replaceSpirit.Id) ? "mine" : "other");
					int? p_6 = replaceSpirit.NewIndex;
					CsfymoiGiO5("replacement", p8hyCjwB2fH, p_5, null, null, null, p_6);
				}
				Log?.Invoke("replace id=" + replaceSpirit.Id + " old=" + replaceSpirit.OldIndex + " new=" + replaceSpirit.NewIndex + " myActive=" + jSnywPdjHxo.MyActiveIndex + " rivalActive=" + jSnywPdjHxo.RivalActiveIndex);
				s2uywdLHTYm = true;
				HnrywYrtMn5 = true;
				return;
			}
			case 720916u:
				if (CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length > 9)
				{
					ObserveTeamSnapshot(CS_0024_003C_003E8__locals61.j6v0q8Z2kId, P_3);
				}
				return;
			case 720904u:
				if (InBattle && CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length >= 4)
				{
					Pu9ymPjTGBI();
					YyYyCngwZlP = true;
					TBGyC7uI7ue = jSnywPdjHxo.Round;
					if (P_2)
					{
						CsfymoiGiO5("ready", P8hyCjwB2fH);
					}
					long tickCount3 = Environment.TickCount64;
					if (P_2)
					{
						UqhywG3sNBd.NyPgS4hSI2Z(BattlePlaybackMilestones.FirstReady, tickCount3);
						UqhywG3sNBd.eUbgSiAFfVl(tickCount3);
					}
					HnrywYrtMn5 |= CombatRound.Ready(jSnywPdjHxo, dKpywoERfBn, Broadcast, Catalog, tickCount3);
					s2uywdLHTYm = true;
				}
				LastBattleAt = Environment.TickCount64;
				return;
			case 720911u:
				if (CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length < 4 || CS_0024_003C_003E8__locals61.j6v0q8Z2kId[0] != 0 || CS_0024_003C_003E8__locals61.j6v0q8Z2kId[1] != 0 || CS_0024_003C_003E8__locals61.j6v0q8Z2kId[2] != 0 || CS_0024_003C_003E8__locals61.j6v0q8Z2kId[3] != 0)
				{
					return;
				}
				QBaymqK2fVL(P_3);
				HealOkAt = Environment.TickCount64;
				if (EfIyCQON66h.Item1 != 0 || EfIyCQON66h.Item2 != 0)
				{
					if (jSnywPdjHxo.NotePetHealed(EfIyCQON66h.Item1, EfIyCQON66h.Item2))
					{
						s2uywdLHTYm = true;
						HnrywYrtMn5 = true;
					}
					EfIyCQON66h = default((int, int));
				}
				return;
			case 720900u:
			{
				FightResult fightResult = CombatCodec.DecodeFightResult(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
				if (!InBattle)
				{
					LastBattleAt = Environment.TickCount64;
					CombatResultInfo combatResInfo = fightResult.CombatResInfo;
					if (combatResInfo != null && combatResInfo.Finished != 0)
					{
						ServerBattleClosedAt = Environment.TickCount64;
						Log?.Invoke($"fight-result finished={fightResult.CombatResInfo.Finished} 本地不在战斗 → 服务端已结算");
						s2uywdLHTYm = true;
						HnrywYrtMn5 = true;
					}
				}
				else
				{
					if (fightResult.Round < jSnywPdjHxo.Round || dKpywoERfBn.WnIgj0KIDWu(fightResult.Round, CS_0024_003C_003E8__locals61.j6v0q8Z2kId))
					{
						return;
					}
					long num7 = _socketTap.WPJyhqy5fih();
					long tickCount2 = Environment.TickCount64;
					bool active = dKpywoERfBn.Delay.Snapshot.Active;
					if (!CombatRound.f3hgBfBRxt0(jSnywPdjHxo, dKpywoERfBn, Broadcast, fightResult, Catalog, Log, (num7 > 0) ? new long?(tickCount2 - num7) : ((long?)null)))
					{
						return;
					}
					Pu9ymPjTGBI();
					dKpywoERfBn.GergjEhE5Ni(fightResult.Round, CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
					if (_hookActive && P_2)
					{
						GetQueryObservations().MmayQBV7iHf(fightResult, active, dKpywoERfBn.Delay.Count);
					}
					LastBattleAt = tickCount2;
					RoundResolvedAt = LastBattleAt;
					CombatResultInfo combatResInfo2 = fightResult.CombatResInfo;
					if (combatResInfo2 != null && combatResInfo2.Finished != 0)
					{
						if (_hookActive && P_2 && !CurrentBattleByRoutine && dKpywoERfBn.Delay.Count > 10 && jSnywPdjHxo.MyUin != 0 && jSnywPdjHxo.MyUin != jSnywPdjHxo.RivalUin && RecordPolicy.IsPlayer(CurrentCombatType, jSnywPdjHxo.RivalUin))
						{
							A7YyCxhNWKB.Insert(0, (jSnywPdjHxo.MyUin, new DelayReport(jSnywPdjHxo.RivalUin, jSnywPdjHxo.RivalName ?? "", dKpywoERfBn.Delay.Count, DateTime.Now)));
							if (A7YyCxhNWKB.Count > 20)
							{
								A7YyCxhNWKB.RemoveAt(20);
							}
						}
						if (RoutineAutoEscape.MayEscape(CurrentBattleByRoutine, CurrentCombatType))
						{
							SettledRoutineBattle = BattleStartedAt;
						}
						InBattle = false;
						BattleEndedAt = Environment.TickCount64;
						if (P_2 && !_socketTap.ReplayActive && LastCombatType == 21)
						{
							_lastElementSettlementAt = BattleEndedAt;
							_nextOwnRankQueryAt = 0;
						}
						if (P_2 && _hasLiveRankedOpponent)
						{
							_pendingSettledRankBattleStartedAt = BattleStartedAt;
						}
						if (P_2 && BattleRecorder.Recording)
						{
							BattleRecorder.StopAndUploadAsync();
						}
					}
					if (P_2)
					{
						UqhywG3sNBd.EKFgSF4Oonj(jSnywPdjHxo, fightResult, tickCount2);
					}
					s2uywdLHTYm = true;
					HnrywYrtMn5 = true;
				}
				return;
			}
			case 196629u:
			{
				PlayerProfile playerProfile2 = PlayerMarkCodec.DecodeUserDetail(CS_0024_003C_003E8__locals61.j6v0q8Z2kId);
				if (playerProfile2 != null)
				{
					WfRytK6VOHI(playerProfile2, P_2);
				}
				return;
			}
			case 720906u:
				Log?.Invoke($"bag-data len={CS_0024_003C_003E8__locals61.j6v0q8Z2kId.Length} hex={Convert.ToHexString(CS_0024_003C_003E8__locals61.j6v0q8Z2kId)}");
				return;
			case 720908u:
				break;
				IL_0c7d:
				flag3 = false;
				goto IL_1b81;
				IL_1b88:
				_hasLiveRankedOpponent = flag5 && startResponse.RivalInfo.Id != 0 && startResponse.RivalInfo.Id != startResponse.MyInfo.Id;
				if (_hasLiveRankedOpponent)
				{
					EnqueueRivalRankQuery(startResponse.RivalInfo.Id);
					QueryLadder[] array3 = GetQueryObservations().GetLeaderboardSnapshot();
					int num12 = -1;
					for (int num13 = 0; num13 < array3.Length; num13++)
					{
						if (array3[num13].Uin == startResponse.RivalInfo.Id)
						{
							num12 = num13;
							break;
						}
					}
					Log?.Invoke((num12 >= 0) ? $"board-lookup rival={startResponse.RivalInfo.Id} rows={array3.Length} hit=#{array3[num12].Rank} lvl={array3[num12].RankLevel?.ToString() ?? "-"}" : $"board-lookup rival={startResponse.RivalInfo.Id} rows={array3.Length} hit=无");
				}
				LastBattleAt = Environment.TickCount64;
				if (P_2)
				{
					UqhywG3sNBd.uX4gS5UupNZ(jSnywPdjHxo, startResponse);
				}
				if (udSywk9kQRS && !_socketTap.ReplayActive)
				{
					JFDyUXHaen0();
				}
				QPyytGE8CE8(startResponse);
				s2uywdLHTYm = true;
				HnrywYrtMn5 = true;
				return;
				IL_1b81:
				flag5 = flag3;
				goto IL_1b88;
			}
			if (InBattle)
			{
				return;
			}
		}
		ObserveTeamSnapshot(CS_0024_003C_003E8__locals61.j6v0q8Z2kId, P_3);
	}

	private void QPyytGE8CE8(StartResponse P_0)
	{
		try
		{
			Log?.Invoke($"start type={P_0.CombatType} canCombat=0x{P_0.CanCombat:X2} bar={CombatBar.From(P_0.CanCombat)}");
			ObjCombatInfo rivalInfo = P_0.RivalInfo;
			if (rivalInfo == null)
			{
				return;
			}
			Log?.Invoke("start rival=" + rivalInfo.NickName + " uin=" + rivalInfo.Id + " mode=" + rivalInfo.ModeData + " cindex=" + rivalInfo.CIndex);
			foreach (SpiritInfo item in rivalInfo.Spirits.Take(2))
			{
				Log?.Invoke("  sp" + item.Index + " id=" + item.Id + " sex=" + item.Sex + " close=" + item.Closeness + " aff=" + item.Affiliation + " eq=[" + string.Join(";", item.Equips.Select((EquipInfo e) => e.ServerId + " " + e.BaseAttr + ":" + e.BaseValue + " " + e.SpecialAttr + ":" + e.SpecialValue)) + "]");
			}
			Log?.Invoke("  equipSlots=[" + string.Join(",", rivalInfo.EquipSlots.Select((EquipSlotRef e) => e.Slot + ":" + e.ItemId)) + "]");
			Log?.Invoke("  talents=[" + string.Join(",", rivalInfo.Talents.Select((TalentInfo t) => t.Type + ":" + t.Level)) + "]");
			Log?.Invoke("  guardian=" + rivalInfo.Guardian?.Energy);
			Log?.Invoke("  trainer me=" + OIGyt6NOD47(P_0.MyInfo.Id) + " rival=" + OIGyt6NOD47(rivalInfo.Id));
		}
		catch
		{
		}
	}

	private string OIGyt6NOD47(uint P_0)
	{
		PlayerProfile playerProfile = Mark(P_0);
		if (playerProfile != null)
		{
			return playerProfile.TrainerLevel + "(" + TrainerRank.Text(playerProfile.TrainerLevel) + ")";
		}
		return "-";
	}

	public void Dispose()
	{
		lock (_stateLock)
		{
			_disposed = true;
		}
		_socketTap.Dispose();
		W4FywKCsJTc.Dispose();
	}

	static BattleWatcher()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		kn3ywcCldQG = Environment.GetEnvironmentVariable("TIANJI_TAP_DEBUG") == "1";
		zQ7ywXaveXV = Environment.GetEnvironmentVariable("TIANJI_MOTORCADE_PVP") == "1";
		fjRywRaQyVJ = Environment.GetEnvironmentVariable("TIANJI_LOAD_PROBE") == "1";
		udSywk9kQRS = Environment.GetEnvironmentVariable("TIANJI_FAST_READY") == "1";
		QDJyCydSFZu = 300000 + (long)(Random.Shared.NextDouble() * 60000.0);
	}

	[CompilerGenerated]
	private void AFjyto8qGaf(int P_0)
	{
		uWhywrdToXQ?.Invoke(P_0);
	}

	private async Task ObserveDelayedLoadAsync()
	{
		await Task.Delay(6000);
		try
		{
			Lqxym1OfrsU(w79yU9k6qV7);
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	internal static void bFfytSVwDE2(string P_0, IReadOnlyList<SpiritState> P_1, ref CallbackScope176_0 P_2)
	{
		for (int i = 0; i < P_1.Count; i++)
		{
			SpiritState spiritState = P_1[i];
			if (spiritState.TalentDisplayMarks.Count == 0)
			{
				continue;
			}
			foreach (KeyValuePair<string, TalentDisplayMark> item in spiritState.TalentDisplayMarks.OrderBy<KeyValuePair<string, TalentDisplayMark>, string>((KeyValuePair<string, TalentDisplayMark> p) => p.Key, StringComparer.Ordinal))
			{
				if (!item.Value.HoverOnly)
				{
					string value = item.Value.Tip.Split('\n')[0];
					P_2.rjR0I1yataW.Add($"{P_0}{i + 1} {item.Key} count={item.Value.Count} tip={value}");
				}
			}
		}
	}

	[CompilerGenerated]
	private bool nw7ytcc3B6t()
	{
		return InBattle;
	}

	[CompilerGenerated]
	private void pcYytr8GQXD(ushort P_0, uint P_1)
	{
		usnywiJr8IL?.Invoke($"剧院免时：服务端拒绝「场景 {P_0} → 144」（code={P_1}），先走到别的图再点");
	}

	[CompilerGenerated]
	private bool j1Eyt5vEVAi(uint P_0)
	{
		CombatSkill combatSkill = Catalog?.Skill(P_0);
		if (combatSkill != null)
		{
			return combatSkill.DamageType == 3;
		}
		return false;
	}

	[CompilerGenerated]
	private bool bh7ytLdbiLS(uint P_0)
	{
		CombatSkill combatSkill = Catalog?.Skill(P_0);
		if (combatSkill != null)
		{
			return combatSkill.PowerValue > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private void hDkyt8euSWY(string P_0)
	{
		Log?.Invoke(P_0);
	}
}

