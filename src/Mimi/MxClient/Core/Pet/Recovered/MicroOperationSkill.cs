namespace MxClient.Core.Pet.Recovered;

internal sealed record MicroOperationSkill(ushort Id, string Name, int Pp, int PpMax)
{
    public override string ToString() => Name;
}
