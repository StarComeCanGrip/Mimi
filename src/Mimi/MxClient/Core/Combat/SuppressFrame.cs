using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public readonly record struct SuppressFrame(
    string Name,
    uint Cmd,
    uint Serial,
    byte[] Body,
    bool ExpectAck,
    int SettleMs)
{

	public string CmdText => "0x" + Cmd.ToString("X");

	static SuppressFrame()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

