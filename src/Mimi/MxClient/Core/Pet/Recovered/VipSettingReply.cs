using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Pet.Recovered;

internal  struct VipSettingReply : IEquatable<VipSettingReply>
{
	[CompilerGenerated]
	private  bool ExOHeNv7haj;

	[CompilerGenerated]
	private  bool? poAHe2VZoYn;

	public VipSettingReply(bool P_0, bool? P_1)
	{
		ExOHeNv7haj = P_0;
		poAHe2VZoYn = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool ICJHewU55f4()
	{
		return ExOHeNv7haj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void dbQHeCN03LF(bool P_0)
	{
		ExOHeNv7haj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool? bFCHeXGthLu()
	{
		return poAHe2VZoYn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void KWjHeRQe9tw(bool? P_0)
	{
		poAHe2VZoYn = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VipSettingReply");
		stringBuilder.Append(" { ");
		if (jEXHemCiHBJ(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool jEXHemCiHBJ(StringBuilder P_0)
	{
		P_0.Append("Sent = ");
		P_0.Append(ICJHewU55f4().ToString());
		P_0.Append(", Enabled = ");
		P_0.Append(bFCHeXGthLu().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(VipSettingReply P_0, VipSettingReply P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(VipSettingReply P_0, VipSettingReply P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(ExOHeNv7haj) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(poAHe2VZoYn);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is VipSettingReply)
		{
			return Equals((VipSettingReply)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(VipSettingReply P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(ExOHeNv7haj, P_0.ExOHeNv7haj))
		{
			return EqualityComparer<bool?>.Default.Equals(poAHe2VZoYn, P_0.poAHe2VZoYn);
		}
		return false;
	}

	[CompilerGenerated]
	public void WG5Hetpj51K(out bool P_0, out bool? P_1)
	{
		P_0 = ICJHewU55f4();
		P_1 = bFCHeXGthLu();
	}

	static VipSettingReply()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
