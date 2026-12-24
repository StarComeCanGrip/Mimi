using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Diag;

internal sealed record ProcessPerformanceSample
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Diag.ProcessPerformanceSample).TypeHandle);
		}
	}

	public long? WorkingSetBytes { get; init; }

	public long? PrivateBytes { get; init; }

	public uint? PageFaults { get; init; }

	public uint? Handles { get; init; }

	public uint? GdiObjects { get; init; }

	public uint? UserObjects { get; init; }

	public double? CpuPercent { get; set; }

	public int? LogicalProcessors { get; set; }

	public long? ManagedHeapBytes { get; set; }

	public long? ManagedAllocatedBytes { get; set; }

	public int? ManagedGc0 { get; set; }

	public int? ManagedGc1 { get; set; }

	public int? ManagedGc2 { get; set; }

	public ProcessPerformanceSample Normalize()
	{
		ProcessPerformanceSample obj = this with
		{
			WorkingSetBytes = ((WorkingSetBytes >= 0) ? WorkingSetBytes : ((long?)null)),
			PrivateBytes = ((PrivateBytes >= 0) ? PrivateBytes : ((long?)null))
		};
		double? cpuPercent = CpuPercent;
		double? cpuPercent2;
		if (cpuPercent.HasValue)
		{
			double valueOrDefault = cpuPercent.GetValueOrDefault();
			if (double.IsFinite(valueOrDefault))
			{
				cpuPercent2 = Math.Clamp(valueOrDefault, 0.0, 100.0);
				goto IL_00c3;
			}
		}
		cpuPercent2 = null;
		goto IL_00c3;
		IL_00c3:
		obj.CpuPercent = cpuPercent2;
		int? logicalProcessors = LogicalProcessors;
		int? logicalProcessors2;
		if (logicalProcessors.HasValue)
		{
			int valueOrDefault2 = logicalProcessors.GetValueOrDefault();
			if (valueOrDefault2 > 0 && valueOrDefault2 <= 4096)
			{
				logicalProcessors2 = LogicalProcessors;
				goto IL_0103;
			}
		}
		logicalProcessors2 = null;
		goto IL_0103;
		IL_0103:
		obj.LogicalProcessors = logicalProcessors2;
		obj.ManagedHeapBytes = ((ManagedHeapBytes >= 0) ? ManagedHeapBytes : ((long?)null));
		obj.ManagedAllocatedBytes = ((ManagedAllocatedBytes >= 0) ? ManagedAllocatedBytes : ((long?)null));
		obj.ManagedGc0 = ((ManagedGc0 >= 0) ? ManagedGc0 : ((int?)null));
		obj.ManagedGc1 = ((ManagedGc1 >= 0) ? ManagedGc1 : ((int?)null));
		obj.ManagedGc2 = ((ManagedGc2 >= 0) ? ManagedGc2 : ((int?)null));
		return obj;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ProcessPerformanceSample");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("WorkingSetBytes = ");
		builder.Append(WorkingSetBytes.ToString());
		builder.Append(", PrivateBytes = ");
		builder.Append(PrivateBytes.ToString());
		builder.Append(", PageFaults = ");
		builder.Append(PageFaults.ToString());
		builder.Append(", Handles = ");
		builder.Append(Handles.ToString());
		builder.Append(", GdiObjects = ");
		builder.Append(GdiObjects.ToString());
		builder.Append(", UserObjects = ");
		builder.Append(UserObjects.ToString());
		builder.Append(", CpuPercent = ");
		builder.Append(CpuPercent.ToString());
		builder.Append(", LogicalProcessors = ");
		builder.Append(LogicalProcessors.ToString());
		builder.Append(", ManagedHeapBytes = ");
		builder.Append(ManagedHeapBytes.ToString());
		builder.Append(", ManagedAllocatedBytes = ");
		builder.Append(ManagedAllocatedBytes.ToString());
		builder.Append(", ManagedGc0 = ");
		builder.Append(ManagedGc0.ToString());
		builder.Append(", ManagedGc1 = ");
		builder.Append(ManagedGc1.ToString());
		builder.Append(", ManagedGc2 = ");
		builder.Append(ManagedGc2.ToString());
		return true;
	}

	[CompilerGenerated]
	private ProcessPerformanceSample(ProcessPerformanceSample original)
	{
		WorkingSetBytes = original.WorkingSetBytes;
		PrivateBytes = original.PrivateBytes;
		PageFaults = original.PageFaults;
		Handles = original.Handles;
		GdiObjects = original.GdiObjects;
		UserObjects = original.UserObjects;
		CpuPercent = original.CpuPercent;
		LogicalProcessors = original.LogicalProcessors;
		ManagedHeapBytes = original.ManagedHeapBytes;
		ManagedAllocatedBytes = original.ManagedAllocatedBytes;
		ManagedGc0 = original.ManagedGc0;
		ManagedGc1 = original.ManagedGc1;
		ManagedGc2 = original.ManagedGc2;
	}

	public ProcessPerformanceSample()
	{
	}

	static ProcessPerformanceSample()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
