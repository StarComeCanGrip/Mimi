using System;
using System.Buffers.Binary;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class VirtualMovementPolicy
{
	public const uint MovementCommand = 196613u;

	public static bool ShouldSuppress(ReadOnlySpan<byte> data, bool enabled, uint account)
	{
		if (enabled && account != 0 && data.Length >= 20 && data.Length <= 65555)
		{
			if (BinaryPrimitives.ReadUInt16BigEndian(data) == 38183)
			{
				ref ReadOnlySpan<byte> reference = ref data;
				if (BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(4, reference.Length - 4)) == 196613)
				{
					reference = ref data;
					if (BinaryPrimitives.ReadUInt32BigEndian(reference.Slice(8, reference.Length - 8)) == account)
					{
						int length = data.Length;
						reference = ref data;
						return length == 20 + BinaryPrimitives.ReadUInt16BigEndian(reference.Slice(18, reference.Length - 18));
					}
				}
			}
			return false;
		}
		return false;
	}

	static VirtualMovementPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
