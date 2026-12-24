using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

public sealed class ServerNotice : IEquatable<ServerNotice>
{

	[CompilerGenerated]
	private Type tQDy9ntcSx0
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.ServerNotice).TypeHandle);
		}
	}

	public string Id { get; init; }

	public string Kind { get; init; }

	public string Title { get; init; }

	public string Body { get; init; }

	public string Severity { get; init; }

	public string? Version { get; init; }

	public bool Mandatory { get; init; }

	public DateTimeOffset? CreatedAt { get; init; }

	public DateTimeOffset? EndsAt { get; init; }

	public ServerNotice(string Id, string Kind, string Title, string Body, string Severity, string? Version, bool Mandatory, DateTimeOffset? CreatedAt, DateTimeOffset? EndsAt)
	{
		this.Id = Id;
		this.Kind = Kind;
		this.Title = Title;
		this.Body = Body;
		this.Severity = Severity;
		this.Version = Version;
		this.Mandatory = Mandatory;
		this.CreatedAt = CreatedAt;
		this.EndsAt = EndsAt;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerNotice");
		stringBuilder.Append(" { ");
		if (jFny9FVX584(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool jFny9FVX584(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Id = ");
		P_0.Append((object?)Id);
		P_0.Append(", Kind = ");
		P_0.Append((object?)Kind);
		P_0.Append(", Title = ");
		P_0.Append((object?)Title);
		P_0.Append(", Body = ");
		P_0.Append((object?)Body);
		P_0.Append(", Severity = ");
		P_0.Append((object?)Severity);
		P_0.Append(", Version = ");
		P_0.Append((object?)Version);
		P_0.Append(", Mandatory = ");
		P_0.Append(Mandatory.ToString());
		P_0.Append(", CreatedAt = ");
		P_0.Append(CreatedAt.ToString());
		P_0.Append(", EndsAt = ");
		P_0.Append(EndsAt.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ServerNotice? left, ServerNotice? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ServerNotice? left, ServerNotice? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(tQDy9ntcSx0) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Title)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Body)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Severity)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Mandatory)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.CreatedAt)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(this.EndsAt);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ServerNotice);
	}

	[CompilerGenerated]
	public bool Equals(ServerNotice? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && tQDy9ntcSx0 == other.tQDy9ntcSx0 && EqualityComparer<string>.Default.Equals(this.Id, other.Id))
			{
				if (EqualityComparer<string>.Default.Equals(this.Kind, other.Kind) && EqualityComparer<string>.Default.Equals(this.Title, other.Title) && EqualityComparer<string>.Default.Equals(this.Body, other.Body) && EqualityComparer<string>.Default.Equals(this.Severity, other.Severity) && EqualityComparer<string>.Default.Equals(this.Version, other.Version) && EqualityComparer<bool>.Default.Equals(this.Mandatory, other.Mandatory) && EqualityComparer<DateTimeOffset?>.Default.Equals(this.CreatedAt, other.CreatedAt))
				{
					return EqualityComparer<DateTimeOffset?>.Default.Equals(this.EndsAt, other.EndsAt);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ServerNotice(ServerNotice original)
	{
		this.Id = original.Id;
		this.Kind = original.Kind;
		this.Title = original.Title;
		this.Body = original.Body;
		this.Severity = original.Severity;
		this.Version = original.Version;
		this.Mandatory = original.Mandatory;
		this.CreatedAt = original.CreatedAt;
		this.EndsAt = original.EndsAt;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Id, out string Kind, out string Title, out string Body, out string Severity, out string? Version, out bool Mandatory, out DateTimeOffset? CreatedAt, out DateTimeOffset? EndsAt)
	{
		Id = this.Id;
		Kind = this.Kind;
		Title = this.Title;
		Body = this.Body;
		Severity = this.Severity;
		Version = this.Version;
		Mandatory = this.Mandatory;
		CreatedAt = this.CreatedAt;
		EndsAt = this.EndsAt;
	}

	static ServerNotice()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
