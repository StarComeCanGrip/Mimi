using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Hardening;

public sealed class IpcVerdict : IEquatable<IpcVerdict>
{

	[CompilerGenerated]
	private Type ymMx1pmqyf
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Hardening.IpcVerdict).TypeHandle);
		}
	}

	public IpcStatus Status { get; init; }

	public byte[] Body { get; init; }

	public string Detail { get; init; }

	public bool Ok => Status == IpcStatus.Ok;

	public IpcVerdict(IpcStatus Status, byte[] Body, string Detail)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = Status;
		this.Body = Body;
		this.Detail = Detail;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("IpcVerdict");
		stringBuilder.Append(" { ");
		if (T41xKfWgdS(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool T41xKfWgdS(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Status = ");
		P_0.Append(Status.ToString());
		while (true)
		{
			P_0.Append(", Body = ");
			int num = 12;
			while (true)
			{
				IL_00ab:
				P_0.Append(Body);
				while (true)
				{
					IL_0061:
					P_0.Append(", Detail = ");
					while (true)
					{
						IL_008e:
						P_0.Append((object?)Detail);
						P_0.Append(", Ok = ");
						while (true)
						{
							P_0.Append(Ok.ToString());
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 992:
									continue;
								case 0:
									goto end_IL_0006;
								case 1:
									goto end_IL_0032;
								case 4:
									goto IL_0061;
								case 3:
									goto IL_008e;
								case 12:
									goto IL_00ab;
								}
								return true;
								end_IL_0006:
								break;
							}
							continue;
							end_IL_0032:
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
	public static bool operator !=(IpcVerdict? left, IpcVerdict? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(IpcVerdict? left, IpcVerdict? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(ymMx1pmqyf) * -1521134295 + EqualityComparer<IpcStatus>.Default.GetHashCode(this.Status)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.Body)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as IpcVerdict);
	}

	[CompilerGenerated]
	public bool Equals(IpcVerdict? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null)
			{
				if (ymMx1pmqyf == other.ymMx1pmqyf && EqualityComparer<IpcStatus>.Default.Equals(this.Status, other.Status) && EqualityComparer<byte[]>.Default.Equals(this.Body, other.Body))
				{
					return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private IpcVerdict(IpcVerdict original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = original.Status;
		this.Body = original.Body;
		this.Detail = original.Detail;
	}

	[CompilerGenerated]
	public void Deconstruct(out IpcStatus Status, out byte[] Body, out string Detail)
	{
		Status = this.Status;
		Body = this.Body;
		Detail = this.Detail;
	}

	static IpcVerdict()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
