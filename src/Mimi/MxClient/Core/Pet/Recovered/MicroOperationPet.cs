using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet.Recovered;

internal sealed class MicroOperationPet : IEquatable<MicroOperationPet>
{
	[CompilerGenerated]
	private sealed class CallbackScope24_0
	{
		public int u8g0iy17Sbg;

		public uint PU80igXDkPX;

		static CallbackScope24_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private Type NaSyO29J956
	{
		[CompilerGenerated]
		get
		{
			return typeof(MicroOperationPet);
		}
	}

	public int Slot { get; init; }

	public string Name { get; init; }

	[CompilerGenerated]
	private IReadOnlyList<MicroOperationSkill> wnjyDuPWVrS;

	[CompilerGenerated]
	private int CFmyDKRoxAx;

	[CompilerGenerated]
	private uint dtcyDPOH2yv;

	public MicroOperationPet(int P_0, string P_1, IReadOnlyList<MicroOperationSkill> P_2, int P_3 = 0, uint P_4 = 0u)
	{
		this.Slot = P_0;
		this.Name = P_1;
		wnjyDuPWVrS = P_2;
		CFmyDKRoxAx = P_3;
		dtcyDPOH2yv = P_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<MicroOperationSkill> dapyOTMDEZD()
	{
		return wnjyDuPWVrS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void rT9yOAO0EZw(IReadOnlyList<MicroOperationSkill> P_0)
	{
		wnjyDuPWVrS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int i0AyOfaZefv()
	{
		return CFmyDKRoxAx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void xDCyOzFBFBE(int P_0)
	{
		CFmyDKRoxAx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint ra7yDyceQux()
	{
		return dtcyDPOH2yv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void pxUyDgYm0RZ(uint P_0)
	{
		dtcyDPOH2yv = P_0;
	}

	public override string ToString()
	{
		return $"{Slot}. {Name}";
	}

	internal static MicroOperationPet? xcwyOhhkTSM(IEnumerable<MicroOperationPet> P_0, int P_1, uint P_2)
	{
		CallbackScope24_0 CS_0024_003C_003E8__locals6 = new CallbackScope24_0();
		CS_0024_003C_003E8__locals6.u8g0iy17Sbg = P_1;
		CS_0024_003C_003E8__locals6.PU80igXDkPX = P_2;
		if (CS_0024_003C_003E8__locals6.u8g0iy17Sbg > 0 && CS_0024_003C_003E8__locals6.PU80igXDkPX != 0)
		{
			MicroOperationPet[] array = P_0.Where((MicroOperationPet p) => p.i0AyOfaZefv() == CS_0024_003C_003E8__locals6.u8g0iy17Sbg && p.ra7yDyceQux() == CS_0024_003C_003E8__locals6.PU80igXDkPX).Take(2).ToArray();
			if (array.Length != 1)
			{
				return null;
			}
			return array[0];
		}
		return null;
	}

	[CompilerGenerated]
	private bool StmyOX52eTQ(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Slot = ");
		P_0.Append(Slot.ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Skills = ");
		P_0.Append(dapyOTMDEZD());
		P_0.Append(", Species = ");
		P_0.Append(i0AyOfaZefv().ToString());
		P_0.Append(", CatchTime = ");
		P_0.Append(ra7yDyceQux().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MicroOperationPet? P_0, MicroOperationPet? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(MicroOperationPet? P_0, MicroOperationPet? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(NaSyO29J956) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Slot)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<IReadOnlyList<MicroOperationSkill>>.Default.GetHashCode(wnjyDuPWVrS)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(CFmyDKRoxAx)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(dtcyDPOH2yv);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as MicroOperationPet);
	}

	[CompilerGenerated]
	public bool Equals(MicroOperationPet? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && NaSyO29J956 == P_0.NaSyO29J956 && EqualityComparer<int>.Default.Equals(this.Slot, P_0.Slot) && EqualityComparer<string>.Default.Equals(this.Name, P_0.Name) && EqualityComparer<IReadOnlyList<MicroOperationSkill>>.Default.Equals(wnjyDuPWVrS, P_0.wnjyDuPWVrS) && EqualityComparer<int>.Default.Equals(CFmyDKRoxAx, P_0.CFmyDKRoxAx))
			{
				return EqualityComparer<uint>.Default.Equals(dtcyDPOH2yv, P_0.dtcyDPOH2yv);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public MicroOperationPet oXvyORmPCm3()
	{
		return new MicroOperationPet(this);
	}

	[CompilerGenerated]
	private MicroOperationPet(MicroOperationPet P_0)
	{
		this.Slot = P_0.Slot;
		this.Name = P_0.Name;
		wnjyDuPWVrS = P_0.wnjyDuPWVrS;
		CFmyDKRoxAx = P_0.CFmyDKRoxAx;
		dtcyDPOH2yv = P_0.dtcyDPOH2yv;
	}

	[CompilerGenerated]
	public void jTIyOQvpdMM(out int P_0, out string P_1, out IReadOnlyList<MicroOperationSkill> P_2, out int P_3, out uint P_4)
	{
		P_0 = Slot;
		P_1 = Name;
		P_2 = dapyOTMDEZD();
		P_3 = i0AyOfaZefv();
		P_4 = ra7yDyceQux();
	}

	static MicroOperationPet()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
