using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Data.Update;

public sealed class UpdateStatus : IEquatable<UpdateStatus>
{

	[CompilerGenerated]
	private Type Jdng8sDqHXj
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Data.Update.UpdateStatus).TypeHandle);
		}
	}

	public UpdatePhase Phase { get; init; }

	public string Text { get; init; }

	public string? Detail { get; init; }

	public string ShortNote
	{
		get
		{
			string result;
			switch (Phase)
			{
			case UpdatePhase.Failed:
				result = "更新失败";
				break;
			case UpdatePhase.Offline:
				result = "离线";
				break;
			case UpdatePhase.Blocked:
				result = "请更新奶龙";
				break;
			case UpdatePhase.Ready:
				result = "数据待重启";
				break;
			default:
				result = "";
				break;
			}
			return result;
		}
	}

	public UpdateStatus(UpdatePhase Phase, string Text, string? Detail = null)
	{
		this.Phase = Phase;
		this.Text = Text;
		this.Detail = Detail;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UpdateStatus");
		stringBuilder.Append(" { ");
		if (CeIg8kyePxv(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool CeIg8kyePxv(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Phase = ");
		P_0.Append(Phase.ToString());
		P_0.Append(", Text = ");
		P_0.Append((object?)Text);
		P_0.Append(", Detail = ");
		P_0.Append((object?)Detail);
		P_0.Append(", ShortNote = ");
		P_0.Append((object?)ShortNote);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(UpdateStatus? left, UpdateStatus? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(UpdateStatus? left, UpdateStatus? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(Jdng8sDqHXj) * -1521134295 + EqualityComparer<UpdatePhase>.Default.GetHashCode(this.Phase)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Text)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as UpdateStatus);
	}

	[CompilerGenerated]
	public bool Equals(UpdateStatus? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && Jdng8sDqHXj == other.Jdng8sDqHXj && EqualityComparer<UpdatePhase>.Default.Equals(this.Phase, other.Phase))
			{
				if (EqualityComparer<string>.Default.Equals(this.Text, other.Text))
				{
					return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private UpdateStatus(UpdateStatus original)
	{
		this.Phase = original.Phase;
		this.Text = original.Text;
		this.Detail = original.Detail;
	}

	[CompilerGenerated]
	public void Deconstruct(out UpdatePhase Phase, out string Text, out string? Detail)
	{
		Phase = this.Phase;
		Text = this.Text;
		Detail = this.Detail;
	}

	static UpdateStatus()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
