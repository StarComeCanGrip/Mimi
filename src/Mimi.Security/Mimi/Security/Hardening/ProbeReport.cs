using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Hardening;

public sealed class ProbeReport : IEquatable<ProbeReport>
{

	[CompilerGenerated]
	private Type E2rxHjqkrC
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Hardening.ProbeReport).TypeHandle);
		}
	}

	public string Name { get; init; }

	public ProtectionLevel Level { get; init; }

	public ProbeVerdict Verdict { get; init; }

	public IReadOnlyList<ProbeFinding> Findings { get; init; }

	public bool ShouldBlock
	{
		get
		{
			if (Level == ProtectionLevel.Enforce)
			{
				return Verdict == ProbeVerdict.Detected;
			}
			return false;
		}
	}

	public bool AnySuspicious => Findings.Any((ProbeFinding f) => f.Suspicious);

	public ProbeReport(string Name, ProtectionLevel Level, ProbeVerdict Verdict, IReadOnlyList<ProbeFinding> Findings)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Name = Name;
		this.Level = Level;
		this.Verdict = Verdict;
		this.Findings = Findings;
	}

	public string Summary()
	{
		if (Verdict == ProbeVerdict.Disabled)
		{
			return Name + ": 已关闭";
		}
		if (Findings.Count == 0)
		{
			return Name + ": 干净";
		}
		return Name + ": " + string.Join("; ", Findings.Select((ProbeFinding f) => f.Probe + "=" + f.Detail));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ProbeReport");
		stringBuilder.Append(" { ");
		if (PFExoYgJg2(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PFExoYgJg2(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Level = ");
		P_0.Append(Level.ToString());
		P_0.Append(", Verdict = ");
		P_0.Append(Verdict.ToString());
		P_0.Append(", Findings = ");
		P_0.Append(Findings);
		P_0.Append(", ShouldBlock = ");
		P_0.Append(ShouldBlock.ToString());
		P_0.Append(", AnySuspicious = ");
		P_0.Append(AnySuspicious.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ProbeReport? left, ProbeReport? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ProbeReport? left, ProbeReport? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(E2rxHjqkrC) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<ProtectionLevel>.Default.GetHashCode(this.Level)) * -1521134295 + EqualityComparer<ProbeVerdict>.Default.GetHashCode(this.Verdict)) * -1521134295 + EqualityComparer<IReadOnlyList<ProbeFinding>>.Default.GetHashCode(this.Findings);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ProbeReport);
	}

	[CompilerGenerated]
	public bool Equals(ProbeReport? other)
	{
		int num = 4;
		while ((object)this != other)
		{
			while (true)
			{
				IL_006a:
				if ((object)other == null)
				{
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 992:
							break;
						case 11:
							goto end_IL_0007;
						default:
							goto IL_004a;
						case 4:
							goto end_IL_006a;
						case 3:
							goto IL_006a;
						case 0:
							goto IL_0070;
						case 2:
							goto IL_0087;
						}
						continue;
						end_IL_0007:
						break;
					}
				}
				else
				{
					if (!(E2rxHjqkrC == other.E2rxHjqkrC) || !EqualityComparer<string>.Default.Equals(this.Name, other.Name))
					{
						goto IL_0087;
					}
					num = 11;
				}
				if (EqualityComparer<ProtectionLevel>.Default.Equals(this.Level, other.Level))
				{
					goto IL_004a;
				}
				goto IL_0087;
				IL_0087:
				return false;
				IL_004a:
				if (EqualityComparer<ProbeVerdict>.Default.Equals(this.Verdict, other.Verdict))
				{
					goto IL_0070;
				}
				goto IL_0087;
				IL_0070:
				return EqualityComparer<IReadOnlyList<ProbeFinding>>.Default.Equals(this.Findings, other.Findings);
				end_IL_006a:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private ProbeReport(ProbeReport original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Name = original.Name;
		this.Level = original.Level;
		this.Verdict = original.Verdict;
		this.Findings = original.Findings;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Name, out ProtectionLevel Level, out ProbeVerdict Verdict, out IReadOnlyList<ProbeFinding> Findings)
	{
		Name = this.Name;
		Level = this.Level;
		Verdict = this.Verdict;
		Findings = this.Findings;
	}

	static ProbeReport()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
