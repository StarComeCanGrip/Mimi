using System.Collections.Generic;

namespace MxClient.Core.Pet.Recovered;

internal sealed record EmergencyPetOption(int Index, string Name, IReadOnlyList<EmergencySkillOption> Skills)
{
	public override string ToString() => $"{Index}. {Name}";
}
