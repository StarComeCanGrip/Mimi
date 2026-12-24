using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class SwapFixView : IEquatable<SwapFixView>
{

	[CompilerGenerated]
	private Type DayH8Cx5QJ5
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.SwapFixView).TypeHandle);
		}
	}

	public int Active { get; init; }

	public int Prev { get; init; }

	public long ChangedAt { get; init; }

	public ushort[][] Skills { get; init; }

	public uint Account { get; init; }

	public long Connection { get; init; }

	public long BattleStartedAt { get; init; }

	public int Generation { get; init; }

	public SwapFixView(int Active, int Prev, long ChangedAt, ushort[][] Skills, uint Account = 0u, long Connection = 0L, long BattleStartedAt = 0L, int Generation = 0)
	{
		this.Active = Active;
		this.Prev = Prev;
		this.ChangedAt = ChangedAt;
		this.Skills = Skills;
		this.Account = Account;
		this.Connection = Connection;
		this.BattleStartedAt = BattleStartedAt;
		this.Generation = Generation;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SwapFixView");
		stringBuilder.Append(" { ");
		if (Y1RH8tOObLj(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Y1RH8tOObLj(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Active = ");
		P_0.Append(Active.ToString());
		P_0.Append(", Prev = ");
		P_0.Append(Prev.ToString());
		P_0.Append(", ChangedAt = ");
		P_0.Append(ChangedAt.ToString());
		P_0.Append(", Skills = ");
		P_0.Append(Skills);
		P_0.Append(", Account = ");
		P_0.Append(Account.ToString());
		P_0.Append(", Connection = ");
		P_0.Append(Connection.ToString());
		P_0.Append(", BattleStartedAt = ");
		P_0.Append(BattleStartedAt.ToString());
		P_0.Append(", Generation = ");
		P_0.Append(Generation.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SwapFixView? left, SwapFixView? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SwapFixView? left, SwapFixView? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(DayH8Cx5QJ5) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Active)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Prev)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.ChangedAt)) * -1521134295 + EqualityComparer<ushort[][]>.Default.GetHashCode(this.Skills)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Account)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Connection)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.BattleStartedAt)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Generation);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SwapFixView);
	}

	[CompilerGenerated]
	public bool Equals(SwapFixView? other)
	{
		int num = 3;
		while ((object)this != other)
		{
			while (true)
			{
				IL_0128:
				if ((object)other != null)
				{
					while (DayH8Cx5QJ5 == other.DayH8Cx5QJ5)
					{
						while (EqualityComparer<int>.Default.Equals(this.Active, other.Active))
						{
							while (EqualityComparer<int>.Default.Equals(this.Prev, other.Prev) && EqualityComparer<long>.Default.Equals(this.ChangedAt, other.ChangedAt) && EqualityComparer<ushort[][]>.Default.Equals(this.Skills, other.Skills))
							{
								while (EqualityComparer<uint>.Default.Equals(this.Account, other.Account))
								{
									int num2;
									if (EqualityComparer<long>.Default.Equals(this.Connection, other.Connection))
									{
										if (EqualityComparer<long>.Default.Equals(this.BattleStartedAt, other.BattleStartedAt))
										{
											goto IL_0078;
										}
										num2 = 14;
									}
									else
									{
										num2 = 7;
									}
									num = num2;
									while (true)
									{
										switch (num)
										{
										case 995:
											break;
										case 6:
											goto end_IL_000a;
										case 5:
											goto IL_0078;
										case 7:
										case 14:
											goto end_IL_005e;
										case 4:
											goto IL_00ad;
										default:
											goto end_IL_0128;
										case 1:
											goto IL_00cd;
										case 2:
											goto IL_0128;
										case 0:
											goto IL_0130;
										}
										continue;
										end_IL_000a:
										break;
									}
									continue;
									IL_0078:
									return EqualityComparer<int>.Default.Equals(this.Generation, other.Generation);
									end_IL_005e:
									break;
								}
								break;
								IL_00ad:;
							}
							break;
							IL_00cd:;
						}
						break;
						IL_0130:;
					}
				}
				return false;
				end_IL_0128:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private SwapFixView(SwapFixView original)
	{
		this.Active = original.Active;
		this.Prev = original.Prev;
		this.ChangedAt = original.ChangedAt;
		this.Skills = original.Skills;
		this.Account = original.Account;
		this.Connection = original.Connection;
		this.BattleStartedAt = original.BattleStartedAt;
		this.Generation = original.Generation;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Active, out int Prev, out long ChangedAt, out ushort[][] Skills, out uint Account, out long Connection, out long BattleStartedAt, out int Generation)
	{
		Active = this.Active;
		Prev = this.Prev;
		ChangedAt = this.ChangedAt;
		Skills = this.Skills;
		Account = this.Account;
		Connection = this.Connection;
		BattleStartedAt = this.BattleStartedAt;
		Generation = this.Generation;
	}

	static SwapFixView()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
