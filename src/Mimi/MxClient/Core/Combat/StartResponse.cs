using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class StartResponse
{

	public ReturnCode Code { get; set; }

	public byte CombatType { get; set; }

	public byte CanCombat { get; set; }

	public ObjCombatInfo MyInfo { get; set; }

	public ObjCombatInfo RivalInfo { get; set; }

	public SpiritInfo? MyCurSpirit { get; set; }

	public SpiritInfo? RivalCurSpirit { get; set; }

	public int Trailing { get; set; }

	public bool IsEmptySuccess
	{
		get
		{
			if (Code.Code == 0 && CombatType == 0 && MyInfo.Spirits.Count == 0)
			{
				return RivalInfo.Spirits.Count == 0;
			}
			return false;
		}
	}

	public StartResponse()
	{
		this.Code = new ReturnCode(0, "");
		this.MyInfo = new ObjCombatInfo();
		this.RivalInfo = new ObjCombatInfo();
	}

	static StartResponse()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
