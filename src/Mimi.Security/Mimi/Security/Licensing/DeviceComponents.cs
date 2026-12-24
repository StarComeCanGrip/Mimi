using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Licensing;

public sealed class DeviceComponents : IEquatable<DeviceComponents>
{

	[CompilerGenerated]
	private Type XS70JHmaGv
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Licensing.DeviceComponents).TypeHandle);
		}
	}

	public string MachineGuid { get; init; }

	public string MachineName { get; init; }

	public string UserName { get; init; }

	public string VolumeSerial { get; init; }

	public DeviceComponents(string MachineGuid, string MachineName, string UserName, string VolumeSerial)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.MachineGuid = MachineGuid;
		this.MachineName = MachineName;
		this.UserName = UserName;
		this.VolumeSerial = VolumeSerial;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DeviceComponents");
		stringBuilder.Append(" { ");
		if (Ovw04wPlrR(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Ovw04wPlrR(StringBuilder P_0)
	{
		int num = 3;
		while (true)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			while (true)
			{
				IL_0079:
				P_0.Append("MachineGuid = ");
				P_0.Append((object?)MachineGuid);
				P_0.Append(", MachineName = ");
				while (true)
				{
					IL_00a4:
					P_0.Append((object?)MachineName);
					while (true)
					{
						P_0.Append(", UserName = ");
						while (true)
						{
							IL_0095:
							P_0.Append((object?)UserName);
							while (true)
							{
								IL_0087:
								P_0.Append(", VolumeSerial = ");
								P_0.Append((object?)VolumeSerial);
								num = 12;
								while (true)
								{
									switch (num)
									{
									case 993:
										break;
									case 4:
										goto end_IL_0007;
									case 3:
										goto end_IL_0043;
									case 12:
										return true;
									case 2:
										goto IL_0079;
									case 5:
										goto IL_0087;
									case 0:
										goto IL_0095;
									default:
										goto IL_00a4;
									}
									continue;
									end_IL_0007:
									break;
								}
								break;
							}
							break;
						}
						continue;
						end_IL_0043:
						break;
					}
					break;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public static bool operator !=(DeviceComponents? left, DeviceComponents? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(DeviceComponents? left, DeviceComponents? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(XS70JHmaGv) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.MachineGuid)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.MachineName)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.UserName)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.VolumeSerial);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as DeviceComponents);
	}

	[CompilerGenerated]
	public bool Equals(DeviceComponents? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && XS70JHmaGv == other.XS70JHmaGv && EqualityComparer<string>.Default.Equals(this.MachineGuid, other.MachineGuid) && EqualityComparer<string>.Default.Equals(this.MachineName, other.MachineName) && EqualityComparer<string>.Default.Equals(this.UserName, other.UserName))
			{
				return EqualityComparer<string>.Default.Equals(this.VolumeSerial, other.VolumeSerial);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private DeviceComponents(DeviceComponents original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.MachineGuid = original.MachineGuid;
		this.MachineName = original.MachineName;
		this.UserName = original.UserName;
		this.VolumeSerial = original.VolumeSerial;
	}

	[CompilerGenerated]
	public void Deconstruct(out string MachineGuid, out string MachineName, out string UserName, out string VolumeSerial)
	{
		MachineGuid = this.MachineGuid;
		MachineName = this.MachineName;
		UserName = this.UserName;
		VolumeSerial = this.VolumeSerial;
	}

	static DeviceComponents()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
