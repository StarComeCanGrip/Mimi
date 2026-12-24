using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class GuardLifecycleMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint Yd6EXKpciLq = P_0;

		[CompilerGenerated]
		private byte Bo9EXPZ9vVI = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint nmaEXyjJepU()
		{
			return Yd6EXKpciLq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UcIEXgFQtJT(uint P_0)
		{
			Yd6EXKpciLq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte A1XEX0qs83g()
		{
			return Bo9EXPZ9vVI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void WayEXE9g3sm(byte P_0)
		{
			Bo9EXPZ9vVI = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (Y3iEhzrrdtf(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Y3iEhzrrdtf(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(nmaEXyjJepU().ToString());
			P_0.Append(", Index = ");
			P_0.Append(A1XEX0qs83g().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Pet P_0, Pet P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Pet P_0, Pet P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(Yd6EXKpciLq) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(Bo9EXPZ9vVI);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Pet)
			{
				return Equals((Pet)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Pet P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(Yd6EXKpciLq, P_0.Yd6EXKpciLq))
			{
				return EqualityComparer<byte>.Default.Equals(Bo9EXPZ9vVI, P_0.Bo9EXPZ9vVI);
			}
			return false;
		}

		[CompilerGenerated]
		public void dXCEXbKn36g(out uint P_0, out byte P_1)
		{
			P_0 = nmaEXyjJepU();
			P_1 = A1XEX0qs83g();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Permanent : IEquatable<Permanent>
	{
		[CompilerGenerated]
		private uint cvIEXDiviDL;

		[CompilerGenerated]
		private string eqhEXJBcAec;

		[CompilerGenerated]
		private Type n9AEXxvNA8H
		{
			[CompilerGenerated]
			get
			{
				return typeof(Permanent);
			}
		}

		public Permanent(uint P_0, string P_1)
		{
			cvIEXDiviDL = P_0;
			eqhEXJBcAec = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint yYcEXc2Jest()
		{
			return cvIEXDiviDL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mjiEXrpxMPA(uint P_0)
		{
			cvIEXDiviDL = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string MfnEXLFK4AK()
		{
			return eqhEXJBcAec;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gLpEX8DRmwS(string P_0)
		{
			eqhEXJBcAec = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Permanent");
			stringBuilder.Append(" { ");
			if (uClEX6Tj8XN(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool uClEX6Tj8XN(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Skill = ");
			P_0.Append(yYcEXc2Jest().ToString());
			P_0.Append(", Scope = ");
			P_0.Append((object?)MfnEXLFK4AK());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Permanent? P_0, Permanent? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Permanent? P_0, Permanent? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(n9AEXxvNA8H) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(cvIEXDiviDL)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(eqhEXJBcAec);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Permanent);
		}

		[CompilerGenerated]
		public bool Equals(Permanent? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && n9AEXxvNA8H == P_0.n9AEXxvNA8H && EqualityComparer<uint>.Default.Equals(cvIEXDiviDL, P_0.cvIEXDiviDL))
				{
					return EqualityComparer<string>.Default.Equals(eqhEXJBcAec, P_0.eqhEXJBcAec);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Permanent P4wEXoPFsAT()
		{
			return new Permanent(this);
		}

		[CompilerGenerated]
		private Permanent(Permanent P_0)
		{
			cvIEXDiviDL = P_0.cvIEXDiviDL;
			eqhEXJBcAec = P_0.eqhEXJBcAec;
		}

		[CompilerGenerated]
		public void uijEXMHaZl0(out uint P_0, out string P_1)
		{
			P_0 = yYcEXc2Jest();
			P_1 = MfnEXLFK4AK();
		}

		static Permanent()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Entry : IEquatable<Entry>
	{
		[CompilerGenerated]
		private byte wjMEXZVrMsK;

		[CompilerGenerated]
		private byte AAQEXUc3bVl;

		[CompilerGenerated]
		private uint yV4EXmCrKbT;

		[CompilerGenerated]
		private int? p0oEXtdhtPp;

		[CompilerGenerated]
		private Type FnxEXF5ty5P
		{
			[CompilerGenerated]
			get
			{
				return typeof(Entry);
			}
		}

		public Entry(byte P_0, byte P_1, uint P_2, int? P_3)
		{
			wjMEXZVrMsK = P_0;
			AAQEXUc3bVl = P_1;
			yV4EXmCrKbT = P_2;
			p0oEXtdhtPp = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte FbvEX7Cktfk()
		{
			return wjMEXZVrMsK;
		}

		[SpecialName]
		[CompilerGenerated]
		public void nYjEXnrjT1p(byte P_0)
		{
			wjMEXZVrMsK = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte nmEEX3yg1Nn()
		{
			return AAQEXUc3bVl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SPCEXVUQhTy(byte P_0)
		{
			AAQEXUc3bVl = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint Gn5EXI8c2Z3()
		{
			return yV4EXmCrKbT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Ju6EXWphu1V(uint P_0)
		{
			yV4EXmCrKbT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? e0KEXvlQQqe()
		{
			return p0oEXtdhtPp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void n5QEXBKsoBm(int? P_0)
		{
			p0oEXtdhtPp = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Entry");
			stringBuilder.Append(" { ");
			if (I6PEXYDl6IQ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool I6PEXYDl6IQ(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("From = ");
			P_0.Append(FbvEX7Cktfk().ToString());
			P_0.Append(", To = ");
			P_0.Append(nmEEX3yg1Nn().ToString());
			P_0.Append(", Round = ");
			P_0.Append(Gn5EXI8c2Z3().ToString());
			P_0.Append(", Count = ");
			P_0.Append(e0KEXvlQQqe().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Entry? P_0, Entry? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Entry? P_0, Entry? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(FnxEXF5ty5P) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(wjMEXZVrMsK)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(AAQEXUc3bVl)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(yV4EXmCrKbT)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(p0oEXtdhtPp);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Entry);
		}

		[CompilerGenerated]
		public bool Equals(Entry? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && FnxEXF5ty5P == P_0.FnxEXF5ty5P && EqualityComparer<byte>.Default.Equals(wjMEXZVrMsK, P_0.wjMEXZVrMsK) && EqualityComparer<byte>.Default.Equals(AAQEXUc3bVl, P_0.AAQEXUc3bVl) && EqualityComparer<uint>.Default.Equals(yV4EXmCrKbT, P_0.yV4EXmCrKbT))
				{
					return EqualityComparer<int?>.Default.Equals(p0oEXtdhtPp, P_0.p0oEXtdhtPp);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Entry fxuEX4s26ZN()
		{
			return new Entry(this);
		}

		[CompilerGenerated]
		private Entry(Entry P_0)
		{
			wjMEXZVrMsK = P_0.wjMEXZVrMsK;
			AAQEXUc3bVl = P_0.AAQEXUc3bVl;
			yV4EXmCrKbT = P_0.yV4EXmCrKbT;
			p0oEXtdhtPp = P_0.p0oEXtdhtPp;
		}

		[CompilerGenerated]
		public void JkPEXeMcsyc(out byte P_0, out byte P_1, out uint P_2, out int? P_3)
		{
			P_0 = FbvEX7Cktfk();
			P_1 = nmEEX3yg1Nn();
			P_2 = Gn5EXI8c2Z3();
			P_3 = e0KEXvlQQqe();
		}

		static Entry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Grant : IEquatable<Grant>
	{

		[CompilerGenerated]
		private Type J00EXQqVrFV
		{
			[CompilerGenerated]
			get
			{
				return typeof(Grant);
			}
		}

		public uint Source { get; init; }

		[CompilerGenerated]
		private uint GnpEXflU7PH;

		[CompilerGenerated]
		private int qVcEXzt2jGL;

		public Grant(uint P_0, uint P_1, int P_2 = 1)
		{
			this.Source = P_0;
			GnpEXflU7PH = P_1;
			qVcEXzt2jGL = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint tHGEX9ikNqh()
		{
			return GnpEXflU7PH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fudEXkcAy1g(uint P_0)
		{
			GnpEXflU7PH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int RNIEXsLEJKB()
		{
			return qVcEXzt2jGL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SGuEXTaGmN9(int P_0)
		{
			qVcEXzt2jGL = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Grant");
			stringBuilder.Append(" { ");
			if (h9pEXCygdZh(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool h9pEXCygdZh(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", AppliedRound = ");
			P_0.Append(tHGEX9ikNqh().ToString());
			P_0.Append(", Turns = ");
			P_0.Append(RNIEXsLEJKB().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Grant? P_0, Grant? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Grant? P_0, Grant? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(J00EXQqVrFV) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(GnpEXflU7PH)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(qVcEXzt2jGL);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Grant);
		}

		[CompilerGenerated]
		public bool Equals(Grant? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && J00EXQqVrFV == P_0.J00EXQqVrFV && EqualityComparer<uint>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<uint>.Default.Equals(GnpEXflU7PH, P_0.GnpEXflU7PH))
				{
					return EqualityComparer<int>.Default.Equals(qVcEXzt2jGL, P_0.qVcEXzt2jGL);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Grant mAvEXhg0ix0()
		{
			return new Grant(this);
		}

		[CompilerGenerated]
		private Grant(Grant P_0)
		{
			this.Source = P_0.Source;
			GnpEXflU7PH = P_0.GnpEXflU7PH;
			qVcEXzt2jGL = P_0.qVcEXzt2jGL;
		}

		[CompilerGenerated]
		public void ummEXXnVb4r(out uint P_0, out uint P_1, out int P_2)
		{
			P_0 = Source;
			P_1 = tHGEX9ikNqh();
			P_2 = RNIEXsLEJKB();
		}

		static Grant()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Window : IEquatable<Window>
	{
		[CompilerGenerated]
		private uint jjNERMYAUif;

		[CompilerGenerated]
		private uint hO2ERSIWbIy;

		[CompilerGenerated]
		private Type TMlERE3702q
		{
			[CompilerGenerated]
			get
			{
				return typeof(Window);
			}
		}

		public Window(uint P_0, uint P_1)
		{
			jjNERMYAUif = P_0;
			hO2ERSIWbIy = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint n4lERudadS1()
		{
			return jjNERMYAUif;
		}

		[SpecialName]
		[CompilerGenerated]
		public void KSXERKi6jKf(uint P_0)
		{
			jjNERMYAUif = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint wxfERGe8OxV()
		{
			return hO2ERSIWbIy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void RhgER62jOne(uint P_0)
		{
			hO2ERSIWbIy = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Window");
			stringBuilder.Append(" { ");
			if (YSxERy6P7gR(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool YSxERy6P7gR(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("First = ");
			P_0.Append(n4lERudadS1().ToString());
			P_0.Append(", Last = ");
			P_0.Append(wxfERGe8OxV().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Window? P_0, Window? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Window? P_0, Window? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(TMlERE3702q) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(jjNERMYAUif)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(hO2ERSIWbIy);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Window);
		}

		[CompilerGenerated]
		public bool Equals(Window? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && TMlERE3702q == P_0.TMlERE3702q && EqualityComparer<uint>.Default.Equals(jjNERMYAUif, P_0.jjNERMYAUif))
				{
					return EqualityComparer<uint>.Default.Equals(hO2ERSIWbIy, P_0.hO2ERSIWbIy);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Window K0GERgIQONc()
		{
			return new Window(this);
		}

		[CompilerGenerated]
		private Window(Window P_0)
		{
			jjNERMYAUif = P_0.jjNERMYAUif;
			hO2ERSIWbIy = P_0.hO2ERSIWbIy;
		}

		[CompilerGenerated]
		public void TYrERHJYXIi(out uint P_0, out uint P_1)
		{
			P_0 = n4lERudadS1();
			P_1 = wxfERGe8OxV();
		}

		static Window()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class BarrierEntry : IEquatable<BarrierEntry>
	{
		[CompilerGenerated]
		private uint Y9jEReJu9sF;

		[CompilerGenerated]
		private bool vlMERiJc8EX;

		[CompilerGenerated]
		private Type U6tER8MInSN
		{
			[CompilerGenerated]
			get
			{
				return typeof(BarrierEntry);
			}
		}

		public BarrierEntry(uint P_0, bool P_1)
		{
			Y9jEReJu9sF = P_0;
			vlMERiJc8EX = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint DvJERORE2eu()
		{
			return Y9jEReJu9sF;
		}

		[SpecialName]
		[CompilerGenerated]
		public void wFMERDGcbdp(uint P_0)
		{
			Y9jEReJu9sF = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool RG8ERdCaFyJ()
		{
			return vlMERiJc8EX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void LabERYcbnew(bool P_0)
		{
			vlMERiJc8EX = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BarrierEntry");
			stringBuilder.Append(" { ");
			if (cqZERc7ELUO(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool cqZERc7ELUO(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Last = ");
			P_0.Append(DvJERORE2eu().ToString());
			P_0.Append(", TimingUnknown = ");
			P_0.Append(RG8ERdCaFyJ().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(BarrierEntry? P_0, BarrierEntry? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(BarrierEntry? P_0, BarrierEntry? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(U6tER8MInSN) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Y9jEReJu9sF)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vlMERiJc8EX);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as BarrierEntry);
		}

		[CompilerGenerated]
		public bool Equals(BarrierEntry? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && U6tER8MInSN == P_0.U6tER8MInSN && EqualityComparer<uint>.Default.Equals(Y9jEReJu9sF, P_0.Y9jEReJu9sF))
				{
					return EqualityComparer<bool>.Default.Equals(vlMERiJc8EX, P_0.vlMERiJc8EX);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public BarrierEntry Q8NERrRZLeV()
		{
			return new BarrierEntry(this);
		}

		[CompilerGenerated]
		private BarrierEntry(BarrierEntry P_0)
		{
			Y9jEReJu9sF = P_0.Y9jEReJu9sF;
			vlMERiJc8EX = P_0.vlMERiJc8EX;
		}

		[CompilerGenerated]
		public void TMkER5aRYOD(out uint P_0, out bool P_1)
		{
			P_0 = DvJERORE2eu();
			P_1 = RG8ERdCaFyJ();
		}

		static BarrierEntry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_0
	{
		public Pet KeYERvSRDKB;

		static CallbackScope54_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public Pet PpKERtcdn2H;

		public int R96ERwJ8AJe;

		public int qQUERCNMsBK;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope57_0
	{
		public uint fWOERXWTb8p;

		static CallbackScope57_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope59_0
	{
		public Pet M9VERNxllxT;

		public GuardLifecycleMechanics p0IER27bW4q;

		static CallbackScope59_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class PetsIterator : IEnumerable<(Pet Pet, SpiritState Spirit)>, IEnumerable, IEnumerator<(Pet Pet, SpiritState Spirit)>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private (Pet Pet, SpiritState Spirit) _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public GuardLifecycleMechanics _003C_003E4__this;

		private List<SpiritState>.Enumerator _003C_003E7__wrap1;

		(Pet Pet, SpiritState Spirit) IEnumerator<(Pet Pet, SpiritState Spirit)>.Current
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
		public PetsIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			case -2:
			case -1:
			case 0:
				break;
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					_003C_003Em__Finally2();
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				GuardLifecycleMechanics guardLifecycleMechanics = _003C_003E4__this;
				SpiritState current;
				SpiritState current2;
				switch (num)
				{
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = guardLifecycleMechanics.U7igAl2SSha.MySpirits.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0074;
				default:
					return false;
				case 2:
					_003C_003E1__state = -4;
					goto IL_0150;
				case 1:
					{
						_003C_003E1__state = -3;
						goto IL_0074;
					}
					IL_0074:
					if (!_003C_003E7__wrap1.MoveNext())
					{
						_003C_003Em__Finally1();
						_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
						_003C_003E7__wrap1 = guardLifecycleMechanics.U7igAl2SSha.RivalSpirits.GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_0150;
					}
					current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = (Pet: new Pet(guardLifecycleMechanics.U7igAl2SSha.MyUin, (byte)current.Index), Spirit: current);
					_003C_003E1__state = 1;
					return true;
					IL_0150:
					if (!_003C_003E7__wrap1.MoveNext())
					{
						_003C_003Em__Finally2();
						_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
						return false;
					}
					current2 = _003C_003E7__wrap1.Current;
					_003C_003E2__current = (Pet: new Pet(guardLifecycleMechanics.U7igAl2SSha.RivalUin, (byte)current2.Index), Spirit: current2);
					_003C_003E1__state = 2;
					return true;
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
			((IDisposable)_003C_003E7__wrap1).Dispose();
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<(Pet Pet, SpiritState Spirit)> IEnumerable<(Pet Pet, SpiritState Spirit)>.GetEnumerator()
		{
			PetsIterator result;
			if (_003C_003E1__state != -2 || _003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
			{
				result = new PetsIterator(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			else
			{
				_003C_003E1__state = 0;
				result = this;
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<(Pet, SpiritState)>)this).GetEnumerator();
		}

		static PetsIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel U7igAl2SSha;

	public const uint EarthEntrySource = 2147486084u;

	public const uint SoulPassiveSource = 2147487641u;

	public const uint BarrierEntrySource = 2147549310u;

	private readonly Dictionary<Pet, Permanent> gWWgAI1Innr;

	private readonly Dictionary<Pet, int?> jDXgAWct8GP;

	private readonly Dictionary<uint, Pet> yAwgAqpDRPg;

	private readonly Dictionary<Pet, Grant> NhEgAvUfo9d;

	private readonly Dictionary<uint, Entry> msQgABswVW6;

	private readonly Dictionary<uint, byte> sw3gAjb8rjr;

	private readonly Dictionary<Pet, int> r8hgAZ5Tyqv;

	private readonly Dictionary<Pet, byte[]> DuvgAUZlLun;

	private readonly Dictionary<Pet, int?> wFRgAm76gh2;

	private readonly Dictionary<Pet, uint> NSrgAt7WH7d;

	private readonly Dictionary<(Pet, uint), Window> MkDgAwnwwMl;

	private readonly HashSet<Pet> er1gACPujbV;

	private readonly HashSet<Pet> lDXgAhJyexf;

	private readonly HashSet<Pet> NpxgAXy7ZCR;

	private readonly HashSet<Pet> qe1gARXWwLn;

	private readonly Dictionary<Pet, BarrierEntry> GabgAQ6vVgY;

	private readonly HashSet<uint> QMjgAN4hBOe;

	private readonly HashSet<string> VVDgA2utpCr;

	private uint mvRgA9vIHED;

	private uint MmdgAkHgHsT;

	private bool zJ2gAp8BJ2K;

	private int QFFgAsehWci;

	public Func<uint, int, uint, bool>? ConfirmedPrimary { get; set; }

	public Func<uint, int, uint, bool>? ConfirmedPrimaryAttempt { get; set; }

	public Func<uint, bool?>? FirstActor { get; set; }

	public GuardLifecycleMechanics(CombatModel model)
	{
		U7igAl2SSha = model;
		gWWgAI1Innr = new Dictionary<Pet, Permanent>();
		jDXgAWct8GP = new Dictionary<Pet, int?>();
		yAwgAqpDRPg = new Dictionary<uint, Pet>();
		NhEgAvUfo9d = new Dictionary<Pet, Grant>();
		msQgABswVW6 = new Dictionary<uint, Entry>();
		sw3gAjb8rjr = new Dictionary<uint, byte>();
		r8hgAZ5Tyqv = new Dictionary<Pet, int>();
		DuvgAUZlLun = new Dictionary<Pet, byte[]>();
		wFRgAm76gh2 = new Dictionary<Pet, int?>();
		NSrgAt7WH7d = new Dictionary<Pet, uint>();
		MkDgAwnwwMl = new Dictionary<(Pet, uint), Window>();
		er1gACPujbV = new HashSet<Pet>();
		lDXgAhJyexf = new HashSet<Pet>();
		NpxgAXy7ZCR = new HashSet<Pet>();
		qe1gARXWwLn = new HashSet<Pet>();
		GabgAQ6vVgY = new Dictionary<Pet, BarrierEntry>();
		QMjgAN4hBOe = new HashSet<uint>();
		VVDgA2utpCr = new HashSet<string>(StringComparer.Ordinal);
	}

	private List<SpiritState>? mqXgA8b22Ae(uint P_0)
	{
		if (P_0 != U7igAl2SSha.MyUin)
		{
			if (P_0 != U7igAl2SSha.RivalUin)
			{
				return null;
			}
			return U7igAl2SSha.RivalSpirits;
		}
		return U7igAl2SSha.MySpirits;
	}

	private SpiritState? BZDgAOG0sNs(Pet P_0)
	{
		List<SpiritState> list = mqXgA8b22Ae(P_0.nmaEXyjJepU());
		if (list == null)
		{
			return null;
		}
		return BattleState.Find(list, P_0.A1XEX0qs83g());
	}

	[IteratorStateMachine(typeof(PetsIterator))]
	private IEnumerable<(Pet, SpiritState)> jhCgADr1Dx3()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new PetsIterator(-2)
		{
			_003C_003E4__this = this
		};
	}

	private static string? pFhgAJ1HbpR(uint P_0)
	{
		string result;
		if (P_0 <= 2061)
		{
			if (P_0 <= 1419)
			{
				if (P_0 == 1406 || P_0 == 1419)
				{
					goto IL_00f5;
				}
			}
			else
			{
				if (P_0 == 1914)
				{
					result = "ControlExceptConfusion";
					goto IL_0101;
				}
				if (P_0 == 2061)
				{
					goto IL_00ec;
				}
			}
		}
		else if (P_0 > 2416)
		{
			if (P_0 == 2557 || P_0 == 3001)
			{
				goto IL_00f5;
			}
			if (P_0 == 3309)
			{
				goto IL_00ec;
			}
		}
		else
		{
			if (P_0 == 2134)
			{
				goto IL_00f5;
			}
			if (P_0 == 2416)
			{
				goto IL_00ec;
			}
		}
		result = null;
		goto IL_0101;
		IL_00f5:
		result = "AllAbnormal";
		goto IL_0101;
		IL_00ec:
		result = "ControlOnly";
		goto IL_0101;
		IL_0101:
		return result;
	}

	private static bool VeigAdp0Gha(uint P_0)
	{
		if (P_0 > 2039)
		{
			if (P_0 == 2070 || P_0 == 2217 || P_0 == 2331)
			{
				goto IL_006f;
			}
		}
		else if (P_0 == 1760 || P_0 == 1894 || P_0 == 2039)
		{
			goto IL_006f;
		}
		return false;
		IL_006f:
		return true;
	}

	private static bool SQsgAY2JsAZ(AttackResInfo P_0)
	{
		if (!P_0.IsMiss && P_0.SuperformType == 0)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0) || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0)
				{
					return true;
				}
				SpiritProps proVars = f.ProVars;
				int num = (((object)proVars != null && proVars.Pa == 0 && proVars.Pd == 0 && proVars.Ma == 0 && proVars.Md == 0 && proVars.Ve == 0 && proVars.Sp == 0 && proVars.Dp == 0 && proVars.Crit == 0) ? 1 : 0);
				return num == 0;
			});
		}
		return true;
	}

	public void Reset()
	{
		foreach (Pet item in qe1gARXWwLn)
		{
			BZDgAOG0sNs(item)?.MIPgiXwUrC4(2147487641u);
		}
		foreach (Pet key in GabgAQ6vVgY.Keys)
		{
			BZDgAOG0sNs(key)?.MIPgiXwUrC4(2147549310u);
		}
		qe1gARXWwLn.Clear();
		GabgAQ6vVgY.Clear();
		foreach (Pet item2 in NpxgAXy7ZCR)
		{
			BZDgAOG0sNs(item2)?.MIPgiXwUrC4(2147486084u);
		}
		NpxgAXy7ZCR.Clear();
		gWWgAI1Innr.Clear();
		jDXgAWct8GP.Clear();
		yAwgAqpDRPg.Clear();
		NhEgAvUfo9d.Clear();
		msQgABswVW6.Clear();
		sw3gAjb8rjr.Clear();
		r8hgAZ5Tyqv.Clear();
		QMjgAN4hBOe.Clear();
		VVDgA2utpCr.Clear();
		DuvgAUZlLun.Clear();
		wFRgAm76gh2.Clear();
		NSrgAt7WH7d.Clear();
		MkDgAwnwwMl.Clear();
		er1gACPujbV.Clear();
		lDXgAhJyexf.Clear();
		mvRgA9vIHED = (MmdgAkHgHsT = 0u);
		zJ2gAp8BJ2K = U7igAl2SSha.Round == 0 && U7igAl2SSha.StartedAt != default(DateTime);
		QFFgAsehWci = U7igAl2SSha.State.WeatherId;
		sw3gAjb8rjr[U7igAl2SSha.MyUin] = (byte)U7igAl2SSha.MyActiveIndex;
		sw3gAjb8rjr[U7igAl2SSha.RivalUin] = (byte)U7igAl2SSha.RivalActiveIndex;
		foreach (var (pet, spiritState) in jhCgADr1Dx3())
		{
			r8hgAZ5Tyqv[pet] = spiritState.Hp;
			if (zJ2gAp8BJ2K)
			{
				lDXgAhJyexf.Add(pet);
			}
			if (U7igAl2SSha.Round == 0 && spiritState.PpKnown)
			{
				DuvgAUZlLun[pet] = (byte[])spiritState.Pps.Clone();
			}
			if (((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3774))
			{
				jDXgAWct8GP[pet] = (zJ2gAp8BJ2K ? new int?(0) : ((int?)null));
			}
			if (((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3993))
			{
				qe1gARXWwLn.Add(pet);
			}
			ushort[] skillIds = spiritState.SkillIds;
			ushort[] array = skillIds;
			foreach (uint p_ in array)
			{
				string text = pFhgAJ1HbpR(p_);
				if (text != null && (!gWWgAI1Innr.TryGetValue(pet, out var _) || text == "AllAbnormal"))
				{
					gWWgAI1Innr[pet] = new Permanent(p_, text);
				}
			}
			eaygA7SHfi0(pet);
		}
		if (zJ2gAp8BJ2K)
		{
			uint[] array2 = new uint[2] { U7igAl2SSha.MyUin, U7igAl2SSha.RivalUin };
			foreach (uint num in array2)
			{
				dZRgA4o4JN7(new Pet(num, sw3gAjb8rjr.GetValueOrDefault(num)), 1u, P_2: false);
			}
		}
	}

	public void OnReplace(ReplaceSpirit change)
	{
		Pet pet = new Pet(change.Id, change.NewIndex);
		SpiritState spiritState = BZDgAOG0sNs(pet);
		if (spiritState != null)
		{
			r8hgAZ5Tyqv[pet] = spiritState.Hp;
		}
		bool p_ = BZDgAOG0sNs(new Pet(change.Id, change.OldIndex))?.Died ?? false;
		vLFgAefwak0(change.Id, change.OldIndex, change.NewIndex, Math.Max(mvRgA9vIHED, U7igAl2SSha.Round), P_4: true, Math.Max(1u, U7igAl2SSha.Round + 1), p_);
	}

	private void dZRgA4o4JN7(Pet P_0, uint P_1, bool P_2)
	{
		SpiritState spiritState = BZDgAOG0sNs(P_0);
		if (spiritState != null && BloodRules.HasAwakenedTalent(spiritState, 126) && spiritState.MaxHp != 0 && r8hgAZ5Tyqv.TryGetValue(P_0, out var value) && value > 0 && 2 * value < spiritState.MaxHp)
		{
			GabgAQ6vVgY[P_0] = new BarrierEntry(P_1, P_2);
		}
	}

	private void vLFgAefwak0(uint P_0, byte P_1, byte P_2, uint P_3, bool P_4 = false, uint? P_5 = null, bool P_6 = false)
	{
		CallbackScope54_0 CS_0024_003C_003E8__locals7 = new CallbackScope54_0();
		if (P_1 == P_2)
		{
			return;
		}
		SpiritState spiritState = BZDgAOG0sNs(new Pet(P_0, P_2));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		if (sw3gAjb8rjr.GetValueOrDefault(P_0) != P_2)
		{
			if (!P_4 && sw3gAjb8rjr.GetValueOrDefault(P_0) != P_1 && msQgABswVW6.TryGetValue(P_0, out var value) && value.nmEEX3yg1Nn() == sw3gAjb8rjr.GetValueOrDefault(P_0) && value.Gn5EXI8c2Z3() + 1 >= P_3)
			{
				return;
			}
			CS_0024_003C_003E8__locals7.KeYERvSRDKB = new Pet(P_0, P_1);
			Pet pet = new Pet(P_0, P_2);
			GabgAQ6vVgY.Remove(CS_0024_003C_003E8__locals7.KeYERvSRDKB);
			BZDgAOG0sNs(CS_0024_003C_003E8__locals7.KeYERvSRDKB)?.MIPgiXwUrC4(2147549310u);
			msQgABswVW6[P_0] = new Entry(P_1, P_2, P_3, jDXgAWct8GP.TryGetValue(CS_0024_003C_003E8__locals7.KeYERvSRDKB, out var value2) ? value2 : (zJ2gAp8BJ2K ? new int?(0) : ((int?)null)));
			jDXgAWct8GP[CS_0024_003C_003E8__locals7.KeYERvSRDKB] = 0;
			sw3gAjb8rjr[P_0] = P_2;
			dZRgA4o4JN7(pet, P_5 ?? P_3, P_6);
			SpiritState spiritState2 = BZDgAOG0sNs(pet);
			if (spiritState2 != null && BloodRules.HasAwakenedTalent(spiritState2, 24) && ((IEnumerable<ushort>)spiritState2.SkillIds).Contains((ushort)2436) && ((IEnumerable<ushort>)spiritState2.SkillIds).Contains((ushort)2433))
			{
				int? num = qTJgAFCIehn(pet, 2433u);
				if (num.HasValue && num.GetValueOrDefault() <= 2)
				{
					NpxgAXy7ZCR.Add(pet);
				}
			}
			lDXgAhJyexf.Add(pet);
			er1gACPujbV.Remove(pet);
			(Pet, uint)[] array = MkDgAwnwwMl.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => k.Pet == CS_0024_003C_003E8__locals7.KeYERvSRDKB).ToArray();
			foreach ((Pet, uint) key in array)
			{
				MkDgAwnwwMl.Remove(key);
			}
			NhEgAvUfo9d.Remove(CS_0024_003C_003E8__locals7.KeYERvSRDKB);
			if (yAwgAqpDRPg.TryGetValue(P_0, out var value3) && value3.A1XEX0qs83g() != P_2)
			{
				NhEgAvUfo9d[pet] = new Grant(3774u, P_3);
				yAwgAqpDRPg.Remove(P_0);
			}
		}
		else
		{
			Pet key2 = new Pet(P_0, P_2);
			if (!P_4 && GabgAQ6vVgY.TryGetValue(key2, out var value4) && value4.RG8ERdCaFyJ())
			{
				GabgAQ6vVgY[key2] = new BarrierEntry(P_3, P_1: false);
			}
		}
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		List<FightBlock>.Enumerator enumerator = default(List<FightBlock>.Enumerator);
		SpiritState spiritState = null;
		Pet pet = default(Pet);
		Pet key = default(Pet);
		Pet[] array = null;
		int num = 0;
		Dictionary<Pet, BarrierEntry>.KeyCollection.Enumerator enumerator2 = default(Dictionary<Pet, BarrierEntry>.KeyCollection.Enumerator);
		CombatResultInfo combatResultInfo = null;
		uint num2 = 0u;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		Entry value = null;
		int? num3 = null;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		byte b = 0;
		byte value2 = 0;
		bool? flag7 = null;
		int? value3 = null;
		int? num4 = null;
		Window value4 = null;
		SpiritState spiritState2 = null;
		Window value5 = null;
		int? value6 = null;
		int? num5 = null;
		int? num6 = null;
		BuffAffect buffAffect = null;
		HashSet<Pet>.Enumerator enumerator3 = default(HashSet<Pet>.Enumerator);
		while (result.Round >= mvRgA9vIHED)
		{
			while (true)
			{
				if (result.Round < U7igAl2SSha.Round)
				{
					return;
				}
				if (result.Round != mvRgA9vIHED)
				{
					goto IL_209b;
				}
				goto IL_012a;
				IL_0102:
				wFRgAm76gh2.Clear();
				QFFgAsehWci = U7igAl2SSha.State.WeatherId;
				goto IL_203b;
				IL_012a:
				enumerator = result.Blocks.GetEnumerator();
				int num7 = 36;
				goto IL_013d;
				IL_013d:
				int num8 = num7;
				while (true)
				{
					switch (num8)
					{
					case 10:
						break;
					case 29:
						goto IL_00e7;
					case 16:
						goto IL_0102;
					case 28:
						spiritState = BZDgAOG0sNs(pet);
						goto case 4;
					case 26:
						key = array[num];
						goto case 19;
					case 0:
						num = 0;
						goto case 3;
					case 9:
						try
						{
							while (enumerator2.MoveNext())
							{
								Pet current4 = enumerator2.Current;
								BZDgAOG0sNs(current4)?.MIPgiXwUrC4(2147549310u);
							}
						}
						finally
						{
							((IDisposable)enumerator2).Dispose();
						}
						goto case 1;
					case 23:
						yAwgAqpDRPg.Clear();
						lDXgAhJyexf.Clear();
						goto case 2;
					case 2:
						DuvgAUZlLun.Clear();
						array = gWWgAI1Innr.Where(delegate(KeyValuePair<Pet, Permanent> p)
						{
							KeyValuePair<Pet, Permanent> keyValuePair = p;
							return keyValuePair.Value.yYcEXc2Jest() == 2682;
						}).Select(delegate(KeyValuePair<Pet, Permanent> p)
						{
							KeyValuePair<Pet, Permanent> keyValuePair = p;
							return keyValuePair.Key;
						}).ToArray();
						goto case 0;
					case 25:
						if (combatResultInfo.Finished != 0)
						{
							enumerator2 = GabgAQ6vVgY.Keys.GetEnumerator();
							goto case 9;
						}
						return;
					case 8:
						num = 0;
						goto case 14;
					case 7:
						num++;
						goto case 14;
					case 6:
						array = jDXgAWct8GP.Keys.ToArray();
						goto case 8;
					case 36:
						try
						{
							while (enumerator.MoveNext())
							{
								CallbackScope55_0 CS_0024_003C_003E8__locals75;
								while (true)
								{
									IL_036f:
									FightBlock current2 = enumerator.Current;
									CS_0024_003C_003E8__locals75 = new CallbackScope55_0();
									while (true)
									{
										IL_038b:
										BuffAffect buffAffect2 = current2.Value as BuffAffect;
										while (true)
										{
											IL_03a0:
											if (buffAffect2 != null)
											{
												goto IL_1e40;
											}
											AttackResInfo attackResInfo = current2.Value as AttackResInfo;
											while (attackResInfo != null)
											{
												while (mqXgA8b22Ae(attackResInfo.OffenseId) != null && VVDgA2utpCr.Add(JsonSerializer.Serialize(attackResInfo)))
												{
													while (true)
													{
														IL_03d2:
														CS_0024_003C_003E8__locals75.PpKERtcdn2H = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
														while (true)
														{
															IL_03f8:
															bool flag8 = attackResInfo.SkillType == 1;
															if (!flag8)
															{
																goto IL_047c;
															}
															goto IL_0415;
															IL_0415:
															num2 = attackResInfo.SkillId;
															if (num2 - 2434 <= 1)
															{
																goto IL_11da;
															}
															goto IL_043b;
															IL_043b:
															int num9;
															if (num2 == 2437)
															{
																num9 = 107;
																goto IL_0c6e;
															}
															goto IL_046b;
															IL_1c6e:
															int? num10 = ((!zJ2gAp8BJ2K) ? ((int?)null) : new int?(0));
															goto IL_1ccd;
															IL_046b:
															flag3 = false;
															goto IL_0471;
															IL_0471:
															flag8 = flag3;
															goto IL_047c;
															IL_047c:
															if (flag8)
															{
																goto IL_048d;
															}
															goto IL_0518;
															IL_0518:
															if (attackResInfo.SkillId == 3309)
															{
																goto IL_1210;
															}
															goto IL_0535;
															IL_0535:
															SpiritState spiritState3 = BZDgAOG0sNs(CS_0024_003C_003E8__locals75.PpKERtcdn2H);
															CS_0024_003C_003E8__locals75.R96ERwJ8AJe = ((spiritState3 != null) ? Array.IndexOf(spiritState3.SkillIds, (ushort)3309) : (-1));
															goto IL_0622;
															IL_1d0c:
															gWWgAI1Innr[CS_0024_003C_003E8__locals75.PpKERtcdn2H] = new Permanent(2373u, "AllAbnormal");
															goto IL_085c;
															IL_138e:
															num = 1;
															goto IL_17f2;
															IL_1ca0:
															if (mvRgA9vIHED != value5.wxfERGe8OxV() || QFFgAsehWci == 7)
															{
																goto IL_0a94;
															}
															goto IL_05d4;
															IL_0622:
															num3 = qTJgAFCIehn(CS_0024_003C_003E8__locals75.PpKERtcdn2H, 3309u);
															goto IL_063e;
															IL_063e:
															if (num3.HasValue)
															{
																goto IL_12da;
															}
															goto IL_0654;
															IL_0654:
															int num11 = 0;
															goto IL_065a;
															IL_065a:
															flag4 = (byte)num11 != 0;
															flag5 = attackResInfo.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU() && f.Index == CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g() && f.ProVars.Pd > 0) && attackResInfo.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU() && f.Index == CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g() && f.ProVars.Md > 0);
															goto IL_06ff;
															IL_1bf9:
															if (attackResInfo.SkillId != 3227 || !MkDgAwnwwMl.TryGetValue((CS_0024_003C_003E8__locals75.PpKERtcdn2H, 3227u), out value5))
															{
																goto IL_0a94;
															}
															goto IL_1ca0;
															IL_1c67:
															num10 = value6;
															goto IL_1ccd;
															IL_1cd4:
															if (!num3.HasValue)
															{
																goto IL_1cfa;
															}
															int? num12 = num3.GetValueOrDefault() + 1;
															goto IL_1d39;
															IL_05d4:
															if (attackResInfo.Weather == 7 && attackResInfo.SkillBgFlag == 6)
															{
																NhEgAvUfo9d[CS_0024_003C_003E8__locals75.PpKERtcdn2H] = new Grant(3227u, mvRgA9vIHED, 2);
															}
															goto IL_0a94;
															IL_1d05:
															num12 = num5;
															goto IL_1d39;
															IL_1cfa:
															num5 = null;
															goto IL_1d05;
															IL_1ccd:
															num3 = num10;
															goto IL_1cd4;
															IL_06ff:
															if (attackResInfo.SkillId == 3309)
															{
																goto IL_15a9;
															}
															goto IL_071c;
															IL_071c:
															int num13 = 0;
															goto IL_0722;
															IL_0722:
															flag6 = (byte)num13 != 0;
															goto IL_072d;
															IL_072d:
															if (flag6)
															{
																MkDgAwnwwMl[(CS_0024_003C_003E8__locals75.PpKERtcdn2H, 3309u)] = new Window(mvRgA9vIHED, mvRgA9vIHED + 5);
															}
															goto IL_07d0;
															IL_1d39:
															num6 = num12;
															goto IL_1d40;
															IL_07d0:
															if (attackResInfo.SkillType == 1 && attackResInfo.SkillId == 2373)
															{
																goto IL_14c0;
															}
															goto IL_082c;
															IL_1d40:
															if (flag)
															{
																goto IL_1d6b;
															}
															goto IL_1d4e;
															IL_082c:
															if (sw3gAjb8rjr.TryGetValue(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU(), out value2))
															{
																goto IL_1298;
															}
															int num14 = 0;
															goto IL_087a;
															IL_1d4e:
															jDXgAWct8GP[CS_0024_003C_003E8__locals75.PpKERtcdn2H] = num6;
															goto IL_1d6b;
															IL_087a:
															flag = (byte)num14 != 0;
															goto IL_0889;
															IL_0889:
															if (msQgABswVW6.TryGetValue(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU(), out value))
															{
																goto IL_08b3;
															}
															goto IL_08dc;
															IL_08dc:
															int num15 = 0;
															goto IL_08e2;
															IL_08e2:
															flag2 = (byte)num15 != 0;
															if (attackResInfo.SkillType != 1 || !(attackResInfo.SkillId != 3309 || flag6))
															{
																goto IL_059f;
															}
															goto IL_0926;
															IL_1d6b:
															num3 = num6;
															goto IL_1d72;
															IL_0926:
															if (!SQsgAY2JsAZ(attackResInfo))
															{
																goto IL_059f;
															}
															goto IL_093f;
															IL_093f:
															if (attackResInfo.IsMiss)
															{
																goto IL_12b9;
															}
															goto IL_0955;
															IL_0955:
															if (!(!flag || flag2))
															{
																goto IL_059f;
															}
															goto IL_096f;
															IL_096f:
															if (!QMjgAN4hBOe.Add(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU()))
															{
																goto IL_059f;
															}
															if (!VeigAdp0Gha(attackResInfo.SkillId))
															{
																goto IL_09ea;
															}
															goto IL_09be;
															IL_1d72:
															num = 2;
															goto IL_1d78;
															IL_09be:
															gWWgAI1Innr[CS_0024_003C_003E8__locals75.PpKERtcdn2H] = new Permanent(attackResInfo.SkillId, "AllAbnormal");
															goto IL_09ea;
															IL_09ea:
															if (attackResInfo.SkillId == 3887)
															{
																Func<uint, int, uint, bool> confirmedPrimary = ConfirmedPrimary;
																if (confirmedPrimary == null)
																{
																	num9 = 133;
																	goto IL_0c6e;
																}
																if (confirmedPrimary(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU(), CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g(), 3887u))
																{
																	flag7 = lNCgAn3Bg05(CS_0024_003C_003E8__locals75.PpKERtcdn2H);
																	goto IL_11c4;
																}
															}
															goto IL_1660;
															IL_1d78:
															if (!(num3 >= num))
															{
																goto IL_059f;
															}
															goto IL_0457;
															IL_0457:
															if (flag && flag2)
															{
																goto IL_04b2;
															}
															goto IL_0573;
															IL_0c6e:
															int num16 = num9;
															while (true)
															{
																switch (num16)
																{
																case 63:
																	break;
																case 125:
																	goto IL_038b;
																default:
																	goto IL_03a0;
																case 84:
																	goto IL_03d2;
																case 12:
																	goto IL_03f8;
																case 89:
																	goto IL_0415;
																case 29:
																	goto IL_043b;
																case 31:
																	goto IL_0457;
																case 126:
																	goto IL_046b;
																case 52:
																case 137:
																	goto IL_0471;
																case 22:
																case 114:
																	goto IL_047c;
																case 55:
																	goto IL_048d;
																case 117:
																	goto IL_04b2;
																case 103:
																case 110:
																case 121:
																	goto IL_0518;
																case 15:
																	goto IL_0535;
																case 44:
																case 85:
																	goto IL_0573;
																case 36:
																case 56:
																case 62:
																case 92:
																case 96:
																	goto IL_059f;
																case 4:
																	goto IL_05d4;
																case 95:
																	goto IL_0622;
																case 54:
																	goto IL_063e;
																case 14:
																case 26:
																case 127:
																	goto IL_06cc;
																case 38:
																	goto IL_06e8;
																case 58:
																	goto IL_06ff;
																case 64:
																	goto IL_071c;
																case 2:
																	goto IL_072d;
																case 131:
																	goto IL_076f;
																case 138:
																	goto IL_07d0;
																case 8:
																case 106:
																	goto IL_07fe;
																case 23:
																	goto IL_080a;
																case 40:
																	goto IL_082c;
																case 140:
																	goto IL_085c;
																case 72:
																	goto IL_0889;
																case 134:
																	goto IL_08b3;
																case 60:
																	goto IL_08dc;
																case 19:
																	goto IL_091d;
																case 41:
																	goto IL_0926;
																case 129:
																	goto IL_093f;
																case 49:
																	goto IL_096f;
																case 135:
																	goto IL_09b5;
																case 33:
																	goto IL_09be;
																case 47:
																	goto IL_09ea;
																case 37:
																	goto IL_0a74;
																case 78:
																	goto IL_0a94;
																case 86:
																	goto IL_0c33;
																case 68:
																	goto IL_0c55;
																case 118:
																	goto end_IL_1e91;
																case 1131:
																	continue;
																case 50:
																	goto IL_1180;
																case 93:
																	goto IL_11a7;
																case 34:
																	goto IL_11c4;
																case 69:
																case 107:
																	goto IL_11da;
																case 113:
																	goto IL_11e3;
																case 90:
																	goto IL_1210;
																case 45:
																	goto IL_124e;
																case 143:
																	goto IL_126b;
																case 7:
																	goto IL_1298;
																case 25:
																	goto IL_12b9;
																case 108:
																	goto IL_12da;
																case 91:
																	goto IL_130e;
																case 42:
																	goto IL_134c;
																case 17:
																	goto IL_138e;
																case 18:
																	goto IL_1397;
																case 101:
																	goto IL_1407;
																case 9:
																	goto IL_1437;
																case 77:
																	goto IL_1452;
																case 65:
																	goto IL_146d;
																case 142:
																	goto IL_14a5;
																case 59:
																	goto IL_14c0;
																case 48:
																	goto IL_14e9;
																case 27:
																	goto IL_1563;
																case 83:
																	goto IL_158e;
																case 16:
																	goto IL_15a9;
																case 3:
																	goto IL_15c2;
																case 81:
																	goto IL_15db;
																case 61:
																	goto IL_15ef;
																case 21:
																case 75:
																	goto IL_1657;
																case 124:
																case 133:
																	goto IL_1660;
																case 94:
																	goto IL_16b1;
																case 1:
																	goto IL_16b7;
																case 28:
																	goto IL_16d1;
																case 119:
																	goto IL_16f1;
																case 76:
																	goto IL_16fd;
																case 0:
																case 104:
																	goto IL_171e;
																case 70:
																	goto IL_1732;
																case 67:
																	goto IL_1738;
																case 10:
																	goto IL_173e;
																case 130:
																	goto IL_1752;
																case 35:
																	goto IL_17a0;
																case 98:
																	goto IL_17f2;
																case 136:
																	goto IL_184d;
																case 13:
																	goto IL_18af;
																case 123:
																	goto IL_18e9;
																case 99:
																	goto IL_190a;
																case 109:
																	goto IL_19bf;
																case 115:
																	goto IL_19df;
																case 102:
																	goto IL_1a05;
																case 5:
																	goto IL_1a3f;
																case 11:
																	goto IL_1a5e;
																case 57:
																	goto IL_1a79;
																case 151:
																	goto IL_1ab9;
																case 39:
																	goto IL_1b05;
																case 30:
																	goto IL_1b9e;
																case 51:
																case 66:
																	goto IL_1bb9;
																case 111:
																	goto IL_1bd9;
																case 79:
																case 116:
																	goto IL_1bf9;
																case 32:
																	goto IL_1c3f;
																case 80:
																	goto IL_1c67;
																case 87:
																	goto IL_1c6e;
																case 73:
																	goto IL_1c8d;
																case 74:
																	goto IL_1ca0;
																case 43:
																	goto IL_1cd4;
																case 128:
																	goto IL_1cfa;
																case 71:
																	goto IL_1d05;
																case 122:
																	goto IL_1d0c;
																case 88:
																	goto IL_1d40;
																case 97:
																	goto IL_1d4e;
																case 82:
																	goto IL_1d6b;
																case 6:
																	goto IL_1d72;
																case 46:
																	goto IL_1d78;
																case 105:
																	goto IL_1dc8;
																case 132:
																	goto IL_1dfb;
																case 120:
																	goto IL_1e0b;
																case 20:
																	goto IL_1e1c;
																case 139:
																	goto IL_1e40;
																case 112:
																	goto IL_1e64;
																case 24:
																case 100:
																case 141:
																	goto end_IL_1dc8;
																}
																break;
															}
															break;
															IL_0573:
															yAwgAqpDRPg[CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU()] = CS_0024_003C_003E8__locals75.PpKERtcdn2H;
															goto IL_059f;
															IL_15a9:
															if (attackResInfo.SkillType == 1)
															{
																goto IL_15c2;
															}
															goto IL_071c;
															IL_15c2:
															if (!attackResInfo.IsMiss)
															{
																goto IL_15db;
															}
															goto IL_071c;
															IL_15db:
															if (flag4 || flag5)
															{
																goto IL_15ef;
															}
															goto IL_071c;
															IL_15ef:
															if (sw3gAjb8rjr.GetValueOrDefault(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU()) != CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g())
															{
																goto IL_071c;
															}
															num13 = ((!QMjgAN4hBOe.Contains(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU())) ? 1 : 0);
															goto IL_0722;
															IL_059f:
															if (attackResInfo.SkillType == 2)
															{
																num2 = attackResInfo.SkillId;
																if (num2 >= 1)
																{
																	goto IL_06e8;
																}
															}
															goto IL_07fe;
															IL_06e8:
															if (num2 <= 6)
															{
																goto IL_076f;
															}
															goto IL_07fe;
															IL_076f:
															QMjgAN4hBOe.Add(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU());
															vLFgAefwak0(attackResInfo.OffenseId, sw3gAjb8rjr.GetValueOrDefault(attackResInfo.OffenseId, attackResInfo.OffenseIndex), (byte)attackResInfo.SkillId, mvRgA9vIHED);
															goto IL_07fe;
															IL_1c8d:
															QFFgAsehWci = attackResInfo.Weather;
															goto end_IL_1dc8;
															IL_14c0:
															if (!wFRgAm76gh2.ContainsKey(CS_0024_003C_003E8__locals75.PpKERtcdn2H))
															{
																goto IL_14e9;
															}
															goto IL_082c;
															IL_14e9:
															Func<uint, int, uint, bool> confirmedPrimary2 = ConfirmedPrimary;
															if (confirmedPrimary2 != null && confirmedPrimary2(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU(), CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g(), 2373u))
															{
																wFRgAm76gh2[CS_0024_003C_003E8__locals75.PpKERtcdn2H] = qTJgAFCIehn(CS_0024_003C_003E8__locals75.PpKERtcdn2H, 2373u);
															}
															goto IL_082c;
															IL_07fe:
															b = attackResInfo.SkillType;
															goto IL_080a;
															IL_080a:
															if (b != 1 && b != 5)
															{
																goto IL_091d;
															}
															goto IL_09b5;
															IL_12da:
															CS_0024_003C_003E8__locals75.qQUERCNMsBK = num3.GetValueOrDefault();
															if (CS_0024_003C_003E8__locals75.R96ERwJ8AJe >= 0)
															{
																goto IL_130e;
															}
															goto IL_0654;
															IL_130e:
															num11 = (attackResInfo.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU() && f.Index == CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g() && f.IsPp && f.PpVar.Length > CS_0024_003C_003E8__locals75.R96ERwJ8AJe && f.PpVar[CS_0024_003C_003E8__locals75.R96ERwJ8AJe] < CS_0024_003C_003E8__locals75.qQUERCNMsBK) ? 1 : 0);
															goto IL_065a;
															IL_091d:
															flag8 = false;
															goto IL_0a74;
															IL_0a94:
															foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
															{
																if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
																{
																	r8hgAZ5Tyqv[new Pet(attackAffect.Id, attackAffect.Index)] = attackAffect.HpVar.HpLeft;
																}
																if (attackAffect.HasAllHp)
																{
																	for (byte b2 = 1; b2 <= attackAffect.AllSpiritsHp.Count && b2 <= 6; b2++)
																	{
																		r8hgAZ5Tyqv[new Pet(attackAffect.Id, b2)] = attackAffect.AllSpiritsHp[b2 - 1];
																	}
																}
																if (attackAffect.IsPp && attackAffect.PpVar.Length >= 4 && BZDgAOG0sNs(new Pet(attackAffect.Id, attackAffect.Index)) != null)
																{
																	DuvgAUZlLun[new Pet(attackAffect.Id, attackAffect.Index)] = (byte[])attackAffect.PpVar.Clone();
																	eaygA7SHfi0(new Pet(attackAffect.Id, attackAffect.Index));
																}
															}
															goto IL_1180;
															IL_0a74:
															if (!flag8 || !SQsgAY2JsAZ(attackResInfo))
															{
																goto IL_0a94;
															}
															goto IL_0c55;
															IL_1180:
															if (attackResInfo.SkillId != 2373)
															{
																goto IL_06cc;
															}
															goto IL_1563;
															IL_09b5:
															flag8 = true;
															goto IL_0a74;
															IL_12b9:
															if (!GuardSkillPolicy.mA1Ho6SMeU3(attackResInfo.SkillId))
															{
																goto IL_059f;
															}
															goto IL_0955;
															IL_1298:
															num14 = ((value2 != CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g()) ? 1 : 0);
															goto IL_087a;
															IL_0c33:
															if (GuardSkillPolicy.mA1Ho6SMeU3(attackResInfo.SkillId))
															{
																goto IL_124e;
															}
															goto IL_0a94;
															IL_124e:
															if (flag)
															{
																goto IL_0a94;
															}
															num2 = attackResInfo.SkillId;
															goto IL_1407;
															IL_0c55:
															if (!attackResInfo.IsMiss)
															{
																goto IL_124e;
															}
															goto IL_0c33;
															IL_1210:
															if (!gWWgAI1Innr.TryGetValue(CS_0024_003C_003E8__locals75.PpKERtcdn2H, out var value7) || value7.MfnEXLFK4AK() != "AllAbnormal")
															{
																goto IL_126b;
															}
															goto IL_0535;
															IL_1563:
															if (wFRgAm76gh2.TryGetValue(CS_0024_003C_003E8__locals75.PpKERtcdn2H, out value3))
															{
																goto IL_17a0;
															}
															goto IL_06cc;
															IL_126b:
															gWWgAI1Innr[CS_0024_003C_003E8__locals75.PpKERtcdn2H] = new Permanent(3309u, "ControlOnly");
															goto IL_0535;
															IL_11da:
															flag3 = true;
															goto IL_0471;
															IL_08b3:
															if (value.FbvEX7Cktfk() == CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g())
															{
																goto IL_11a7;
															}
															goto IL_08dc;
															IL_11a7:
															num15 = ((value.Gn5EXI8c2Z3() + 1 >= mvRgA9vIHED) ? 1 : 0);
															goto IL_08e2;
															IL_1437:
															if (num2 != 2683)
															{
																goto IL_14a5;
															}
															goto IL_16b1;
															IL_14a5:
															if (num2 == 3271)
															{
																goto IL_16b1;
															}
															goto IL_1657;
															IL_1407:
															if (num2 <= 3271)
															{
																goto IL_1437;
															}
															if (num2 == 3424)
															{
																goto IL_16b1;
															}
															goto IL_158e;
															IL_048d:
															if (SQsgAY2JsAZ(attackResInfo) && !CombatModel.t4ggvr3bS3v(attackResInfo))
															{
																goto IL_134c;
															}
															goto IL_0518;
															IL_17a0:
															Func<uint, int, uint, bool> confirmedPrimary3 = ConfirmedPrimary;
															if (confirmedPrimary3 == null || !confirmedPrimary3(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU(), CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g(), 2373u))
															{
																goto IL_06cc;
															}
															goto IL_1a3f;
															IL_134c:
															if (sw3gAjb8rjr.GetValueOrDefault(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU()) == CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g())
															{
																goto IL_1397;
															}
															goto IL_0518;
															IL_1397:
															if (r8hgAZ5Tyqv.GetValueOrDefault(CS_0024_003C_003E8__locals75.PpKERtcdn2H) > 0)
															{
																Func<uint, int, uint, bool> confirmedPrimaryAttempt = ConfirmedPrimaryAttempt;
																if (confirmedPrimaryAttempt != null && confirmedPrimaryAttempt(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU(), CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g(), attackResInfo.SkillId))
																{
																	goto IL_1452;
																}
															}
															goto IL_0518;
															IL_158e:
															if (num2 == 3732)
															{
																goto IL_16b1;
															}
															goto IL_1657;
															IL_16b1:
															flag8 = true;
															goto IL_171e;
															IL_1452:
															NpxgAXy7ZCR.Remove(CS_0024_003C_003E8__locals75.PpKERtcdn2H);
															goto IL_146d;
															IL_146d:
															BZDgAOG0sNs(CS_0024_003C_003E8__locals75.PpKERtcdn2H)?.MIPgiXwUrC4(2147486084u);
															goto IL_0518;
															IL_1657:
															flag8 = false;
															goto IL_171e;
															IL_04b2:
															if (value.nmEEX3yg1Nn() != CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g())
															{
																NhEgAvUfo9d[new Pet(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU(), value.nmEEX3yg1Nn())] = new Grant(3774u, mvRgA9vIHED);
																goto IL_059f;
															}
															goto IL_0573;
															IL_085c:
															NSrgAt7WH7d.Remove(CS_0024_003C_003E8__locals75.PpKERtcdn2H);
															goto IL_06cc;
															IL_11c4:
															if (flag7 == true)
															{
																goto IL_11e3;
															}
															goto IL_1660;
															IL_11e3:
															gWWgAI1Innr[CS_0024_003C_003E8__locals75.PpKERtcdn2H] = new Permanent(3887u, "AllAbnormal");
															goto IL_1660;
															IL_1660:
															Func<uint, int, uint, bool> confirmedPrimary4 = ConfirmedPrimary;
															if (confirmedPrimary4 == null || !confirmedPrimary4(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU(), CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g(), attackResInfo.SkillId))
															{
																goto IL_1bb9;
															}
															goto IL_16b7;
															IL_171e:
															if (flag8)
															{
																goto IL_184d;
															}
															goto IL_1bf9;
															IL_16b7:
															if (attackResInfo.SkillId == 2373)
															{
																goto IL_16d1;
															}
															goto IL_16f1;
															IL_16d1:
															NSrgAt7WH7d[CS_0024_003C_003E8__locals75.PpKERtcdn2H] = 2373u;
															goto IL_16f1;
															IL_16f1:
															num2 = attackResInfo.SkillId;
															goto IL_16fd;
															IL_16fd:
															if (num2 == 3227 || num2 == 3424)
															{
																goto IL_1738;
															}
															goto IL_1732;
															IL_184d:
															if (!MkDgAwnwwMl.TryGetValue((CS_0024_003C_003E8__locals75.PpKERtcdn2H, attackResInfo.SkillId), out value4) || mvRgA9vIHED > value4.wxfERGe8OxV())
															{
																goto IL_1bf9;
															}
															if (attackResInfo.SkillId == 3732)
															{
																goto IL_18e9;
															}
															goto IL_194c;
															IL_1732:
															flag8 = false;
															goto IL_173e;
															IL_1738:
															flag8 = true;
															goto IL_173e;
															IL_173e:
															if (!flag8)
															{
																goto IL_18af;
															}
															goto IL_1752;
															IL_1752:
															MkDgAwnwwMl[(CS_0024_003C_003E8__locals75.PpKERtcdn2H, attackResInfo.SkillId)] = new Window(mvRgA9vIHED, mvRgA9vIHED + (uint)((attackResInfo.SkillId == 3227) ? 3 : 4));
															goto IL_18af;
															IL_1a3f:
															num4 = qTJgAFCIehn(CS_0024_003C_003E8__locals75.PpKERtcdn2H, 2373u);
															goto IL_1b05;
															IL_18e9:
															if (mvRgA9vIHED <= value4.n4lERudadS1())
															{
																goto IL_1bf9;
															}
															goto IL_194c;
															IL_06cc:
															if (attackResInfo.Weather == 0)
															{
																goto end_IL_1dc8;
															}
															goto IL_1c8d;
															IL_18af:
															if (attackResInfo.SkillId == 2683)
															{
																goto IL_1985;
															}
															if (attackResInfo.SkillId != 3271)
															{
																goto IL_19bf;
															}
															goto IL_190a;
															IL_194c:
															Func<uint, bool?> firstActor = FirstActor;
															if (firstActor == null)
															{
																goto IL_1bf9;
															}
															flag7 = firstActor(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU());
															goto IL_1a79;
															IL_190a:
															Func<uint, bool?> firstActor2 = FirstActor;
															if (firstActor2 != null)
															{
																flag7 = firstActor2(CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU());
																if (flag7 == true)
																{
																	goto IL_1985;
																}
															}
															goto IL_19bf;
															IL_1b05:
															bool flag9 = attackResInfo.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals75.PpKERtcdn2H.nmaEXyjJepU() && f.Index == CS_0024_003C_003E8__locals75.PpKERtcdn2H.A1XEX0qs83g() && f.IsPp && f.PpVar.Length >= 4);
															if (flag9)
															{
																num3 = num4;
																num = 0;
																if (num3 > num)
																{
																	NSrgAt7WH7d.Remove(CS_0024_003C_003E8__locals75.PpKERtcdn2H);
																}
															}
															if (!flag9)
															{
																goto IL_06cc;
															}
															num3 = value3;
															goto IL_138e;
															IL_1985:
															MkDgAwnwwMl[(CS_0024_003C_003E8__locals75.PpKERtcdn2H, attackResInfo.SkillId)] = new Window(mvRgA9vIHED, mvRgA9vIHED + 2);
															goto IL_19bf;
															IL_19bf:
															if (attackResInfo.SkillId != 3732)
															{
																goto IL_1bb9;
															}
															goto IL_19df;
															IL_19df:
															if (lDXgAhJyexf.Contains(CS_0024_003C_003E8__locals75.PpKERtcdn2H))
															{
																goto IL_1a05;
															}
															goto IL_1b9e;
															IL_1a05:
															if (er1gACPujbV.Contains(CS_0024_003C_003E8__locals75.PpKERtcdn2H))
															{
																goto IL_1b9e;
															}
															spiritState2 = BZDgAOG0sNs(CS_0024_003C_003E8__locals75.PpKERtcdn2H);
															goto IL_1a5e;
															IL_1a79:
															if (flag7 == true)
															{
																NhEgAvUfo9d[CS_0024_003C_003E8__locals75.PpKERtcdn2H] = new Grant(attackResInfo.SkillId, mvRgA9vIHED);
															}
															goto IL_1bf9;
															IL_1a5e:
															if (spiritState2 != null)
															{
																goto IL_1ab9;
															}
															goto IL_1b9e;
															IL_1ab9:
															if (BloodRules.HasAwakenedTalent(spiritState2, 111))
															{
																MkDgAwnwwMl[(CS_0024_003C_003E8__locals75.PpKERtcdn2H, 3732u)] = new Window(mvRgA9vIHED, mvRgA9vIHED + 3);
															}
															goto IL_1b9e;
															IL_17f2:
															if (num3 > num)
															{
																num3 = num4;
																num = 0;
																if (num3 == num)
																{
																	goto IL_1d0c;
																}
															}
															goto IL_06cc;
															IL_1b9e:
															er1gACPujbV.Add(CS_0024_003C_003E8__locals75.PpKERtcdn2H);
															goto IL_1bb9;
															IL_1bb9:
															if (attackResInfo.SkillId != 3774)
															{
																goto IL_059f;
															}
															goto IL_1bd9;
															IL_1bd9:
															if (!(flag && flag2))
															{
																goto IL_1c3f;
															}
															num10 = value.e0KEXvlQQqe();
															goto IL_1ccd;
															IL_1c3f:
															if (!jDXgAWct8GP.TryGetValue(CS_0024_003C_003E8__locals75.PpKERtcdn2H, out value6))
															{
																goto IL_1c6e;
															}
															goto IL_1c67;
														}
														break;
													}
													goto IL_036f;
													end_IL_1dc8:
													break;
													IL_1dc8:;
												}
												break;
												IL_1dfb:;
											}
											break;
											IL_1e0b:
											if (buffAffect == null)
											{
												break;
											}
											goto IL_1e1c;
											IL_1e1c:
											GEygAiFUymA(new Pet(buffAffect.Id, buffAffect.Index), buffAffect.HpVar);
											break;
											IL_1e40:
											GEygAiFUymA(new Pet(buffAffect2.Id, buffAffect2.Index), buffAffect2.HpVar);
											goto IL_1e64;
											IL_1e64:
											buffAffect = buffAffect2.Other;
											goto IL_1e0b;
										}
										break;
									}
									break;
								}
								continue;
								end_IL_1e91:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						combatResultInfo = result.CombatResInfo;
						if (combatResultInfo != null)
						{
							goto case 25;
						}
						return;
					case 14:
					case 15:
						if (num < array.Length)
						{
							goto case 26;
						}
						goto case 23;
					case 4:
						if (spiritState != null)
						{
							goto case 27;
						}
						goto case 24;
					case 1:
						GabgAQ6vVgY.Clear();
						return;
					default:
						return;
					case 27:
					{
						GuardState guardState = spiritState.DhhgihspGPI(2682u);
						guardState.Permanent = false;
						guardState.CountdownUnknown = true;
						goto case 24;
					}
					case 18:
						try
						{
							while (enumerator3.MoveNext())
							{
								Pet current = enumerator3.Current;
								BZDgAOG0sNs(current)?.MIPgiXwUrC4(2147486084u);
							}
						}
						finally
						{
							((IDisposable)enumerator3).Dispose();
						}
						NpxgAXy7ZCR.Clear();
						zJ2gAp8BJ2K = false;
						goto case 6;
					case 3:
						if (num >= array.Length)
						{
							goto IL_20d1;
						}
						goto case 20;
					case 20:
						pet = array[num];
						gWWgAI1Innr.Remove(pet);
						NSrgAt7WH7d[pet] = 2682u;
						goto case 28;
					case 24:
						num++;
						goto case 3;
					case 19:
					{
						int? num17 = (jDXgAWct8GP[key] = null);
						num3 = num17;
						goto case 7;
					}
					case 1017:
						continue;
					case 5:
						goto IL_203b;
					case 17:
						goto IL_209b;
					case 22:
						goto IL_20ba;
					case 13:
						goto IL_20d1;
					case 12:
						goto end_IL_00a5;
					}
					break;
				}
				continue;
				IL_203b:
				foreach (var (key2, spiritState4) in jhCgADr1Dx3())
				{
					r8hgAZ5Tyqv[key2] = spiritState4.Hp;
				}
				goto IL_012a;
				IL_209b:
				if (result.Round <= mvRgA9vIHED + 1)
				{
					goto IL_20d1;
				}
				goto IL_20ba;
				IL_20ba:
				enumerator3 = NpxgAXy7ZCR.GetEnumerator();
				num7 = 18;
				goto IL_013d;
				IL_20d1:
				mvRgA9vIHED = result.Round;
				goto IL_00e7;
				IL_00e7:
				QMjgAN4hBOe.Clear();
				VVDgA2utpCr.Clear();
				goto IL_0102;
				end_IL_00a5:
				break;
			}
		}
	}

	private void GEygAiFUymA(Pet P_0, HpVar P_1)
	{
		if (P_1.HitTimes > 0 || P_1.HpV != 0)
		{
			r8hgAZ5Tyqv[P_0] = P_1.HpLeft;
		}
	}

	private int? qTJgAFCIehn(Pet P_0, uint P_1)
	{
		CallbackScope57_0 CS_0024_003C_003E8__locals2 = new CallbackScope57_0();
		CS_0024_003C_003E8__locals2.fWOERXWTb8p = P_1;
		SpiritState spiritState = BZDgAOG0sNs(P_0);
		if (spiritState != null && DuvgAUZlLun.TryGetValue(P_0, out var value))
		{
			int num = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals2.fWOERXWTb8p);
			if (num >= 0 && num < value.Length)
			{
				return value[num];
			}
			return null;
		}
		return null;
	}

	private void eaygA7SHfi0(Pet P_0)
	{
		int? num = qTJgAFCIehn(P_0, 2682u);
		if (num.HasValue && NSrgAt7WH7d.GetValueOrDefault(P_0) == 2682)
		{
			NSrgAt7WH7d.Remove(P_0);
			if (num > 0)
			{
				SpiritState spiritState = BZDgAOG0sNs(P_0);
				if (spiritState != null)
				{
					GuardState guardState = spiritState.DhhgihspGPI(2682u);
					if (guardState != null && guardState.CountdownUnknown)
					{
						guardState.MinimumTurns = 0;
						guardState.MaximumTurns = 6;
						guardState.LastSettledRound = mvRgA9vIHED;
					}
				}
			}
		}
		Permanent value;
		if (num == 0)
		{
			gWWgAI1Innr[P_0] = new Permanent(2682u, "AllAbnormal");
		}
		else if (num > 0 && gWWgAI1Innr.TryGetValue(P_0, out value) && value.yYcEXc2Jest() == 2682)
		{
			gWWgAI1Innr.Remove(P_0);
			SpiritState spiritState2 = BZDgAOG0sNs(P_0);
			if (spiritState2 != null && spiritState2.DhhgihspGPI(2682u).Permanent)
			{
				spiritState2.MIPgiXwUrC4(2682u);
			}
		}
	}

	private bool? lNCgAn3Bg05(Pet P_0)
	{
		CallbackScope59_0 CS_0024_003C_003E8__locals6 = new CallbackScope59_0();
		CS_0024_003C_003E8__locals6.M9VERNxllxT = P_0;
		CS_0024_003C_003E8__locals6.p0IER27bW4q = this;
		List<SpiritState> list = mqXgA8b22Ae(CS_0024_003C_003E8__locals6.M9VERNxllxT.nmaEXyjJepU());
		if (zJ2gAp8BJ2K && list != null && list.Count != 0 && !list.Any((SpiritState s) => s.Id == 0 || s.MaxHp == 0))
		{
			return list.Where((SpiritState s) => s.Index != CS_0024_003C_003E8__locals6.M9VERNxllxT.A1XEX0qs83g()).All((SpiritState s) => CS_0024_003C_003E8__locals6.p0IER27bW4q.r8hgAZ5Tyqv.TryGetValue(new Pet(CS_0024_003C_003E8__locals6.M9VERNxllxT.nmaEXyjJepU(), (byte)s.Index), out var value) && value == 0);
		}
		return null;
	}

	public bool BeginDecision(uint round)
	{
		if (round > Math.Max(mvRgA9vIHED, MmdgAkHgHsT))
		{
			MmdgAkHgHsT = round;
			bool flag = gEggAaoCJku();
			return ntRgA3Rv1no() || flag;
		}
		return false;
	}

	private bool gEggAaoCJku()
	{
		Pet key = default(Pet);
		BarrierEntry value = null;
		bool flag = false;
		uint num = Math.Max(mvRgA9vIHED, MmdgAkHgHsT);
		KeyValuePair<Pet, BarrierEntry>[] array = GabgAQ6vVgY.ToArray();
		foreach (KeyValuePair<Pet, BarrierEntry> keyValuePair in array)
		{
			keyValuePair.Deconstruct(out key, out value);
			Pet pet = key;
			BarrierEntry barrierEntry = value;
			SpiritState spiritState = BZDgAOG0sNs(pet);
			if (spiritState == null || spiritState.Died || sw3gAjb8rjr.GetValueOrDefault(pet.nmaEXyjJepU()) != pet.A1XEX0qs83g() || num > barrierEntry.DvJERORE2eu())
			{
				GabgAQ6vVgY.Remove(pet);
				spiritState?.MIPgiXwUrC4(2147549310u);
				flag = true;
				continue;
			}
			GuardState guardState = spiritState.DhhgihspGPI(2147549310u);
			flag |= guardState.Turns != ((!barrierEntry.RG8ERdCaFyJ()) ? 1 : 0) || guardState.CountdownUnknown != barrierEntry.RG8ERdCaFyJ();
			guardState.SkillId = 2147549310u;
			guardState.Skill = "屏障·入场保护";
			guardState.Scope = "AllAbnormal";
			guardState.Permanent = false;
			guardState.CountdownUnknown = barrierEntry.RG8ERdCaFyJ();
			guardState.Turns = ((!barrierEntry.RG8ERdCaFyJ()) ? 1 : 0);
			guardState.MinimumTurns = 0;
			guardState.MaximumTurns = (barrierEntry.RG8ERdCaFyJ() ? 1 : 0);
			guardState.LastSettledRound = barrierEntry.DvJERORE2eu();
			guardState.Source = GuardSource.Inferred;
			spiritState.urqgiRjMxhD();
		}
		return flag;
	}

	private bool ntRgA3Rv1no()
	{
		bool flag = false;
		uint num = Math.Max(mvRgA9vIHED, MmdgAkHgHsT);
		foreach (var item3 in jhCgADr1Dx3())
		{
			Pet item = item3.Item1;
			SpiritState item2 = item3.Item2;
			TalentDisplayMark valueOrDefault = item2.TalentDisplayMarks.GetValueOrDefault("guard/queen-window");
			item2.TalentDisplayMarks.Remove("guard/queen-window");
			if (!item2.Died && MkDgAwnwwMl.TryGetValue((item, 3309u), out var value) && num <= value.wxfERGe8OxV())
			{
				int num2 = (int)(value.wxfERGe8OxV() - num + 1);
				item2.TalentDisplayMarks["guard/queen-window"] = new TalentDisplayMark("guard_permanent", $"举棋若定：免疫负面及记录伤害剩{num2}回合。\n末回合回复全体存活宠物累计所受伤害的35%；重新主动使用重置记录。\n携带时七种控制异常免疫独立生效。", null, HoverOnly: true, $"举棋 {num2}回合" + ((num2 == 1) ? " · 末轮抬血" : ""));
			}
			flag |= valueOrDefault != item2.TalentDisplayMarks.GetValueOrDefault("guard/queen-window");
		}
		return flag;
	}

	public void Apply(CombatCatalog? cat)
	{
		ntRgA3Rv1no();
		gEggAaoCJku();
		foreach (Pet item in qe1gARXWwLn)
		{
			SpiritState spiritState = BZDgAOG0sNs(item);
			if (spiritState != null)
			{
				GuardState guardState = spiritState.DhhgihspGPI(2147487641u);
				guardState.SkillId = 2147487641u;
				guardState.Skill = "招魂引魄·携带";
				guardState.Scope = "ConfusionAndCurse";
				guardState.Permanent = true;
				guardState.Turns = 0;
				guardState.CountdownUnknown = false;
				int num = (guardState.MaximumTurns = 0);
				int minimumTurns = num;
				guardState.MinimumTurns = minimumTurns;
				guardState.Source = GuardSource.Inferred;
			}
		}
		foreach (Pet item2 in NpxgAXy7ZCR)
		{
			SpiritState spiritState2 = BZDgAOG0sNs(item2);
			if (spiritState2 != null && !spiritState2.Died && sw3gAjb8rjr.GetValueOrDefault(item2.nmaEXyjJepU()) == item2.A1XEX0qs83g())
			{
				GuardState guardState2 = spiritState2.DhhgihspGPI(2147486084u);
				guardState2.SkillId = 2147486084u;
				guardState2.Skill = "天动地坼·入场保护";
				guardState2.Scope = "AllAbnormal";
				guardState2.Turns = 0;
				guardState2.Permanent = true;
				guardState2.CountdownUnknown = false;
				int num = (guardState2.MaximumTurns = 0);
				int minimumTurns2 = num;
				guardState2.MinimumTurns = minimumTurns2;
				guardState2.Source = GuardSource.Inferred;
			}
		}
		Pet key;
		foreach (KeyValuePair<Pet, Permanent> item3 in gWWgAI1Innr)
		{
			item3.Deconstruct(out key, out var value);
			Pet p_ = key;
			Permanent permanent = value;
			SpiritState spiritState3 = BZDgAOG0sNs(p_);
			if (spiritState3 != null)
			{
				GuardState guardState3 = spiritState3.DhhgihspGPI(permanent.yYcEXc2Jest());
				guardState3.Turns = 0;
				guardState3.Permanent = true;
				guardState3.CountdownUnknown = false;
				int num = (guardState3.MaximumTurns = 0);
				int minimumTurns3 = num;
				guardState3.MinimumTurns = minimumTurns3;
				guardState3.SkillId = permanent.yYcEXc2Jest();
				guardState3.Skill = cat?.Skill(permanent.yYcEXc2Jest())?.Name ?? RuleBook.Skill(permanent.yYcEXc2Jest())?.Name ?? "技能被动";
				guardState3.Source = GuardSource.Inferred;
				guardState3.Scope = permanent.MfnEXLFK4AK();
			}
		}
		uint value3;
		foreach (KeyValuePair<Pet, Grant> item4 in NhEgAvUfo9d)
		{
			item4.Deconstruct(out key, out var value2);
			Pet p_2 = key;
			Grant grant = value2;
			int num5 = grant.RNIEXsLEJKB() - (int)(mvRgA9vIHED - grant.tHGEX9ikNqh());
			SpiritState spiritState4 = BZDgAOG0sNs(p_2);
			if (spiritState4 == null || spiritState4.Died || num5 <= 0)
			{
				continue;
			}
			GuardState guardState4 = spiritState4.DhhgihspGPI(grant.Source);
			if (!guardState4.Permanent && guardState4.Turns <= num5)
			{
				guardState4.Turns = num5;
				guardState4.Permanent = false;
				guardState4.CountdownUnknown = false;
				guardState4.SkillId = grant.Source;
				int num = (guardState4.MaximumTurns = 0);
				int minimumTurns4 = num;
				guardState4.MinimumTurns = minimumTurns4;
				GuardState guardState5 = guardState4;
				string text = cat?.Skill(grant.Source)?.Name;
				if (text == null)
				{
					value3 = grant.Source;
					text = value3 switch
					{
						3774u => "丰稔庆典", 
						3732u => "礼剑", 
						3424u => "音域共鸣", 
						3227u => "疏云唤梦", 
						_ => "条件防控", 
					};
				}
				guardState5.Skill = text;
				guardState4.Scope = "AllAbnormal";
				guardState4.Source = GuardSource.Inferred;
				guardState4.LastSettledRound = mvRgA9vIHED;
			}
		}
		foreach (KeyValuePair<Pet, uint> item5 in NSrgAt7WH7d)
		{
			item5.Deconstruct(out key, out value3);
			Pet p_3 = key;
			uint num7 = value3;
			SpiritState spiritState5 = BZDgAOG0sNs(p_3);
			if (spiritState5 != null && !spiritState5.Died && !spiritState5.DhhgihspGPI(num7).Permanent)
			{
				GuardState guardState6 = spiritState5.DhhgihspGPI(num7);
				guardState6.Turns = 0;
				guardState6.CountdownUnknown = true;
				int num = (guardState6.MaximumTurns = 0);
				int minimumTurns5 = num;
				guardState6.MinimumTurns = minimumTurns5;
				guardState6.SkillId = num7;
				guardState6.Skill = cat?.Skill(num7)?.Name ?? ((num7 == 2682) ? "乾明四至" : "遮云蔽日");
				guardState6.Scope = "AllAbnormal";
				guardState6.Source = GuardSource.Inferred;
			}
		}
		foreach (var item6 in jhCgADr1Dx3())
		{
			item6.Item2.urqgiRjMxhD();
		}
	}

	internal int? UARgAVCJfVn(uint P_0, byte P_1)
	{
		return jDXgAWct8GP.GetValueOrDefault(new Pet(P_0, P_1));
	}

	static GuardLifecycleMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
