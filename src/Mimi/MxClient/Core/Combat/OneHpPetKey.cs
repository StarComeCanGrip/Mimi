using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public readonly record struct OneHpPetKey
{
	public int Species { get; init; }

	public uint CatchTime { get; init; }

	public OneHpPetKey(int Species, uint CatchTime)
	{
		this.Species = Species;
		this.CatchTime = CatchTime;
	}

	public static OneHpPetKey Of(TeamPet pet)
	{
		return new OneHpPetKey(pet.Species, pet.CatchTime);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OneHpPetKey");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	public void Deconstruct(out int Species, out uint CatchTime)
	{
		Species = this.Species;
		CatchTime = this.CatchTime;
	}

	static OneHpPetKey()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
