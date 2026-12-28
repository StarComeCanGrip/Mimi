namespace MxClient.Core.Pet.Recovered;

internal sealed record EmergencySkillOption(ushort Id, string Name)
{
	public override string ToString() => Name.Length == 0 ? $"0x{Id:X}" : Name;
}
