using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class BattleBroadcast
{
	internal sealed class ExportSnapshot : IEquatable<ExportSnapshot>
	{

		[CompilerGenerated]
		private Type iuGEb5s8oVb
		{
			[CompilerGenerated]
			get
			{
				return typeof(ExportSnapshot);
			}
		}

		public (int, string)[] hItEbOCDInV { get; init; }

		[CompilerGenerated]
		private bool O7oEb4cE9Jk;

		public ExportSnapshot((int, string)[] Rows, bool P_1)
		{
			this.hItEbOCDInV = Rows;
			O7oEb4cE9Jk = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool dIxEbDUMerR()
		{
			return O7oEb4cE9Jk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mYGEbJubp9T(bool P_0)
		{
			O7oEb4cE9Jk = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ExportSnapshot");
			stringBuilder.Append(" { ");
			if (jn0EbSu7Hn0(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool jn0EbSu7Hn0(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Rows = ");
			P_0.Append(hItEbOCDInV);
			P_0.Append(", Finished = ");
			P_0.Append(dIxEbDUMerR().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(ExportSnapshot? P_0, ExportSnapshot? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(ExportSnapshot? P_0, ExportSnapshot? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Type>.Default.GetHashCode(iuGEb5s8oVb) * -1521134295 + EqualityComparer<(int, string)[]>.Default.GetHashCode(this.hItEbOCDInV)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(O7oEb4cE9Jk);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as ExportSnapshot);
		}

		[CompilerGenerated]
		public bool Equals(ExportSnapshot? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && iuGEb5s8oVb == P_0.iuGEb5s8oVb && EqualityComparer<(int, string)[]>.Default.Equals(this.hItEbOCDInV, P_0.hItEbOCDInV))
				{
					return EqualityComparer<bool>.Default.Equals(O7oEb4cE9Jk, P_0.O7oEb4cE9Jk);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public ExportSnapshot LrhEbx7LdYe()
		{
			return new ExportSnapshot(this);
		}

		[CompilerGenerated]
		private ExportSnapshot(ExportSnapshot P_0)
		{
			this.hItEbOCDInV = P_0.hItEbOCDInV;
			O7oEb4cE9Jk = P_0.O7oEb4cE9Jk;
		}

		[CompilerGenerated]
		public void bTrEbcdGSoO(out (int, string)[] Rows, out bool P_1)
		{
			Rows = hItEbOCDInV;
			P_1 = dIxEbDUMerR();
		}

		static ExportSnapshot()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct TextRange(int P_0, int P_1) : IEquatable<TextRange>
	{
		[CompilerGenerated]
		private int mH4EbILPphl = P_0;

		[CompilerGenerated]
		private int qFOEbW4l8Mv = P_1;

		[SpecialName]
		[CompilerGenerated]
		public int sK7Eb7GNtTP()
		{
			return mH4EbILPphl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void oDOEbnmsKBc(int P_0)
		{
			mH4EbILPphl = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int t2jEb3yvbjX()
		{
			return qFOEbW4l8Mv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ivSEbVtqPv6(int P_0)
		{
			qFOEbW4l8Mv = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("TextRange");
			stringBuilder.Append(" { ");
			if (IBUEbisM39S(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool IBUEbisM39S(StringBuilder P_0)
		{
			P_0.Append("Start = ");
			P_0.Append(sK7Eb7GNtTP().ToString());
			P_0.Append(", Length = ");
			P_0.Append(t2jEb3yvbjX().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(TextRange P_0, TextRange P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(TextRange P_0, TextRange P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(mH4EbILPphl) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(qFOEbW4l8Mv);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is TextRange)
			{
				return Equals((TextRange)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(TextRange P_0)
		{
			if (EqualityComparer<int>.Default.Equals(mH4EbILPphl, P_0.mH4EbILPphl))
			{
				return EqualityComparer<int>.Default.Equals(qFOEbW4l8Mv, P_0.qFOEbW4l8Mv);
			}
			return false;
		}

		[CompilerGenerated]
		public void FFWEbFUx3Kn(out int P_0, out int P_1)
		{
			P_0 = sK7Eb7GNtTP();
			P_1 = t2jEb3yvbjX();
		}

		static TextRange()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct LineFormat(BattleReportSections P_0, TextRange P_1, TextRange P_2, int P_3) : IEquatable<LineFormat>
	{
		[CompilerGenerated]
		private BattleReportSections RSGEb9iTK4P = P_0;

		[CompilerGenerated]
		private TextRange aG1EbkuPstY = P_1;

		[CompilerGenerated]
		private TextRange njWEbp8gcy9 = P_2;

		[CompilerGenerated]
		private int EaCEbsE79Yv = P_3;

		[SpecialName]
		[CompilerGenerated]
		public BattleReportSections By4EbZWbDhE()
		{
			return RSGEb9iTK4P;
		}

		[SpecialName]
		[CompilerGenerated]
		public void kiBEbUIHhIy(BattleReportSections P_0)
		{
			RSGEb9iTK4P = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public TextRange B0YEbtBfVFY()
		{
			return aG1EbkuPstY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HOOEbwTquht(TextRange P_0)
		{
			aG1EbkuPstY = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public TextRange lxmEbhOBkJR()
		{
			return njWEbp8gcy9;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Nf3EbXIDv8k(TextRange P_0)
		{
			njWEbp8gcy9 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int UCOEbQZNA7c()
		{
			return EaCEbsE79Yv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PpTEbN1EL7E(int P_0)
		{
			EaCEbsE79Yv = P_0;
		}

		internal string xI8EbvQi0I2(string P_0, BattleReportSections P_1)
		{
			if ((P_1 & By4EbZWbDhE()) != By4EbZWbDhE())
			{
				return "";
			}
			if (lxmEbhOBkJR().t2jEb3yvbjX() > 0 && (P_1 & BattleReportSections.Status) == 0)
			{
				P_0 = P_0.Remove(UCOEbQZNA7c() + lxmEbhOBkJR().sK7Eb7GNtTP(), lxmEbhOBkJR().t2jEb3yvbjX());
			}
			if (By4EbZWbDhE() == BattleReportSections.None && B0YEbtBfVFY().t2jEb3yvbjX() > 0 && (P_1 & BattleReportSections.Count) == 0)
			{
				P_0 = P_0.Remove(UCOEbQZNA7c() + B0YEbtBfVFY().sK7Eb7GNtTP(), B0YEbtBfVFY().t2jEb3yvbjX());
			}
			return P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LineFormat");
			stringBuilder.Append(" { ");
			if (FZaEbBAU5pF(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool FZaEbBAU5pF(StringBuilder P_0)
		{
			P_0.Append("Section = ");
			P_0.Append(By4EbZWbDhE().ToString());
			P_0.Append(", Count = ");
			P_0.Append(B0YEbtBfVFY().ToString());
			P_0.Append(", StatusSuffix = ");
			P_0.Append(lxmEbhOBkJR().ToString());
			P_0.Append(", PrefixLength = ");
			P_0.Append(UCOEbQZNA7c().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(LineFormat P_0, LineFormat P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(LineFormat P_0, LineFormat P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<BattleReportSections>.Default.GetHashCode(RSGEb9iTK4P) * -1521134295 + EqualityComparer<TextRange>.Default.GetHashCode(aG1EbkuPstY)) * -1521134295 + EqualityComparer<TextRange>.Default.GetHashCode(njWEbp8gcy9)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(EaCEbsE79Yv);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is LineFormat)
			{
				return Equals((LineFormat)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(LineFormat P_0)
		{
			if (EqualityComparer<BattleReportSections>.Default.Equals(RSGEb9iTK4P, P_0.RSGEb9iTK4P) && EqualityComparer<TextRange>.Default.Equals(aG1EbkuPstY, P_0.aG1EbkuPstY) && EqualityComparer<TextRange>.Default.Equals(njWEbp8gcy9, P_0.njWEbp8gcy9))
			{
				return EqualityComparer<int>.Default.Equals(EaCEbsE79Yv, P_0.EaCEbsE79Yv);
			}
			return false;
		}

		[CompilerGenerated]
		public void jOqEbj6dAwM(out BattleReportSections P_0, out TextRange P_1, out TextRange P_2, out int P_3)
		{
			P_0 = By4EbZWbDhE();
			P_1 = B0YEbtBfVFY();
			P_2 = lxmEbhOBkJR();
			P_3 = UCOEbQZNA7c();
		}

		static LineFormat()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct OrderSlot(bool P_0, int P_1, bool P_2 = false, bool P_3 = true, SettlementSource? P_4 = null, int P_5 = -1, bool P_6 = false, bool P_7 = false) : IEquatable<OrderSlot>
	{
		[CompilerGenerated]
		private bool ViwEyJKkGNl = P_0;

		[CompilerGenerated]
		private int OTlEydxSeNa = P_1;

		[CompilerGenerated]
		private bool W6JEyY22iQR = P_2;

		[CompilerGenerated]
		private bool TUOEy4k7atr = P_3;

		[CompilerGenerated]
		private SettlementSource? euAEyeBCrgX = P_4;

		[CompilerGenerated]
		private int wLLEyibLynC = P_5;

		[CompilerGenerated]
		private bool b9YEyFpRXJn = P_6;

		[CompilerGenerated]
		private bool STgEy7dhO5f = P_7;

		[SpecialName]
		[CompilerGenerated]
		public bool PsiEbfo4O1N()
		{
			return ViwEyJKkGNl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void nxSEbzhNntw(bool P_0)
		{
			ViwEyJKkGNl = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int P39Eyymw9Eb()
		{
			return OTlEydxSeNa;
		}

		[SpecialName]
		[CompilerGenerated]
		public void V7ZEygPKDnx(int P_0)
		{
			OTlEydxSeNa = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool V4dEy0VNs84()
		{
			return W6JEyY22iQR;
		}

		[SpecialName]
		[CompilerGenerated]
		public void WZ9EyE1MxVQ(bool P_0)
		{
			W6JEyY22iQR = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool MR1EyK0u5C4()
		{
			return TUOEy4k7atr;
		}

		[SpecialName]
		[CompilerGenerated]
		public void x49EyP9UgW9(bool P_0)
		{
			TUOEy4k7atr = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SettlementSource? KM2Ey6fKkmi()
		{
			return euAEyeBCrgX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void P9TEyogCst0(SettlementSource? P_0)
		{
			euAEyeBCrgX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int PccEySEaJ4i()
		{
			return wLLEyibLynC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void oiFEyxdaKOp(int P_0)
		{
			wLLEyibLynC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool PsJEyr8sLlW()
		{
			return b9YEyFpRXJn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void IcAEy5mnGiL(bool P_0)
		{
			b9YEyFpRXJn = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool OrpEy8uN5Qd()
		{
			return STgEy7dhO5f;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jLCEyOmZ7yd(bool P_0)
		{
			STgEy7dhO5f = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OrderSlot");
			stringBuilder.Append(" { ");
			if (WIQEbAgwuPj(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool WIQEbAgwuPj(StringBuilder P_0)
		{
			P_0.Append("Mine = ");
			P_0.Append(PsiEbfo4O1N().ToString());
			P_0.Append(", Offset = ");
			P_0.Append(P39Eyymw9Eb().ToString());
			P_0.Append(", Active = ");
			P_0.Append(V4dEy0VNs84().ToString());
			P_0.Append(", Show = ");
			P_0.Append(MR1EyK0u5C4().ToString());
			P_0.Append(", Skill = ");
			P_0.Append(KM2Ey6fKkmi().ToString());
			P_0.Append(", SkillSlot = ");
			P_0.Append(PccEySEaJ4i().ToString());
			P_0.Append(", AtEvent = ");
			P_0.Append(PsJEyr8sLlW().ToString());
			P_0.Append(", AtDefeat = ");
			P_0.Append(OrpEy8uN5Qd().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(OrderSlot P_0, OrderSlot P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(OrderSlot P_0, OrderSlot P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((EqualityComparer<bool>.Default.GetHashCode(ViwEyJKkGNl) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OTlEydxSeNa)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(W6JEyY22iQR)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(TUOEy4k7atr)) * -1521134295 + EqualityComparer<SettlementSource?>.Default.GetHashCode(euAEyeBCrgX)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(wLLEyibLynC)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(b9YEyFpRXJn)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(STgEy7dhO5f);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is OrderSlot)
			{
				return Equals((OrderSlot)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(OrderSlot P_0)
		{
			if (EqualityComparer<bool>.Default.Equals(ViwEyJKkGNl, P_0.ViwEyJKkGNl) && EqualityComparer<int>.Default.Equals(OTlEydxSeNa, P_0.OTlEydxSeNa) && EqualityComparer<bool>.Default.Equals(W6JEyY22iQR, P_0.W6JEyY22iQR) && EqualityComparer<bool>.Default.Equals(TUOEy4k7atr, P_0.TUOEy4k7atr) && EqualityComparer<SettlementSource?>.Default.Equals(euAEyeBCrgX, P_0.euAEyeBCrgX) && EqualityComparer<int>.Default.Equals(wLLEyibLynC, P_0.wLLEyibLynC) && EqualityComparer<bool>.Default.Equals(b9YEyFpRXJn, P_0.b9YEyFpRXJn))
			{
				return EqualityComparer<bool>.Default.Equals(STgEy7dhO5f, P_0.STgEy7dhO5f);
			}
			return false;
		}

		[CompilerGenerated]
		public void P9XEb1Ys50g(out bool P_0, out int P_1, out bool P_2, out bool P_3, out SettlementSource? P_4, out int P_5, out bool P_6, out bool P_7)
		{
			P_0 = PsiEbfo4O1N();
			P_1 = P39Eyymw9Eb();
			P_2 = V4dEy0VNs84();
			P_3 = MR1EyK0u5C4();
			P_4 = KM2Ey6fKkmi();
			P_5 = PccEySEaJ4i();
			P_6 = PsJEyr8sLlW();
			P_7 = OrpEy8uN5Qd();
		}

		static OrderSlot()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class LineVisibilityState
	{
		public bool HiHEyaEWD7D;

		public bool W4oEy3DTOvM;

		static LineVisibilityState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public sealed class BroadcastCursor
	{
		public int Generation;

		public int Position;

		public bool Reset;

		internal int OINEyVdkncW;

		public BroadcastCursor()
		{
			Generation = -1;
		}

		static BroadcastCursor()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct SettlementSource(uint P_0, byte P_1, uint P_2) : IEquatable<SettlementSource>
	{
		[CompilerGenerated]
		private uint h38EyCiDEsc = P_0;

		[CompilerGenerated]
		private byte M45EyhXn71t = P_1;

		[CompilerGenerated]
		private uint CdmEyXJKbaB = P_2;

		[SpecialName]
		[CompilerGenerated]
		public uint KWbEyqdu37k()
		{
			return h38EyCiDEsc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sx9EyvCukeX(uint P_0)
		{
			h38EyCiDEsc = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte PXnEyjd3uNa()
		{
			return M45EyhXn71t;
		}

		[SpecialName]
		[CompilerGenerated]
		public void RAyEyZTehPD(byte P_0)
		{
			M45EyhXn71t = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint GxcEymCtPdZ()
		{
			return CdmEyXJKbaB;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gayEytYARRD(uint P_0)
		{
			CdmEyXJKbaB = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SettlementSource");
			stringBuilder.Append(" { ");
			if (CMoEyIh60ED(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool CMoEyIh60ED(StringBuilder P_0)
		{
			P_0.Append("Owner = ");
			P_0.Append(KWbEyqdu37k().ToString());
			P_0.Append(", Index = ");
			P_0.Append(PXnEyjd3uNa().ToString());
			P_0.Append(", Skill = ");
			P_0.Append(GxcEymCtPdZ().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(SettlementSource P_0, SettlementSource P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(SettlementSource P_0, SettlementSource P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<uint>.Default.GetHashCode(h38EyCiDEsc) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(M45EyhXn71t)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(CdmEyXJKbaB);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is SettlementSource)
			{
				return Equals((SettlementSource)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(SettlementSource P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(h38EyCiDEsc, P_0.h38EyCiDEsc) && EqualityComparer<byte>.Default.Equals(M45EyhXn71t, P_0.M45EyhXn71t))
			{
				return EqualityComparer<uint>.Default.Equals(CdmEyXJKbaB, P_0.CdmEyXJKbaB);
			}
			return false;
		}

		[CompilerGenerated]
		public void P8GEyWjPNja(out uint P_0, out byte P_1, out uint P_2)
		{
			P_0 = KWbEyqdu37k();
			P_1 = PXnEyjd3uNa();
			P_2 = GxcEymCtPdZ();
		}

		static SettlementSource()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class GuardLine : IEquatable<GuardLine>
	{

		[CompilerGenerated]
		private Type H9JEykFu4pS
		{
			[CompilerGenerated]
			get
			{
				return typeof(GuardLine);
			}
		}

		public (uint, uint, byte, uint) HTPEyTkOQrJ { get; init; }

		[CompilerGenerated]
		private string bXuEgG2iuqi;

		[CompilerGenerated]
		private BattleReportSections n82Eg6uYxCp;

		[CompilerGenerated]
		private TextRange oATEgowuyUt;

		[CompilerGenerated]
		private OrderSlot? qG3EgMhXUwE;

		public GuardLine((uint, uint, byte, uint) P_0, string Text, BattleReportSections P_2 = BattleReportSections.Guard, TextRange P_3 = default(TextRange), OrderSlot? P_4 = null)
		{
			this.HTPEyTkOQrJ = P_0;
			bXuEgG2iuqi = Text;
			n82Eg6uYxCp = P_2;
			oATEgowuyUt = P_3;
			qG3EgMhXUwE = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public string zsoEyAo3UaQ()
		{
			return bXuEgG2iuqi;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Xb9Ey1fFvpx(string P_0)
		{
			bXuEgG2iuqi = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public BattleReportSections Y18EyzWx6b2()
		{
			return n82Eg6uYxCp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UUmEgbfrYV3(BattleReportSections P_0)
		{
			n82Eg6uYxCp = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public TextRange NX0Egg39unS()
		{
			return oATEgowuyUt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void JSjEgHrDULp(TextRange P_0)
		{
			oATEgowuyUt = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public OrderSlot? zZUEgEgF3xw()
		{
			return qG3EgMhXUwE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HDxEguTeRut(OrderSlot? P_0)
		{
			qG3EgMhXUwE = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GuardLine");
			stringBuilder.Append(" { ");
			if (cJLEyQcWRyD(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool cJLEyQcWRyD(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Key = ");
			P_0.Append(HTPEyTkOQrJ.ToString());
			P_0.Append(", Text = ");
			P_0.Append((object?)zsoEyAo3UaQ());
			P_0.Append(", Section = ");
			P_0.Append(Y18EyzWx6b2().ToString());
			P_0.Append(", Count = ");
			P_0.Append(NX0Egg39unS().ToString());
			P_0.Append(", Order = ");
			P_0.Append(zZUEgEgF3xw().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(GuardLine? P_0, GuardLine? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(GuardLine? P_0, GuardLine? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<Type>.Default.GetHashCode(H9JEykFu4pS) * -1521134295 + EqualityComparer<(uint, uint, byte, uint)>.Default.GetHashCode(this.HTPEyTkOQrJ)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(bXuEgG2iuqi)) * -1521134295 + EqualityComparer<BattleReportSections>.Default.GetHashCode(n82Eg6uYxCp)) * -1521134295 + EqualityComparer<TextRange>.Default.GetHashCode(oATEgowuyUt)) * -1521134295 + EqualityComparer<OrderSlot?>.Default.GetHashCode(qG3EgMhXUwE);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as GuardLine);
		}

		[CompilerGenerated]
		public bool Equals(GuardLine? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && H9JEykFu4pS == P_0.H9JEykFu4pS && EqualityComparer<(uint, uint, byte, uint)>.Default.Equals(this.HTPEyTkOQrJ, P_0.HTPEyTkOQrJ) && EqualityComparer<string>.Default.Equals(bXuEgG2iuqi, P_0.bXuEgG2iuqi) && EqualityComparer<BattleReportSections>.Default.Equals(n82Eg6uYxCp, P_0.n82Eg6uYxCp) && EqualityComparer<TextRange>.Default.Equals(oATEgowuyUt, P_0.oATEgowuyUt))
				{
					return EqualityComparer<OrderSlot?>.Default.Equals(qG3EgMhXUwE, P_0.qG3EgMhXUwE);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public GuardLine EpVEyNLcOMd()
		{
			return new GuardLine(this);
		}

		[CompilerGenerated]
		private GuardLine(GuardLine P_0)
		{
			this.HTPEyTkOQrJ = P_0.HTPEyTkOQrJ;
			bXuEgG2iuqi = P_0.bXuEgG2iuqi;
			n82Eg6uYxCp = P_0.n82Eg6uYxCp;
			oATEgowuyUt = P_0.oATEgowuyUt;
			qG3EgMhXUwE = P_0.qG3EgMhXUwE;
		}

		[CompilerGenerated]
		public void mvAEy2XuOn2(out (uint, uint, byte, uint) P_0, out string Text, out BattleReportSections P_2, out TextRange P_3, out OrderSlot? P_4)
		{
			P_0 = HTPEyTkOQrJ;
			Text = zsoEyAo3UaQ();
			P_2 = Y18EyzWx6b2();
			P_3 = NX0Egg39unS();
			P_4 = zZUEgEgF3xw();
		}

		static GuardLine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct GuardReadout(string P_0, string P_1) : IEquatable<GuardReadout>
	{
		[CompilerGenerated]
		private string ubSEgeXf3Mc = P_0;

		[CompilerGenerated]
		private string RfVEgi6tG7L = P_1;

		[SpecialName]
		[CompilerGenerated]
		public string J4tEgrAhEBx()
		{
			return ubSEgeXf3Mc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void rhxEg5kExGA(string P_0)
		{
			ubSEgeXf3Mc = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string P6TEg83fPjw()
		{
			return RfVEgi6tG7L;
		}

		[SpecialName]
		[CompilerGenerated]
		public void giSEgO8tsVA(string P_0)
		{
			RfVEgi6tG7L = P_0;
		}

		[SpecialName]
		public bool kOPEgJGwiZt()
		{
			string text = J4tEgrAhEBx();
			if ((!(text == "永久") && !(text == "未定")) || 1 == 0)
			{
				string text2 = P6TEg83fPjw();
				if (!(text2 == "永久"))
				{
					text2 = null;
					if (text2 == "未定")
					{
					}
				}
			}
			return false;
		}

		[SpecialName]
		public string OsVEgYksaVV()
		{
			return J4tEgrAhEBx() + "/" + P6TEg83fPjw();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GuardReadout");
			stringBuilder.Append(" { ");
			if (jNiEgxbWKPC(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool jNiEgxbWKPC(StringBuilder P_0)
		{
			P_0.Append("Mine = ");
			P_0.Append((object?)J4tEgrAhEBx());
			P_0.Append(", Rival = ");
			P_0.Append((object?)P6TEg83fPjw());
			P_0.Append(", Symbol = ");
			P_0.Append(kOPEgJGwiZt().ToString());
			P_0.Append(", Key = ");
			P_0.Append((object?)OsVEgYksaVV());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(GuardReadout P_0, GuardReadout P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(GuardReadout P_0, GuardReadout P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<string>.Default.GetHashCode(ubSEgeXf3Mc) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RfVEgi6tG7L);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is GuardReadout)
			{
				return Equals((GuardReadout)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(GuardReadout P_0)
		{
			if (EqualityComparer<string>.Default.Equals(ubSEgeXf3Mc, P_0.ubSEgeXf3Mc))
			{
				return EqualityComparer<string>.Default.Equals(RfVEgi6tG7L, P_0.RfVEgi6tG7L);
			}
			return false;
		}

		[CompilerGenerated]
		public void rgqEgcxcjR6(out string P_0, out string P_1)
		{
			P_0 = J4tEgrAhEBx();
			P_1 = P6TEg83fPjw();
		}

		static GuardReadout()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class BufferedReportScope : IDisposable
	{
		[CompilerGenerated]
		private BattleBroadcast hTyEg3cDxUl;

		internal (uint, SpiritState, uint)? IdXEgVqEL09;

		private readonly List<(int, int, string, BattleReportSections, TextRange, TextRange, OrderSlot?, SettlementSource?)> bO2EglpdvOn;

		public BufferedReportScope(BattleBroadcast P_0)
		{
			hTyEg3cDxUl = P_0;
			bO2EglpdvOn = new List<(int, int, string, BattleReportSections, TextRange, TextRange, OrderSlot?, SettlementSource?)>();
		}

		internal void fncEg7st883(int P_0, string P_1, BattleReportSections P_2, TextRange P_3, TextRange P_4, OrderSlot? P_5, SettlementSource? P_6)
		{
			bO2EglpdvOn.Add((P_0, hTyEg3cDxUl.Round, P_1, P_2, P_3, P_4, P_5, P_6));
		}

		internal void qU9EgnN4I9M()
		{
			if (bO2EglpdvOn.Count != 0)
			{
				(int, int, string, BattleReportSections, TextRange, TextRange, OrderSlot?, SettlementSource?)[] array = bO2EglpdvOn.OrderBy<(int, int, string, BattleReportSections, TextRange, TextRange, OrderSlot?, SettlementSource?), int>(((int Slot, int Round, string Text, BattleReportSections Section, TextRange Count, TextRange StatusSuffix, OrderSlot? Order, SettlementSource? Settlement) l) => l.Slot).ToArray();
				bO2EglpdvOn.Clear();
				(int, int, string, BattleReportSections, TextRange, TextRange, OrderSlot?, SettlementSource?)[] array2 = array;
				for (int num = 0; num < array2.Length; num++)
				{
					(int, int, string, BattleReportSections, TextRange, TextRange, OrderSlot?, SettlementSource?) tuple = array2[num];
					hTyEg3cDxUl.dnlgJIwg9G1(tuple.Item2, tuple.Item3, P_2: true, tuple.Item4, tuple.Item5, tuple.Item6, P_6: false, tuple.Item7, tuple.Rest.Item1);
				}
			}
		}

		internal void R5TEgahbwG9()
		{
			IdXEgVqEL09 = null;
			qU9EgnN4I9M();
		}

		public void Dispose()
		{
			hTyEg3cDxUl.lGggY6wYoNj = null;
			qU9EgnN4I9M();
			if (!hTyEg3cDxUl.GRngdZyq0IB)
			{
				hTyEg3cDxUl.PXCgJqgJx47();
			}
			hTyEg3cDxUl.DJQgJhaem4N();
		}

		static BufferedReportScope()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ReportOrderingState
	{
		internal readonly int cLtEgW4GrkT;

		internal readonly bool n9cEgqYao9U;

		internal bool WZhEgvb3ewo;

		internal int nOMEgB45quk;

		internal int j4ZEgjEKTUG;

		internal byte JNxEgZGQXnj;

		internal bool DsdEgUAMksf;

		internal bool vrWEgml602o;

		internal bool MiLEgtYWlmo;

		internal SpiritState? KKvEgwkmW6S;

		public ReportOrderingState(int P_0, bool P_1)
		{
			cLtEgW4GrkT = P_0;
			n9cEgqYao9U = P_1;
		}

		static ReportOrderingState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[Flags]
	private enum ReportOrderingKind
	{

	}

	private sealed class ReportLineState
	{
		internal readonly uint ItAEgX2Hmdi;

		internal readonly ReportOrderingState s0LEgRDYDYf;

		internal readonly ReportOrderingState bq9EgQ62EXK;

		internal readonly Dictionary<(bool, byte, byte), ReportOrderingKind> OA0EgNsO6P7;

		internal readonly Dictionary<(bool, byte, byte), bool> aDeEg2JxMDp;

		internal readonly HashSet<(bool, byte, byte)> QBOEg9o9VKK;

		internal readonly Dictionary<int, List<string>> xtwEgkGrcIM;

		internal readonly List<(SettlementSource, string)> T14EgpcWfsF;

		internal readonly Dictionary<SettlementSource, int> wT9EgswUc2e;

		internal List<(int, string, TextRange, TextRange, OrderSlot)>? R36EgTCI5RN;

		internal readonly HashSet<(bool, byte)> pg5EgAfUCyF;

		internal readonly List<ContinuationClosureTracker.Status> LvgEg1mHt8Q;

		internal bool Ad0EgfDOEBF;

		internal bool HqGEgzjXgsw;

		internal bool hNmEHb3r9ZB;

		internal bool A5iEHyl63ue;

		public ReportLineState(uint P_0, BattleState P_1)
		{
			ItAEgX2Hmdi = P_0;
			s0LEgRDYDYf = new ReportOrderingState(P_1.MyActiveIndex, sMggJj3UNbZ(P_1.MyActive));
			bq9EgQ62EXK = new ReportOrderingState(P_1.RivalActiveIndex, sMggJj3UNbZ(P_1.RivalActive));
			OA0EgNsO6P7 = new Dictionary<(bool, byte, byte), ReportOrderingKind>();
			aDeEg2JxMDp = new Dictionary<(bool, byte, byte), bool>();
			QBOEg9o9VKK = new HashSet<(bool, byte, byte)>();
			xtwEgkGrcIM = new Dictionary<int, List<string>>();
			T14EgpcWfsF = new List<(SettlementSource, string)>();
			wT9EgswUc2e = new Dictionary<SettlementSource, int>();
			pg5EgAfUCyF = new HashSet<(bool, byte)>();
			LvgEg1mHt8Q = new List<ContinuationClosureTracker.Status>();
			SpiritState rivalActive = P_1.RivalActive;
			Ad0EgfDOEBF = rivalActive != null && rivalActive.PpKnown && rivalActive.Pps.All((byte pp) => pp == 0) && !c0UgJByBxNo(rivalActive);
		}

		internal ReportOrderingState Source((bool Mine, byte Slot, byte Buff) key)
		{
			if (!aDeEg2JxMDp.GetValueOrDefault(key, !key.Mine))
			{
				return bq9EgQ62EXK;
			}
			return s0LEgRDYDYf;
		}

		static ReportLineState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct DisplayRow(int P_0, int P_1 = 0) : IEquatable<DisplayRow>
	{
		[CompilerGenerated]
		private int BB6EHoufVBb = P_0;

		[CompilerGenerated]
		private int K0MEHMauBYO = P_1;

		[SpecialName]
		[CompilerGenerated]
		public int jlJEHELoq9i()
		{
			return BB6EHoufVBb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void cS5EHubZNvY(int P_0)
		{
			BB6EHoufVBb = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int tArEHPkmuPB()
		{
			return K0MEHMauBYO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void CxfEHGBqxBg(int P_0)
		{
			K0MEHMauBYO = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DisplayRow");
			stringBuilder.Append(" { ");
			if (qxlEHHQxOQp(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool qxlEHHQxOQp(StringBuilder P_0)
		{
			P_0.Append("Position = ");
			P_0.Append(jlJEHELoq9i().ToString());
			P_0.Append(", Order = ");
			P_0.Append(tArEHPkmuPB().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(DisplayRow P_0, DisplayRow P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(DisplayRow P_0, DisplayRow P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(BB6EHoufVBb) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(K0MEHMauBYO);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is DisplayRow)
			{
				return Equals((DisplayRow)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(DisplayRow P_0)
		{
			if (EqualityComparer<int>.Default.Equals(BB6EHoufVBb, P_0.BB6EHoufVBb))
			{
				return EqualityComparer<int>.Default.Equals(K0MEHMauBYO, P_0.K0MEHMauBYO);
			}
			return false;
		}

		[CompilerGenerated]
		public void cyXEH05WRZ5(out int P_0, out int P_1)
		{
			P_0 = jlJEHELoq9i();
			P_1 = tArEHPkmuPB();
		}

		static DisplayRow()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope116_0
	{
		public uint P6OEHQwgvFZ;

		static CallbackScope116_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope117_0
	{
		public uint UavEHTO6p6l;

		static CallbackScope117_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope120_0
	{
		public int I5dEH1NbEO7;

		static CallbackScope120_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CallbackScope124_0
	{
		public BattleState fTjEHfy9ZRh;

		public BattleBroadcast dwQEHzHwtYl;

		public SkillCastEvent qAJE0bVdH9R;

		public CombatCatalog C2WE0yieIKp;
	}

	[CompilerGenerated]
	private sealed class CallbackScope146_0
	{
		public (uint, uint, byte) zHRE0ENc6rn;

		public SkillCastEvent yCYE0u9eSF1;

		static CallbackScope146_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope148_0
	{
		public ReplaceSpirit a9sE0GYyiBC;

		static CallbackScope148_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope157_0
	{
		public SpiritState dddE0oyKGmG;

		static CallbackScope157_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope172_0
	{
		public BattleBroadcast ySVE0xfuAjt;

		public int JppE0c2I5qs;

		public string Qo6E0rUSjxo;

		public bool mQLE05m9gm4;

		public BattleReportSections QksE0Leg8yw;

		public TextRange gQaE08uRqZf;

		public TextRange QjXE0OaHogN;

		public bool KOUE0Dd8kR7;

		public OrderSlot? yQ2E0JlITFD;

		static CallbackScope172_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope187_0
	{
		public BattleState zpgE0YFVPmP;

		public FightResult C3SE04tUcbG;

		public int ER8E0eQU4y9;

		public ReportLineState NYoE0i1aAUx;

		public BattleBroadcast uG3E0FLWNoy;

		public int KrPE07vleqb;

		public CombatCatalog WePE0n4LDYo;

		internal void K7ME0da75B2(uint owner, byte slot, byte id, ReportOrderingKind receipt, uint? caster = null)
		{
			CallbackScope187_2 CS_0024_003C_003E8__locals21 = new CallbackScope187_2();
			CS_0024_003C_003E8__locals21.GGZE0q8YByu = this;
			CS_0024_003C_003E8__locals21.kLXE0lRRwdK = owner;
			CS_0024_003C_003E8__locals21.UDfE0IoVxWo = slot;
			CS_0024_003C_003E8__locals21.V1IE0WTQjOq = receipt;
			bool flag = CS_0024_003C_003E8__locals21.kLXE0lRRwdK == zpgE0YFVPmP.MyUin;
			bool flag2 = (!flag && CS_0024_003C_003E8__locals21.kLXE0lRRwdK != zpgE0YFVPmP.RivalUin) || CS_0024_003C_003E8__locals21.kLXE0lRRwdK == 0;
			if (!flag2)
			{
				bool flag3 = ((CS_0024_003C_003E8__locals21.UDfE0IoVxWo < 1 || CS_0024_003C_003E8__locals21.UDfE0IoVxWo > 6) ? true : false);
				flag2 = flag3;
			}
			if (flag2)
			{
				return;
			}
			SpiritState spiritState = BattleState.Find(flag ? zpgE0YFVPmP.MySpirits : zpgE0YFVPmP.RivalSpirits, CS_0024_003C_003E8__locals21.UDfE0IoVxWo);
			if (spiritState == null || spiritState.Id == 0 || spiritState.Died)
			{
				return;
			}
			FightSettlementContext wi2gqyHa9Yj = C3SE04tUcbG.wi2gqyHa9Yj;
			if (wi2gqyHa9Yj != null && wi2gqyHa9Yj.xmKgUmDnQNx().Any((FightSettlementContext.Death d) => d.iAFEcjNFDrF() == CS_0024_003C_003E8__locals21.kLXE0lRRwdK && d.QXPEcmSreBk() == CS_0024_003C_003E8__locals21.UDfE0IoVxWo && (d.N8bEcFP0wlm() < CS_0024_003C_003E8__locals21.GGZE0q8YByu.ER8E0eQU4y9 || (d.N8bEcFP0wlm() == CS_0024_003C_003E8__locals21.GGZE0q8YByu.ER8E0eQU4y9 && CS_0024_003C_003E8__locals21.V1IE0WTQjOq != (ReportOrderingKind)2))))
			{
				return;
			}
			(bool, byte, byte) tuple = (flag, CS_0024_003C_003E8__locals21.UDfE0IoVxWo, id);
			if (CS_0024_003C_003E8__locals21.V1IE0WTQjOq == (ReportOrderingKind)1 && caster.HasValue)
			{
				NYoE0i1aAUx.QBOEg9o9VKK.Remove(tuple);
				uG3E0FLWNoy.FGFgYM5n9to[tuple] = caster.Value == zpgE0YFVPmP.MyUin;
			}
			if (CS_0024_003C_003E8__locals21.V1IE0WTQjOq == (ReportOrderingKind)4 && caster.HasValue)
			{
				if (NYoE0i1aAUx.QBOEg9o9VKK.Add(tuple))
				{
					if (!NYoE0i1aAUx.xtwEgkGrcIM.TryGetValue(KrPE07vleqb, out var value))
					{
						NYoE0i1aAUx.xtwEgkGrcIM.Add(KrPE07vleqb, value = new List<string>());
					}
					List<SpiritState> list = ((!flag) ? zpgE0YFVPmP.RivalSpirits : zpgE0YFVPmP.MySpirits);
					List<SpiritState> p_ = list;
					value.Add($"{(flag ? "我方" : "对方")}{CS_0024_003C_003E8__locals21.UDfE0IoVxWo}宠“{kGSgJnJH2ak(p_, CS_0024_003C_003E8__locals21.UDfE0IoVxWo, WePE0n4LDYo)}”{BuffNames.Status(id)}状态解除。");
					ReportOrderingKind reportOrderingKind = NYoE0i1aAUx.OA0EgNsO6P7.GetValueOrDefault(tuple);
					if (NYoE0i1aAUx.aDeEg2JxMDp.GetValueOrDefault(tuple, !flag) == (caster.Value == zpgE0YFVPmP.MyUin))
					{
						reportOrderingKind &= (ReportOrderingKind)(-2);
					}
					if (IjggJmVEJ3O(id).Length == 0)
					{
						reportOrderingKind &= (ReportOrderingKind)(-3);
					}
					reportOrderingKind &= (ReportOrderingKind)(-5);
					if (reportOrderingKind == (ReportOrderingKind)0)
					{
						NYoE0i1aAUx.OA0EgNsO6P7.Remove(tuple);
					}
					else
					{
						NYoE0i1aAUx.OA0EgNsO6P7[tuple] = reportOrderingKind;
					}
					uG3E0FLWNoy.FGFgYM5n9to.Remove(tuple);
				}
			}
			else if (!NYoE0i1aAUx.QBOEg9o9VKK.Contains(tuple))
			{
				NYoE0i1aAUx.aDeEg2JxMDp[tuple] = uG3E0FLWNoy.FGFgYM5n9to.GetValueOrDefault(tuple, !flag);
				NYoE0i1aAUx.OA0EgNsO6P7[tuple] = NYoE0i1aAUx.OA0EgNsO6P7.GetValueOrDefault(tuple) | CS_0024_003C_003E8__locals21.V1IE0WTQjOq;
			}
		}

		static CallbackScope187_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope187_2
	{
		public uint kLXE0lRRwdK;

		public byte UDfE0IoVxWo;

		public ReportOrderingKind V1IE0WTQjOq;

		public CallbackScope187_0 GGZE0q8YByu;

		static CallbackScope187_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope187_3
	{
		public BuffInfo E20E0BVdPhu;

		static CallbackScope187_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CallbackScope190_0
	{
		public BattleState SW2E0ZThKLS;

		public ReportLineState uwNE0UAm4i5;

		public BattleBroadcast IPNE0mEKIA9;
	}

	[CompilerGenerated]
	private sealed class CallbackScope193_0
	{
		public bool iF5E0C0ZkFv;

		public FightSettlementContext.Death tkdE0hDRbMc;

		static CallbackScope193_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CallbackScope195_0
	{
		public bool A7eE0Qynxor;

		public List<SpiritState> SQ8E0NjZPjS;

		public CombatCatalog R00E02D48L7;

		public ReportLineState QVAE09k06Rs;

		public bool xLKE0kHZEwj;

		public BattleBroadcast AS2E0pytgE2;

		public bool VxoE0s2Fm8P;
	}

	[CompilerGenerated]
	private sealed class CallbackScope200_0
	{
		public BattleBroadcast PaXEEgGgxJa;

		public ContinuationEffectNotice FDfEEHoy0Ov;

		static CallbackScope200_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope200_1
	{
		public int KB1EEEhOTOq;

		public CallbackScope200_0 cSsEEuA03xd;

		static CallbackScope200_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope201_0
	{
		public int w0AEEchcnic;

		public List<int> ec4EErXVXV6;

		public BattleBroadcast lvNEE5iSgmR;

		public (byte, bool) WykEELRj9nZ;

		public (byte, bool) vAIEE8k6OWC;

		internal void zD6EEKmbgkt(int until)
		{
			if (until != w0AEEchcnic + 1)
			{
				if (until > w0AEEchcnic)
				{
					foreach (IGrouping<bool, int> item in from p in Enumerable.Range(w0AEEchcnic, until - w0AEEchcnic)
						group p by lvNEE5iSgmR.HdBgdFGTprY[p].Item2.PsiEbfo4O1N() into @group
						orderby @group.FirstOrDefault((int p) => lvNEE5iSgmR.HdBgdFGTprY[p].Item2.V4dEy0VNs84(), @group.First())
						select @group)
					{
						ec4EErXVXV6.AddRange(item.Where((int p) => lvNEE5iSgmR.HdBgdFGTprY[p].Item2.V4dEy0VNs84()));
						int count = ec4EErXVXV6.Count;
						foreach (int item2 in item.Where((int p) => !lvNEE5iSgmR.HdBgdFGTprY[p].Item2.V4dEy0VNs84()))
						{
							if (lvNEE5iSgmR.HdBgdFGTprY[item2].Item2.PccEySEaJ4i() >= 0)
							{
								ec4EErXVXV6.Add(item2);
								continue;
							}
							RxHEESwrDtI(count, ec4EErXVXV6.Count);
							ec4EErXVXV6.Add(item2);
							count = ec4EErXVXV6.Count;
						}
						RxHEESwrDtI(count, ec4EErXVXV6.Count);
					}
				}
			}
			else
			{
				ec4EErXVXV6.Add(w0AEEchcnic);
			}
			w0AEEchcnic = until;
			WykEELRj9nZ = (vAIEE8k6OWC = default((byte, bool)));
		}

		internal void RxHEESwrDtI(int from, int until)
		{
			if (until - from >= 2)
			{
				ec4EErXVXV6.Sort(from, until - from, Comparer<int>.Create(delegate(int a, int b)
				{
					int num = lvNEE5iSgmR.HdBgdFGTprY[a].Item2.PccEySEaJ4i().CompareTo(lvNEE5iSgmR.HdBgdFGTprY[b].Item2.PccEySEaJ4i());
					return (num != 0) ? num : a.CompareTo(b);
				}));
			}
		}

		static CallbackScope201_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_0
	{
		public BattleBroadcast IxyEE4J8NHn;

		public (int, string)[] XtfEEerbyOS;

		public int DxWEEitGA5m;

		static CallbackScope56_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope86_0
	{
		public FightResult sq9EEaQxHP7;

		static CallbackScope86_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope98_0
	{
		public ContinuationEffectNotice vVnEEW8RQCT;

		static CallbackScope98_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class GuardMessagesIterator : IEnumerable<GuardLine>, IEnumerable, IEnumerator<GuardLine>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GuardLine _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private BattleState state;

		public BattleState _003C_003E3__state;

		private CallbackScope157_0 _003C_003E8__1;

		public BattleBroadcast _003C_003E4__this;

		private bool settledOnly;

		public bool _003C_003E3__settledOnly;

		private bool[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private bool _003Cmine_003E5__4;

		private IEnumerator<GuardState> _003C_003E7__wrap4;

		GuardLine IEnumerator<GuardLine>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public GuardMessagesIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num != -3 && (uint)(num - 1) > 2u)
			{
				return;
			}
			try
			{
			}
			finally
			{
				_003C_003Em__Finally1();
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				BattleBroadcast battleBroadcast = _003C_003E4__this;
				TextRange P_ = default(TextRange);
				switch (num)
				{
				default:
					return false;
				case 1:
					_003C_003E1__state = -3;
					goto IL_00e0;
				case 3:
					_003C_003E1__state = -3;
					goto IL_00e0;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = new bool[2] { true, false };
					_003C_003E7__wrap2 = 0;
					goto IL_0152;
				case 2:
					{
						_003C_003E1__state = -3;
						goto IL_00e0;
					}
					IL_00e0:
					while (_003C_003E7__wrap4.MoveNext())
					{
						GuardState current = _003C_003E7__wrap4.Current;
						bool flag = current.Permanent;
						if (!flag)
						{
							uint skillId = current.SkillId;
							bool flag2 = ((skillId == 2997 || skillId == 3268) ? true : false);
							flag = flag2;
						}
						if (flag)
						{
							continue;
						}
						(uint, uint, byte, uint) tuple = (state.Round, _003Cmine_003E5__4 ? state.MyUin : state.RivalUin, (byte)_003C_003E8__1.dddE0oyKGmG.Index, current.SkillId);
						int num2 = ((current.SkillId == 3746 && current.StartedAtRound != 0 && current.StartedAtRound < state.Round && ImplicitContinuationCatalog.OTFHDqtTUMT(current) > 0) ? 1 : 0);
						bool flag3 = (byte)num2 != 0;
						bool flag4;
						if (flag3)
						{
							flag4 = battleBroadcast.Rwwgd2Oh4qP.Contains(tuple);
						}
						else
						{
							if (battleBroadcast.Y0IgdCP6pqE.Contains(tuple))
							{
								continue;
							}
							flag4 = battleBroadcast.NuagdXH9FuI.Contains(tuple);
						}
						if (flag4 || (settledOnly && (current.ElapsedTurns <= 0 || current.Permanent)))
						{
							continue;
						}
						object obj = ((!_003Cmine_003E5__4) ? "对方" : "我方");
						string text = (string)obj;
						if (current.ElapsedTurns <= 0 || current.Permanent)
						{
							if (current.CountdownUnknown)
							{
								_003C_003E2__current = new GuardLine(tuple, text + ControlGuard.ShortScopeLabel(current.Scope) + ControlGuard.DurationLabel(current));
								_003C_003E1__state = 2;
								return true;
							}
							if (current.Turns > 0)
							{
								_003C_003E2__current = new GuardLine(tuple, $"{text}{ControlGuard.ShortScopeLabel(current.Scope)}剩{current.Turns}回合");
								_003C_003E1__state = 3;
								return true;
							}
						}
						else
						{
							if (current.LastSettledRound != state.Round)
							{
								continue;
							}
							int num3 = ImplicitContinuationCatalog.OTFHDqtTUMT(current);
							if (num3 <= 0)
							{
								continue;
							}
							BroadcastContinuationKind broadcastContinuationKind;
							if (!ImplicitContinuationCatalog.hGdHDWq3X9R(current.SkillId))
							{
								broadcastContinuationKind = BroadcastContinuationKind.ImplicitSettlement;
								if (!flag3 && battleBroadcast.FLQgdmtLRHh.VIFHDzD9YTP(tuple.Item1, tuple.Item2, tuple.Item3, current.SkillId))
								{
									continue;
								}
								num3 = battleBroadcast.FLQgdmtLRHh.TUEHJyPuMD3(tuple.Item1, tuple.Item2, tuple.Item3, current.SkillId, num3);
							}
							else
							{
								broadcastContinuationKind = BroadcastContinuationKind.ContinuousSkill;
							}
							flag = _003Cmine_003E5__4;
							string skill = current.Skill;
							int p_ = num3;
							BroadcastContinuationKind p_2 = broadcastContinuationKind;
							uint skillId = current.SkillId;
							bool flag2 = ((skillId == 2528 || skillId == 2711 || skillId == 3746) ? true : false);
							string text2 = Bp3gJOAHdso(flag, skill, p_, p_2, out P_, flag2);
							_003C_003E2__current = new GuardLine(tuple, text2, InggJ8DgbZj(broadcastContinuationKind), P_, new OrderSlot(_003Cmine_003E5__4, 2, P_2: false, P_3: true, new SettlementSource(tuple.Item2, tuple.Item3, tuple.Item4), _003C_003E8__1.dddE0oyKGmG.QCogiQBbtDU(tuple.Item4)));
							_003C_003E1__state = 1;
							return true;
						}
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap4 = null;
					_003C_003E8__1 = null;
					goto IL_0142;
					IL_0142:
					_003C_003E7__wrap2++;
					goto IL_0152;
					IL_0152:
					if (_003C_003E7__wrap2 >= _003C_003E7__wrap1.Length)
					{
						_003C_003E7__wrap1 = null;
						return false;
					}
					_003Cmine_003E5__4 = _003C_003E7__wrap1[_003C_003E7__wrap2];
					_003C_003E8__1 = new CallbackScope157_0();
					_003C_003E8__1.dddE0oyKGmG = state.ActiveOf(_003Cmine_003E5__4);
					if (_003C_003E8__1.dddE0oyKGmG == null || _003C_003E8__1.dddE0oyKGmG.Died)
					{
						goto IL_0142;
					}
					_003C_003E7__wrap4 = _003C_003E8__1.dddE0oyKGmG.Guards.OrderBy(delegate(GuardState g)
					{
						int num4 = _003C_003E8__1.dddE0oyKGmG.QCogiQBbtDU(g.SkillId);
						return (num4 == -1) ? int.MaxValue : num4;
					}).ThenBy((GuardState g) => g.SkillId).GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_00e0;
				}
			}
			catch
			{
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap4 != null)
			{
				_003C_003E7__wrap4.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<GuardLine> IEnumerable<GuardLine>.GetEnumerator()
		{
			GuardMessagesIterator guardMessagesIterator;
			if (_003C_003E1__state != -2 || _003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
			{
				guardMessagesIterator = new GuardMessagesIterator(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			else
			{
				_003C_003E1__state = 0;
				guardMessagesIterator = this;
			}
			guardMessagesIterator.state = _003C_003E3__state;
			guardMessagesIterator.settledOnly = _003C_003E3__settledOnly;
			return guardMessagesIterator;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GuardLine>)this).GetEnumerator();
		}

		static GuardMessagesIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class StatusHighlightsIterator : IEnumerable<(int Start, int Length)>, IEnumerable, IEnumerator<(int Start, int Length)>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private (int Start, int Length) _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string line;

		public string _003C_003E3__line;

		private IEnumerator _003C_003E7__wrap1;

		private int _003Cstart_003E5__3;

		private string[] _003C_003E7__wrap3;

		private int _003C_003E7__wrap4;

		private string _003Cname_003E5__6;

		(int Start, int Length) IEnumerator<(int Start, int Length)>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public StatusHighlightsIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -3;
					goto IL_00d9;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = D0qgdo4wihB.Matches(line).GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_0061;
				IL_010b:
				if (_003C_003E7__wrap4 >= _003C_003E7__wrap3.Length)
				{
					_003C_003E7__wrap3 = null;
					goto IL_0061;
				}
				_003Cname_003E5__6 = _003C_003E7__wrap3[_003C_003E7__wrap4];
				if (_003Cname_003E5__6.Length > 0)
				{
					_003C_003E2__current = (Start: _003Cstart_003E5__3, Length: _003Cname_003E5__6.Length);
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00d9;
				IL_00d9:
				_003Cstart_003E5__3 += _003Cname_003E5__6.Length + 1;
				_003Cname_003E5__6 = null;
				_003C_003E7__wrap4++;
				goto IL_010b;
				IL_0061:
				if (!_003C_003E7__wrap1.MoveNext())
				{
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					return false;
				}
				Group obj = ((Match)_003C_003E7__wrap1.Current).Groups["names"];
				_003Cstart_003E5__3 = obj.Index;
				_003C_003E7__wrap3 = obj.Value.Split('、');
				_003C_003E7__wrap4 = 0;
				goto IL_010b;
			}
			catch
			{
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap1 is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<(int Start, int Length)> IEnumerable<(int Start, int Length)>.GetEnumerator()
		{
			StatusHighlightsIterator statusHighlightsIterator;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				statusHighlightsIterator = this;
			}
			else
			{
				statusHighlightsIterator = new StatusHighlightsIterator(0);
			}
			statusHighlightsIterator.line = _003C_003E3__line;
			return statusHighlightsIterator;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<(int, int)>)this).GetEnumerator();
		}

		static StatusHighlightsIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Regex D0qgdo4wihB;

	private static readonly Regex NKQgdMPOLtR;

	private readonly List<string> qM9gdSBrRj7;

	private readonly List<int> hw6gdxff2MT;

	private readonly List<LineFormat> elrgdcbu7Ax;

	private readonly List<(int, string)> ulAgdrBErY8;

	private readonly object JU8gd5VKl40;

	private bool B22gdLybc4g;

	public IReadOnlyList<string> Lines => qM9gdSBrRj7;

	public string Rival { get; private set; }

	public uint RivalId { get; private set; }

	public int Round { get; private set; }

	private int cKugdJbOAyp;

	private long dEcgddb6yTX;

	public int Revision
	{
		get
		{
			lock (JU8gd5VKl40)
			{
				return cKugdJbOAyp;
			}
		}
	}

	public int Generation { get; private set; }

	private uint IHUgd47sOp5;

	private bool gYZgdeI2RYe;

	private readonly Dictionary<(int, bool), LineVisibilityState> VkNgdiU6tFV;

	private readonly Dictionary<int, (int, OrderSlot)> HdBgdFGTprY;

	private readonly Dictionary<int, (int, bool)> l98gd7JpBt8;

	private readonly Dictionary<(int, bool), int> BQ2gdn2xi5C;

	[CompilerGenerated]
	private Action? xTcgdaXMVui;

	private readonly Dictionary<(bool, int), byte> HkEgd3STiFE;

	private readonly Dictionary<(bool, int), int> t2SgdV1yspD;

	private readonly HashSet<(uint, uint, byte)> hVUgdllhNCv;

	private readonly Dictionary<(uint, byte, uint), (uint, int)> zW8gdIR25pu;

	private readonly Dictionary<(uint, byte, uint), (uint, int, bool)> XZXgdWLR6WX;

	private readonly HashSet<(uint, SettlementSource)> BaqgdqEDMKQ;

	private readonly HashSet<(uint, SettlementSource)> NT3gdvGWXNK;

	private readonly HashSet<(uint, SettlementSource, string)> YgbgdB0ZY1p;

	private readonly Queue<(uint, SettlementSource?, Action<bool>)> Wshgdjd8mNL;

	private bool GRngdZyq0IB;

	private readonly HashSet<(uint, byte, uint, uint)> WQQgdUr063h;

	private readonly ImplicitContinuationTracker FLQgdmtLRHh;

	private FightSettlementContext? GaRgdtCYFnk;

	private uint WUegdwDI3nC;

	private readonly HashSet<(uint, uint, byte, uint)> Y0IgdCP6pqE;

	private readonly HashSet<(uint, uint, byte, byte)> VSygdhokWgG;

	private readonly HashSet<(uint, uint, byte, uint)> NuagdXH9FuI;

	private readonly HashSet<(uint, uint, byte, uint)> fW2gdRDhyB3;

	private readonly HashSet<(uint, uint, byte, uint)> fd4gdQGNnEf;

	private readonly HashSet<(uint, uint, byte, uint)> rHAgdNJfGRm;

	private readonly HashSet<(uint, uint, byte, uint)> Rwwgd2Oh4qP;

	private readonly HashSet<(uint, uint, byte, uint)> xUagd9kEb4f;

	private readonly Dictionary<(uint, byte, uint), GuardState> bKxgdkQNcqO;

	private uint GS4gdpq2G3q;

	private readonly HashSet<uint> bXrgdsWqKdS;

	private uint qfqgdTlBpiN;

	private (uint, uint, byte)? samgdASI9So;

	private uint? mKggd1tSBKD;

	private uint? HcFgdfbbIKF;

	private uint? tedgdzIBZmp;

	private readonly List<GuardLine> eL0gYbU3TDi;

	private GuardReadout? EFQgYyCWev3;

	private uint? sTDgYgw13bY;

	private uint? IfggYHM1tJr;

	private string? xC8gY01Katv;

	private bool n2dgYEvsOb8;

	private uint XMAgYu02xF8;

	public long Evicted
	{
		get
		{
			lock (JU8gd5VKl40)
			{
				return dEcgddb6yTX;
			}
		}
	}

	public int LineCount
	{
		get
		{
			lock (JU8gd5VKl40)
			{
				return qM9gdSBrRj7.Count;
			}
		}
	}

	public bool ShowGuard { get; set; }

	public bool ShowExtras { get; set; }

	public bool ShowHits { get; set; }

	private BufferedReportScope? lGggY6wYoNj;

	private ReportLineState? YN6gYoucjII;

	private readonly Dictionary<(bool, byte, byte), bool> FGFgYM5n9to;

	public event Action? Changed
	{
		[CompilerGenerated]
		add
		{
			Action action = xTcgdaXMVui;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref xTcgdaXMVui, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = xTcgdaXMVui;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref xTcgdaXMVui, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private void CLqgDUxFCbA(int P_0, int P_1, OrderSlot P_2)
	{
		HdBgdFGTprY.Add(P_0, (P_1, P_2));
		(int, bool) key = (P_1, P_2.PsiEbfo4O1N());
		if (!VkNgdiU6tFV.TryGetValue(key, out var value))
		{
			LineVisibilityState lineVisibilityState = (VkNgdiU6tFV[key] = new LineVisibilityState());
			value = lineVisibilityState;
		}
		if (P_2.V4dEy0VNs84())
		{
			value.HiHEyaEWD7D = true;
		}
		else
		{
			value.W4oEy3DTOvM = true;
		}
	}

	private string sMRgDmnPqbW(string P_0, DisplayRow P_1)
	{
		if (P_1.tArEHPkmuPB() == 0)
		{
			return P_0;
		}
		OrderSlot item = HdBgdFGTprY[P_1.jlJEHELoq9i()].Item2;
		string text = ((P_1.tArEHPkmuPB() == 1) ? "先手" : "后手");
		if (item.V4dEy0VNs84())
		{
			if (!P_0.AsSpan(item.P39Eyymw9Eb(), text.Length).SequenceEqual(text.AsSpan()))
			{
				return P_0.Remove(item.P39Eyymw9Eb(), text.Length).Insert(item.P39Eyymw9Eb(), text);
			}
			return P_0;
		}
		if (P_0.AsSpan(item.P39Eyymw9Eb()).StartsWith("技能“", StringComparison.Ordinal))
		{
			int num = P_0.IndexOf('”', item.P39Eyymw9Eb());
			if (num >= 0)
			{
				return P_0.Insert(num + 1, text);
			}
		}
		return P_0.Insert(item.P39Eyymw9Eb(), text);
	}

	private string A6FgDtvgZ9i()
	{
		string result = (gYZgdeI2RYe ? "先手" : "后手");
		gYZgdeI2RYe = false;
		return result;
	}

	public void Append(string line)
	{
		x5ugJlovymJ(line);
	}

	public bool Read(BroadcastCursor cursor, List<string> into)
	{
		return AD2gDC3ft3L(cursor, into, null);
	}

	internal ExportSnapshot? guigDw1kyHU(int? P_0 = null)
	{
		CallbackScope56_0 CS_0024_003C_003E8__locals10 = new CallbackScope56_0();
		CS_0024_003C_003E8__locals10.IxyEE4J8NHn = this;
		ExportSnapshot result;
		lock (JU8gd5VKl40)
		{
			if (!P_0.HasValue)
			{
				goto IL_0074;
			}
			int valueOrDefault = P_0.GetValueOrDefault();
			if (valueOrDefault == Generation)
			{
				goto IL_0074;
			}
			result = null;
			goto end_IL_002a;
			IL_0074:
			CS_0024_003C_003E8__locals10.XtfEEerbyOS = new(int, string)[ulAgdrBErY8.Count + qM9gdSBrRj7.Count];
			ulAgdrBErY8.CopyTo(CS_0024_003C_003E8__locals10.XtfEEerbyOS);
			for (int i = 0; i < qM9gdSBrRj7.Count; i++)
			{
				CS_0024_003C_003E8__locals10.XtfEEerbyOS[ulAgdrBErY8.Count + i] = (hw6gdxff2MT[i], qM9gdSBrRj7[i]);
			}
			CS_0024_003C_003E8__locals10.DxWEEitGA5m = cKugdJbOAyp - CS_0024_003C_003E8__locals10.XtfEEerbyOS.Length;
			result = new ExportSnapshot(EnumerateDisplayRows(CS_0024_003C_003E8__locals10.DxWEEitGA5m, cKugdJbOAyp).Select(delegate(DisplayRow p)
			{
				(int, string) tuple = CS_0024_003C_003E8__locals10.XtfEEerbyOS[p.jlJEHELoq9i() - CS_0024_003C_003E8__locals10.DxWEEitGA5m - 1];
				return (tuple.Item1, CS_0024_003C_003E8__locals10.IxyEE4J8NHn.sMRgDmnPqbW(tuple.Item2, p));
			}).ToArray(), B22gdLybc4g);
			end_IL_002a:;
		}
		return result;
	}

	internal bool AD2gDC3ft3L(BroadcastCursor P_0, List<string> P_1, List<int>? rounds, (int, int)? through = null, bool P_4 = false, BattleReportSections P_5 = BattleReportSections.All)
	{
		if (P_0 == null)
		{
			return false;
		}
		P_1.Clear();
		rounds?.Clear();
		bool result = false;
		lock (JU8gd5VKl40)
		{
			int num = cKugdJbOAyp - qM9gdSBrRj7.Count;
			if (!through.HasValue)
			{
				goto IL_00ad;
			}
			(int, int) valueOrDefault = through.GetValueOrDefault();
			if (valueOrDefault.Item1 == Generation && valueOrDefault.Item2 >= num)
			{
				goto IL_00ad;
			}
			result = false;
			goto end_IL_003f;
			IL_00ad:
			int num2 = Math.Min(cKugdJbOAyp, through?.Item2 ?? cKugdJbOAyp);
			P_0.Reset = false;
			if (P_0.Generation != Generation)
			{
				P_0.Generation = Generation;
				P_0.Position = 0;
				P_0.Reset = true;
			}
			if (P_0.Position < num)
			{
				P_0.Position = num;
				P_0.Reset = true;
			}
			if (P_0.Position > cKugdJbOAyp)
			{
				P_0.Position = cKugdJbOAyp;
				P_0.Reset = true;
			}
			if (P_0.Position <= num2)
			{
				if (P_0.Position > num && P_0.Position < num2 && GetRoundAtPosition(P_0.Position) == GetRoundAtPosition(P_0.Position + 1))
				{
					int num3 = Math.Max(num, GetRoundStartPosition(P_0.Position));
					if (!EnumerateDisplayRows(num3, P_0.Position).SequenceEqual(EnumerateDisplayRows(num3, num2).Take(P_0.Position - num3)))
					{
						P_0.Position = num;
						P_0.Reset = true;
					}
				}
				if (P_4 && (long)num2 - (long)P_0.OINEyVdkncW > 800)
				{
					P_0.Position = num;
					P_0.Reset = true;
				}
				if (P_0.Reset)
				{
					P_0.OINEyVdkncW = P_0.Position;
				}
				foreach (DisplayRow item in EnumerateDisplayRows(P_0.Position, num2))
				{
					int index = item.jlJEHELoq9i() - num - 1;
					LineFormat lineFormat = elrgdcbu7Ax[index];
					string text = ((P_5 == BattleReportSections.All) ? qM9gdSBrRj7[index] : lineFormat.xI8EbvQi0I2(qM9gdSBrRj7[index], P_5));
					P_1.Add(((P_5 & lineFormat.By4EbZWbDhE()) == lineFormat.By4EbZWbDhE()) ? sMRgDmnPqbW(text, item) : text);
					rounds?.Add(hw6gdxff2MT[index]);
				}
				P_0.Position = num2;
				result = P_1.Count > 0 || P_0.Reset;
			}
			else
			{
				result = false;
			}
			end_IL_003f:;
		}
		return result;
	}

	public void Clear()
	{
		lock (JU8gd5VKl40)
		{
			qM9gdSBrRj7.Clear();
			hw6gdxff2MT.Clear();
			elrgdcbu7Ax.Clear();
			ulAgdrBErY8.Clear();
			VkNgdiU6tFV.Clear();
			HdBgdFGTprY.Clear();
			l98gd7JpBt8.Clear();
			BQ2gdn2xi5C.Clear();
			B22gdLybc4g = false;
			Generation++;
		}
		Rival = "";
		RivalId = 0u;
		Round = 0;
		IHUgd47sOp5 = 0u;
		gYZgdeI2RYe = true;
		HkEgd3STiFE.Clear();
		t2SgdV1yspD.Clear();
		hVUgdllhNCv.Clear();
		zW8gdIR25pu.Clear();
		XZXgdWLR6WX.Clear();
		BaqgdqEDMKQ.Clear();
		NT3gdvGWXNK.Clear();
		YgbgdB0ZY1p.Clear();
		Wshgdjd8mNL.Clear();
		GRngdZyq0IB = false;
		WQQgdUr063h.Clear();
		FLQgdmtLRHh.LjrHJ0ThVh1();
		GaRgdtCYFnk = null;
		WUegdwDI3nC = 0u;
		YN6gYoucjII = null;
		FGFgYM5n9to.Clear();
		Y0IgdCP6pqE.Clear();
		NuagdXH9FuI.Clear();
		fW2gdRDhyB3.Clear();
		fd4gdQGNnEf.Clear();
		rHAgdNJfGRm.Clear();
		Rwwgd2Oh4qP.Clear();
		xUagd9kEb4f.Clear();
		VSygdhokWgG.Clear();
		bKxgdkQNcqO.Clear();
		GS4gdpq2G3q = 0u;
		bXrgdsWqKdS.Clear();
		mKggd1tSBKD = null;
		HcFgdfbbIKF = (tedgdzIBZmp = null);
		samgdASI9So = null;
		eL0gYbU3TDi.Clear();
		EFQgYyCWev3 = null;
		sTDgYgw13bY = (IfggYHM1tJr = null);
		xC8gY01Katv = null;
		n2dgYEvsOb8 = false;
		XMAgYu02xF8 = 0u;
		xTcgdaXMVui?.Invoke();
	}

	private void hvSgDhFjh1g(bool P_0, int P_1)
	{
		int value = 0;
		if (t2SgdV1yspD.Count == 0)
		{
			return;
		}
		KeyValuePair<(bool, int), int>[] array = t2SgdV1yspD.ToArray();
		foreach (KeyValuePair<(bool, int), int> keyValuePair in array)
		{
			keyValuePair.Deconstruct(out var key, out value);
			(bool, int) key2 = key;
			int num = value;
			if (((P_0 == key2.Item1) ? key2.Item2 : num) == P_1)
			{
				t2SgdV1yspD.Remove(key2);
				HkEgd3STiFE.Remove(key2);
			}
		}
	}

	private static bool Vg9gDXaI9PE(uint P_0)
	{
		if (!ContinuationDefinitionCatalog.ApTgtvAYRix.ContainsKey(P_0))
		{
			return (SkillEffectClassificationTable.GetFlags(P_0) & SkillEffectFlags.ContinuousBroadcastCandidate) != 0;
		}
		return true;
	}

	internal void zf2gDRIFr24(BattleState? P_0 = null, CombatCatalog? P_1 = null)
	{
		GRngdZyq0IB = false;
		iwDgDQ0GQQ1();
		if (P_0 != null)
		{
			ContinuationEffectNotice[] array = FLQgdmtLRHh.oDxHJvhq3nk();
			ContinuationEffectNotice[] array2 = array;
			foreach (ContinuationEffectNotice notice in array2)
			{
				RenderContinuationEffect(notice, P_0, P_1);
			}
		}
		PXCgJqgJx47();
	}

	private void iwDgDQ0GQQ1()
	{
		(uint, SettlementSource?, Action<bool>) result;
		while (Wshgdjd8mNL.TryPeek(out result))
		{
			SettlementSource? item = result.Item2;
			int num;
			if (item.HasValue)
			{
				SettlementSource valueOrDefault = item.GetValueOrDefault();
				num = (BaqgdqEDMKQ.Contains((result.Item1, valueOrDefault)) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool flag = (byte)num != 0;
			if (!flag)
			{
				item = result.Item2;
				if (item.HasValue)
				{
					SettlementSource valueOrDefault2 = item.GetValueOrDefault();
					if (GRngdZyq0IB && (Vg9gDXaI9PE(valueOrDefault2.GxcEymCtPdZ()) || !FLQgdmtLRHh.zODHJbJkMRS(result.Item1, valueOrDefault2.KWbEyqdu37k(), valueOrDefault2.PXnEyjd3uNa())))
					{
						break;
					}
				}
			}
			Wshgdjd8mNL.Dequeue();
			Action<bool> item2 = result.Item3;
			int num2;
			if (!flag)
			{
				item = result.Item2;
				if (item.HasValue)
				{
					SettlementSource valueOrDefault3 = item.GetValueOrDefault();
					num2 = (FLQgdmtLRHh.VIFHDzD9YTP(result.Item1, valueOrDefault3.KWbEyqdu37k(), valueOrDefault3.PXnEyjd3uNa(), valueOrDefault3.GxcEymCtPdZ()) ? 1 : 0);
				}
				else
				{
					num2 = 0;
				}
			}
			else
			{
				num2 = 1;
			}
			item2((byte)num2 != 0);
		}
	}

	internal FightResult KUmgDNSIceO(CombatModel P_0, FightResult P_1)
	{
		if (P_1.Round != WUegdwDI3nC)
		{
			zf2gDRIFr24();
		}
		FightSettlementContext fightSettlementContext = FightSettlementContext.QhagUBJr0RH(P_0.State, P_1, P_0);
		FightSettlementContext gaRgdtCYFnk = GaRgdtCYFnk;
		if (gaRgdtCYFnk != null && gaRgdtCYFnk.ghFgUQqgkFF())
		{
			if (WUegdwDI3nC != P_1.Round)
			{
				if (P_1.Round == WUegdwDI3nC + 1)
				{
					KeyValuePair<(uint, byte, uint), (uint, int)>[] array = zW8gdIR25pu.ToArray();
					foreach (KeyValuePair<(uint, byte, uint), (uint, int)> keyValuePair in array)
					{
						KeyValuePair<(uint, byte, uint), (uint, int)> keyValuePair2 = keyValuePair;
						var (key, tuple3) = keyValuePair2;
						if (tuple3.Item1 + 1 == WUegdwDI3nC)
						{
							zW8gdIR25pu[key] = (WUegdwDI3nC, tuple3.Item2);
						}
					}
				}
			}
			else
			{
				fightSettlementContext.z71gUZhfTCL();
			}
		}
		GaRgdtCYFnk = fightSettlementContext;
		WUegdwDI3nC = P_1.Round;
		P_1.wi2gqyHa9Yj = fightSettlementContext;
		FightResult fightResult = fightSettlementContext.PW8gUU6CKtQ(P_1);
		fightResult.wi2gqyHa9Yj = fightSettlementContext;
		return fightResult;
	}

	internal void TqHgD2TEVDa(FightResult frame, CombatModel model, CombatCatalog? P_2, Func<AttackResInfo, bool>? priorContinuation = null, Func<AttackResInfo, int?>? flameLayersAt = null, IReadOnlySet<uint>? P_5 = null, Func<AttackResInfo, bool>? a101Primary = null, GuardFormulaObserver? P_7 = null, SkillEffectEvidenceTracker? P_8 = null)
	{
		FLQgdmtLRHh.ObserveRound(frame, model, P_2, priorContinuation, flameLayersAt, P_5, a101Primary, P_7, P_8);
	}

	internal (int, uint)? FWpgD9ryl5F(AttackResInfo action)
	{
		return FLQgdmtLRHh.pGFHJjaxNrS(action);
	}

	internal bool MbCgDkBaNy6(uint P_0, int P_1, AttackResInfo P_2)
	{
		if (!FLQgdmtLRHh.KSpHJI6EQEe(P_0, P_1, P_2))
		{
			if (FLQgdmtLRHh.tIhHJlR42Kf(P_0, P_1, P_2) && GS4gdpq2G3q == P_0 && bKxgdkQNcqO.TryGetValue((P_2.OffenseId, P_2.OffenseIndex, P_2.SkillId), out var value) && value.Active && value.StartedAtRound != 0 && value.StartedAtRound < P_0)
			{
				return ImplicitContinuationCatalog.W8JHDIracP0(value);
			}
			return false;
		}
		return true;
	}

	internal bool yjwgDpqxGkb(uint P_0, int P_1, AttackResInfo P_2)
	{
		return FLQgdmtLRHh.AeCHJWdWyut(P_0, P_1, P_2);
	}

	internal int? aHsgDsWrMWg(SkillCastEvent P_0, BattleState P_1, out bool P_2)
	{
		return FLQgdmtLRHh.BCAHJQtceVH(P_0, P_1, out P_2);
	}

	internal IEnumerable<ContinuationEffectNotice> NvVgDTtteIW(uint P_0)
	{
		return FLQgdmtLRHh.JINHJq2HQ9G(P_0);
	}

	internal ContinuationEffectNotice[] UIPgDAVcMDs(FightResult P_0, ContinuationEffectNotice[] P_1)
	{
		return FLQgdmtLRHh.v6HHJBPk5EY(P_0, P_1);
	}

	internal void bBUgD1qyvou(FightResult P_0, BattleState P_1, IEnumerable<SkillCastEvent> P_2, bool P_3, ContinuationMechanics? continuations = null)
	{
		CallbackScope86_0 CS_0024_003C_003E8__locals5 = new CallbackScope86_0();
		CS_0024_003C_003E8__locals5.sq9EEaQxHP7 = P_0;
		FLQgdmtLRHh.LVdHJS8Ypny(CS_0024_003C_003E8__locals5.sq9EEaQxHP7, P_1, P_2, continuations);
		GRngdZyq0IB = P_3;
		BaqgdqEDMKQ.RemoveWhere(((uint Round, SettlementSource Source) row) => row.Round < CS_0024_003C_003E8__locals5.sq9EEaQxHP7.Round);
		NT3gdvGWXNK.RemoveWhere(((uint Round, SettlementSource Source) row) => row.Round < CS_0024_003C_003E8__locals5.sq9EEaQxHP7.Round);
		YgbgdB0ZY1p.RemoveWhere(((uint Round, SettlementSource Source, string Text) row) => row.Round < CS_0024_003C_003E8__locals5.sq9EEaQxHP7.Round);
		if (!ShowExtras || !ShowHits)
		{
			return;
		}
		foreach (SkillCastEvent item in P_2)
		{
			if (!Vg9gDXaI9PE(item.SkillId) || !OZcgJbnsj2L(item) || FLQgdmtLRHh.BCAHJQtceVH(item, P_1, out var _) == 0)
			{
				continue;
			}
			SkillCastEvent skillCastEvent = iOlgJME1iUT(FLQgdmtLRHh.Q91HJ2qbRoq(item, P_1));
			if ((object)skillCastEvent != null && skillCastEvent.ImplicitContinuation)
			{
				int? implicitPhase = skillCastEvent.ImplicitPhase;
				if (implicitPhase.HasValue && implicitPhase.GetValueOrDefault() > 1 && !skillCastEvent.ContinuationPhaseUnknown && !skillCastEvent.IsImplicitExpiry && !skillCastEvent.SuppressContinuationCast && ImplicitContinuationCatalog.DSBHDB3wfpK(skillCastEvent) == BroadcastContinuationKind.ContinuousSkill)
				{
					BaqgdqEDMKQ.Add((item.Round, new SettlementSource(item.CasterUin, item.CasterIndex, item.SkillId)));
				}
			}
		}
	}

	internal void mgegDfJBMYa(IEnumerable<ContinuationEffectNotice> P_0)
	{
		foreach (ContinuationEffectNotice item in P_0)
		{
			if (!item.OnDeath && item.Kind == BroadcastContinuationKind.ContinuousSkill && item.Phase > 1)
			{
				BaqgdqEDMKQ.Add((item.Round, new SettlementSource(item.OwnerUin, item.SourceIndex, item.SkillId)));
			}
		}
		iwDgDQ0GQQ1();
	}

	internal bool Ov5gDzZEd8S(ContinuationEffectNotice P_0)
	{
		if (!P_0.BZigNADHmuj() && WUegdwDI3nC == P_0.Round)
		{
			FightSettlementContext gaRgdtCYFnk = GaRgdtCYFnk;
			if (gaRgdtCYFnk != null && !gaRgdtCYFnk.KI5gUvN5i5W(P_0))
			{
				return false;
			}
		}
		if (!P_0.OnDeath && !P_0.Permanent && P_0.Kind != BroadcastContinuationKind.ContinuousSkill && FLQgdmtLRHh.VIFHDzD9YTP(P_0.Round, P_0.OwnerUin, P_0.SourceIndex, P_0.SkillId))
		{
			return !ImplicitContinuationCatalog.s9pHDv3JnwA(P_0.SkillId);
		}
		return true;
	}

	internal bool OZcgJbnsj2L(SkillCastEvent P_0)
	{
		if (WUegdwDI3nC == P_0.Round)
		{
			return GaRgdtCYFnk?.xrRgUqoOviR(P_0.Order, P_0.CasterUin, P_0.CasterIndex, P_0.SkillId) ?? true;
		}
		return true;
	}

	public void RenderContinuationEffect(ContinuationEffectNotice notice, BattleState state, CombatCatalog? cat, bool afterOwnAction = false)
	{
		CallbackScope98_0 CS_0024_003C_003E8__locals124 = new CallbackScope98_0();
		CS_0024_003C_003E8__locals124.vVnEEW8RQCT = notice;
		if (!Ov5gDzZEd8S(CS_0024_003C_003E8__locals124.vVnEEW8RQCT) || !ShowExtras || !ShowHits || (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin != state.MyUin && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin != state.RivalUin))
		{
			return;
		}
		bool flag = CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsGuard && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId == 2436;
		if ((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsGuard && !ShowGuard && !flag) || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Permanent)
		{
			return;
		}
		bool flag2 = CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OnDeath && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId == 2625;
		if ((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Phase <= 0 && !flag2) || (!CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OnDeath && InggJ8DgbZj(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Kind) == BattleReportSections.Implicit && BaqgdqEDMKQ.Contains((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round, new SettlementSource(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId)))))
		{
			return;
		}
		if (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Kind != BroadcastContinuationKind.ContinuousSkill || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Phase <= 1)
		{
			if (!(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId == 3746 || flag))
			{
				if (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId == 3911 || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsExpiry || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OnDeath)
				{
					xUagd9kEb4f.RemoveWhere(((uint Round, uint Uin, byte Index, uint Skill) k) => k.Round < CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round);
					if (!xUagd9kEb4f.Add((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId)))
					{
						return;
					}
				}
				else if (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Kind != BroadcastContinuationKind.ConditionalSettlement)
				{
					if (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.BZigNADHmuj())
					{
						rHAgdNJfGRm.RemoveWhere(((uint Round, uint Uin, byte Index, uint Skill) key) => key.Round < CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round);
						if (!rHAgdNJfGRm.Add((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId)))
						{
							return;
						}
					}
					else if (!Y0IgdCP6pqE.Add((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId)))
					{
						return;
					}
				}
				else
				{
					fW2gdRDhyB3.RemoveWhere(((uint Round, uint Uin, byte Index, uint Skill) key) => key.Round < CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round);
					if (!fW2gdRDhyB3.Add((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId)))
					{
						return;
					}
				}
			}
			else
			{
				HashSet<(uint, uint, byte, uint)> hashSet = ((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId == 3746 && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsGuard) ? Rwwgd2Oh4qP : fd4gdQGNnEf);
				hashSet.RemoveWhere(((uint Round, uint Uin, byte Index, uint Skill) k) => k.Round < CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round);
				if (!hashSet.Add((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId)))
				{
					return;
				}
			}
		}
		else
		{
			(uint, SettlementSource) item = (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round, new SettlementSource(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId));
			BaqgdqEDMKQ.Add(item);
			if (!NT3gdvGWXNK.Add(item))
			{
				return;
			}
		}
		VEcgJ6mN8PS(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round);
		string text = cat?.Skill(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId)?.Name ?? $"0x{CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId:X}";
		if (flag2)
		{
			x5ugJlovymJ(((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin == state.MyUin) ? "我方" : "对方") + "技能“" + text + "”隐式结算终止", P_1: true, BattleReportSections.Implicit);
			return;
		}
		bool flag3 = CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Phase > 0 && !CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsGuard && !CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsExpiry && !CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OnDeath;
		if (flag3)
		{
			uint skillId = CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId;
			bool flag4 = ((skillId == 3746 || skillId == 3911) ? true : false);
			flag3 = !flag4;
		}
		if (flag3 && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Kind == BroadcastContinuationKind.ImplicitSettlement)
		{
			XZXgdWLR6WX[(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId)] = (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Phase, false);
		}
		bool flag5 = CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId == 2997 && !CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsGuard && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Phase == 3;
		bool flag6 = CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsGuard && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId == 3268;
		int p_ = ((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OnDeath || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Kind == BroadcastContinuationKind.ContinuousSkill || flag5 || flag6 || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId == 3379) ? CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Phase : FLQgdmtLRHh.TUEHJyPuMD3(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Round, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Phase));
		TextRange P_;
		string text2 = Bp3gJOAHdso(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin == state.MyUin, text, p_, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Kind, out P_, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsGuard && !flag6 && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId != 1605);
		AttackResInfo attackResInfo = CS_0024_003C_003E8__locals124.vVnEEW8RQCT.JN2g2g9u46R();
		object obj;
		if (attackResInfo == null || !attackResInfo.IsMiss)
		{
			attackResInfo = CS_0024_003C_003E8__locals124.vVnEEW8RQCT.JN2g2g9u46R();
			obj = ((attackResInfo != null && attackResInfo.IsShaut) ? "[暴击]" : "");
		}
		else
		{
			obj = "[被闪避]";
		}
		string p_2 = text2 + (string)obj + ((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId == 3699 && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Kind == BroadcastContinuationKind.ConditionalSettlement) ? "（魔防+1）" : "");
		BattleReportSections p_3 = InggJ8DgbZj(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Kind);
		TextRange p_4 = P_;
		bool p_5 = CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin == state.MyUin;
		SettlementSource? p_6 = new SettlementSource(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId);
		int p_7 = BattleState.Find((CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin == state.MyUin) ? state.MySpirits : state.RivalSpirits, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex)?.QCogiQBbtDU(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId) ?? (-1);
		int num;
		if (!CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OnDeath)
		{
			FightSettlementContext gaRgdtCYFnk = GaRgdtCYFnk;
			num = ((gaRgdtCYFnk != null && gaRgdtCYFnk.ghFgUQqgkFF() && (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.PZRg2EjGBCr() != null || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.iHwg260V8wQ.HasValue)) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		flag3 = (byte)num != 0;
		OrderSlot? p_8 = new OrderSlot(p_5, 2, P_2: false, P_3: true, p_6, p_7, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.JwNg2xcXhhs() || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OnDeath || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsExpiry || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.jZQgNzUfc0r() != null || (!CS_0024_003C_003E8__locals124.vVnEEW8RQCT.AWVg2oEK9sE() && (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.PZRg2EjGBCr() != null || CS_0024_003C_003E8__locals124.vVnEEW8RQCT.iHwg260V8wQ.HasValue)), flag3);
		SettlementSource? p_9 = ((!CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OnDeath && InggJ8DgbZj(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.Kind) == BattleReportSections.Implicit) ? new SettlementSource?(new SettlementSource(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId)) : ((SettlementSource?)null));
		if (afterOwnAction && CS_0024_003C_003E8__locals124.vVnEEW8RQCT.jZQgNzUfc0r() == null && !CS_0024_003C_003E8__locals124.vVnEEW8RQCT.IsExpiry && !CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OnDeath)
		{
			if (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.PZRg2EjGBCr() == null && !CS_0024_003C_003E8__locals124.vVnEEW8RQCT.iHwg260V8wQ.HasValue)
			{
				goto IL_0d0b;
			}
			if (CS_0024_003C_003E8__locals124.vVnEEW8RQCT.AWVg2oEK9sE())
			{
				FightSettlementContext gaRgdtCYFnk2 = GaRgdtCYFnk;
				if (gaRgdtCYFnk2 == null || !gaRgdtCYFnk2.ghFgUQqgkFF())
				{
					goto IL_0d0b;
				}
			}
		}
		int num2 = -1;
		goto IL_0ce5;
		IL_0ce5:
		int p_10 = num2;
		x5ugJlovymJ(p_2, P_1: true, p_3, p_4, default(TextRange), P_5: false, p_10, p_8, p_9);
		return;
		IL_0d0b:
		num2 = Nd2gJVHtlio(CS_0024_003C_003E8__locals124.vVnEEW8RQCT.OwnerUin, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SourceIndex, CS_0024_003C_003E8__locals124.vVnEEW8RQCT.SkillId);
		goto IL_0ce5;
	}

	internal void SwsgJyCeWJf(BattleState P_0, uint P_1)
	{
		if (GS4gdpq2G3q == P_1)
		{
			return;
		}
		GS4gdpq2G3q = P_1;
		bKxgdkQNcqO.Clear();
		bool[] array = new bool[2] { true, false };
		foreach (bool flag in array)
		{
			foreach (SpiritState item in flag ? P_0.MySpirits : P_0.RivalSpirits)
			{
				foreach (GuardState guard in item.Guards)
				{
					bKxgdkQNcqO[(flag ? P_0.MyUin : P_0.RivalUin, (byte)item.Index, guard.SkillId)] = guard.BSlgiDKS3Jh();
				}
			}
		}
	}

	private void YI6gJgJIroi(uint P_0)
	{
		CallbackScope116_0 CS_0024_003C_003E8__locals4 = new CallbackScope116_0();
		CS_0024_003C_003E8__locals4.P6OEHQwgvFZ = P_0;
		(uint, byte, uint)[] array = zW8gdIR25pu.Keys.Where<(uint, byte, uint)>(((uint Uin, byte Index, uint Skill) k) => k.Uin == CS_0024_003C_003E8__locals4.P6OEHQwgvFZ).ToArray();
		(uint, byte, uint)[] array2 = array;
		foreach ((uint, byte, uint) key in array2)
		{
			zW8gdIR25pu.Remove(key);
		}
		array = XZXgdWLR6WX.Keys.Where<(uint, byte, uint)>(((uint Uin, byte Index, uint Skill) k) => k.Uin == CS_0024_003C_003E8__locals4.P6OEHQwgvFZ).ToArray();
		foreach ((uint, byte, uint) key2 in array)
		{
			XZXgdWLR6WX.Remove(key2);
		}
		bXrgdsWqKdS.Remove(CS_0024_003C_003E8__locals4.P6OEHQwgvFZ);
	}

	private void a8mgJHP0MQu(uint P_0)
	{
		CallbackScope117_0 CS_0024_003C_003E8__locals7 = new CallbackScope117_0();
		CS_0024_003C_003E8__locals7.UavEHTO6p6l = P_0;
		if (qfqgdTlBpiN != CS_0024_003C_003E8__locals7.UavEHTO6p6l)
		{
			qfqgdTlBpiN = CS_0024_003C_003E8__locals7.UavEHTO6p6l;
			bXrgdsWqKdS.Clear();
			Y0IgdCP6pqE.RemoveWhere(((uint Round, uint Uin, byte Index, uint Skill) k) => k.Round < CS_0024_003C_003E8__locals7.UavEHTO6p6l);
			Rwwgd2Oh4qP.RemoveWhere(((uint Round, uint Uin, byte Index, uint Skill) k) => k.Round < CS_0024_003C_003E8__locals7.UavEHTO6p6l);
			NuagdXH9FuI.RemoveWhere(((uint Round, uint Uin, byte Index, uint Skill) k) => k.Round < CS_0024_003C_003E8__locals7.UavEHTO6p6l);
			fW2gdRDhyB3.RemoveWhere(((uint Round, uint Uin, byte Index, uint Skill) k) => k.Round < CS_0024_003C_003E8__locals7.UavEHTO6p6l);
		}
	}

	internal void KcagJ0QUNHn(uint P_0)
	{
		lGggY6wYoNj?.R5TEgahbwG9();
		YI6gJgJIroi(P_0);
	}

	public void RenderEntry(BattleState state, bool mine, int oldIndex, int newIndex, uint round, CombatCatalog? cat, IReadOnlyList<BuffInfo>? incomingBuffs = null)
	{
		QXMgJEawJWW(state, mine, oldIndex, newIndex, round, cat, incomingBuffs, SkillActivationKind.Unknown, null);
	}

	internal void QXMgJEawJWW(BattleState P_0, bool P_1, int P_2, int P_3, uint P_4, CombatCatalog? cat, IReadOnlyList<BuffInfo>? incomingBuffs, SkillActivationKind P_7, bool? P_8, bool P_9 = false)
	{
		CallbackScope120_0 CS_0024_003C_003E8__locals8 = new CallbackScope120_0();
		CS_0024_003C_003E8__locals8.I5dEH1NbEO7 = P_2;
		if (P_3 <= 0 || P_3 == CS_0024_003C_003E8__locals8.I5dEH1NbEO7)
		{
			return;
		}
		List<SpiritState> list = (P_1 ? P_0.MySpirits : P_0.RivalSpirits);
		bool? flag = P_8;
		bool flag2;
		if (!flag.HasValue)
		{
			SpiritState spiritState = list.FirstOrDefault((SpiritState x) => x.Index == CS_0024_003C_003E8__locals8.I5dEH1NbEO7);
			if (spiritState == null)
			{
				goto IL_00c2;
			}
			flag2 = spiritState.Died;
		}
		else
		{
			flag2 = flag == true;
		}
		int num;
		if (flag2)
		{
			num = ((!(P_7 == SkillActivationKind.Passive && P_9)) ? 1 : 0);
			goto IL_00c8;
		}
		goto IL_00c2;
		IL_00c8:
		bool flag3 = (byte)num != 0;
		bool flag4 = !flag3 && P_7 == SkillActivationKind.Active;
		if (!ShowExtras && !flag4)
		{
			return;
		}
		VEcgJ6mN8PS(P_4);
		if (!VSygdhokWgG.Add((P_4, P_1 ? P_0.MyUin : P_0.RivalUin, (byte)CS_0024_003C_003E8__locals8.I5dEH1NbEO7, (byte)P_3)))
		{
			return;
		}
		hvSgDhFjh1g(P_1, CS_0024_003C_003E8__locals8.I5dEH1NbEO7);
		lGggY6wYoNj?.R5TEgahbwG9();
		string p_ = (flag4 ? A6FgDtvgZ9i() : ((P_7 != SkillActivationKind.Passive) ? "" : "被动"));
		if (ShowExtras)
		{
			uint num2 = (P_1 ? P_0.MyUin : P_0.RivalUin);
			a8mgJHP0MQu(P_4);
			YI6gJgJIroi(num2);
			if (flag4)
			{
				bXrgdsWqKdS.Add(num2);
			}
			TextRange P_10;
			string p_2 = rZHgJugZ9rf(list, P_1, (byte)CS_0024_003C_003E8__locals8.I5dEH1NbEO7, (byte)P_3, cat, incomingBuffs, flag3, out P_10, p_);
			TextRange p_3 = P_10;
			OrderSlot? p_4 = ((CS_0024_003C_003E8__locals8.I5dEH1NbEO7 > 0 && !flag3) ? new OrderSlot?(new OrderSlot(P_1, $"我方{CS_0024_003C_003E8__locals8.I5dEH1NbEO7}宠".Length, flag4, flag4)) : ((OrderSlot?)null));
			x5ugJlovymJ(p_2, P_1: true, BattleReportSections.None, default(TextRange), p_3, P_5: false, -1, p_4);
		}
		return;
		IL_00c2:
		num = 0;
		goto IL_00c8;
	}

	private static string rZHgJugZ9rf(IReadOnlyList<SpiritState> P_0, bool P_1, byte P_2, byte P_3, CombatCatalog? cat, IReadOnlyList<BuffInfo>? incomingBuffs, bool P_6, out TextRange P_7, string P_8 = "")
	{
		string value = (P_1 ? "我方" : "对方");
		object obj = (from x in incomingBuffs?.Where((BuffInfo x) => x.BuffType == 1)
			select BuffNames.Status(x.Id) into x
			where x.Length > 0
			select x).Distinct().ToArray();
		if (obj == null)
		{
			obj = Array.Empty<string>();
		}
		string[] array = (string[])obj;
		string text = ((array.Length != 0) ? ("（携带" + string.Join("、", array) + "异常）") : "");
		object obj2 = ((P_6 || P_2 == 0) ? $"{value}召唤{P_3}宠“{kGSgJnJH2ak(P_0, P_3, cat)}”替补登场！" : $"{value}{P_2}宠{P_8}切换为{P_3}宠“{kGSgJnJH2ak(P_0, P_3, cat)}”。");
		string text2 = (string)obj2;
		P_7 = new TextRange(text2.Length, text.Length);
		return text2 + text;
	}

	private void XiZgJKTcKjA(BattleState P_0, CombatCatalog? cat)
	{
		bool[] array = new bool[2] { true, false };
		foreach (bool flag in array)
		{
			List<SpiritState> list = (flag ? P_0.MySpirits : P_0.RivalSpirits);
			foreach (SpiritState item in list)
			{
				if (P_0.HolyLocked(flag ? P_0.MyUin : P_0.RivalUin))
				{
					continue;
				}
				(bool, int) key = (flag, item.Index);
				if (!t2SgdV1yspD.ContainsKey(key))
				{
					byte value;
					byte b = (byte)(HkEgd3STiFE.TryGetValue(key, out value) ? value : 0);
					if (item.IntensifyLock != 0 && b == 0 && !item.Died)
					{
						VEcgJ6mN8PS(P_0.Round);
						x5ugJlovymJ($"{(flag ? "我方" : "对方")}·{kGSgJnJH2ak(flag ? P_0.MySpirits : P_0.RivalSpirits, (byte)item.Index, cat)} {T6WgJPZtDGb(item.IntensifyLock)}");
					}
					HkEgd3STiFE[key] = item.IntensifyLock;
				}
			}
		}
	}

	private static string T6WgJPZtDGb(byte P_0)
	{
		if (P_0 != 251)
		{
			return "被锁定强化";
		}
		return "锁定强化";
	}

	private void ftWgJG8DVBD(SkillCastEvent P_0, BattleState P_1, CombatCatalog? cat)
	{
		CallbackScope124_0 P_2 = new CallbackScope124_0
		{
			fTjEHfy9ZRh = P_1,
			dwQEHzHwtYl = this,
			qAJE0bVdH9R = P_0,
			C2WE0yieIKp = cat
		};
		if (!ShowExtras)
		{
			return;
		}
		HolyLockReadout holyLock = P_2.qAJE0bVdH9R.HolyLock;
		if ((object)holyLock == null)
		{
			znEgJ1a1twt(P_2.qAJE0bVdH9R.CasterUin, P_2.qAJE0bVdH9R.CasterIndex, P_2.qAJE0bVdH9R.CasterLock, ref P_2);
			znEgJ1a1twt(P_2.qAJE0bVdH9R.TargetUin, P_2.qAJE0bVdH9R.TargetIndex, P_2.qAJE0bVdH9R.TargetLock, ref P_2);
		}
		else if (hVUgdllhNCv.Add((P_2.qAJE0bVdH9R.Round, P_2.qAJE0bVdH9R.CasterUin, P_2.qAJE0bVdH9R.CasterIndex)))
		{
			VEcgJ6mN8PS(P_2.qAJE0bVdH9R.Round);
			string text = holyLock.ResetSides switch
			{
				2 => "重置对方正负面成功，", 
				3 => "重置全场正负面成功，", 
				1 => "重置我方正负面成功，", 
				_ => "", 
			};
			string text2 = holyLock.LockedSides switch
			{
				3 => "双方", 
				1 => "我方", 
				2 => "对方", 
				_ => "", 
			};
			if (text2.Length > 0)
			{
				x5ugJlovymJ(text + "本局永久锁定" + text2 + "强化。");
			}
		}
	}

	public void Begin(StartResponse start)
	{
		Clear();
		Rival = start.RivalInfo.NickName ?? "";
		RivalId = start.RivalInfo.Id;
		xTcgdaXMVui?.Invoke();
	}

	public void Guard(uint round, int mine, int theirs)
	{
		if (ShowGuard && (mine > 0 || theirs > 0) && round != XMAgYu02xF8)
		{
			XMAgYu02xF8 = round;
			VEcgJ6mN8PS(round);
			x5ugJlovymJ($"[防控] 我方 {Math.Max(0, mine)}  ｜  对方 {Math.Max(0, theirs)}", P_1: true, BattleReportSections.Guard);
			muUgJFjvaRg(round, new GuardReadout((mine > 0) ? mine.ToString() : "无", (theirs > 0) ? theirs.ToString() : "无"));
		}
	}

	private void VEcgJ6mN8PS(uint P_0)
	{
		uint? hcFgdfbbIKF = HcFgdfbbIKF;
		if (hcFgdfbbIKF.HasValue)
		{
			uint valueOrDefault = hcFgdfbbIKF.GetValueOrDefault();
			if (P_0 > valueOrDefault)
			{
				sxEgJLqgLAt();
			}
		}
		Round = (int)P_0;
		if (P_0 != IHUgd47sOp5)
		{
			IHUgd47sOp5 = P_0;
			gYZgdeI2RYe = true;
			if (!ShowExtras)
			{
				x5ugJlovymJ($"===Round:{P_0}===");
			}
		}
	}

	public void Render(BattleEvent ev, BattleState state, CombatCatalog? cat)
	{
		YfAgJomJb8J(ev, state, cat, null);
	}

	internal void YfAgJomJb8J(BattleEvent P_0, BattleState P_1, CombatCatalog? cat, Action<int>? beforeCastLocks)
	{
		if (P_0 is SkillBlindChangedEvent p_)
		{
			O1PgJS7fjUV(p_, P_1, cat);
			return;
		}
		if (P_0 is SkillCastEvent p_2)
		{
			if (OZcgJbnsj2L(p_2))
			{
				SkillCastEvent skillCastEvent = iOlgJME1iUT(FLQgdmtLRHh.Q91HJ2qbRoq(p_2, P_1));
				if (!skillCastEvent.SuppressContinuationCast && !skillCastEvent.IsImplicitExpiry && (ShowExtras || skillCastEvent.SkillType != 5))
				{
					P0UgJcDEnjd(skillCastEvent, P_1, cat);
					beforeCastLocks?.Invoke(skillCastEvent.Order);
					ftWgJG8DVBD(skillCastEvent, P_1, cat);
				}
			}
			return;
		}
		RoundEndedEvent roundEndedEvent;
		if (!(P_0 is SpiritSwitchedEvent p_3))
		{
			if (!((roundEndedEvent = P_0 as RoundEndedEvent) != null))
			{
				return;
			}
			CombatResultInfo result = roundEndedEvent.Result;
			if (result == null || result.Finished == 0)
			{
				return;
			}
			if (WUegdwDI3nC == roundEndedEvent.Round)
			{
				FightSettlementContext gaRgdtCYFnk = GaRgdtCYFnk;
				if (gaRgdtCYFnk != null && gaRgdtCYFnk.eXfgUXlYe6X())
				{
					HcFgdfbbIKF = null;
					eL0gYbU3TDi.Clear();
					EFQgYyCWev3 = null;
					goto IL_01a0;
				}
			}
			sxEgJLqgLAt();
			goto IL_01a0;
		}
		dJEgJ5BKD3w(p_3, P_1, cat);
		return;
		IL_01a0:
		VEcgJ6mN8PS(roundEndedEvent.Round);
		x5ugJlovymJ($"历经{roundEndedEvent.Round}回合，战斗结束。", P_1: true, BattleReportSections.None, default(TextRange), default(TextRange), P_5: true);
	}

	private static SkillCastEvent iOlgJME1iUT(SkillCastEvent P_0)
	{
		if (P_0.SkillId == 2415 && P_0.ImplicitContinuation)
		{
			int? implicitPhase = P_0.ImplicitPhase;
			if (implicitPhase.HasValue && implicitPhase.GetValueOrDefault() > 1)
			{
				return P_0 with
				{
					ImplicitPhase = P_0.ImplicitPhase - 1,
					ContinuationKind = BroadcastContinuationKind.ImplicitSettlement
				};
			}
		}
		if (!ImplicitContinuationCatalog.pDuHDVWXI2a(P_0.SkillId))
		{
			return P_0;
		}
		return P_0 with
		{
			ImplicitPhase = null,
			ShowActivePhase = false,
			IsImplicitExpiry = false,
			SuppressContinuationCast = false
		};
	}

	private void O1PgJS7fjUV(SkillBlindChangedEvent P_0, BattleState P_1, CombatCatalog? cat)
	{
		bool flag = P_1.MyUin != 0 && P_0.OwnerUin == P_1.MyUin;
		int num = ((!flag) ? ((P_1.RivalUin == 0) ? 1 : ((P_0.OwnerUin != P_1.RivalUin) ? 1 : 0)) : 0);
		bool flag2 = (byte)num != 0;
		if (!flag2)
		{
			byte index = P_0.Index;
			bool flag3 = ((index < 1 || index > 6) ? true : false);
			flag2 = flag3;
		}
		if (!flag2 && P_0.SkillId != 0 && P_0.Remaining >= -1 && !SkillBlindImmunityCatalog.ncAHrusO56c(P_0.SkillId))
		{
			List<SpiritState> p_ = (flag ? P_1.MySpirits : P_1.RivalSpirits);
			string value = cat?.Skill(P_0.SkillId)?.Name ?? $"0x{P_0.SkillId:X}";
			VEcgJ6mN8PS(P_0.Round);
			object obj2;
			if (P_0.Remaining >= 0)
			{
				object obj = ((P_0.Kind != SkillBlindKind.Rounds) ? $"剩余{P_0.Remaining}次" : $"剩余{P_0.Remaining}回合");
				obj2 = (string)obj + ((P_0.Remaining == 0) ? "，限制结束" : "");
			}
			else
			{
				obj2 = "";
			}
			string value2 = (string)obj2;
			x5ugJlovymJ($"[抓瞎] {(flag ? "我方" : "对方")}·{kGSgJnJH2ak(p_, P_0.Index, cat)}[{value}]{value2}", P_1: true, BattleReportSections.SkillBlind);
		}
	}

	internal static IEnumerable<(int, int)> a8QgJx672wl(string P_0)
	{
		Match match = NKQgdMPOLtR.Match(P_0);
		if (match.Success)
		{
			Group number = match.Groups["number"];
			yield return (number.Index, number.Length);
		}
	}

	private void P0UgJcDEnjd(SkillCastEvent P_0, BattleState P_1, CombatCatalog? cat)
	{
		int? num = null;
		(uint, int) value = default((uint, int));
		(uint, uint, byte, uint) item = default((uint, uint, byte, uint));
		bool flag = false;
		bool flag2 = false;
		int num2 = 0;
		BroadcastContinuationKind broadcastContinuationKind = BroadcastContinuationKind.Unspecified;
		int num3 = 0;
		uint num4 = 0u;
		List<SpiritState> p_ = null;
		bool flag3 = false;
		string value2 = null;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default(DefaultInterpolatedStringHandler);
		int val = 0;
		StringBuilder stringBuilder = null;
		string text = null;
		int p_2 = 0;
		TextRange P_2 = default(TextRange);
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		int num5 = 0;
		(uint, int, bool) value3 = default((uint, int, bool));
		SettlementSource item2 = default(SettlementSource);
		OrderSlot? orderSlot = null;
		string value4 = null;
		(uint, int) value5 = default((uint, int));
		(uint, int) value6 = default((uint, int));
		(uint, int) value7 = default((uint, int));
		bool flag7 = false;
		(uint, int, bool) value8 = default((uint, int, bool));
		(uint, int) value9 = default((uint, int));
		bool flag8 = false;
		bool flag9 = false;
		BufferedReportScope bufferedReportScope = null;
		bool flag10 = false;
		int num6 = 0;
		StringBuilder stringBuilder2 = null;
		bool flag11 = false;
		(uint, int, bool) value10 = default((uint, int, bool));
		int num7 = 0;
		bool flag12 = false;
		string value11 = null;
		bool flag13 = false;
		bool flag14 = false;
		int value12 = 0;
		OrderSlot? orderSlot2 = null;
		HashSet<(uint, uint, byte, uint)> hashSet = null;
		GuardState value13 = null;
		int num8 = 0;
		GuardState value14 = null;
		uint? num9 = null;
		uint? num10 = null;
		(uint, SpiritState, uint) tuple = default((uint, SpiritState, uint));
		(uint, SpiritState, uint)? tuple2 = null;
		GuardLine p_3 = null;
		GuardLine[] array = null;
		while (true)
		{
			CallbackScope146_0 CS_0024_003C_003E8__locals178 = new CallbackScope146_0();
			while (true)
			{
				CS_0024_003C_003E8__locals178.yCYE0u9eSF1 = P_0;
				while (true)
				{
					IL_0141:
					if (ShowExtras)
					{
						goto IL_0153;
					}
					goto IL_01d6;
					IL_01d6:
					while (true)
					{
						IL_01d6_2:
						if (ShowExtras && CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ContinuationPhaseUnknown)
						{
							goto IL_3ab8;
						}
						goto IL_0241;
						IL_0201:
						if (!CS_0024_003C_003E8__locals178.yCYE0u9eSF1.HasAffects && !CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsMiss)
						{
							return;
						}
						goto IL_0241;
						IL_0241:
						while (true)
						{
							IL_0241_2:
							if (ShowExtras)
							{
								goto IL_3a7f;
							}
							goto IL_0256;
							IL_0256:
							VEcgJ6mN8PS(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round);
							while (true)
							{
								IL_0275:
								if (!ShowExtras)
								{
									goto IL_38e6;
								}
								goto IL_028a;
								IL_028a:
								if (!ShowGuard)
								{
									goto IL_38e6;
								}
								goto IL_38f7;
								IL_38f7:
								(uint, uint, byte)? tuple3 = samgdASI9So;
								if (!tuple3.HasValue)
								{
									goto IL_38e6;
								}
								CS_0024_003C_003E8__locals178.zHRE0ENc6rn = tuple3.GetValueOrDefault();
								goto IL_393d;
								IL_3981:
								if (O4HgJJ9l6pg(p_3))
								{
									goto IL_3a3a;
								}
								goto IL_3a1f;
								IL_393d:
								if (CS_0024_003C_003E8__locals178.zHRE0ENc6rn.Item1 != CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
								{
									goto IL_38e6;
								}
								goto IL_39a0;
								IL_39a0:
								if (CS_0024_003C_003E8__locals178.zHRE0ENc6rn.Item2 == CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin)
								{
									goto IL_38e6;
								}
								goto IL_39db;
								IL_39db:
								array = (from g in p9cgJYU4MYx(P_1, cat, P_2: true)
									where g.HTPEyTkOQrJ.Item2 == CS_0024_003C_003E8__locals178.zHRE0ENc6rn.Item2 && g.HTPEyTkOQrJ.Item3 == CS_0024_003C_003E8__locals178.zHRE0ENc6rn.Item3
									select g).ToArray();
								goto IL_3a46;
								IL_3a1f:
								num8++;
								goto IL_3a4c;
								IL_3a3a:
								gS3gJDc2ZGG(p_3);
								goto IL_3a1f;
								IL_3a46:
								num8 = 0;
								goto IL_3a4c;
								IL_3a4c:
								if (num8 >= array.Length)
								{
									goto IL_38e6;
								}
								goto IL_3933;
								IL_38e6:
								while (true)
								{
									IL_38e6_2:
									samgdASI9So = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex);
									while (true)
									{
										IL_02f2:
										BufferedReportScope bufferedReportScope2 = lGggY6wYoNj;
										while (true)
										{
											IL_0301:
											if (bufferedReportScope2 != null)
											{
												goto IL_388b;
											}
											goto IL_0315;
											IL_0315:
											a8mgJHP0MQu(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round);
											while (true)
											{
												IL_0334:
												bool flag15 = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillType == 5;
												while (true)
												{
													IL_0351:
													if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin != P_1.MyUin)
													{
														goto IL_0381;
													}
													List<SpiritState> source = P_1.MySpirits;
													goto IL_038c;
													IL_0381:
													source = P_1.RivalSpirits;
													goto IL_038c;
													IL_038c:
													SpiritState spiritState = source.FirstOrDefault((SpiritState s) => s.Index == CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex);
													while (true)
													{
														IL_03c0:
														if (spiritState == null)
														{
															goto IL_03d4;
														}
														goto IL_37c1;
														IL_37c1:
														object obj = spiritState.Guards.FirstOrDefault((GuardState g) => g.SkillId == CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId && g.ElapsedTurns > 0);
														goto IL_03da;
														IL_03d4:
														obj = null;
														goto IL_03da;
														IL_03da:
														GuardState guardState = (GuardState)obj;
														(uint, byte, uint) key = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId);
														while (true)
														{
															IL_0424:
															if (ShowExtras && flag15)
															{
																goto IL_35e9;
															}
															goto IL_0443;
															IL_0443:
															while (true)
															{
																IL_0443_2:
																if (!ShowExtras)
																{
																	goto IL_0462;
																}
																goto IL_325f;
																IL_325f:
																if (guardState != null)
																{
																	goto IL_0462;
																}
																num = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitPhase;
																goto IL_32b7;
																IL_340d:
																guardState.LastSettledRound = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round;
																goto IL_0462;
																IL_32b7:
																if (num.HasValue || ImplicitContinuationCatalog.jPcHDlID8rx(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId))
																{
																	goto IL_0462;
																}
																goto IL_331d;
																IL_33b5:
																if (value13.ElapsedTurns <= 0)
																{
																	goto IL_0462;
																}
																goto IL_33d9;
																IL_0462:
																while (true)
																{
																	IL_0462_2:
																	int num11 = ImplicitContinuationCatalog.WGBHDZiuZxy(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId);
																	while (true)
																	{
																		IL_0481:
																		if (!(ShowExtras && flag15) || guardState != null)
																		{
																			goto IL_050e;
																		}
																		num = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitPhase;
																		goto IL_31b8;
																		IL_04eb:
																		if (value.Item2 >= num11)
																		{
																			return;
																		}
																		goto IL_050e;
																		IL_31dc:
																		if (num11 <= 0 || !zW8gdIR25pu.TryGetValue(key, out value))
																		{
																			goto IL_050e;
																		}
																		goto IL_04eb;
																		IL_050e:
																		while (true)
																		{
																			IL_050e_2:
																			if (guardState != null && guardState.StartedAtRound != 0)
																			{
																				goto IL_052b;
																			}
																			goto IL_054a;
																			IL_052b:
																			bool flag16 = guardState.StartedAtRound < CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round;
																			goto IL_0557;
																			IL_054a:
																			flag16 = false;
																			goto IL_0557;
																			IL_0557:
																			while (true)
																			{
																				IL_0557_2:
																				if (ShowExtras)
																				{
																					goto IL_0569;
																				}
																				goto IL_05ce;
																				IL_05ce:
																				int num12 = 0;
																				goto IL_05d4;
																				IL_05d4:
																				bool flag17 = (byte)num12 != 0;
																				while (true)
																				{
																					IL_05e3:
																					if (flag17)
																					{
																						goto IL_05f4;
																					}
																					goto IL_30e4;
																					IL_30e4:
																					bool flag18 = false;
																					goto IL_061f;
																					IL_061f:
																					while (true)
																					{
																						IL_061f_2:
																						if (!ShowExtras)
																						{
																							goto IL_0686;
																						}
																						num = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitPhase;
																						goto IL_0666;
																						IL_0686:
																						while (true)
																						{
																							IL_0686_2:
																							bool flag19 = flag17;
																							if (flag19)
																							{
																								goto IL_300d;
																							}
																							goto IL_069b;
																							IL_069b:
																							if (flag19)
																							{
																								return;
																							}
																							item = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId);
																							int num13 = 364;
																							goto IL_2ffc;
																							IL_06fd:
																							flag = true;
																							goto IL_3090;
																							IL_2ffc:
																							while (true)
																							{
																								int num14 = num13;
																								while (true)
																								{
																									int num19;
																									object obj3;
																									int num24;
																									int num21;
																									object obj2;
																									int num26;
																									HashSet<(uint, uint, byte, uint)> y0IgdCP6pqE2;
																									HashSet<(uint, uint, byte, uint)> rwwgd2Oh4qP;
																									int num20;
																									OrderSlot? orderSlot3;
																									object obj4;
																									int num16;
																									int num27;
																									int num15;
																									int num23;
																									int num17;
																									int num25;
																									int num18;
																									HashSet<(uint, uint, byte, uint)> y0IgdCP6pqE;
																									int num22;
																									int num28;
																									switch (num14)
																									{
																									case 38:
																										break;
																									case 148:
																										goto IL_0141;
																									case 308:
																										goto IL_0153;
																									case 154:
																										goto IL_016e;
																									case 318:
																										goto IL_01ac;
																									case 46:
																									case 309:
																									case 334:
																										goto IL_01d6_2;
																									case 143:
																										goto IL_0201;
																									case 233:
																									case 335:
																										goto IL_0241_2;
																									case 291:
																										goto IL_0275;
																									case 36:
																										goto IL_028a;
																									case 53:
																										goto IL_02f2;
																									case 77:
																										goto IL_0301;
																									case 192:
																										goto IL_0334;
																									case 184:
																										goto IL_0351;
																									case 161:
																										goto IL_0381;
																									case 79:
																										goto IL_03c0;
																									case 4:
																										goto IL_03d4;
																									case 76:
																										goto IL_0424;
																									case 2:
																										goto IL_0443_2;
																									case 30:
																									case 87:
																									case 158:
																									case 307:
																									case 332:
																										goto IL_0462_2;
																									case 302:
																										goto IL_0481;
																									case 15:
																										goto IL_04b5;
																									case 191:
																										goto IL_04eb;
																									case 83:
																									case 139:
																									case 185:
																										goto IL_050e_2;
																									case 316:
																										goto IL_052b;
																									case 146:
																										goto IL_054a;
																									case 106:
																										goto IL_0557_2;
																									case 0:
																										goto IL_0569;
																									case 221:
																										goto IL_057e;
																									case 208:
																										goto IL_05ce;
																									case 333:
																										goto IL_05e3;
																									case 12:
																										goto IL_05f4;
																									case 112:
																										goto IL_061f_2;
																									case 338:
																										goto IL_0646;
																									case 157:
																										goto IL_0666;
																									case 75:
																									case 113:
																										goto IL_0686_2;
																									case 287:
																										goto IL_06fd;
																									case 10:
																										if (!flag17)
																										{
																											goto case 245;
																										}
																										num19 = 1;
																										goto IL_2d7d;
																									case 85:
																										if (!ShowExtras)
																										{
																											goto IL_2c7d;
																										}
																										goto case 8;
																									case 91:
																									case 168:
																										flag19 = flag;
																										goto case 121;
																									case 119:
																									case 174:
																										zW8gdIR25pu.Remove(key);
																										goto case 58;
																									case 248:
																										flag = true;
																										goto case 91;
																									case 250:
																										if (!flag17)
																										{
																											goto case 18;
																										}
																										goto case 73;
																									case 95:
																										if (flag)
																										{
																											goto IL_2f6e;
																										}
																										goto case 178;
																									case 344:
																										obj3 = "";
																										goto IL_2d22;
																									case 82:
																										if (!flag2)
																										{
																											goto case 181;
																										}
																										goto case 205;
																									case 239:
																										flag19 = flag17;
																										goto case 138;
																									case 207:
																										if (num2 > 0)
																										{
																											if (!flag17)
																											{
																												goto case 321;
																											}
																											goto case 336;
																										}
																										goto case 117;
																									case 255:
																										broadcastContinuationKind = BroadcastContinuationKind.ImplicitSettlement;
																										goto case 250;
																									case 272:
																										num24 = ((CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId != 3746) ? 1 : 0);
																										goto IL_2e6b;
																									case 122:
																										flag = true;
																										goto case 170;
																									case 303:
																										if (num3 <= 0)
																										{
																											goto case 297;
																										}
																										num21 = 1;
																										goto IL_2d8b;
																									case 178:
																										num4 = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId;
																										if (num4 == 3666)
																										{
																											goto case 284;
																										}
																										goto case 7;
																									case 18:
																									case 179:
																										p_ = (flag3 ? P_1.MySpirits : P_1.RivalSpirits);
																										value2 = (flag3 ? "我方" : "对方") + "\"" + kGSgJnJH2ak(p_, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, cat) + "\"";
																										if (cat != null)
																										{
																											CombatSkill combatSkill = cat.Skill(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId);
																											if (combatSkill == null)
																											{
																												goto case 28;
																											}
																											obj2 = combatSkill.Name;
																										}
																										else
																										{
																											obj2 = null;
																										}
																										goto IL_2c2d;
																									case 349:
																										if (!ShowExtras)
																										{
																											goto case 58;
																										}
																										goto case 52;
																									case 132:
																									{
																										if (zW8gdIR25pu.TryGetValue(key, out var value15) && CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round > value15.Item1 + 1)
																										{
																											zW8gdIR25pu.Remove(key);
																										}
																										goto case 58;
																									}
																									case 262:
																										defaultInterpolatedStringHandler.AppendLiteral("[");
																										defaultInterpolatedStringHandler.AppendFormatted(Math.Min(val, 8));
																										goto case 54;
																									case 320:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.HasAffects)
																										{
																											goto case 49;
																										}
																										goto case 134;
																									case 35:
																										stringBuilder.Append(Bp3gJOAHdso(flag3, text, p_2, broadcastContinuationKind, out P_2, flag4));
																										goto case 51;
																									case 118:
																										num3 = (ShowExtras ? FLQgdmtLRHh.H9qHJXNdopc(CS_0024_003C_003E8__locals178.yCYE0u9eSF1) : 0);
																										goto case 10;
																									case 284:
																										flag5 = true;
																										goto case 190;
																									case 29:
																									case 356:
																										flag6 = flag19;
																										goto case 50;
																									case 234:
																										if (num5 <= value3.Item2)
																										{
																											if (!flag17)
																											{
																												goto case 78;
																											}
																											goto case 130;
																										}
																										goto case 172;
																									case 45:
																										num26 = ((guardState == null) ? 1 : 0);
																										goto IL_2e7f;
																									case 6:
																										flag19 = !flag;
																										goto IL_2bfa;
																									case 345:
																										y0IgdCP6pqE2 = Y0IgdCP6pqE;
																										goto IL_2f8d;
																									case 348:
																										BaqgdqEDMKQ.Add((CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, item2));
																										goto case 37;
																									case 13:
																										defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId, "X");
																										goto case 55;
																									case 5:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ShowActivePhase)
																										{
																											num = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitPhase;
																											goto case 115;
																										}
																										goto case 17;
																									case 181:
																										if (flag17)
																										{
																											goto case 257;
																										}
																										goto case 151;
																									case 150:
																										if (!flag18)
																										{
																											goto case 31;
																										}
																										goto case 261;
																									case 257:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId == 3746)
																										{
																											goto case 80;
																										}
																										goto case 151;
																									case 176:
																										num5 = value3.Item2 + 1;
																										goto case 183;
																									case 78:
																										if (num3 > 0)
																										{
																											goto case 130;
																										}
																										goto case 172;
																									case 74:
																										orderSlot = new OrderSlot(flag3, stringBuilder.Length, P_2: true);
																										stringBuilder.Append(value4).Append("使用【").Append(text)
																											.Append('】');
																										goto case 51;
																									case 88:
																										if (!flag17)
																										{
																											goto case 82;
																										}
																										goto case 289;
																									case 298:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round - value5.Item1 > 1)
																										{
																											goto case 119;
																										}
																										if (flag15 && !CS_0024_003C_003E8__locals178.yCYE0u9eSF1.HasAffects)
																										{
																											goto case 58;
																										}
																										goto default;
																									case 170:
																									case 267:
																										flag19 = flag;
																										goto case 135;
																									case 337:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round == value6.Item1 + 1 && value6.Item2 < 3)
																										{
																											goto case 343;
																										}
																										goto IL_2b80;
																									case 278:
																										if (num5 <= 0)
																										{
																											goto case 26;
																										}
																										goto case 196;
																									case 65:
																										if (!ShowExtras)
																										{
																											goto IL_2cc7;
																										}
																										num = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.w31gYaBj8bN();
																										goto case 171;
																									case 325:
																										if (num4 == 3746)
																										{
																											goto case 248;
																										}
																										goto case 123;
																									case 339:
																										if (guardState != null)
																										{
																											goto case 102;
																										}
																										goto case 326;
																									case 49:
																									case 260:
																										if (zW8gdIR25pu.TryGetValue(key, out value7))
																										{
																											goto case 322;
																										}
																										goto case 134;
																									case 190:
																										flag = flag5;
																										goto IL_2f6e;
																									case 115:
																										if (num.HasValue && num.GetValueOrDefault() > 1)
																										{
																											goto case 99;
																										}
																										goto case 17;
																									case 355:
																										flag2 = ImplicitContinuationCatalog.Windows(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId).Length != 0;
																										goto case 194;
																									case 42:
																										flag6 = flag19;
																										goto case 251;
																									case 331:
																										if (flag7)
																										{
																											goto case 303;
																										}
																										num21 = 0;
																										goto IL_2d8b;
																									case 321:
																										if (num3 > 0)
																										{
																											goto case 336;
																										}
																										goto case 117;
																									case 244:
																										if (flag17)
																										{
																											goto case 210;
																										}
																										goto case 23;
																									case 224:
																										if (!flag4)
																										{
																											goto case 241;
																										}
																										rwwgd2Oh4qP = Rwwgd2Oh4qP;
																										goto IL_2d40;
																									case 277:
																										if (ShowGuard)
																										{
																											goto IL_2dce;
																										}
																										goto IL_2e07;
																									case 121:
																										flag4 = flag19;
																										goto case 328;
																									case 47:
																										num20 = ((!FLQgdmtLRHh.UVkHJRnFlTb(CS_0024_003C_003E8__locals178.yCYE0u9eSF1)) ? 1 : 0);
																										goto IL_2ba9;
																									case 96:
																										orderSlot3 = orderSlot2;
																										goto IL_2f1f;
																									case 57:
																										if (value8.Item1 == CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
																										{
																											goto case 69;
																										}
																										goto IL_2f65;
																									case 340:
																										if (!flag17)
																										{
																											goto case 269;
																										}
																										obj4 = "";
																										goto IL_2d31;
																									case 310:
																										if (value9.Item1 == CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
																										{
																											goto case 58;
																										}
																										goto case 212;
																									case 343:
																										num5 = value6.Item2 + 1;
																										zW8gdIR25pu[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, num5);
																										goto case 58;
																									case 16:
																										num16 = ((!ImplicitContinuationCatalog.jPcHDlID8rx(guardState.SkillId)) ? 1 : 0);
																										goto IL_2bcd;
																									case 364:
																										num5 = 0;
																										goto case 155;
																									case 265:
																										num27 = ((value3.Item1 + 1 == CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round) ? 1 : 0);
																										goto IL_2ede;
																									case 201:
																										if (!flag19)
																										{
																											goto case 135;
																										}
																										goto case 293;
																									case 34:
																										if (num4 == 2711)
																										{
																											goto case 248;
																										}
																										goto case 325;
																									case 297:
																										num21 = ((InggJ8DgbZj(broadcastContinuationKind) == BattleReportSections.Implicit) ? 1 : 0);
																										goto IL_2d8b;
																									case 50:
																										stringBuilder.Append(Bp3gJOAHdso(flag3, text, FLQgdmtLRHh.TUEHJyPuMD3(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId, num3), BroadcastContinuationKind.ImplicitSettlement, out P_2));
																										goto case 51;
																									case 120:
																										if (num3 <= 0)
																										{
																											goto case 20;
																										}
																										goto case 105;
																									case 235:
																									case 236:
																										if (flag)
																										{
																											goto case 107;
																										}
																										goto IL_2c27;
																									case 203:
																										if (!ShowExtras)
																										{
																											goto case 283;
																										}
																										goto case 229;
																									case 130:
																										num5 = value3.Item2 + 1;
																										goto case 172;
																									case 286:
																										if (!ShowExtras)
																										{
																											goto case 294;
																										}
																										orderSlot3 = new OrderSlot(flag3, 2);
																										goto IL_2f1f;
																									case 54:
																										defaultInterpolatedStringHandler.AppendLiteral("/8]");
																										goto case 220;
																									case 172:
																										if (!(ShowExtras && num3 > 0 && flag8))
																										{
																											goto IL_2eec;
																										}
																										goto case 145;
																									case 58:
																									case 72:
																									case 84:
																									case 92:
																									case 97:
																									case 98:
																									case 199:
																									case 209:
																									case 242:
																									case 253:
																									case 329:
																										flag3 = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin == P_1.MyUin;
																										goto case 64;
																									case 226:
																										num15 = num5;
																										goto IL_2f15;
																									case 135:
																									case 225:
																										if (flag19)
																										{
																											goto case 234;
																										}
																										goto case 172;
																									case 51:
																									case 110:
																									case 256:
																									case 323:
																										if (!(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId == 3746 && flag9))
																										{
																											goto case 88;
																										}
																										goto case 224;
																									case 219:
																										bufferedReportScope.IdXEgVqEL09 = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, spiritState, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId);
																										return;
																									case 167:
																										if (bufferedReportScope != null && spiritState != null)
																										{
																											goto case 219;
																										}
																										return;
																									case 26:
																										if (!flag18)
																										{
																											goto case 149;
																										}
																										goto case 196;
																									case 116:
																										if (broadcastContinuationKind == BroadcastContinuationKind.ConditionalSettlement && flag8)
																										{
																											goto case 176;
																										}
																										goto case 183;
																									case 44:
																									case 346:
																										if (!ShowExtras)
																										{
																											goto case 349;
																										}
																										goto case 89;
																									case 282:
																										if (!flag10)
																										{
																											goto case 345;
																										}
																										goto case 271;
																									case 180:
																										if (!num.HasValue)
																										{
																											goto case 21;
																										}
																										goto case 330;
																									case 89:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId != 3911)
																										{
																											goto case 349;
																										}
																										goto case 193;
																									case 204:
																										flag5 = false;
																										goto case 190;
																									case 293:
																										if ((uint)(broadcastContinuationKind - 2) <= 1u)
																										{
																											goto case 122;
																										}
																										goto case 27;
																									case 27:
																										flag = false;
																										goto case 170;
																									case 231:
																										num5 = num6;
																										goto case 71;
																									case 245:
																										num19 = ((num3 > 0) ? 1 : 0);
																										goto IL_2d7d;
																									case 145:
																										if (value3.Item1 + 1 != CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
																										{
																											goto IL_2eec;
																										}
																										goto case 114;
																									case 147:
																										num5 = value7.Item2 + 1;
																										goto case 206;
																									case 171:
																										if (!num.HasValue)
																										{
																											goto IL_2cc7;
																										}
																										goto case 133;
																									case 216:
																										if (!CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ContinuationPhaseUnknown)
																										{
																											goto case 45;
																										}
																										goto IL_2e79;
																									case 292:
																										num4 = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId;
																										goto case 41;
																									case 213:
																										if (BaqgdqEDMKQ.Contains((CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, item2)))
																										{
																											return;
																										}
																										goto IL_2de1;
																									case 304:
																										if (!ImplicitContinuationCatalog.s9pHDv3JnwA(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId))
																										{
																											goto IL_2e34;
																										}
																										num23 = (FLQgdmtLRHh.VIFHDzD9YTP(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId) ? 1 : 0);
																										goto IL_2e3a;
																									case 306:
																										zW8gdIR25pu[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, num5);
																										goto case 58;
																									case 305:
																										stringBuilder2 = stringBuilder;
																										goto case 279;
																									case 222:
																										val = num.GetValueOrDefault();
																										goto case 252;
																									case 160:
																										num17 = (NuagdXH9FuI.Contains(item) ? 1 : 0);
																										goto IL_2fcb;
																									case 241:
																										rwwgd2Oh4qP = fd4gdQGNnEf;
																										goto IL_2d40;
																									case 64:
																										broadcastContinuationKind = ImplicitContinuationCatalog.DSBHDB3wfpK(CS_0024_003C_003E8__locals178.yCYE0u9eSF1);
																										goto case 182;
																									case 183:
																									case 215:
																									case 342:
																										if (ShowExtras && flag8)
																										{
																											goto case 265;
																										}
																										goto case 357;
																									case 21:
																									case 259:
																										if (ShowExtras)
																										{
																											goto case 109;
																										}
																										goto case 32;
																									case 69:
																										flag11 = value8.Item2 > 0;
																										goto case 239;
																									case 249:
																										if (ShowExtras)
																										{
																											num = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitPhase;
																											goto case 180;
																										}
																										goto case 21;
																									case 20:
																										if (!flag18)
																										{
																											goto case 244;
																										}
																										goto case 280;
																									case 194:
																										flag10 = broadcastContinuationKind == BroadcastContinuationKind.ConditionalSettlement;
																										goto case 152;
																									case 165:
																										if (!flag7)
																										{
																											goto case 5;
																										}
																										goto case 17;
																									case 212:
																										flag17 = false;
																										goto case 140;
																									case 107:
																										if (XZXgdWLR6WX.TryGetValue(key, out value10))
																										{
																											goto case 263;
																										}
																										goto IL_2c27;
																									case 105:
																										if (ShowHits)
																										{
																											goto case 47;
																										}
																										num20 = 1;
																										goto IL_2ba9;
																									case 124:
																										item2 = new SettlementSource(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId);
																										goto case 59;
																									case 206:
																										flag17 = true;
																										zW8gdIR25pu[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, num5);
																										goto case 58;
																									default:
																										num5 = value5.Item2 + ((CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round > value5.Item1) ? 1 : 0);
																										zW8gdIR25pu[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, num5);
																										goto case 58;
																									case 218:
																										flag8 = WQQgdUr063h.Contains((key.Item1, key.Item2, key.Item3, value3.Item1));
																										goto case 312;
																									case 7:
																										if (num4 == 3668)
																										{
																											goto case 284;
																										}
																										goto case 204;
																									case 283:
																										stringBuilder.Append(value2).Append(value4).Append("发动\"")
																											.Append(text)
																											.Append("\"");
																										goto case 90;
																									case 243:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ContinuationKind == BroadcastContinuationKind.Unspecified && ImplicitContinuationCatalog.Windows(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId).Length == 0)
																										{
																											num5 = Math.Max(0, num5 - 1);
																										}
																										goto case 18;
																									case 330:
																										num6 = num.GetValueOrDefault();
																										goto case 231;
																									case 227:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsMiss)
																										{
																											goto case 150;
																										}
																										goto case 261;
																									case 123:
																										flag = false;
																										goto case 91;
																									case 279:
																									{
																										StringBuilder stringBuilder3 = stringBuilder2;
																										StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(5, 1, stringBuilder2);
																										handler.AppendLiteral("（第");
																										handler.AppendFormatted(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitPhase);
																										handler.AppendLiteral("回合）");
																										stringBuilder3.Append(ref handler);
																										P_2 = new TextRange(num7, stringBuilder.Length - num7);
																										goto case 17;
																									}
																									case 313:
																										flag = true;
																										goto case 235;
																									case 251:
																										if (flag12)
																										{
																											flag6 = !ShowHits || !NT3gdvGWXNK.Add((CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, item2));
																										}
																										goto case 120;
																									case 109:
																										if (guardState != null)
																										{
																											goto case 61;
																										}
																										goto case 32;
																									case 125:
																										if (ShowExtras)
																										{
																											goto case 165;
																										}
																										goto case 17;
																									case 230:
																										if (num3 != 0)
																										{
																											goto IL_2fec;
																										}
																										if (!CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitPhase.HasValue)
																										{
																											goto case 339;
																										}
																										goto case 326;
																									case 189:
																										num25 = ((value10.Item2 == num3) ? 1 : 0);
																										goto IL_2c19;
																									case 138:
																										if (!flag19)
																										{
																											goto case 42;
																										}
																										goto case 295;
																									case 99:
																										num7 = stringBuilder.Length;
																										goto case 305;
																									case 193:
																										if (flag15)
																										{
																											goto case 320;
																										}
																										goto IL_2ff6;
																									case 182:
																										if (guardState != null)
																										{
																											goto case 16;
																										}
																										goto case 175;
																									case 263:
																										if (value10.Item1 == CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
																										{
																											goto case 189;
																										}
																										goto IL_2c27;
																									case 155:
																										if (!flag18)
																										{
																											goto case 249;
																										}
																										goto case 60;
																									case 140:
																										zW8gdIR25pu[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, 1);
																										goto case 58;
																									case 274:
																										zW8gdIR25pu[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, 1);
																										goto case 58;
																									case 350:
																										if (!flag17)
																										{
																											bufferedReportScope = lGggY6wYoNj;
																											goto case 167;
																										}
																										return;
																									case 90:
																									case 197:
																										stringBuilder.Append(value11);
																										goto case 125;
																									case 31:
																										WQQgdUr063h.Add((CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round));
																										goto case 261;
																									case 261:
																										if (num3 <= 0)
																										{
																											goto case 226;
																										}
																										num15 = num3;
																										goto IL_2f15;
																									case 81:
																										P_2 = default(TextRange);
																										flag6 = false;
																										goto case 203;
																									case 152:
																										if (flag17)
																										{
																											goto case 230;
																										}
																										goto case 326;
																									case 41:
																										if (num4 != 1636 && num4 != 1771 && num4 != 2038)
																										{
																											flag = false;
																											goto case 235;
																										}
																										goto case 313;
																									case 67:
																										num18 = num5;
																										goto IL_2cbd;
																									case 71:
																										if (num5 <= 0)
																										{
																											goto case 58;
																										}
																										goto case 351;
																									case 149:
																										NuagdXH9FuI.Add(item);
																										return;
																									case 73:
																										if (broadcastContinuationKind == BroadcastContinuationKind.ImplicitSettlement && guardState == null)
																										{
																											num = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitPhase;
																											if (!num.HasValue)
																											{
																												goto case 243;
																											}
																										}
																										goto case 18;
																									case 252:
																										defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
																										goto case 262;
																									case 276:
																										if (!zW8gdIR25pu.TryGetValue(key, out value5) || CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round < value5.Item1)
																										{
																											goto case 119;
																										}
																										goto case 298;
																									case 229:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ContinuationPhaseUnknown)
																										{
																											goto case 355;
																										}
																										flag2 = false;
																										goto case 194;
																									case 93:
																										if (num5 > 1)
																										{
																											goto case 126;
																										}
																										goto case 266;
																									case 214:
																										y0IgdCP6pqE = Y0IgdCP6pqE;
																										goto IL_2f29;
																									case 196:
																										stringBuilder = new StringBuilder();
																										goto case 286;
																									case 351:
																										zW8gdIR25pu[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, num5);
																										goto case 58;
																									case 322:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round == value7.Item1 + 1 && value7.Item2 < 3)
																										{
																											goto case 147;
																										}
																										goto case 134;
																									case 61:
																										num5 = ImplicitContinuationCatalog.OTFHDqtTUMT(guardState);
																										goto case 306;
																									case 17:
																									case 354:
																										if (!CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsMiss)
																										{
																											goto case 314;
																										}
																										stringBuilder.Append(ShowExtras ? "[被闪避]" : "被闪避!");
																										goto IL_2c61;
																									case 294:
																										orderSlot2 = null;
																										goto case 96;
																									case 141:
																										num4 = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId;
																										if (num4 == 2528)
																										{
																											goto case 248;
																										}
																										goto case 34;
																									case 295:
																										flag = flag11 || !ShowHits;
																										goto case 95;
																									case 134:
																										if (flag17)
																										{
																											goto case 132;
																										}
																										goto case 274;
																									case 128:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId != 3491)
																										{
																											goto case 44;
																										}
																										goto case 1;
																									case 126:
																										num22 = ((broadcastContinuationKind == BroadcastContinuationKind.ContinuousSkill) ? 1 : 0);
																										goto IL_2e10;
																									case 188:
																										if (ShowExtras)
																										{
																											goto case 227;
																										}
																										goto case 261;
																									case 80:
																									case 352:
																										flag6 = flag6 || flag13;
																										goto case 90;
																									case 37:
																										if (flag9)
																										{
																											goto case 304;
																										}
																										goto IL_2e34;
																									case 52:
																										if (!flag17)
																										{
																											zW8gdIR25pu[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, 1);
																											goto case 58;
																										}
																										goto case 276;
																									case 114:
																										if (value3.Item2 < num3)
																										{
																											goto IL_2eec;
																										}
																										goto case 290;
																									case 269:
																										obj4 = A6FgDtvgZ9i();
																										goto IL_2d31;
																									case 314:
																										if (!CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsShaut)
																										{
																											goto IL_2c61;
																										}
																										goto case 33;
																									case 151:
																										if (!flag17 && ImplicitContinuationCatalog.LZqHD2L9Lr4(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId))
																										{
																											goto case 80;
																										}
																										if (!(flag10 && flag17))
																										{
																											goto case 214;
																										}
																										y0IgdCP6pqE = fW2gdRDhyB3;
																										goto IL_2f29;
																									case 102:
																										num28 = ((num5 > 0) ? 1 : 0);
																										goto IL_2f3e;
																									case 25:
																										if (flag14)
																										{
																											goto case 218;
																										}
																										flag8 = false;
																										goto case 312;
																									case 8:
																										if (flag7)
																										{
																											goto IL_2c7d;
																										}
																										XZXgdWLR6WX[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, 0, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsMiss);
																										goto case 117;
																									case 312:
																										if (ShowExtras && flag15 && flag17)
																										{
																											goto case 131;
																										}
																										goto IL_2e79;
																									case 328:
																										if (XZXgdWLR6WX.TryGetValue(key, out value8))
																										{
																											goto case 57;
																										}
																										goto IL_2f65;
																									case 1:
																										if (flag15)
																										{
																											goto case 58;
																										}
																										if (flag17 && zW8gdIR25pu.TryGetValue(key, out value6))
																										{
																											goto case 337;
																										}
																										goto IL_2b80;
																									case 133:
																										value12 = num.GetValueOrDefault();
																										if (!Y0IgdCP6pqE.Add((CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId)))
																										{
																											return;
																										}
																										goto case 159;
																									case 3:
																									case 56:
																									case 66:
																									case 86:
																									case 94:
																									case 187:
																									case 211:
																									case 296:
																										return;
																									case 290:
																										num3 = value3.Item2 + 1;
																										goto IL_2eec;
																									case 59:
																										if (!flag9)
																										{
																											goto IL_2de1;
																										}
																										goto case 213;
																									case 205:
																										NuagdXH9FuI.Add(item);
																										goto case 80;
																									case 336:
																										XZXgdWLR6WX[key] = (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, num2, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsMiss);
																										goto case 117;
																									case 32:
																									case 166:
																										if (!ShowExtras)
																										{
																											goto case 44;
																										}
																										goto case 128;
																									case 100:
																										defaultInterpolatedStringHandler.AppendLiteral("0x");
																										goto case 13;
																									case 289:
																										if (ShowHits)
																										{
																											goto case 82;
																										}
																										goto case 80;
																									case 210:
																										if (!flag9)
																										{
																											goto case 67;
																										}
																										num18 = FLQgdmtLRHh.TUEHJyPuMD3(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId, num5);
																										goto IL_2cbd;
																									case 60:
																										num5 = 0;
																										goto case 58;
																									case 131:
																										if (num5 == 0)
																										{
																											goto case 216;
																										}
																										goto IL_2e79;
																									case 175:
																										num16 = 0;
																										goto IL_2bcd;
																									case 28:
																										obj2 = null;
																										goto IL_2c2d;
																									case 55:
																										obj2 = defaultInterpolatedStringHandler.ToStringAndClear();
																										goto IL_2c52;
																									case 159:
																									{
																										string p_4 = $"{(flag3 ? "我方" : "对方")}技能“{text}”使{(flag3 ? "对方" : "我方")}损失{value12}点精力" + (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsShaut ? "[暴击]" : "");
																										orderSlot2 = new OrderSlot(flag3, 2, P_2: false, P_3: true, new SettlementSource(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId), spiritState?.QCogiQBbtDU(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId) ?? (-1));
																										x5ugJlovymJ(p_4, P_1: true, BattleReportSections.None, default(TextRange), default(TextRange), P_5: false, -1, orderSlot2);
																										return;
																									}
																									case 220:
																										obj3 = defaultInterpolatedStringHandler.ToStringAndClear();
																										goto IL_2d22;
																									case 266:
																									case 353:
																										num22 = 0;
																										goto IL_2e10;
																									case 357:
																										num27 = 0;
																										goto IL_2ede;
																									case 326:
																										num28 = 0;
																										goto IL_2f3e;
																									case 271:
																										y0IgdCP6pqE2 = fW2gdRDhyB3;
																										goto IL_2f8d;
																									case 137:
																										num17 = 1;
																										goto IL_2fcb;
																									case 280:
																										stringBuilder.Append(flag3 ? "我方" : "对方").Append("带出技能“").Append(text)
																											.Append('”');
																										goto case 51;
																									case 23:
																									case 136:
																										stringBuilder.Append(flag3 ? "我方" : "对方").Append(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex).Append("宠“")
																											.Append(kGSgJnJH2ak(p_, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, cat))
																											.Append('”');
																										goto case 74;
																									case 33:
																										stringBuilder.Append(ShowExtras ? "[暴击]" : "且暴击!");
																										goto IL_2c61;
																									case 117:
																									{
																										string p_5 = stringBuilder.ToString();
																										BattleReportSections p_6 = ((num3 > 0) ? BattleReportSections.Implicit : (flag17 ? InggJ8DgbZj(broadcastContinuationKind) : BattleReportSections.None));
																										TextRange p_7 = P_2;
																										SettlementSource? p_8 = (flag9 ? new SettlementSource?(new SettlementSource(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId)) : ((SettlementSource?)null));
																										num8 = (flag17 ? Nd2gJVHtlio(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId) : (-1));
																										OrderSlot? orderSlot4;
																										if (orderSlot.HasValue)
																										{
																											OrderSlot valueOrDefault = orderSlot.GetValueOrDefault();
																											OrderSlot value16 = valueOrDefault;
																											value16.P9TEyogCst0(new SettlementSource(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex, CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId));
																											value16.oiFEyxdaKOp(spiritState?.QCogiQBbtDU(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId) ?? (-1));
																											value16.IcAEy5mnGiL(flag17 && broadcastContinuationKind == BroadcastContinuationKind.ConditionalSettlement);
																											orderSlot4 = value16;
																										}
																										else
																										{
																											orderSlot4 = null;
																										}
																										orderSlot2 = orderSlot4;
																										x5ugJlovymJ(p_5, P_1: true, p_6, p_7, default(TextRange), P_5: false, num8, orderSlot2, p_8);
																										goto case 350;
																									}
																									case 1345:
																										continue;
																									case 319:
																										goto IL_300d;
																									case 104:
																										goto IL_3023;
																									case 347:
																										goto IL_3043;
																									case 63:
																										goto IL_3090;
																									case 169:
																										goto IL_30a8;
																									case 70:
																										goto IL_30e4;
																									case 144:
																										goto IL_30ed;
																									case 127:
																										goto IL_311c;
																									case 223:
																										goto IL_314a;
																									case 186:
																										goto IL_31b8;
																									case 198:
																										goto IL_31dc;
																									case 173:
																										goto IL_320d;
																									case 164:
																										goto IL_325f;
																									case 156:
																										goto IL_3293;
																									case 163:
																										goto IL_32b7;
																									case 202:
																										goto IL_32f0;
																									case 62:
																										goto IL_331d;
																									case 14:
																										goto IL_3339;
																									case 9:
																										goto IL_3357;
																									case 268:
																										goto IL_33b5;
																									case 11:
																										goto IL_33d9;
																									case 238:
																										goto IL_340d;
																									case 254:
																										goto IL_342c;
																									case 101:
																										goto IL_3462;
																									case 195:
																										goto IL_348a;
																									case 288:
																										goto IL_34a9;
																									case 301:
																										goto IL_34b8;
																									case 22:
																										goto IL_34e6;
																									case 275:
																										goto IL_351c;
																									case 324:
																										goto IL_3555;
																									case 129:
																										goto IL_3590;
																									case 285:
																										goto IL_35b9;
																									case 246:
																										goto IL_35e9;
																									case 177:
																										goto IL_361c;
																									case 281:
																										goto IL_3643;
																									case 111:
																										goto IL_3652;
																									case 232:
																										goto IL_365d;
																									case 270:
																										goto IL_366b;
																									case 247:
																										goto IL_3687;
																									case 217:
																										goto IL_36d6;
																									case 200:
																										goto IL_3730;
																									case 19:
																										goto IL_3763;
																									case 48:
																										goto IL_3789;
																									case 153:
																										goto IL_37c1;
																									case 327:
																										goto IL_382e;
																									case 24:
																										goto IL_388b;
																									case 299:
																										goto IL_3897;
																									case 108:
																										goto IL_38b8;
																									case 240:
																									case 311:
																										goto IL_38e6_2;
																									case 228:
																										goto IL_38f7;
																									case 300:
																										goto IL_3933;
																									case 68:
																										goto IL_393d;
																									case 258:
																										goto IL_3981;
																									case 142:
																										goto IL_39a0;
																									case 273:
																										goto IL_39db;
																									case 264:
																										goto IL_3a3a;
																									case 40:
																										goto IL_3a46;
																									case 43:
																									case 237:
																										goto IL_3a4c;
																									case 162:
																										goto IL_3a7f;
																									case 317:
																										goto IL_3ab8;
																									case 341:
																										goto IL_3afa;
																									case 39:
																										goto end_IL_012d;
																										IL_2b80:
																										if (zW8gdIR25pu.TryGetValue(key, out value9))
																										{
																											goto case 310;
																										}
																										goto case 212;
																										IL_2f65:
																										flag11 = false;
																										goto case 239;
																										IL_2f15:
																										num2 = num15;
																										goto case 85;
																										IL_2f29:
																										y0IgdCP6pqE.Add(item);
																										goto case 80;
																										IL_2bcd:
																										flag19 = (byte)num16 != 0;
																										if (flag19)
																										{
																											flag = (uint)(broadcastContinuationKind - 3) <= 1u;
																											goto case 6;
																										}
																										goto IL_2bfa;
																										IL_2f6e:
																										if (!flag)
																										{
																											goto case 282;
																										}
																										goto case 137;
																										IL_2bfa:
																										if (!flag19)
																										{
																											goto case 250;
																										}
																										goto case 255;
																										IL_2f8d:
																										if (!y0IgdCP6pqE2.Contains(item))
																										{
																											if (!flag2)
																											{
																												num17 = 0;
																												goto IL_2fcb;
																											}
																											goto case 160;
																										}
																										goto case 137;
																										IL_2fcb:
																										flag19 = (byte)num17 != 0;
																										goto case 42;
																										IL_2c2d:
																										if (obj2 == null)
																										{
																											defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
																											goto case 100;
																										}
																										goto IL_2c52;
																										IL_2c52:
																										text = (string)obj2;
																										goto case 65;
																										IL_2cc7:
																										if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId == 3696)
																										{
																											num = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.WanxiangUses;
																											if (num.HasValue)
																											{
																												goto case 222;
																											}
																										}
																										goto case 344;
																										IL_2d22:
																										value11 = (string)obj3;
																										goto case 340;
																										IL_2d31:
																										value4 = (string)obj4;
																										goto case 118;
																										IL_2cbd:
																										p_2 = num18;
																										goto case 35;
																										IL_2d7d:
																										flag7 = (byte)num19 != 0;
																										goto case 331;
																										IL_2c7d:
																										if (ShowExtras && CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId != 3746)
																										{
																											goto case 207;
																										}
																										goto case 117;
																										IL_2d8b:
																										flag9 = (byte)num21 != 0;
																										if (!(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId == 3837 && flag17) || flag9)
																										{
																											goto case 124;
																										}
																										return;
																										IL_2de1:
																										if (flag17 && !flag9)
																										{
																											goto case 93;
																										}
																										goto case 266;
																										IL_2ba9:
																										flag19 = (byte)num20 != 0;
																										if (flag19)
																										{
																											goto case 29;
																										}
																										goto case 292;
																										IL_2e10:
																										flag12 = (byte)num22 != 0;
																										if (flag12)
																										{
																											goto case 348;
																										}
																										goto case 37;
																										IL_2c61:
																										if (flag6)
																										{
																											goto case 350;
																										}
																										goto case 188;
																										IL_2e34:
																										num23 = 0;
																										goto IL_2e3a;
																										IL_2e3a:
																										flag13 = (byte)num23 != 0;
																										if (XZXgdWLR6WX.TryGetValue(key, out value3))
																										{
																											goto case 272;
																										}
																										num24 = 0;
																										goto IL_2e6b;
																										IL_2e6b:
																										flag14 = (byte)num24 != 0;
																										goto case 25;
																										IL_2c27:
																										num25 = 0;
																										goto IL_2c19;
																										IL_2c19:
																										flag19 = (byte)num25 != 0;
																										goto case 29;
																										IL_2e79:
																										num26 = 0;
																										goto IL_2e7f;
																										IL_2e7f:
																										if ((num26 & (flag14 ? 1 : 0)) != 0 && value3.Item1 + 1 == CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
																										{
																											if (broadcastContinuationKind == BroadcastContinuationKind.ImplicitSettlement)
																											{
																												goto case 176;
																											}
																											goto case 116;
																										}
																										goto case 183;
																										IL_2d40:
																										hashSet = rwwgd2Oh4qP;
																										if (ShowHits)
																										{
																											if (flag4)
																											{
																												goto case 277;
																											}
																											goto IL_2dce;
																										}
																										goto IL_2e07;
																										IL_2ede:
																										flag19 = (byte)num27 != 0;
																										goto case 201;
																										IL_2e07:
																										flag6 = true;
																										goto case 88;
																										IL_2dce:
																										flag6 = !hashSet.Add(item);
																										goto case 88;
																										IL_2eec:
																										if (flag17 && num3 <= 0)
																										{
																											goto case 278;
																										}
																										goto case 196;
																										IL_2f1f:
																										orderSlot = orderSlot3;
																										goto case 81;
																										IL_2f3e:
																										flag19 = (byte)num28 != 0;
																										if (!flag19)
																										{
																											goto case 121;
																										}
																										goto case 141;
																									}
																									break;
																								}
																								break;
																								IL_2fec:
																								num13 = 326;
																								continue;
																								IL_2ff6:
																								num13 = 49;
																							}
																							break;
																							IL_300d:
																							num4 = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId;
																							goto IL_3023;
																							IL_3023:
																							if (num4 == 2798)
																							{
																								goto IL_06fd;
																							}
																							goto IL_3043;
																							IL_3043:
																							if (num4 != 3631)
																							{
																								if (num4 != 3849)
																								{
																									flag = false;
																									goto IL_3090;
																								}
																								num13 = 287;
																								goto IL_2ffc;
																							}
																							goto IL_06fd;
																							IL_3090:
																							flag19 = flag;
																							goto IL_069b;
																						}
																						break;
																						IL_0666:
																						if (!num.HasValue)
																						{
																							goto IL_0686;
																						}
																						goto IL_30a8;
																						IL_30a8:
																						if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitContinuation)
																						{
																							goto IL_0686;
																						}
																						goto IL_0646;
																						IL_0646:
																						bXrgdsWqKdS.Add(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin);
																						goto IL_0686;
																					}
																					break;
																					IL_05f4:
																					if ((object)CS_0024_003C_003E8__locals178.yCYE0u9eSF1 != null)
																					{
																						goto IL_30ed;
																					}
																					goto IL_0612;
																					IL_30ed:
																					if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId == 614)
																					{
																						goto IL_311c;
																					}
																					goto IL_0612;
																					IL_311c:
																					if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsMiss)
																					{
																						goto IL_314a;
																					}
																					goto IL_0612;
																					IL_314a:
																					if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitContinuation)
																					{
																						flag18 = !CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ContinuationPhaseUnknown;
																						goto IL_061f;
																					}
																					goto IL_0612;
																					IL_0612:
																					flag18 = false;
																					goto IL_061f;
																				}
																				break;
																				IL_05ca:
																				int num29;
																				num12 = num29;
																				goto IL_05d4;
																				IL_0569:
																				num = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitPhase;
																				goto IL_057e;
																				IL_057e:
																				bool num30;
																				if (num.HasValue)
																				{
																					num30 = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.ImplicitContinuation;
																				}
																				else
																				{
																					if (flag15 || flag16)
																					{
																						goto IL_05c9;
																					}
																					num30 = !bXrgdsWqKdS.Add(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin);
																				}
																				if (num30)
																				{
																					goto IL_05c9;
																				}
																				num29 = 0;
																				goto IL_05ca;
																				IL_05c9:
																				num29 = 1;
																				goto IL_05ca;
																			}
																			break;
																		}
																		break;
																		IL_31b8:
																		if (num.HasValue)
																		{
																			goto IL_050e;
																		}
																		goto IL_320d;
																		IL_320d:
																		if (ImplicitContinuationCatalog.jPcHDlID8rx(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId))
																		{
																			goto IL_050e;
																		}
																		goto IL_04b5;
																		IL_04b5:
																		if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.HasAffects || CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsMiss)
																		{
																			goto IL_050e;
																		}
																		goto IL_31dc;
																	}
																	break;
																}
																break;
																IL_331d:
																if (spiritState == null)
																{
																	goto IL_0462;
																}
																goto IL_3339;
																IL_3339:
																if (spiritState.Died)
																{
																	goto IL_0462;
																}
																goto IL_3357;
																IL_3357:
																if (spiritState.Index != ((CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin == P_1.MyUin) ? P_1.MyActiveIndex : P_1.RivalActiveIndex) || CS_0024_003C_003E8__locals178.yCYE0u9eSF1.HasAffects)
																{
																	goto IL_0462;
																}
																goto IL_3462;
																IL_342c:
																if (value13.LastSettledRound + 1 != CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
																{
																	goto IL_0462;
																}
																goto IL_34a9;
																IL_34a9:
																guardState = value13.BSlgiDKS3Jh();
																goto IL_3555;
																IL_33d9:
																if (value13.StartedAtRound >= CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
																{
																	goto IL_0462;
																}
																goto IL_342c;
																IL_3555:
																num8 = guardState.ElapsedTurns++;
																goto IL_340d;
																IL_3462:
																if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsMiss)
																{
																	goto IL_0462;
																}
																goto IL_348a;
																IL_348a:
																if (!flag15)
																{
																	goto IL_34b8;
																}
																goto IL_351c;
																IL_34b8:
																if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillType != 1)
																{
																	goto IL_0462;
																}
																goto IL_34e6;
																IL_34e6:
																if (!bXrgdsWqKdS.Contains(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin))
																{
																	goto IL_0462;
																}
																goto IL_351c;
																IL_351c:
																if (GS4gdpq2G3q != CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
																{
																	goto IL_0462;
																}
																goto IL_3590;
																IL_3590:
																if (!bKxgdkQNcqO.TryGetValue(key, out value13))
																{
																	goto IL_0462;
																}
																goto IL_35b9;
																IL_35b9:
																if (value13 == null)
																{
																	goto IL_0462;
																}
																goto IL_3293;
																IL_3293:
																if (value13.Turns != 1)
																{
																	goto IL_0462;
																}
																goto IL_32f0;
																IL_32f0:
																if (value13.Permanent || value13.CountdownUnknown)
																{
																	goto IL_0462;
																}
																goto IL_33b5;
															}
															break;
															IL_35e9:
															if (bXrgdsWqKdS.Contains(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin))
															{
																goto IL_0443;
															}
															goto IL_361c;
															IL_361c:
															if (guardState == null)
															{
																goto IL_3652;
															}
															uint? num31 = guardState.StartedAtRound;
															goto IL_3664;
															IL_3652:
															num9 = null;
															goto IL_365d;
															IL_365d:
															num31 = num9;
															goto IL_3664;
															IL_36d6:
															guardState.ElapsedTurns += (int)(ControlGuard.PausesWhenInterrupted(CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId) ? 1 : (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round - value14.LastSettledRound));
															goto IL_0443;
															IL_3664:
															num10 = num31;
															goto IL_366b;
															IL_366b:
															num4 = CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round;
															goto IL_3687;
															IL_3687:
															if (num10 != num4)
															{
																goto IL_0443;
															}
															goto IL_3730;
															IL_3730:
															if (GS4gdpq2G3q != CS_0024_003C_003E8__locals178.yCYE0u9eSF1.Round)
															{
																goto IL_0443;
															}
															goto IL_3763;
															IL_3763:
															if (!bKxgdkQNcqO.TryGetValue(key, out value14))
															{
																goto IL_0443;
															}
															goto IL_3789;
															IL_3789:
															if (value14.ElapsedTurns <= 0)
															{
																goto IL_0443;
															}
															goto IL_3643;
															IL_3643:
															guardState = value14.BSlgiDKS3Jh();
															goto IL_36d6;
														}
														break;
													}
													break;
												}
												break;
											}
											break;
											IL_382e:
											if (tuple.Item1 != CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterUin || tuple.Item2.Index != CS_0024_003C_003E8__locals178.yCYE0u9eSF1.CasterIndex)
											{
												bufferedReportScope2.R5TEgahbwG9();
											}
											goto IL_0315;
											IL_388b:
											tuple2 = bufferedReportScope2.IdXEgVqEL09;
											goto IL_3897;
											IL_3897:
											if (!tuple2.HasValue)
											{
												goto IL_0315;
											}
											goto IL_38b8;
											IL_38b8:
											tuple = tuple2.GetValueOrDefault();
											goto IL_382e;
										}
										break;
									}
									break;
								}
								break;
								IL_3933:
								p_3 = array[num8];
								goto IL_3981;
							}
							break;
							IL_3a7f:
							if (ImplicitContinuationCatalog.JGaHDTjZE9m(CS_0024_003C_003E8__locals178.yCYE0u9eSF1))
							{
								return;
							}
							goto IL_0256;
						}
						break;
						IL_3ab8:
						if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillType != 5)
						{
							goto IL_0241;
						}
						goto IL_0201;
					}
					break;
					IL_0153:
					if ((object)CS_0024_003C_003E8__locals178.yCYE0u9eSF1 != null)
					{
						goto IL_016e;
					}
					goto IL_01d6;
					IL_016e:
					if (CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillId == 2996 && CS_0024_003C_003E8__locals178.yCYE0u9eSF1.SkillType == 5)
					{
						goto IL_3afa;
					}
					goto IL_01d6;
					IL_01ac:
					if (!CS_0024_003C_003E8__locals178.yCYE0u9eSF1.HasAffects)
					{
						return;
					}
					goto IL_01d6;
					IL_3afa:
					if (!CS_0024_003C_003E8__locals178.yCYE0u9eSF1.dZbgY4D4b3m())
					{
						if (!CS_0024_003C_003E8__locals178.yCYE0u9eSF1.IsMiss)
						{
							goto IL_01d6;
						}
						goto IL_01ac;
					}
					return;
				}
				continue;
				end_IL_012d:
				break;
			}
		}
	}

	[IteratorStateMachine(typeof(StatusHighlightsIterator))]
	internal static IEnumerable<(int, int)> FbUgJrpwCiX(string P_0)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new StatusHighlightsIterator(-2)
		{
			_003C_003E3__line = P_0
		};
	}

	internal void dJEgJ5BKD3w(SpiritSwitchedEvent P_0, BattleState P_1, CombatCatalog? cat, bool P_3 = false, IReadOnlyList<BuffInfo>? carriedBuffs = null)
	{
		CallbackScope148_0 CS_0024_003C_003E8__locals16 = new CallbackScope148_0();
		CS_0024_003C_003E8__locals16.a9sE0GYyiBC = P_0.Spirit;
		FLQgdmtLRHh.u93HJEkiZJD(CS_0024_003C_003E8__locals16.a9sE0GYyiBC, P_1);
		VEcgJ6mN8PS(ShowExtras ? (P_0.Round + 1) : P_0.Round);
		mKggd1tSBKD = null;
		bool flag = CS_0024_003C_003E8__locals16.a9sE0GYyiBC.Id == P_1.MyUin;
		if (CS_0024_003C_003E8__locals16.a9sE0GYyiBC.OldIndex != CS_0024_003C_003E8__locals16.a9sE0GYyiBC.NewIndex && (flag || CS_0024_003C_003E8__locals16.a9sE0GYyiBC.Id == P_1.RivalUin))
		{
			hvSgDhFjh1g(flag, CS_0024_003C_003E8__locals16.a9sE0GYyiBC.OldIndex);
		}
		List<SpiritState> list = (flag ? P_1.MySpirits : P_1.RivalSpirits);
		string value = kGSgJnJH2ak(list, CS_0024_003C_003E8__locals16.a9sE0GYyiBC.OldIndex, cat);
		string value2 = kGSgJnJH2ak(list, CS_0024_003C_003E8__locals16.a9sE0GYyiBC.NewIndex, cat);
		if (ShowExtras)
		{
			if (CS_0024_003C_003E8__locals16.a9sE0GYyiBC.OldIndex != CS_0024_003C_003E8__locals16.a9sE0GYyiBC.NewIndex)
			{
				YI6gJgJIroi(CS_0024_003C_003E8__locals16.a9sE0GYyiBC.Id);
			}
			if (!P_3)
			{
				TextRange P_4;
				string p_ = rZHgJugZ9rf(list, flag, CS_0024_003C_003E8__locals16.a9sE0GYyiBC.OldIndex, CS_0024_003C_003E8__locals16.a9sE0GYyiBC.NewIndex, cat, carriedBuffs ?? CS_0024_003C_003E8__locals16.a9sE0GYyiBC.BuffVars, list.FirstOrDefault((SpiritState s) => s.Index == CS_0024_003C_003E8__locals16.a9sE0GYyiBC.OldIndex)?.Died ?? false, out P_4);
				TextRange p_2 = P_4;
				x5ugJlovymJ(p_, P_1: true, BattleReportSections.None, default(TextRange), p_2);
			}
		}
		else
		{
			x5ugJlovymJ($"{(flag ? "我方" : "对方")}\"{value}\"切换为\"{value2}\"宠");
		}
	}

	public void RenderRoundTail(BattleState state, CombatCatalog? cat = null, bool immediateConfirmed = false)
	{
		GuardReadout guardReadout = NVogJe6O5R1(state);
		kXOgJiNei1A(state.Round, guardReadout);
		if (!ShowExtras)
		{
			if (RqugJ7odATe(state.Round, guardReadout, P_2: false) || (IfggYHM1tJr == state.Round && xC8gY01Katv == guardReadout.OsVEgYksaVV()))
			{
				return;
			}
			if (guardReadout.kOPEgJGwiZt())
			{
				if (ShowGuard && state.Round != XMAgYu02xF8)
				{
					XMAgYu02xF8 = state.Round;
					VEcgJ6mN8PS(state.Round);
					x5ugJlovymJ("[防控] 我方 " + guardReadout.J4tEgrAhEBx() + "  ｜  对方 " + guardReadout.P6TEg83fPjw(), P_1: true, BattleReportSections.Guard);
					muUgJFjvaRg(state.Round, guardReadout);
				}
			}
			else
			{
				Guard(state.Round, Vq4gJ4uxEbs(state, P_1: true), Vq4gJ4uxEbs(state, P_1: false));
			}
			return;
		}
		XiZgJKTcKjA(state, cat);
		uint? hcFgdfbbIKF = HcFgdfbbIKF;
		if (hcFgdfbbIKF.HasValue)
		{
			uint valueOrDefault = hcFgdfbbIKF.GetValueOrDefault();
			if (state.Round > valueOrDefault)
			{
				sxEgJLqgLAt();
			}
		}
		if (state.Round == 0)
		{
			return;
		}
		hcFgdfbbIKF = tedgdzIBZmp;
		if (hcFgdfbbIKF.HasValue)
		{
			uint valueOrDefault2 = hcFgdfbbIKF.GetValueOrDefault();
			if (state.Round <= valueOrDefault2)
			{
				if (state.Round != valueOrDefault2)
				{
					return;
				}
				bool flag = false;
				if (ShowGuard)
				{
					GuardLine[] array = p9cgJYU4MYx(state, cat).ToArray();
					GuardLine[] array2 = array;
					foreach (GuardLine p_ in array2)
					{
						if (O4HgJJ9l6pg(p_))
						{
							VEcgJ6mN8PS(state.Round);
							gS3gJDc2ZGG(p_);
							flag = true;
						}
					}
				}
				if (!flag || IfggYHM1tJr == state.Round)
				{
					RqugJ7odATe(state.Round, guardReadout, P_2: true);
				}
				else
				{
					muUgJFjvaRg(state.Round, guardReadout);
				}
				return;
			}
		}
		HcFgdfbbIKF = state.Round;
		EFQgYyCWev3 = guardReadout;
		eL0gYbU3TDi.Clear();
		if (ShowGuard)
		{
			eL0gYbU3TDi.AddRange(p9cgJYU4MYx(state, cat));
		}
		if (immediateConfirmed)
		{
			sxEgJLqgLAt();
		}
	}

	internal bool sxEgJLqgLAt()
	{
		uint? hcFgdfbbIKF = HcFgdfbbIKF;
		if (hcFgdfbbIKF.HasValue)
		{
			uint valueOrDefault = hcFgdfbbIKF.GetValueOrDefault();
			HcFgdfbbIKF = null;
			GuardLine[] array = eL0gYbU3TDi.ToArray();
			GuardReadout? eFQgYyCWev = EFQgYyCWev3;
			eL0gYbU3TDi.Clear();
			EFQgYyCWev3 = null;
			hcFgdfbbIKF = tedgdzIBZmp;
			if (hcFgdfbbIKF.HasValue)
			{
				uint valueOrDefault2 = hcFgdfbbIKF.GetValueOrDefault();
				if (valueOrDefault <= valueOrDefault2)
				{
					return false;
				}
			}
			tedgdzIBZmp = valueOrDefault;
			if (ShowExtras && ShowGuard)
			{
				if (eFQgYyCWev.HasValue)
				{
					GuardReadout valueOrDefault3 = eFQgYyCWev.GetValueOrDefault();
					if (IfggYHM1tJr == valueOrDefault && xC8gY01Katv == valueOrDefault3.OsVEgYksaVV())
					{
						return false;
					}
					if (IfggYHM1tJr == valueOrDefault && RqugJ7odATe(valueOrDefault, valueOrDefault3, P_2: true))
					{
						return true;
					}
					muUgJFjvaRg(valueOrDefault, valueOrDefault3);
				}
				if (array.Length == 0)
				{
					return false;
				}
				VEcgJ6mN8PS(valueOrDefault);
				bool result = false;
				GuardLine[] array2 = array;
				foreach (GuardLine p_ in array2)
				{
					if (O4HgJJ9l6pg(p_))
					{
						gS3gJDc2ZGG(p_);
						result = true;
					}
				}
				return result;
			}
			return false;
		}
		return false;
	}

	public void RenderDecisionGuard(BattleState state, CombatCatalog? cat = null)
	{
		uint num = state.Round + 1;
		if (!ShowExtras || !ShowGuard || mKggd1tSBKD == num)
		{
			return;
		}
		mKggd1tSBKD = num;
		HcFgdfbbIKF = null;
		eL0gYbU3TDi.Clear();
		EFQgYyCWev3 = null;
		foreach (GuardLine item in p9cgJYU4MYx(state, cat))
		{
			if (O4HgJJ9l6pg(item))
			{
				VEcgJ6mN8PS(state.Round);
				gS3gJDc2ZGG(item);
			}
		}
	}

	private static BattleReportSections InggJ8DgbZj(BroadcastContinuationKind P_0)
	{
		if ((uint)(P_0 - 2) > 2u)
		{
			return BattleReportSections.Count;
		}
		return BattleReportSections.Implicit;
	}

	private static string Bp3gJOAHdso(bool P_0, string P_1, int P_2, BroadcastContinuationKind P_3, out TextRange P_4, bool P_5 = false)
	{
		string text = (P_0 ? "我方" : "对方");
		(string, string, string) tuple = (((uint)(P_3 - 2) <= 2u) ? (text + "技能“" + P_1 + "”" + (P_5 ? "防控触发" : "触发"), $"第{P_2}次", "隐式结算") : (text + "带出技能“" + P_1 + "”", $"第{P_2}回合", ""));
		(string, string, string) tuple2 = tuple;
		string item = tuple2.Item1;
		string item2 = tuple2.Item2;
		string item3 = tuple2.Item3;
		P_4 = new TextRange(item.Length, item2.Length);
		return item + item2 + item3;
	}

	private void gS3gJDc2ZGG(GuardLine P_0)
	{
		SettlementSource settlementSource = new SettlementSource(P_0.HTPEyTkOQrJ.Item2, P_0.HTPEyTkOQrJ.Item3, P_0.HTPEyTkOQrJ.Item4);
		if (P_0.Y18EyzWx6b2() != BattleReportSections.Count || (!BaqgdqEDMKQ.Contains((P_0.HTPEyTkOQrJ.Item1, settlementSource)) && NT3gdvGWXNK.Add((P_0.HTPEyTkOQrJ.Item1, settlementSource))))
		{
			string p_ = P_0.zsoEyAo3UaQ();
			BattleReportSections p_2 = P_0.Y18EyzWx6b2();
			TextRange p_3 = P_0.NX0Egg39unS();
			OrderSlot? p_4 = P_0.zZUEgEgF3xw();
			SettlementSource? p_5 = ((P_0.Y18EyzWx6b2() == BattleReportSections.Implicit) ? new SettlementSource?(settlementSource) : ((SettlementSource?)null));
			int p_6 = ((P_0.NX0Egg39unS().t2jEb3yvbjX() > 0) ? Nd2gJVHtlio(P_0.HTPEyTkOQrJ.Item2, P_0.HTPEyTkOQrJ.Item3, P_0.HTPEyTkOQrJ.Item4) : (-1));
			x5ugJlovymJ(p_, P_1: true, p_2, p_3, default(TextRange), P_5: false, p_6, p_4, p_5);
		}
	}

	private bool O4HgJJ9l6pg(GuardLine P_0)
	{
		return ((P_0.HTPEyTkOQrJ.Item4 == 3746 && P_0.Y18EyzWx6b2() == BattleReportSections.Implicit) ? Rwwgd2Oh4qP : Y0IgdCP6pqE).Add(P_0.HTPEyTkOQrJ);
	}

	internal void HSIgJddST6k(BattleState P_0, CombatCatalog? cat)
	{
		BufferedReportScope bufferedReportScope = lGggY6wYoNj;
		if (bufferedReportScope == null)
		{
			return;
		}
		(uint, SpiritState, uint)? idXEgVqEL = bufferedReportScope.IdXEgVqEL09;
		if (!idXEgVqEL.HasValue)
		{
			return;
		}
		(uint, SpiritState, uint) valueOrDefault = idXEgVqEL.GetValueOrDefault();
		if (ShowGuard)
		{
			foreach (GuardLine item in p9cgJYU4MYx(P_0, cat, P_2: true))
			{
				if (item.HTPEyTkOQrJ.Item2 == valueOrDefault.Item1 && item.HTPEyTkOQrJ.Item3 == valueOrDefault.Item2.Index && Nd2gJVHtlio(item.HTPEyTkOQrJ.Item2, item.HTPEyTkOQrJ.Item3, item.HTPEyTkOQrJ.Item4) >= 0 && O4HgJJ9l6pg(item))
				{
					gS3gJDc2ZGG(item);
				}
			}
		}
		bufferedReportScope.R5TEgahbwG9();
	}

	[IteratorStateMachine(typeof(GuardMessagesIterator))]
	private IEnumerable<GuardLine> p9cgJYU4MYx(BattleState P_0, CombatCatalog? cat, bool P_2 = false)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new GuardMessagesIterator(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__state = P_0,
			_003C_003E3__settledOnly = P_2
		};
	}

	private static int Vq4gJ4uxEbs(BattleState P_0, bool P_1)
	{
	SpiritState? spiritState = P_0.ActiveOf(P_1);
	if (spiritState == null)
	{
		return 0;
	}
	return (from g in spiritState.Guards
		where !g.Permanent && g.Scope != "NonControl"
		select g.Turns).DefaultIfEmpty(0).Max();
}

	private static GuardReadout NVogJe6O5R1(BattleState P_0)
	{
		return new GuardReadout(CDNgJfbIbKQ(P_0.MyActive), CDNgJfbIbKQ(P_0.RivalActive));
	}

	private void kXOgJiNei1A(uint P_0, GuardReadout P_1)
	{
		uint? num = sTDgYgw13bY;
		if (num.HasValue)
		{
			uint valueOrDefault = num.GetValueOrDefault();
			if (P_0 < valueOrDefault)
			{
				return;
			}
		}
		if (sTDgYgw13bY != P_0)
		{
			sTDgYgw13bY = P_0;
			n2dgYEvsOb8 = false;
		}
		n2dgYEvsOb8 |= P_1.kOPEgJGwiZt();
	}

	private void muUgJFjvaRg(uint P_0, GuardReadout P_1)
	{
		IfggYHM1tJr = P_0;
		xC8gY01Katv = P_1.OsVEgYksaVV();
	}

	private bool RqugJ7odATe(uint P_0, GuardReadout P_1, bool P_2)
	{
		if (ShowGuard && sTDgYgw13bY == P_0 && n2dgYEvsOb8)
		{
			uint? ifggYHM1tJr = IfggYHM1tJr;
			if (ifggYHM1tJr.HasValue)
			{
				uint valueOrDefault = ifggYHM1tJr.GetValueOrDefault();
				if (P_0 < valueOrDefault)
				{
					goto IL_018b;
				}
			}
			if ((IfggYHM1tJr != P_0 || !(xC8gY01Katv == P_1.OsVEgYksaVV())) && (IfggYHM1tJr == P_0 || P_2))
			{
				VEcgJ6mN8PS(P_0);
				x5ugJlovymJ($"{(ShowExtras ? "防控修正：" : "[防控更新] ")}我方 {IKUgJzVWl9a(P_1.J4tEgrAhEBx())}  ｜  对方 {IKUgJzVWl9a(P_1.P6TEg83fPjw())}", P_1: false, BattleReportSections.Guard);
				XMAgYu02xF8 = P_0;
				muUgJFjvaRg(P_0, P_1);
				return true;
			}
		}
		goto IL_018b;
		IL_018b:
		return false;
	}

	private static string kGSgJnJH2ak(IReadOnlyList<SpiritState> P_0, byte P_1, CombatCatalog? cat)
	{
		foreach (SpiritState item in P_0)
		{
			if (item.Index == P_1)
			{
				object obj = cat?.Spirit(item.Id)?.Name;
				string text = (string)obj;
				return (!string.IsNullOrEmpty(text)) ? text : $"#{item.Id}";
			}
		}
		return $"#{P_1}";
	}

	public void DelayNotice(uint round, int count)
	{
		VEcgJ6mN8PS(round);
		x5ugJlovymJ($"[卡秒] 检测到对方卡秒（本局第 {count} 次）", P_1: true, BattleReportSections.Delay);
	}

	internal void MMbgJaAmacd(int P_0)
	{
		x5ugJlovymJ($"[卡秒] 本局累计 {P_0} 次", P_1: true, BattleReportSections.Delay);
	}

	public void Note(string line)
	{
		if (!string.IsNullOrEmpty(line))
		{
			x5ugJlovymJ(line);
		}
	}

	internal IDisposable? SGPgJ3Tw2ja()
	{
		return lGggY6wYoNj = (ShowExtras ? new BufferedReportScope(this) : null);
	}

	private int Nd2gJVHtlio(uint P_0, byte P_1, uint P_2)
	{
		(uint, SpiritState, uint)? tuple = lGggY6wYoNj?.IdXEgVqEL09;
		if (tuple.HasValue)
		{
			(uint, SpiritState, uint) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1 == P_0 && valueOrDefault.Item2.Index == P_1 && valueOrDefault.Item3 != P_2)
			{
				return valueOrDefault.Item2.QCogiQBbtDU(P_2);
			}
		}
		return -1;
	}

	private void x5ugJlovymJ(string P_0, bool P_1 = true, BattleReportSections P_2 = BattleReportSections.None, TextRange P_3 = default(TextRange), TextRange P_4 = default(TextRange), bool P_5 = false, int P_6 = -1, OrderSlot? P_7 = null, SettlementSource? P_8 = null)
	{
		BufferedReportScope bufferedReportScope;
		SettlementSource? p_;
		if (P_6 >= 0)
		{
			bufferedReportScope = lGggY6wYoNj;
			if (bufferedReportScope != null)
			{
				if (P_8.HasValue)
				{
					SettlementSource valueOrDefault = P_8.GetValueOrDefault();
					if (Vg9gDXaI9PE(valueOrDefault.GxcEymCtPdZ()))
					{
						p_ = valueOrDefault;
						goto IL_0094;
					}
				}
				p_ = null;
				goto IL_0094;
			}
		}
		lGggY6wYoNj?.qU9EgnN4I9M();
		dnlgJIwg9G1(Round, P_0, P_1, P_2, P_3, P_4, P_5, P_7, P_8);
		return;
		IL_0094:
		bufferedReportScope.fncEg7st883(P_6, P_0, P_2, P_3, P_4, P_7, p_);
	}

	private void dnlgJIwg9G1(int P_0, string P_1, bool P_2, BattleReportSections P_3, TextRange P_4, TextRange P_5, bool P_6, OrderSlot? P_7, SettlementSource? P_8 = null)
	{
		CallbackScope172_0 CS_0024_003C_003E8__locals29 = new CallbackScope172_0();
		CS_0024_003C_003E8__locals29.ySVE0xfuAjt = this;
		CS_0024_003C_003E8__locals29.JppE0c2I5qs = P_0;
		CS_0024_003C_003E8__locals29.Qo6E0rUSjxo = P_1;
		CS_0024_003C_003E8__locals29.mQLE05m9gm4 = P_2;
		CS_0024_003C_003E8__locals29.QksE0Leg8yw = P_3;
		CS_0024_003C_003E8__locals29.gQaE08uRqZf = P_4;
		CS_0024_003C_003E8__locals29.QjXE0OaHogN = P_5;
		CS_0024_003C_003E8__locals29.KOUE0Dd8kR7 = P_6;
		CS_0024_003C_003E8__locals29.yQ2E0JlITFD = P_7;
		if (P_8.HasValue)
		{
			SettlementSource valueOrDefault = P_8.GetValueOrDefault();
			if (BaqgdqEDMKQ.Contains(((uint)CS_0024_003C_003E8__locals29.JppE0c2I5qs, valueOrDefault)))
			{
				return;
			}
		}
		if (GRngdZyq0IB)
		{
			if (Wshgdjd8mNL.Count > 0)
			{
				goto IL_01ae;
			}
			if (P_8.HasValue)
			{
				SettlementSource valueOrDefault2 = P_8.GetValueOrDefault();
				if (Vg9gDXaI9PE(valueOrDefault2.GxcEymCtPdZ()) || !FLQgdmtLRHh.zODHJbJkMRS((uint)CS_0024_003C_003E8__locals29.JppE0c2I5qs, valueOrDefault2.KWbEyqdu37k(), valueOrDefault2.PXnEyjd3uNa()))
				{
					goto IL_01ae;
				}
			}
		}
		FapgJW8gcMS(CS_0024_003C_003E8__locals29.JppE0c2I5qs, CS_0024_003C_003E8__locals29.Qo6E0rUSjxo, CS_0024_003C_003E8__locals29.mQLE05m9gm4, CS_0024_003C_003E8__locals29.QksE0Leg8yw, CS_0024_003C_003E8__locals29.gQaE08uRqZf, CS_0024_003C_003E8__locals29.QjXE0OaHogN, CS_0024_003C_003E8__locals29.KOUE0Dd8kR7, CS_0024_003C_003E8__locals29.yQ2E0JlITFD);
		return;
		IL_01ae:
		Wshgdjd8mNL.Enqueue(((uint)CS_0024_003C_003E8__locals29.JppE0c2I5qs, P_8, delegate(bool hide)
		{
			if (!hide)
			{
				CS_0024_003C_003E8__locals29.ySVE0xfuAjt.FapgJW8gcMS(CS_0024_003C_003E8__locals29.JppE0c2I5qs, CS_0024_003C_003E8__locals29.Qo6E0rUSjxo, CS_0024_003C_003E8__locals29.mQLE05m9gm4, CS_0024_003C_003E8__locals29.QksE0Leg8yw, CS_0024_003C_003E8__locals29.gQaE08uRqZf, CS_0024_003C_003E8__locals29.QjXE0OaHogN, CS_0024_003C_003E8__locals29.KOUE0Dd8kR7, CS_0024_003C_003E8__locals29.yQ2E0JlITFD);
			}
		}));
	}

	private void FapgJW8gcMS(int P_0, string P_1, bool P_2, BattleReportSections P_3, TextRange P_4, TextRange P_5, bool P_6, OrderSlot? P_7, int P_8 = 0, int P_9 = 0)
	{
		if (P_3 == BattleReportSections.Implicit && P_4.t2jEb3yvbjX() > 0 && P_7.HasValue)
		{
			OrderSlot valueOrDefault = P_7.GetValueOrDefault();
			SettlementSource? settlementSource = valueOrDefault.KM2Ey6fKkmi();
			if (settlementSource.HasValue)
			{
				SettlementSource valueOrDefault2 = settlementSource.GetValueOrDefault();
				ReportLineState yN6gYoucjII = YN6gYoucjII;
				if (yN6gYoucjII != null && yN6gYoucjII.ItAEgX2Hmdi == P_0)
				{
					SpiritState kKvEgwkmW6S = (valueOrDefault.PsiEbfo4O1N() ? yN6gYoucjII.s0LEgRDYDYf : yN6gYoucjII.bq9EgQ62EXK).KKvEgwkmW6S;
					if (kKvEgwkmW6S != null && kKvEgwkmW6S.Index == valueOrDefault2.PXnEyjd3uNa())
					{
						int num = kKvEgwkmW6S.QCogiQBbtDU(valueOrDefault2.GxcEymCtPdZ());
						if (num >= 0)
						{
							List<(int, string, TextRange, TextRange, OrderSlot)> r36EgTCI5RN = yN6gYoucjII.R36EgTCI5RN;
							if (r36EgTCI5RN != null && r36EgTCI5RN.Count > 0 && r36EgTCI5RN[0].Item5.PsiEbfo4O1N() != valueOrDefault.PsiEbfo4O1N())
							{
								PXCgJqgJx47();
							}
							ReportLineState reportLineState = yN6gYoucjII;
							(reportLineState.R36EgTCI5RN ?? (reportLineState.R36EgTCI5RN = new List<(int, string, TextRange, TextRange, OrderSlot)>())).Add((num, P_1, P_4, P_5, valueOrDefault));
							return;
						}
					}
				}
			}
		}
		PXCgJqgJx47();
		uCWgJvsnsIT(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, P_8, P_9);
	}

	private void PXCgJqgJx47()
	{
		ReportLineState yN6gYoucjII = YN6gYoucjII;
		if (yN6gYoucjII == null)
		{
			return;
		}
		List<(int, string, TextRange, TextRange, OrderSlot)> r36EgTCI5RN = yN6gYoucjII.R36EgTCI5RN;
		if (r36EgTCI5RN == null)
		{
			return;
		}
		yN6gYoucjII.R36EgTCI5RN = null;
		foreach (var item in r36EgTCI5RN.OrderBy<(int, string, TextRange, TextRange, OrderSlot), int>(((int Slot, string Text, TextRange Count, TextRange StatusSuffix, OrderSlot Order) row) => row.Slot))
		{
			uCWgJvsnsIT((int)yN6gYoucjII.ItAEgX2Hmdi, item.Item2, P_2: true, BattleReportSections.Implicit, item.Item3, item.Item4, P_6: false, item.Item5);
		}
	}

	private void uCWgJvsnsIT(int P_0, string P_1, bool P_2, BattleReportSections P_3, TextRange P_4, TextRange P_5, bool P_6, OrderSlot? P_7, int P_8 = 0, int P_9 = 0)
	{
		SettlementSource item = default(SettlementSource);
		int num = ((P_3 == BattleReportSections.Implicit && P_4.t2jEb3yvbjX() > 0) ? 1 : 0);
		bool flag = (byte)num != 0;
		if (!flag)
		{
			goto IL_00c3;
		}
		SettlementSource? settlementSource = P_7?.KM2Ey6fKkmi();
		item = default(SettlementSource);
		bool flag2;
		if (settlementSource.HasValue)
		{
			item = settlementSource.GetValueOrDefault();
			uint num2 = item.GxcEymCtPdZ();
			uint num3 = num2;
			if (num3 == 3378 || num3 == 3965)
			{
				flag2 = true;
				goto IL_00b7;
			}
		}
		flag2 = false;
		goto IL_00b7;
		IL_00c3:
		if (flag && !YgbgdB0ZY1p.Add(((uint)P_0, item, P_1)))
		{
			return;
		}
		int num4 = 0;
		if (ShowExtras && P_2 && P_0 > 0)
		{
			string text = $"[Round-{P_0}] ";
			num4 = text.Length;
			P_1 = text + P_1;
		}
		lock (JU8gd5VKl40)
		{
			if (P_8 > 0 && P_8 <= cKugdJbOAyp)
			{
				l98gd7JpBt8.Add(cKugdJbOAyp + 1, (P_8, false));
			}
			if (P_9 > 0 && P_9 <= cKugdJbOAyp)
			{
				l98gd7JpBt8.Add(cKugdJbOAyp + 1, (P_9, true));
			}
			if (P_7.HasValue)
			{
				OrderSlot valueOrDefault = P_7.GetValueOrDefault();
				if (valueOrDefault.MR1EyK0u5C4())
				{
					int p_ = cKugdJbOAyp + 1;
					OrderSlot p_2 = valueOrDefault;
					p_2.V7ZEygPKDnx(num4 + valueOrDefault.P39Eyymw9Eb());
					CLqgDUxFCbA(p_, P_0, p_2);
				}
				else
				{
					BQ2gdn2xi5C.TryAdd((P_0, valueOrDefault.PsiEbfo4O1N()), cKugdJbOAyp + 1);
				}
				ReportLineState yN6gYoucjII = YN6gYoucjII;
				if (yN6gYoucjII != null && !yN6gYoucjII.A5iEHyl63ue && yN6gYoucjII.ItAEgX2Hmdi == P_0)
				{
					settlementSource = valueOrDefault.KM2Ey6fKkmi();
					if (settlementSource.HasValue)
					{
						SettlementSource valueOrDefault2 = settlementSource.GetValueOrDefault();
						yN6gYoucjII.wT9EgswUc2e[valueOrDefault2] = cKugdJbOAyp + 1;
					}
					ReportOrderingState reportOrderingState = (valueOrDefault.PsiEbfo4O1N() ? yN6gYoucjII.s0LEgRDYDYf : yN6gYoucjII.bq9EgQ62EXK);
					ReportOrderingState reportOrderingState2 = (valueOrDefault.PsiEbfo4O1N() ? yN6gYoucjII.bq9EgQ62EXK : yN6gYoucjII.s0LEgRDYDYf);
					reportOrderingState.WZhEgvb3ewo = true;
					reportOrderingState.nOMEgB45quk = 0;
					if (reportOrderingState2.WZhEgvb3ewo && reportOrderingState2.nOMEgB45quk == 0)
					{
						reportOrderingState2.nOMEgB45quk = cKugdJbOAyp + 1;
					}
				}
			}
			qM9gdSBrRj7.Add(P_1);
			hw6gdxff2MT.Add(P_0);
			elrgdcbu7Ax.Add(new LineFormat(P_3, P_4, P_5, num4));
			if (P_6)
			{
				B22gdLybc4g = true;
			}
			cKugdJbOAyp++;
			if (qM9gdSBrRj7.Count > 400)
			{
				int num5 = qM9gdSBrRj7.Count - 400;
				for (int i = 0; i < num5; i++)
				{
					ulAgdrBErY8.Add((hw6gdxff2MT[i], qM9gdSBrRj7[i]));
				}
				qM9gdSBrRj7.RemoveRange(0, num5);
				hw6gdxff2MT.RemoveRange(0, num5);
				elrgdcbu7Ax.RemoveRange(0, num5);
				dEcgddb6yTX += num5;
			}
		}
		xTcgdaXMVui?.Invoke();
		return;
		IL_00b7:
		flag = flag2;
		goto IL_00c3;
	}

	internal static bool c0UgJByBxNo(SpiritState? P_0)
	{
		return P_0?.Buffs.Any((BuffInfo b) => b.Id != 13 && BuffNames.IsControl(b.Id)) ?? false;
	}

	private static bool sMggJj3UNbZ(SpiritState? P_0)
	{
		if (P_0 != null && P_0.SealTurns > 0)
		{
			return !P_0.gnkgiAfpKVC();
		}
		return false;
	}

	private static bool qwMgJZgquSr(byte P_0)
	{
		return (P_0 == 1 || P_0 == 4 || P_0 == 8) ? true : false;
	}

	private static bool TWVgJUs9JpC(byte P_0)
	{
		if (P_0 != 2 && P_0 != 11)
		{
			return false;
		}
		return true;
	}

	private static string IjggJmVEJ3O(byte P_0)
	{
		return P_0 switch
		{
			10 => "被诅咒了", 
			5 => "中毒了", 
			6 => "中了剧毒", 
			3 => "烧伤了", 
			_ => "", 
		};
	}

	private static string QusgJtc2HjA(byte P_0, ReportOrderingKind P_1)
	{
		if (!P_1.HasFlag((ReportOrderingKind)1))
		{
			if (P_1.HasFlag((ReportOrderingKind)4))
			{
				return BuffNames.Status(P_0) + "状态解除。";
			}
			return IjggJmVEJ3O(P_0);
		}
		string text = IjggJmVEJ3O(P_0);
		if (text == null || text.Length <= 0)
		{
			return "陷入[" + BuffNames.Status(P_0) + "]状态";
		}
		return text;
	}

	internal void T6QgJwcZUBE(BattleState P_0, FightResult P_1, CombatCatalog? cat)
	{
		CallbackScope187_0 callbackScope187_ = new CallbackScope187_0();
		callbackScope187_.zpgE0YFVPmP = P_0;
		callbackScope187_.C3SE04tUcbG = P_1;
		callbackScope187_.uG3E0FLWNoy = this;
		callbackScope187_.WePE0n4LDYo = cat;
		if (!ShowExtras || callbackScope187_.C3SE04tUcbG.Round == 0 || callbackScope187_.zpgE0YFVPmP.RivalUin == 0 || callbackScope187_.zpgE0YFVPmP.RivalUin == callbackScope187_.zpgE0YFVPmP.MyUin)
		{
			return;
		}
		if (YN6gYoucjII?.ItAEgX2Hmdi != callbackScope187_.C3SE04tUcbG.Round)
		{
			YN6gYoucjII = new ReportLineState(callbackScope187_.C3SE04tUcbG.Round, callbackScope187_.zpgE0YFVPmP);
			(bool, byte, byte)[] array = FGFgYM5n9to.Keys.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				(bool, byte, byte) GjBE03EavLb = array[i];
				List<SpiritState> list = (GjBE03EavLb.Item1 ? callbackScope187_.zpgE0YFVPmP.MySpirits : callbackScope187_.zpgE0YFVPmP.RivalSpirits);
				SpiritState spiritState = BattleState.Find(list, GjBE03EavLb.Item2);
				if (spiritState == null || spiritState.Died || !spiritState.Buffs.Any((BuffInfo b) => b.Id == GjBE03EavLb.Item3))
				{
					FGFgYM5n9to.Remove(GjBE03EavLb);
				}
			}
		}
		callbackScope187_.NYoE0i1aAUx = YN6gYoucjII;
		if (callbackScope187_.NYoE0i1aAUx.A5iEHyl63ue)
		{
			return;
		}
		callbackScope187_.NYoE0i1aAUx.xtwEgkGrcIM.Clear();
		callbackScope187_.ER8E0eQU4y9 = 0;
		callbackScope187_.KrPE07vleqb = 0;
		foreach (FightBlock block in callbackScope187_.C3SE04tUcbG.Blocks)
		{
			callbackScope187_.ER8E0eQU4y9++;
			object value = block.Value;
			if (value is AttackResInfo || value is BuffAffect)
			{
				callbackScope187_.NYoE0i1aAUx.HqGEgzjXgsw = true;
			}
			if (block.Value is AttackResInfo attackResInfo)
			{
				callbackScope187_.KrPE07vleqb++;
				if (attackResInfo.SkillType == 4)
				{
					callbackScope187_.NYoE0i1aAUx.hNmEHb3r9ZB = true;
				}
				if (attackResInfo.SkillType == 3)
				{
					callbackScope187_.NYoE0i1aAUx.s0LEgRDYDYf.vrWEgml602o |= attackResInfo.OffenseId == callbackScope187_.zpgE0YFVPmP.MyUin;
					callbackScope187_.NYoE0i1aAUx.bq9EgQ62EXK.vrWEgml602o |= attackResInfo.OffenseId == callbackScope187_.zpgE0YFVPmP.RivalUin;
					bool flag = attackResInfo.OffenseId == callbackScope187_.zpgE0YFVPmP.MyUin;
					if (flag || attackResInfo.OffenseId == callbackScope187_.zpgE0YFVPmP.RivalUin)
					{
						SpiritState spiritState2 = BattleState.Find(flag ? callbackScope187_.zpgE0YFVPmP.MySpirits : callbackScope187_.zpgE0YFVPmP.RivalSpirits, attackResInfo.OffenseIndex);
						if (spiritState2 != null && spiritState2.Id == 2930)
						{
							(flag ? callbackScope187_.NYoE0i1aAUx.s0LEgRDYDYf : callbackScope187_.NYoE0i1aAUx.bq9EgQ62EXK).KKvEgwkmW6S = spiritState2;
						}
					}
				}
				byte skillType = attackResInfo.SkillType;
				if ((skillType == 1 || skillType == 5) && (attackResInfo.OffenseId == callbackScope187_.zpgE0YFVPmP.MyUin || attackResInfo.OffenseId == callbackScope187_.zpgE0YFVPmP.RivalUin))
				{
					FightSettlementContext wi2gqyHa9Yj = callbackScope187_.C3SE04tUcbG.wi2gqyHa9Yj;
					if (wi2gqyHa9Yj == null || wi2gqyHa9Yj.xrRgUqoOviR(callbackScope187_.KrPE07vleqb, attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillId))
					{
						foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
						{
							using List<BuffInfo>.Enumerator enumerator3 = attackAffect.BuffVars.GetEnumerator();
							while (enumerator3.MoveNext())
							{
								CallbackScope187_3 CS_0024_003C_003E8__locals9 = new CallbackScope187_3();
								CS_0024_003C_003E8__locals9.E20E0BVdPhu = enumerator3.Current;
								if (BuffNames.Status(CS_0024_003C_003E8__locals9.E20E0BVdPhu.Id).Length == 0)
								{
									continue;
								}
								if (CS_0024_003C_003E8__locals9.E20E0BVdPhu.BuffType == 1)
								{
									callbackScope187_.K7ME0da75B2(attackAffect.Id, attackAffect.Index, CS_0024_003C_003E8__locals9.E20E0BVdPhu.Id, (ReportOrderingKind)1, attackResInfo.OffenseId);
								}
								if (CS_0024_003C_003E8__locals9.E20E0BVdPhu.BuffType != 2)
								{
									continue;
								}
								if (attackResInfo.SkillId == 2891 && attackResInfo.SkillType == 1 && !attackResInfo.IsMiss && attackAffect.Id == attackResInfo.OffenseId && attackAffect.Index == attackResInfo.OffenseIndex)
								{
									bool flag2 = attackAffect.Id == callbackScope187_.zpgE0YFVPmP.MyUin;
									foreach (SpiritState item in flag2 ? callbackScope187_.zpgE0YFVPmP.MySpirits : callbackScope187_.zpgE0YFVPmP.RivalSpirits)
									{
										if (!item.Died && (item.Buffs.Any((BuffInfo b) => b.Id == CS_0024_003C_003E8__locals9.E20E0BVdPhu.Id) || FGFgYM5n9to.ContainsKey((flag2, (byte)item.Index, CS_0024_003C_003E8__locals9.E20E0BVdPhu.Id))))
										{
											callbackScope187_.K7ME0da75B2(attackAffect.Id, (byte)item.Index, CS_0024_003C_003E8__locals9.E20E0BVdPhu.Id, (ReportOrderingKind)4, attackResInfo.OffenseId);
										}
									}
								}
								else
								{
									callbackScope187_.K7ME0da75B2(attackAffect.Id, attackAffect.Index, CS_0024_003C_003E8__locals9.E20E0BVdPhu.Id, (ReportOrderingKind)4, attackResInfo.OffenseId);
								}
							}
						}
					}
				}
			}
			if (!(block.Value is BuffAffect buffAffect) || BuffNames.Status(buffAffect.BuffId).Length == 0)
			{
				continue;
			}
			if (IjggJmVEJ3O(buffAffect.BuffId).Length <= 0)
			{
				if (!qwMgJZgquSr(buffAffect.BuffId))
				{
					if (buffAffect.IsRemove == 0 && (TWVgJUs9JpC(buffAffect.BuffId) || buffAffect.Id == callbackScope187_.zpgE0YFVPmP.RivalUin))
					{
						callbackScope187_.K7ME0da75B2(buffAffect.Id, buffAffect.Index, buffAffect.BuffId, (ReportOrderingKind)2);
					}
				}
				else
				{
					callbackScope187_.K7ME0da75B2(buffAffect.Id, buffAffect.Index, buffAffect.BuffId, (buffAffect.IsRemove != 0) ? ((ReportOrderingKind)4) : ((ReportOrderingKind)2));
				}
			}
			else if (buffAffect.IsRemove == 0 || buffAffect.HpVar.HpV < 0)
			{
				callbackScope187_.K7ME0da75B2(buffAffect.Id, buffAffect.Index, buffAffect.BuffId, (ReportOrderingKind)2);
			}
			if (buffAffect.IsRemove != 0)
			{
				FGFgYM5n9to.Remove((buffAffect.Id == callbackScope187_.zpgE0YFVPmP.MyUin, buffAffect.Index, buffAffect.BuffId));
			}
		}
	}

	internal void m8PgJCcswt2(SkillCastEvent P_0)
	{
		ReportLineState yN6gYoucjII = YN6gYoucjII;
		if (yN6gYoucjII == null || yN6gYoucjII.ItAEgX2Hmdi != P_0.Round || !yN6gYoucjII.xtwEgkGrcIM.Remove(P_0.Order, out var value))
		{
			return;
		}
		foreach (string item in value)
		{
			yN6gYoucjII.T14EgpcWfsF.Add((new SettlementSource(P_0.CasterUin, P_0.CasterIndex, P_0.SkillId), item));
		}
	}

	private void DJQgJhaem4N(bool P_0 = false)
	{
		ReportLineState yN6gYoucjII = YN6gYoucjII;
		if (yN6gYoucjII == null || yN6gYoucjII.T14EgpcWfsF.Count == 0)
		{
			return;
		}
		PXCgJqgJx47();
		(SettlementSource, string)[] array = yN6gYoucjII.T14EgpcWfsF.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			(SettlementSource, string) item = array[i];
			int valueOrDefault = yN6gYoucjII.wT9EgswUc2e.GetValueOrDefault(item.Item1);
			if (valueOrDefault != 0 || P_0)
			{
				yN6gYoucjII.T14EgpcWfsF.Remove(item);
				FapgJW8gcMS((int)yN6gYoucjII.ItAEgX2Hmdi, item.Item2, P_2: true, BattleReportSections.Status, default(TextRange), default(TextRange), P_6: false, null, 0, valueOrDefault);
			}
		}
	}

	internal bool PKWgJXYfmt7(BattleState P_0, FightResult P_1)
	{
		CallbackScope190_0 P_2 = new CallbackScope190_0
		{
			SW2E0ZThKLS = P_0,
			IPNE0mEKIA9 = this,
			uwNE0UAm4i5 = YN6gYoucjII
		};
		if (P_2.uwNE0UAm4i5 == null || P_2.uwNE0UAm4i5.A5iEHyl63ue || P_2.uwNE0UAm4i5.ItAEgX2Hmdi != P_1.Round)
		{
			return false;
		}
		SD9gdbPoZN3(P_0: true, P_2.uwNE0UAm4i5.s0LEgRDYDYf, ref P_2);
		SD9gdbPoZN3(P_0: false, P_2.uwNE0UAm4i5.bq9EgQ62EXK, ref P_2);
		FightSettlementContext wi2gqyHa9Yj = P_1.wi2gqyHa9Yj;
		if (wi2gqyHa9Yj != null)
		{
			foreach (FightSettlementContext.Death item in wi2gqyHa9Yj.xmKgUmDnQNx())
			{
				if (item.PEfEcC9EoTD())
				{
					P_2.uwNE0UAm4i5.Ad0EgfDOEBF = false;
					P_2.uwNE0UAm4i5.s0LEgRDYDYf.MiLEgtYWlmo |= item.iAFEcjNFDrF() == P_2.SW2E0ZThKLS.MyUin;
					P_2.uwNE0UAm4i5.bq9EgQ62EXK.MiLEgtYWlmo |= item.iAFEcjNFDrF() == P_2.SW2E0ZThKLS.RivalUin;
				}
			}
		}
		CombatResultInfo combatResultInfo = P_1.CombatResInfo ?? P_1.Blocks.Select((FightBlock b) => b.Value).OfType<CombatResultInfo>().FirstOrDefault();
		if (combatResultInfo != null && combatResultInfo.Finished == 0)
		{
			P_2.uwNE0UAm4i5.HqGEgzjXgsw = true;
		}
		if (combatResultInfo == null || combatResultInfo.Finished == 0)
		{
			return false;
		}
		P_2.uwNE0UAm4i5.Ad0EgfDOEBF = false;
		return true;
	}

	internal void of9gJRnLBXL(uint P_0, ContinuationClosureTracker.Status P_1, BattleState P_2)
	{
		ReportLineState yN6gYoucjII = YN6gYoucjII;
		if (yN6gYoucjII != null && !yN6gYoucjII.A5iEHyl63ue && yN6gYoucjII.ItAEgX2Hmdi == P_0)
		{
			yN6gYoucjII.LvgEg1mHt8Q.Add(P_1);
			if (P_1.Vloud06sNtP() == P_2.RivalUin)
			{
				yN6gYoucjII.Ad0EgfDOEBF = false;
			}
		}
	}

	private void r8NgJQOEYiw(uint P_0, ContinuationClosureTracker.Status P_1, BattleState P_2, CombatCatalog? cat)
	{
		bool flag = P_1.Vloud06sNtP() == P_2.MyUin;
		List<SpiritState> list = (flag ? P_2.MySpirits : P_2.RivalSpirits);
		SpiritState spiritState = BattleState.Find(list, P_1.IL8udKsnG1d());
		if (spiritState != null && !spiritState.Died)
		{
			string text = $"{(flag ? "我方" : "对方")}{P_1.IL8udKsnG1d()}宠“{kGSgJnJH2ak(list, P_1.IL8udKsnG1d(), cat)}”";
			object obj = (P_1.Kglud6ijC2k() ? "陷入[禁锢]状态" : $"禁锢状态剩余{P_1.CERudShFulL()}回合");
			string text2 = (string)obj;
			FapgJW8gcMS((int)P_0, text + text2, P_2: true, BattleReportSections.Status, default(TextRange), default(TextRange), P_6: false, null);
		}
	}

	internal void MIogJNDq96k(uint P_0, FightSettlementContext.Death P_1, BattleState P_2, CombatCatalog? cat)
	{
		CallbackScope193_0 CS_0024_003C_003E8__locals13 = new CallbackScope193_0();
		CS_0024_003C_003E8__locals13.tkdE0hDRbMc = P_1;
		if (!ShowExtras)
		{
			return;
		}
		CS_0024_003C_003E8__locals13.iF5E0C0ZkFv = CS_0024_003C_003E8__locals13.tkdE0hDRbMc.iAFEcjNFDrF() == P_2.MyUin;
		List<SpiritState> list = (CS_0024_003C_003E8__locals13.iF5E0C0ZkFv ? P_2.MySpirits : P_2.RivalSpirits);
		List<SpiritState> p_ = list;
		VEcgJ6mN8PS(P_0);
		string text = $"{(CS_0024_003C_003E8__locals13.iF5E0C0ZkFv ? "我方" : "对方")}{CS_0024_003C_003E8__locals13.tkdE0hDRbMc.QXPEcmSreBk()}宠“{kGSgJnJH2ak(p_, CS_0024_003C_003E8__locals13.tkdE0hDRbMc.QXPEcmSreBk(), cat)}”";
		ReportLineState yN6gYoucjII = YN6gYoucjII;
		if (yN6gYoucjII != null && yN6gYoucjII.ItAEgX2Hmdi == P_0 && yN6gYoucjII.pg5EgAfUCyF.Add((CS_0024_003C_003E8__locals13.iF5E0C0ZkFv, CS_0024_003C_003E8__locals13.tkdE0hDRbMc.QXPEcmSreBk())))
		{
			lGggY6wYoNj?.qU9EgnN4I9M();
			PXCgJqgJx47();
			DJQgJhaem4N();
			foreach (var item in from k in yN6gYoucjII.OA0EgNsO6P7.Keys
				where k.Item1 == CS_0024_003C_003E8__locals13.iF5E0C0ZkFv && k.Item2 == CS_0024_003C_003E8__locals13.tkdE0hDRbMc.QXPEcmSreBk()
				orderby k.Item3 == CS_0024_003C_003E8__locals13.tkdE0hDRbMc.DojEcqwTlkX()?.BuffId
				select k)
			{
				string text2 = QusgJtc2HjA(item.Item3, yN6gYoucjII.OA0EgNsO6P7[item]);
				if (text2.Length != 0)
				{
					FapgJW8gcMS((int)P_0, text + text2, P_2: true, BattleReportSections.Status, default(TextRange), default(TextRange), P_6: false, null, (item.Item3 != CS_0024_003C_003E8__locals13.tkdE0hDRbMc.DojEcqwTlkX()?.BuffId) ? yN6gYoucjII.Source(item).nOMEgB45quk : 0);
				}
			}
		}
		x5ugJlovymJ(text + "战败了！", P_1: true, BattleReportSections.Defeat);
	}

	internal bool C8ggJ2AQhe6(BattleState P_0, CombatCatalog? cat)
	{
		ReportLineState yN6gYoucjII = YN6gYoucjII;
		if (yN6gYoucjII != null && !yN6gYoucjII.A5iEHyl63ue)
		{
			lGggY6wYoNj?.qU9EgnN4I9M();
			PXCgJqgJx47();
			DJQgJhaem4N(P_0: true);
			yN6gYoucjII.A5iEHyl63ue = true;
			if (yN6gYoucjII.HqGEgzjXgsw && !yN6gYoucjII.hNmEHb3r9ZB)
			{
				bool flag = EqbgJ9N11aj(yN6gYoucjII, P_1: true, P_0, cat);
				bool flag2 = EqbgJ9N11aj(yN6gYoucjII, P_1: false, P_0, cat);
				foreach (ContinuationClosureTracker.Status item in yN6gYoucjII.LvgEg1mHt8Q)
				{
					r8NgJQOEYiw(yN6gYoucjII.ItAEgX2Hmdi, item, P_0, cat);
				}
				if (!(flag || flag2))
				{
					return yN6gYoucjII.LvgEg1mHt8Q.Count > 0;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private bool EqbgJ9N11aj(ReportLineState P_0, bool P_1, BattleState P_2, CombatCatalog? cat)
	{
		CallbackScope195_0 P_3 = new CallbackScope195_0
		{
			A7eE0Qynxor = P_1,
			R00E02D48L7 = cat,
			QVAE09k06Rs = P_0,
			AS2E0pytgE2 = this
		};
		ReportOrderingState reportOrderingState = (P_3.A7eE0Qynxor ? P_3.QVAE09k06Rs.s0LEgRDYDYf : P_3.QVAE09k06Rs.bq9EgQ62EXK);
		ReportOrderingState reportOrderingState2 = reportOrderingState;
		ReportOrderingState p_ = (P_3.A7eE0Qynxor ? P_3.QVAE09k06Rs.bq9EgQ62EXK : P_3.QVAE09k06Rs.s0LEgRDYDYf);
		P_3.SQ8E0NjZPjS = (P_3.A7eE0Qynxor ? P_2.MySpirits : P_2.RivalSpirits);
		LineVisibilityState valueOrDefault = VkNgdiU6tFV.GetValueOrDefault(((int)P_3.QVAE09k06Rs.ItAEgX2Hmdi, P_3.A7eE0Qynxor));
		P_3.xLKE0kHZEwj = GaRgdtCYFnk?.eXfgUXlYe6X() ?? false;
		bool flag = !P_3.xLKE0kHZEwj && !reportOrderingState2.MiLEgtYWlmo && !reportOrderingState2.vrWEgml602o && reportOrderingState2.DsdEgUAMksf && !(valueOrDefault?.HiHEyaEWD7D ?? false);
		P_3.VxoE0s2Fm8P = false;
		if (!P_3.xLKE0kHZEwj && reportOrderingState2.DsdEgUAMksf)
		{
			SpiritState spiritState = P_2.ActiveOf(P_3.A7eE0Qynxor);
			if (spiritState != null && !spiritState.Died)
			{
				foreach (BuffInfo item in spiritState.Buffs.Where((BuffInfo b) => IjggJmVEJ3O(b.Id).Length > 0))
				{
					(bool, byte, byte) tuple = (P_3.A7eE0Qynxor, (byte)spiritState.Index, item.Id);
					if (!P_3.QVAE09k06Rs.QBOEg9o9VKK.Contains(tuple) && P_3.QVAE09k06Rs.OA0EgNsO6P7.TryAdd(tuple, (ReportOrderingKind)2))
					{
						P_3.QVAE09k06Rs.aDeEg2JxMDp[tuple] = FGFgYM5n9to.GetValueOrDefault(tuple, !P_3.A7eE0Qynxor);
					}
				}
			}
		}
		foreach (var (key, p_2) in P_3.QVAE09k06Rs.OA0EgNsO6P7)
		{
			if (key.Item1 == P_3.A7eE0Qynxor && !Dl0gdgoLl2R(key.Item2, ref P_3))
			{
				string text = BuffNames.Status(key.Item3);
				string text2 = QusgJtc2HjA(key.Item3, p_2);
				if (text2 != null && text2.Length > 0)
				{
					TPkgdHOggqU(key.Item2, text2, P_3.QVAE09k06Rs.Source(key), ref P_3);
				}
				else if (flag && key.Item2 == reportOrderingState2.cLtEgW4GrkT)
				{
					TPkgdHOggqU(key.Item2, (qwMgJZgquSr(key.Item3) || TWVgJUs9JpC(key.Item3)) ? (text + "状态生效。") : ("[" + text + "]状态生效。"), P_3.QVAE09k06Rs.Source(key), ref P_3);
				}
			}
		}
		if (reportOrderingState2.JNxEgZGQXnj != 0 && !Dl0gdgoLl2R(reportOrderingState2.JNxEgZGQXnj, ref P_3))
		{
			TPkgdHOggqU(reportOrderingState2.JNxEgZGQXnj, "陷入[禁锢]状态", p_, ref P_3);
		}
		else if (reportOrderingState2.DsdEgUAMksf && (reportOrderingState2.j4ZEgjEKTUG > 0 || reportOrderingState2.n9cEgqYao9U))
		{
			TPkgdHOggqU((byte)reportOrderingState2.cLtEgW4GrkT, $"禁锢状态剩余{reportOrderingState2.j4ZEgjEKTUG}回合", p_, ref P_3);
		}
		if (!(P_3.VxoE0s2Fm8P | P_3.A7eE0Qynxor) && flag && P_3.QVAE09k06Rs.Ad0EgfDOEBF && (valueOrDefault == null || !valueOrDefault.W4oEy3DTOvM))
		{
			VEcgJ6mN8PS(P_3.QVAE09k06Rs.ItAEgX2Hmdi);
			x5ugJlovymJ(NPUgdySKP4t((byte)reportOrderingState2.cLtEgW4GrkT, ref P_3) + "本回合未行动");
			return true;
		}
		return P_3.VxoE0s2Fm8P;
	}

	private int GetRoundAtPosition(int P_0)
	{
		int num = cKugdJbOAyp - qM9gdSBrRj7.Count;
		if (P_0 <= num)
		{
			return ulAgdrBErY8[P_0 - num + ulAgdrBErY8.Count - 1].Item1;
		}
		return hw6gdxff2MT[P_0 - num - 1];
	}

	private int GetRoundStartPosition(int P_0)
	{
		int num = cKugdJbOAyp - qM9gdSBrRj7.Count - ulAgdrBErY8.Count;
		int num2 = GetRoundAtPosition(P_0);
		while (P_0 > num + 1 && GetRoundAtPosition(P_0 - 1) == num2)
		{
			P_0--;
		}
		return P_0 - 1;
	}

	private IEnumerable<DisplayRow> EnumerateDisplayRows(int afterPosition, int throughPosition)
	{
		if (afterPosition >= throughPosition)
		{
			yield break;
		}

		int roundStart = GetRoundStartPosition(afterPosition + 1);
		while (roundStart < throughPosition)
		{
			int round = GetRoundAtPosition(roundStart + 1);
			int roundEnd = roundStart + 1;
			while (roundEnd < throughPosition && GetRoundAtPosition(roundEnd + 1) == round)
			{
				roundEnd++;
			}

			List<int> positions = GetOrderedPositions(roundStart, roundEnd);
			if (l98gd7JpBt8.Count > 0 && positions.Any(l98gd7JpBt8.ContainsKey))
			{
				var originalIndices = positions.Select((position, index) => (position, index))
					.ToDictionary(item => item.position, item => item.index);
				positions = positions.OrderBy(position => l98gd7JpBt8.TryGetValue(position, out var anchor)
						? originalIndices.GetValueOrDefault(anchor.Item1, originalIndices[position])
						: originalIndices[position])
					.ThenBy(position => l98gd7JpBt8.TryGetValue(position, out var anchor) ? (anchor.Item2 ? 1 : -1) : 0)
					.ToList();
			}

			int mine = FindSideDisplayIndex(positions, mine: true);
			int rival = FindSideDisplayIndex(positions, mine: false);
			for (int index = 0; index < positions.Count; index++)
			{
				int position = positions[index];
				if (position <= afterPosition) continue;
				int marker = index == mine ? GetDisplayOrderMarker(positions, round, index, rival, otherIsMine: false)
					: index == rival ? GetDisplayOrderMarker(positions, round, index, mine, otherIsMine: true) : 0;
				yield return new DisplayRow(position, marker);
			}
			roundStart = roundEnd;
		}
	}
	internal void mmLgJTr71sY(ContinuationEffectNotice P_0, BattleState P_1, CombatCatalog? cat)
	{
		CallbackScope200_0 callbackScope200_ = new CallbackScope200_0();
		callbackScope200_.PaXEEgGgxJa = this;
		callbackScope200_.FDfEEHoy0Ov = P_0;
		lGggY6wYoNj?.qU9EgnN4I9M();
		PXCgJqgJx47();
		lock (JU8gd5VKl40)
		{
			CallbackScope200_1 CS_0024_003C_003E8__locals14 = new CallbackScope200_1();
			CS_0024_003C_003E8__locals14.cSsEEuA03xd = callbackScope200_;
			int num = cKugdJbOAyp;
			RenderContinuationEffect(CS_0024_003C_003E8__locals14.cSsEEuA03xd.FDfEEHoy0Ov, P_1, cat);
			bool mine = CS_0024_003C_003E8__locals14.cSsEEuA03xd.FDfEEHoy0Ov.OwnerUin == P_1.MyUin;
			if (cKugdJbOAyp != num + 1)
			{
				return;
			}
			SpiritState spiritState = P_1.ActiveOf(mine);
			if (spiritState == null || spiritState.Died || spiritState.Index != CS_0024_003C_003E8__locals14.cSsEEuA03xd.FDfEEHoy0Ov.SourceIndex)
			{
				return;
			}
			CS_0024_003C_003E8__locals14.KB1EEEhOTOq = spiritState.QCogiQBbtDU(CS_0024_003C_003E8__locals14.cSsEEuA03xd.FDfEEHoy0Ov.SkillId);
			if (CS_0024_003C_003E8__locals14.KB1EEEhOTOq < 0)
			{
				return;
			}
			int[] array = GetOrderedPositions(GetRoundStartPosition(cKugdJbOAyp), num).Where(delegate(int position)
			{
				if (CS_0024_003C_003E8__locals14.cSsEEuA03xd.PaXEEgGgxJa.HdBgdFGTprY.TryGetValue(position, out var value))
				{
					SettlementSource? settlementSource = value.Item2.KM2Ey6fKkmi();
					if (settlementSource.HasValue)
					{
						SettlementSource valueOrDefault = settlementSource.GetValueOrDefault();
						if (valueOrDefault.KWbEyqdu37k() == CS_0024_003C_003E8__locals14.cSsEEuA03xd.FDfEEHoy0Ov.OwnerUin)
						{
							return valueOrDefault.PXnEyjd3uNa() == CS_0024_003C_003E8__locals14.cSsEEuA03xd.FDfEEHoy0Ov.SourceIndex;
						}
					}
				}
				return false;
			}).ToArray();
			int num2 = Array.FindLastIndex(array, (int position) => CS_0024_003C_003E8__locals14.cSsEEuA03xd.PaXEEgGgxJa.HdBgdFGTprY[position].Item2.V4dEy0VNs84());
			int num3 = array.Skip(num2 + 1).FirstOrDefault((int position) => CS_0024_003C_003E8__locals14.cSsEEuA03xd.PaXEEgGgxJa.HdBgdFGTprY[position].Item2.PccEySEaJ4i() > CS_0024_003C_003E8__locals14.KB1EEEhOTOq && !CS_0024_003C_003E8__locals14.cSsEEuA03xd.PaXEEgGgxJa.HdBgdFGTprY[position].Item2.OrpEy8uN5Qd());
			if (num3 > 0)
			{
				l98gd7JpBt8[cKugdJbOAyp] = (num3, false);
			}
			else if (array.Length != 0)
			{
				l98gd7JpBt8[cKugdJbOAyp] = (array[^1], true);
			}
		}
	}

	private List<int> GetOrderedPositions(int P_0, int P_1)
	{
		(int, OrderSlot) value = default((int, OrderSlot));
		(int, OrderSlot) value2 = default((int, OrderSlot));
		Unsafe.NullRef<(byte, bool)>();
		CallbackScope201_0 callbackScope201_ = new CallbackScope201_0();
		callbackScope201_.lvNEE5iSgmR = this;
		callbackScope201_.ec4EErXVXV6 = new List<int>(P_1 - P_0);
		callbackScope201_.w0AEEchcnic = P_0 + 1;
		callbackScope201_.WykEELRj9nZ = default((byte, bool));
		callbackScope201_.vAIEE8k6OWC = default((byte, bool));
		for (int i = callbackScope201_.w0AEEchcnic; i <= P_1; i++)
		{
			if (HdBgdFGTprY.TryGetValue(i, out value))
			{
				SettlementSource? settlementSource = value.Item2.KM2Ey6fKkmi();
				if (settlementSource.HasValue)
				{
					SettlementSource valueOrDefault = settlementSource.GetValueOrDefault();
					if (!value.Item2.PsJEyr8sLlW())
					{
						ref(byte, bool) reference = ref !value.Item2.PsiEbfo4O1N() ? ref callbackScope201_.vAIEE8k6OWC : ref callbackScope201_.WykEELRj9nZ;
						if (reference.Item1 != 0 && (reference.Item1 != valueOrDefault.PXnEyjd3uNa() || (reference.Item2 && value.Item2.V4dEy0VNs84())))
						{
							callbackScope201_.zD6EEKmbgkt(i);
						}
						reference = (valueOrDefault.PXnEyjd3uNa(), reference.Item2 || value.Item2.V4dEy0VNs84());
						continue;
					}
				}
			}
			callbackScope201_.zD6EEKmbgkt(i);
			callbackScope201_.ec4EErXVXV6.Add(i);
			callbackScope201_.w0AEEchcnic = i + 1;
		}
		callbackScope201_.zD6EEKmbgkt(P_1 + 1);
		int num = 0;
		SettlementSource? settlementSource2 = null;
		for (int num2 = 0; num2 <= callbackScope201_.ec4EErXVXV6.Count; num2++)
		{
			SettlementSource? settlementSource3;
			if (num2 < callbackScope201_.ec4EErXVXV6.Count && HdBgdFGTprY.TryGetValue(callbackScope201_.ec4EErXVXV6[num2], out value2))
			{
				OrderSlot item = value2.Item2;
				if (!item.V4dEy0VNs84() && !item.OrpEy8uN5Qd() && item.PccEySEaJ4i() >= 0)
				{
					settlementSource3 = value2.Item2.KM2Ey6fKkmi();
					goto IL_02a7;
				}
			}
			settlementSource3 = null;
			goto IL_02a7;
			IL_02a7:
			SettlementSource? settlementSource4 = settlementSource3;
			if (!settlementSource4.HasValue || settlementSource2?.KWbEyqdu37k() != settlementSource4.Value.KWbEyqdu37k() || settlementSource2.Value.PXnEyjd3uNa() != settlementSource4.Value.PXnEyjd3uNa())
			{
				callbackScope201_.RxHEESwrDtI(num, num2);
				int num3 = ((!settlementSource4.HasValue) ? (num2 + 1) : num2);
				num = num3;
			}
			settlementSource2 = settlementSource4;
		}
		return callbackScope201_.ec4EErXVXV6;
	}

	public BattleBroadcast()
	{
		qM9gdSBrRj7 = new List<string>();
		hw6gdxff2MT = new List<int>();
		elrgdcbu7Ax = new List<LineFormat>();
		ulAgdrBErY8 = new List<(int, string)>();
		JU8gd5VKl40 = new object();
		this.Rival = "";
		gYZgdeI2RYe = true;
		VkNgdiU6tFV = new Dictionary<(int, bool), LineVisibilityState>();
		HdBgdFGTprY = new Dictionary<int, (int, OrderSlot)>();
		l98gd7JpBt8 = new Dictionary<int, (int, bool)>();
		BQ2gdn2xi5C = new Dictionary<(int, bool), int>();
		HkEgd3STiFE = new Dictionary<(bool, int), byte>();
		t2SgdV1yspD = new Dictionary<(bool, int), int>();
		hVUgdllhNCv = new HashSet<(uint, uint, byte)>();
		zW8gdIR25pu = new Dictionary<(uint, byte, uint), (uint, int)>();
		XZXgdWLR6WX = new Dictionary<(uint, byte, uint), (uint, int, bool)>();
		BaqgdqEDMKQ = new HashSet<(uint, SettlementSource)>();
		NT3gdvGWXNK = new HashSet<(uint, SettlementSource)>();
		YgbgdB0ZY1p = new HashSet<(uint, SettlementSource, string)>();
		Wshgdjd8mNL = new Queue<(uint, SettlementSource?, Action<bool>)>();
		WQQgdUr063h = new HashSet<(uint, byte, uint, uint)>();
		FLQgdmtLRHh = new ImplicitContinuationTracker();
		Y0IgdCP6pqE = new HashSet<(uint, uint, byte, uint)>();
		VSygdhokWgG = new HashSet<(uint, uint, byte, byte)>();
		NuagdXH9FuI = new HashSet<(uint, uint, byte, uint)>();
		fW2gdRDhyB3 = new HashSet<(uint, uint, byte, uint)>();
		fd4gdQGNnEf = new HashSet<(uint, uint, byte, uint)>();
		rHAgdNJfGRm = new HashSet<(uint, uint, byte, uint)>();
		Rwwgd2Oh4qP = new HashSet<(uint, uint, byte, uint)>();
		xUagd9kEb4f = new HashSet<(uint, uint, byte, uint)>();
		bKxgdkQNcqO = new Dictionary<(uint, byte, uint), GuardState>();
		bXrgdsWqKdS = new HashSet<uint>();
		eL0gYbU3TDi = new List<GuardLine>();
		this.ShowGuard = true;
		this.ShowHits = true;
		FGFgYM5n9to = new Dictionary<(bool, byte, byte), bool>();
	}

	static BattleBroadcast()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		D0qgdo4wihB = new Regex("(?:陷入|携带|(?<=”))[\\[【](?<names>[^\\[\\]【】\\r\\n]+)[\\]】](?=状态(?:生效。)?$|异常，请留意）|[；）])|（携带(?<names>[\\p{L}、]+)异常）$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		NKQgdMPOLtR = new Regex("^(?:\\[Round-[0-9]+\\] )?\\[抓瞎\\] .+[\\[【][^\\]】]+[\\]】]剩余(?<number>[0-9]+)(?:次|回合)(?:，限制结束)?$", RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}

	[CompilerGenerated]
	private void znEgJ1a1twt(uint P_0, byte P_1, byte? P_2, ref CallbackScope124_0 P_3)
	{
		if (!P_2.HasValue || P_1 == 0 || (P_0 != P_3.fTjEHfy9ZRh.MyUin && P_0 != P_3.fTjEHfy9ZRh.RivalUin) || P_3.fTjEHfy9ZRh.HolyLocked(P_0))
		{
			return;
		}
		bool flag = P_0 == P_3.fTjEHfy9ZRh.MyUin;
		(bool, int) key = (flag, P_1);
		if (t2SgdV1yspD.ContainsKey(key))
		{
			return;
		}
		byte valueOrDefault = HkEgd3STiFE.GetValueOrDefault(key);
		HkEgd3STiFE[key] = P_2.Value;
		if (P_3.qAJE0bVdH9R.nB1gYFnX8UE() && P_0 == P_3.qAJE0bVdH9R.TargetUin && P_2 == byte.MaxValue)
		{
			t2SgdV1yspD[key] = P_3.qAJE0bVdH9R.CasterIndex;
		}
		if (P_2.Value != 0 && valueOrDefault == 0)
		{
			List<SpiritState> list = (flag ? P_3.fTjEHfy9ZRh.MySpirits : P_3.fTjEHfy9ZRh.RivalSpirits);
			SpiritState spiritState = BattleState.Find(list, P_1);
			if (spiritState != null && !spiritState.Died)
			{
				VEcgJ6mN8PS(P_3.qAJE0bVdH9R.Round);
				x5ugJlovymJ($"{(flag ? "我方" : "对方")}·{kGSgJnJH2ak(list, P_1, P_3.C2WE0yieIKp)} {T6WgJPZtDGb(P_2.Value)}");
			}
		}
	}

	[CompilerGenerated]
	internal static string CDNgJfbIbKQ(SpiritState? pet)
	{
		if (pet != null && !pet.Died)
		{
			GuardState guardState = (from g in pet.Guards
				where !g.Permanent && g.Scope != "NonControl"
				orderby g.CountdownUnknown descending, g.Turns descending
				select g).FirstOrDefault();
			if (guardState != null)
			{
				return ControlGuard.DurationLabel(guardState);
			}
			return "无";
		}
		return "无";
	}

	[CompilerGenerated]
	internal static string IKUgJzVWl9a(string P_0)
	{
		bool flag;
		switch (P_0)
		{
		default:
			flag = false;
			break;
		case "永久":
		case "未定":
		case "无":
			flag = true;
			break;
		}
		if (!flag)
		{
			return P_0 + "回合";
		}
		return P_0;
	}

	[CompilerGenerated]
	private void SD9gdbPoZN3(bool P_0, ReportOrderingState P_1, ref CallbackScope190_0 P_2)
	{
		SpiritState spiritState = P_2.SW2E0ZThKLS.ActiveOf(P_0);
		P_1.DsdEgUAMksf = spiritState != null && spiritState.Id != 0 && !spiritState.Died && spiritState.Index == P_1.cLtEgW4GrkT;
		P_1.j4ZEgjEKTUG = (sMggJj3UNbZ(spiritState) ? spiritState.SealTurns : 0);
		if (P_1.j4ZEgjEKTUG > 0 && spiritState.SealStartRound == P_2.uwNE0UAm4i5.ItAEgX2Hmdi)
		{
			P_1.JNxEgZGQXnj = (byte)spiritState.Index;
		}
		if (!P_0 && (c0UgJByBxNo(spiritState) || (spiritState != null && spiritState.SealTurns > 0) || !P_1.DsdEgUAMksf))
		{
			P_2.uwNE0UAm4i5.Ad0EgfDOEBF = false;
		}
		if (!P_1.DsdEgUAMksf)
		{
			return;
		}
		foreach (BuffInfo item in spiritState.Buffs.Where((BuffInfo b) => qwMgJZgquSr(b.Id)))
		{
			(bool, byte, byte) tuple = (P_0, (byte)spiritState.Index, item.Id);
			if (!P_2.uwNE0UAm4i5.QBOEg9o9VKK.Contains(tuple) && P_2.uwNE0UAm4i5.OA0EgNsO6P7.TryAdd(tuple, (ReportOrderingKind)2))
			{
				P_2.uwNE0UAm4i5.aDeEg2JxMDp[tuple] = FGFgYM5n9to.GetValueOrDefault(tuple, !P_0);
			}
		}
	}

	[CompilerGenerated]
	private string NPUgdySKP4t(byte P_0, ref CallbackScope195_0 P_1)
	{
		return $"{(P_1.A7eE0Qynxor ? "我方" : "对方")}{P_0}宠“{kGSgJnJH2ak(P_1.SQ8E0NjZPjS, P_0, P_1.R00E02D48L7)}”";
	}

	[CompilerGenerated]
	private bool Dl0gdgoLl2R(byte P_0, ref CallbackScope195_0 P_1)
	{
		if (!P_1.QVAE09k06Rs.pg5EgAfUCyF.Contains((P_1.A7eE0Qynxor, P_0)))
		{
			if (P_1.xLKE0kHZEwj)
			{
				return BattleState.Find(P_1.SQ8E0NjZPjS, P_0)?.Died ?? false;
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void TPkgdHOggqU(byte P_0, string P_1, ReportOrderingState P_2, ref CallbackScope195_0 P_3)
	{
		VEcgJ6mN8PS(P_3.QVAE09k06Rs.ItAEgX2Hmdi);
		FapgJW8gcMS((int)P_3.QVAE09k06Rs.ItAEgX2Hmdi, NPUgdySKP4t(P_0, ref P_3) + P_1, P_2: true, BattleReportSections.Status, default(TextRange), default(TextRange), P_6: false, null, P_2.nOMEgB45quk);
		P_3.VxoE0s2Fm8P = true;
	}

	[CompilerGenerated]
	private int s0ugd05Ymll(int P_0)
	{
		if (!l98gd7JpBt8.TryGetValue(P_0, out var value))
		{
			return 0;
		}
		if (!value.Item2)
		{
			return -1;
		}
		return 1;
	}

	private int FindSideDisplayIndex(List<int> positions, bool mine)
	{
		int first = -1;
		for (int index = 0; index < positions.Count; index++)
		{
			if (!HdBgdFGTprY.TryGetValue(positions[index], out var entry) || entry.Item2.PsiEbfo4O1N() != mine)
				continue;
			if (entry.Item2.V4dEy0VNs84()) return index;
			if (first < 0) first = index;
		}
		return first;
	}

	private int GetDisplayOrderMarker(List<int> positions, int round, int index, int otherIndex, bool otherIsMine)
	{
		if (otherIndex < 0 && !HdBgdFGTprY[positions[index]].Item2.V4dEy0VNs84()
			&& BQ2gdn2xi5C.TryGetValue((round, otherIsMine), out int otherPosition))
		{
			otherIndex = positions.IndexOf(otherPosition);
		}
		return otherIndex >= 0 && index >= otherIndex ? 2 : 1;
	}
}

