using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Integrity;

public sealed class IntegrityEntry : IEquatable<IntegrityEntry>
{

	[CompilerGenerated]
	private Type jnZ8eW4NQB
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Integrity.IntegrityEntry).TypeHandle);
		}
	}

	public string Path { get; init; }

	public EntryStatus Status { get; init; }

	public string Expected { get; init; }

	public string Actual { get; init; }

	public bool Critical { get; init; }

	public string Detail { get; init; }

	public IntegrityEntry(string Path, EntryStatus Status, string Expected, string Actual, bool Critical, string Detail)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Path = Path;
		this.Status = Status;
		this.Expected = Expected;
		this.Actual = Actual;
		this.Critical = Critical;
		this.Detail = Detail;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("IntegrityEntry");
		stringBuilder.Append(" { ");
		if (GWv88tMHdh(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool GWv88tMHdh(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Path = ");
		while (true)
		{
			P_0.Append((object?)Path);
			while (true)
			{
				IL_00c4:
				P_0.Append(", Status = ");
				while (true)
				{
					P_0.Append(Status.ToString());
					P_0.Append(", Expected = ");
					while (true)
					{
						IL_0089:
						P_0.Append((object?)Expected);
						while (true)
						{
							IL_0104:
							P_0.Append(", Actual = ");
							while (true)
							{
								P_0.Append((object?)Actual);
								P_0.Append(", Critical = ");
								while (true)
								{
									IL_00a7:
									P_0.Append(Critical.ToString());
									P_0.Append(", Detail = ");
									P_0.Append((object?)Detail);
									int num = 14;
									while (true)
									{
										switch (num)
										{
										case 994:
											break;
										case 6:
											goto end_IL_0003;
										default:
											goto end_IL_004c;
										case 0:
											goto IL_0089;
										case 2:
											goto end_IL_005e;
										case 1:
											goto IL_00a7;
										case 3:
											goto IL_00c4;
										case 14:
											return true;
										case 5:
											goto IL_0104;
										}
										continue;
										end_IL_0003:
										break;
									}
									break;
								}
								continue;
								end_IL_004c:
								break;
							}
							break;
						}
						break;
					}
					continue;
					end_IL_005e:
					break;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public static bool operator !=(IntegrityEntry? left, IntegrityEntry? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(IntegrityEntry? left, IntegrityEntry? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(jnZ8eW4NQB) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Path)) * -1521134295 + EqualityComparer<EntryStatus>.Default.GetHashCode(this.Status)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Expected)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Actual)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Critical)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as IntegrityEntry);
	}

	[CompilerGenerated]
	public bool Equals(IntegrityEntry? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && jnZ8eW4NQB == other.jnZ8eW4NQB && EqualityComparer<string>.Default.Equals(this.Path, other.Path) && EqualityComparer<EntryStatus>.Default.Equals(this.Status, other.Status) && EqualityComparer<string>.Default.Equals(this.Expected, other.Expected) && EqualityComparer<string>.Default.Equals(this.Actual, other.Actual) && EqualityComparer<bool>.Default.Equals(this.Critical, other.Critical))
			{
				return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private IntegrityEntry(IntegrityEntry original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Path = original.Path;
		this.Status = original.Status;
		this.Expected = original.Expected;
		this.Actual = original.Actual;
		this.Critical = original.Critical;
		this.Detail = original.Detail;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Path, out EntryStatus Status, out string Expected, out string Actual, out bool Critical, out string Detail)
	{
		Path = this.Path;
		Status = this.Status;
		Expected = this.Expected;
		Actual = this.Actual;
		Critical = this.Critical;
		Detail = this.Detail;
	}

	static IntegrityEntry()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
