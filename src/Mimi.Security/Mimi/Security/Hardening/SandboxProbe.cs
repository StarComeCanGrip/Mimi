using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;

using Microsoft.Win32;
using Mimi.Security.Diagnostics;


namespace Mimi.Security.Hardening;

public static class SandboxProbe
{
	public sealed class SandboxResult : IEquatable<SandboxResult>
	{

		[CompilerGenerated]
		private Type nRCKQlTB0g
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Hardening.SandboxProbe.SandboxResult).TypeHandle);
			}
		}

		public ProbeReport Report { get; init; }

		public bool IsLikelyVirtualMachine { get; init; }

		public IReadOnlyList<string> Evidence { get; init; }

		public SandboxResult(ProbeReport Report, bool IsLikelyVirtualMachine, IReadOnlyList<string> Evidence)
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
			this.Report = Report;
			this.IsLikelyVirtualMachine = IsLikelyVirtualMachine;
			this.Evidence = Evidence;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SandboxResult");
			stringBuilder.Append(" { ");
			if (XZvKikokTV(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool XZvKikokTV(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Report = ");
			P_0.Append(Report);
			P_0.Append(", IsLikelyVirtualMachine = ");
			P_0.Append(IsLikelyVirtualMachine.ToString());
			P_0.Append(", Evidence = ");
			P_0.Append(Evidence);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(SandboxResult? left, SandboxResult? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(SandboxResult? left, SandboxResult? right)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(nRCKQlTB0g) * -1521134295 + EqualityComparer<ProbeReport>.Default.GetHashCode(this.Report)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.IsLikelyVirtualMachine)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.Evidence);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as SandboxResult);
		}

		[CompilerGenerated]
		public bool Equals(SandboxResult? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && nRCKQlTB0g == other.nRCKQlTB0g && EqualityComparer<ProbeReport>.Default.Equals(this.Report, other.Report) && EqualityComparer<bool>.Default.Equals(this.IsLikelyVirtualMachine, other.IsLikelyVirtualMachine))
				{
					return EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.Evidence, other.Evidence);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private SandboxResult(SandboxResult original)
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
			this.Report = original.Report;
			this.IsLikelyVirtualMachine = original.IsLikelyVirtualMachine;
			this.Evidence = original.Evidence;
		}

		[CompilerGenerated]
		public void Deconstruct(out ProbeReport Report, out bool IsLikelyVirtualMachine, out IReadOnlyList<string> Evidence)
		{
			Report = this.Report;
			IsLikelyVirtualMachine = this.IsLikelyVirtualMachine;
			Evidence = this.Evidence;
		}

		static SandboxResult()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope3_0
	{
		public string sQBKk0ZGP9;

		public CallbackScope3_0()
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
		}

		static CallbackScope3_0()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
		}
	}

	private static readonly string[] PV1x9NbjIa;

	public static SandboxResult Run(ProtectionLevel level, SecurityLog? log = null)
	{
		if (level != ProtectionLevel.Off)
		{
			List<string> list = new List<string>();
			RkQxaE6kJj("HARDWARE\\DESCRIPTION\\System\\BIOS", "SystemManufacturer", list);
			RkQxaE6kJj("HARDWARE\\DESCRIPTION\\System\\BIOS", "SystemProductName", list);
			RkQxaE6kJj("SYSTEM\\CurrentControlSet\\Control\\SystemInformation", "SystemManufacturer", list);
			RkQxaE6kJj("SYSTEM\\CurrentControlSet\\Services\\Disk\\Enum", "0", list);
			bool flag = list.Count > 0;
			List<ProbeFinding> findings = list.Select((string e) => new ProbeFinding("vm", e, Suspicious: true)).ToList();
			ProbeVerdict verdict = ((!flag) ? ProbeVerdict.Clean : ProbeVerdict.Suspicious);
			if (flag)
			{
				log?.Info("sandbox", "VM_HINT", string.Join("; ", list));
			}
			return new SandboxResult(new ProbeReport("sandbox", level, verdict, findings), flag, list);
		}
		return new SandboxResult(new ProbeReport("sandbox", level, ProbeVerdict.Disabled, Array.Empty<ProbeFinding>()), IsLikelyVirtualMachine: false, Array.Empty<string>());
	}

	private static void RkQxaE6kJj(string P_0, string P_1, List<string> P_2)
	{
		try
		{
			CallbackScope3_0 CS_0024_003C_003E8__locals2 = new CallbackScope3_0();
			if (!OperatingSystem.IsWindows()) return;
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(P_0);
			string text = registryKey?.GetValue(P_1)?.ToString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				CS_0024_003C_003E8__locals2.sQBKk0ZGP9 = text.ToLowerInvariant();
				if (PV1x9NbjIa.Any((string marker) => CS_0024_003C_003E8__locals2.sQBKk0ZGP9.Contains(marker, StringComparison.Ordinal)))
				{
					P_2.Add(P_0 + "\\" + P_1 + "=" + text);
				}
			}
		}
		catch
		{
		}
	}

	static SandboxProbe()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		PV1x9NbjIa = new string[10] { "vmware", "virtualbox", "vbox", "qemu", "xen", "hyper-v", "parallels", "virtual machine", "bochs", "kvm" };
	}
}
