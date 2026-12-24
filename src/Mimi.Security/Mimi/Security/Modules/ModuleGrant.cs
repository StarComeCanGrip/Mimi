using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Modules;

public sealed class ModuleGrant : IEquatable<ModuleGrant>
{

	[CompilerGenerated]
	private Type ylMXaTJ2Ys
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Modules.ModuleGrant).TypeHandle);
		}
	}

	public string Module { get; init; }

	public string Version { get; init; }

	public string Sha256 { get; init; }

	public string Edition { get; init; }

	public string Plan { get; init; }

	public string License { get; init; }

	public string Device { get; init; }

	public long NotBefore { get; init; }

	public long NotAfter { get; init; }

	public string Jti { get; init; }

	public string Alg { get; init; }

	public string KeyId { get; init; }

	public string Signature { get; init; }

	public ModuleGrant(string Module, string Version, string Sha256, string Edition, string Plan, string License, string Device, long NotBefore, long NotAfter, string Jti, string Alg, string KeyId, string Signature)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Module = Module;
		this.Version = Version;
		this.Sha256 = Sha256;
		this.Edition = Edition;
		this.Plan = Plan;
		this.License = License;
		this.Device = Device;
		this.NotBefore = NotBefore;
		this.NotAfter = NotAfter;
		this.Jti = Jti;
		this.Alg = Alg;
		this.KeyId = KeyId;
		this.Signature = Signature;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ModuleGrant");
		stringBuilder.Append(" { ");
		if (EtcXhSDLX2(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool EtcXhSDLX2(StringBuilder P_0)
	{
		int num = 11;
		while (true)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			while (true)
			{
				IL_01b7:
				P_0.Append("Module = ");
				while (true)
				{
					IL_0234:
					P_0.Append((object?)Module);
					P_0.Append(", Version = ");
					while (true)
					{
						P_0.Append((object?)Version);
						num = 13;
						while (true)
						{
							IL_01a7:
							P_0.Append(", Sha256 = ");
							while (true)
							{
								IL_01c5:
								P_0.Append((object?)Sha256);
								while (true)
								{
									IL_0113:
									P_0.Append(", Edition = ");
									while (true)
									{
										IL_0104:
										P_0.Append((object?)Edition);
										while (true)
										{
											IL_00da:
											P_0.Append(", Plan = ");
											while (true)
											{
												P_0.Append((object?)Plan);
												P_0.Append(", License = ");
												while (true)
												{
													IL_00e8:
													P_0.Append((object?)License);
													while (true)
													{
														IL_0226:
														P_0.Append(", Device = ");
														P_0.Append((object?)Device);
														P_0.Append(", NotBefore = ");
														P_0.Append(NotBefore.ToString());
														num = 24;
														while (true)
														{
															IL_01d7:
															P_0.Append(", NotAfter = ");
															while (true)
															{
																IL_0206:
																P_0.Append(NotAfter.ToString());
																P_0.Append(", Jti = ");
																while (true)
																{
																	IL_01f7:
																	P_0.Append((object?)Jti);
																	while (true)
																	{
																		IL_0199:
																		P_0.Append(", Alg = ");
																		P_0.Append((object?)Alg);
																		while (true)
																		{
																			P_0.Append(", KeyId = ");
																			while (true)
																			{
																				IL_0163:
																				P_0.Append((object?)KeyId);
																				P_0.Append(", Signature = ");
																				P_0.Append((object?)Signature);
																				num = 6;
																				while (true)
																				{
																					switch (num)
																					{
																					case 1005:
																						continue;
																					case 5:
																						goto end_IL_000b;
																					case 1:
																						goto end_IL_007f;
																					case 12:
																						goto end_IL_0090;
																					case 16:
																						goto IL_00da;
																					case 4:
																						goto IL_00e8;
																					case 11:
																						goto end_IL_00a2;
																					case 8:
																						goto IL_0104;
																					case 17:
																						goto IL_0113;
																					case 9:
																						goto IL_0163;
																					case 2:
																						goto IL_0199;
																					case 13:
																						goto IL_01a7;
																					case 10:
																						goto IL_01b7;
																					case 14:
																						goto IL_01c5;
																					case 24:
																						goto IL_01d7;
																					case 7:
																						goto IL_01f7;
																					case 15:
																						goto IL_0206;
																					case 0:
																						goto IL_0226;
																					case 3:
																						goto IL_0234;
																					}
																					return true;
																					end_IL_000b:
																					break;
																				}
																				break;
																			}
																			continue;
																			end_IL_007f:
																			break;
																		}
																		break;
																	}
																	break;
																}
																break;
															}
															break;
														}
														break;
													}
													break;
												}
												continue;
												end_IL_0090:
												break;
											}
											break;
										}
										break;
									}
									break;
								}
								break;
							}
							break;
						}
						continue;
						end_IL_00a2:
						break;
					}
					break;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public static bool operator !=(ModuleGrant? left, ModuleGrant? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ModuleGrant? left, ModuleGrant? right)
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
		return ((((((((((((EqualityComparer<Type>.Default.GetHashCode(ylMXaTJ2Ys) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Module)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Sha256)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Edition)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Plan)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.License)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Device)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.NotBefore)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.NotAfter)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Jti)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Alg)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.KeyId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Signature);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ModuleGrant);
	}

	[CompilerGenerated]
	public bool Equals(ModuleGrant? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null)
			{
				while (ylMXaTJ2Ys == other.ylMXaTJ2Ys)
				{
					while (EqualityComparer<string>.Default.Equals(this.Module, other.Module))
					{
						while (EqualityComparer<string>.Default.Equals(this.Version, other.Version) && EqualityComparer<string>.Default.Equals(this.Sha256, other.Sha256))
						{
							while (EqualityComparer<string>.Default.Equals(this.Edition, other.Edition))
							{
								while (EqualityComparer<string>.Default.Equals(this.Plan, other.Plan))
								{
									while (EqualityComparer<string>.Default.Equals(this.License, other.License))
									{
										while (EqualityComparer<string>.Default.Equals(this.Device, other.Device) && EqualityComparer<long>.Default.Equals(this.NotBefore, other.NotBefore) && EqualityComparer<long>.Default.Equals(this.NotAfter, other.NotAfter))
										{
											while (EqualityComparer<string>.Default.Equals(this.Jti, other.Jti))
											{
												while (true)
												{
													IL_01cb:
													if (!EqualityComparer<string>.Default.Equals(this.Alg, other.Alg))
													{
														int num = 19;
														while (true)
														{
															switch (num)
															{
															case 999:
																break;
															case 3:
																goto end_IL_0006;
															case 7:
																goto IL_008d;
															default:
																goto end_IL_018e;
															case 0:
																goto IL_00df;
															case 11:
																goto IL_00ff;
															case 1:
																goto IL_0119;
															case 8:
																goto IL_0136;
															case 5:
																goto IL_014e;
															case 6:
																goto IL_016e;
															case 10:
																goto IL_018e;
															case 2:
																goto IL_01cb;
															}
															continue;
															end_IL_0006:
															break;
														}
														break;
													}
													if (!EqualityComparer<string>.Default.Equals(this.KeyId, other.KeyId))
													{
														goto end_IL_018e;
													}
													goto IL_008d;
													IL_008d:
													return EqualityComparer<string>.Default.Equals(this.Signature, other.Signature);
												}
												goto IL_004b;
												end_IL_018e:
												break;
												IL_018e:;
											}
											break;
											IL_014e:;
										}
										break;
										IL_00ff:;
									}
									break;
									IL_004b:;
								}
								break;
								IL_016e:;
							}
							break;
							IL_00df:;
						}
						break;
						IL_0119:;
					}
					break;
					IL_0136:;
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ModuleGrant(ModuleGrant original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Module = original.Module;
		this.Version = original.Version;
		this.Sha256 = original.Sha256;
		this.Edition = original.Edition;
		this.Plan = original.Plan;
		this.License = original.License;
		this.Device = original.Device;
		this.NotBefore = original.NotBefore;
		this.NotAfter = original.NotAfter;
		this.Jti = original.Jti;
		this.Alg = original.Alg;
		this.KeyId = original.KeyId;
		this.Signature = original.Signature;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Module, out string Version, out string Sha256, out string Edition, out string Plan, out string License, out string Device, out long NotBefore, out long NotAfter, out string Jti, out string Alg, out string KeyId, out string Signature)
	{
		Module = this.Module;
		Version = this.Version;
		Sha256 = this.Sha256;
		Edition = this.Edition;
		Plan = this.Plan;
		License = this.License;
		Device = this.Device;
		NotBefore = this.NotBefore;
		NotAfter = this.NotAfter;
		Jti = this.Jti;
		Alg = this.Alg;
		KeyId = this.KeyId;
		Signature = this.Signature;
	}

	static ModuleGrant()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
