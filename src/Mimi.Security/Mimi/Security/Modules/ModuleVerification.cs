using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Modules;

public sealed class ModuleVerification : IEquatable<ModuleVerification>
{

	[CompilerGenerated]
	private Type zY80ya5QGa
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Modules.ModuleVerification).TypeHandle);
		}
	}

	public bool Ok { get; init; }

	public string Reason { get; init; }

	public string ModuleId { get; init; }

	public string Version { get; init; }

	public byte[]? Payload { get; init; }

	public string Detail { get; init; }

	public ModuleVerification(bool Ok, string Reason, string ModuleId, string Version, byte[]? Payload, string Detail)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Ok = Ok;
		this.Reason = Reason;
		this.ModuleId = ModuleId;
		this.Version = Version;
		this.Payload = Payload;
		this.Detail = Detail;
	}

	public string Describe()
	{
		if (!Ok)
		{
			return Reason + " " + Detail;
		}
		return "ok " + ModuleId + "@" + Version;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModuleVerification");
		stringBuilder.Append(" { ");
		if (Snl00xF6G9(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Snl00xF6G9(StringBuilder P_0)
	{
		int num = 4;
		while (true)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			while (true)
			{
				IL_007a:
				P_0.Append("Ok = ");
				while (true)
				{
					IL_00b8:
					P_0.Append(Ok.ToString());
					while (true)
					{
						IL_0088:
						P_0.Append(", Reason = ");
						P_0.Append((object?)Reason);
						while (true)
						{
							P_0.Append(", ModuleId = ");
							P_0.Append((object?)ModuleId);
							P_0.Append(", Version = ");
							P_0.Append((object?)Version);
							while (true)
							{
								IL_0052:
								P_0.Append(", Payload = ");
								num = 7;
								while (true)
								{
									IL_00f9:
									P_0.Append(Payload);
									while (true)
									{
										IL_0065:
										P_0.Append(", Detail = ");
										P_0.Append((object?)Detail);
										num = 14;
										while (true)
										{
											switch (num)
											{
											case 995:
												break;
											case 14:
												return true;
											case 0:
												goto end_IL_0007;
											case 1:
												goto IL_0052;
											case 5:
												goto IL_0065;
											case 4:
												goto end_IL_0041;
											case 3:
												goto IL_007a;
											case 6:
												goto IL_0088;
											case 2:
												goto IL_00b8;
											default:
												goto IL_00f9;
											}
											continue;
											end_IL_0007:
											break;
										}
										break;
									}
									break;
								}
								break;
							}
							continue;
							end_IL_0041:
							break;
						}
						break;
					}
					break;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public static bool operator !=(ModuleVerification? left, ModuleVerification? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ModuleVerification? left, ModuleVerification? right)
	{
		if ((object)left == right)
		{
			return true;
		}
		return left?.Equals(right) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<Type>.Default.GetHashCode(zY80ya5QGa) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Ok)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Reason)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.ModuleId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.Payload)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ModuleVerification);
	}

	[CompilerGenerated]
	public bool Equals(ModuleVerification? other)
	{
		int num = 6;
		while ((object)this != other)
		{
			while (true)
			{
				IL_008f:
				if ((object)other != null)
				{
					while (zY80ya5QGa == other.zY80ya5QGa && EqualityComparer<bool>.Default.Equals(this.Ok, other.Ok) && EqualityComparer<string>.Default.Equals(this.Reason, other.Reason) && EqualityComparer<string>.Default.Equals(this.ModuleId, other.ModuleId) && EqualityComparer<string>.Default.Equals(this.Version, other.Version))
					{
						while (true)
						{
							IL_0094:
							if (!EqualityComparer<byte[]>.Default.Equals(this.Payload, other.Payload))
							{
								num = 13;
								while (true)
								{
									switch (num)
									{
									case 994:
										break;
									case 5:
										goto end_IL_000a;
									case 1:
										goto IL_0094;
									case 3:
										goto IL_00b3;
									case 2:
									case 4:
									case 13:
										goto end_IL_00d4;
									default:
										goto end_IL_008f;
									case 0:
										goto IL_00d4;
									}
									continue;
									end_IL_000a:
									break;
								}
								break;
							}
							goto IL_00b3;
							IL_00b3:
							return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
						}
						goto IL_008f;
						end_IL_00d4:
						break;
						IL_00d4:;
					}
				}
				return false;
				end_IL_008f:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private ModuleVerification(ModuleVerification original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Ok = original.Ok;
		this.Reason = original.Reason;
		this.ModuleId = original.ModuleId;
		this.Version = original.Version;
		this.Payload = original.Payload;
		this.Detail = original.Detail;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Ok, out string Reason, out string ModuleId, out string Version, out byte[]? Payload, out string Detail)
	{
		Ok = this.Ok;
		Reason = this.Reason;
		ModuleId = this.ModuleId;
		Version = this.Version;
		Payload = this.Payload;
		Detail = this.Detail;
	}

	static ModuleVerification()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
