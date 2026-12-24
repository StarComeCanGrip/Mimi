using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;

public sealed class CleanPlan
{

	public List<CacheFile> Files { get; }

	public List<CacheFile> Protected { get; }

	public long Bytes { get; private set; }

	public long ProtectedBytes { get; private set; }

	public void Add(CacheFile f)
	{
		if (!CleanPolicy.IsProtected(f.Path))
		{
			Files.Add(f);
			Bytes += f.Bytes;
		}
		else
		{
			Protected.Add(f);
			ProtectedBytes += f.Bytes;
		}
	}

	public CleanPlan()
	{
		this.Files = new List<CacheFile>();
		this.Protected = new List<CacheFile>();
	}

	static CleanPlan()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
