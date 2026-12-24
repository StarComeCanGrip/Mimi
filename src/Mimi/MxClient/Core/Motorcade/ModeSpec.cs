using System;
using Mimi.Deobfuscation;


namespace MxClient.Core.Motorcade;

public sealed class ModeSpec
{
	public uint Match;

	public uint Query;

	public uint Cancel;

	public byte[] Tail;

	public static ModeSpec For(MotorcadeMode m)
	{
		ModeSpec result;
		switch (m)
		{
		case MotorcadeMode.Memory:
			result = new ModeSpec
			{
				Match = 722542u,
				Query = 722541u,
				Cancel = 722543u
			};
			break;
		case MotorcadeMode.Category:
			result = new ModeSpec
			{
				Match = 722514u,
				Query = 722513u,
				Cancel = 722515u
			};
			break;
		case MotorcadeMode.Ladder:
		{
			ModeSpec modeSpec = new ModeSpec();
			modeSpec.Match = 722201u;
			modeSpec.Query = 720897u;
			modeSpec.Cancel = 722199u;
			modeSpec.Tail = new byte[2] { 16, 0 };
			result = modeSpec;
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("m");
		case MotorcadeMode.Peak:
		{
			ModeSpec modeSpec = new ModeSpec();
			modeSpec.Match = 722201u;
			modeSpec.Query = 722196u;
			modeSpec.Cancel = 722199u;
			modeSpec.Tail = new byte[2] { 16, 1 };
			result = modeSpec;
			break;
		}
		}
		return result;
	}

	public ModeSpec()
	{
		Tail = Array.Empty<byte>();
	}

	static ModeSpec()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
