using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Crypto;
using Mimi.Security.Diagnostics;

namespace Mimi.Security.Integrity;

public sealed class IntegrityVerifier
{
	private readonly string Hk28OMQWXO;

	private readonly IntegrityManifest jTA8ixwCMl;

	private readonly string? vh48bXrymQ;

	private readonly SecurityLog? KuG8Q0PNNp;

	private readonly IReadOnlyCollection<string> cEc86XeVeN;

	public IntegrityVerifier(string root, IntegrityManifest manifest, string? publicKeyB64, SecurityLog? log = null, IReadOnlyCollection<string>? ignore = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		Hk28OMQWXO = Path.GetFullPath(root);
		jTA8ixwCMl = manifest;
		vh48bXrymQ = publicKeyB64;
		KuG8Q0PNNp = log;
		cEc86XeVeN = ignore ?? Array.Empty<string>();
	}

	public IntegrityReport Verify(ProtectionLevel level = ProtectionLevel.Report)
	{
		List<IntegrityEntry> list = new List<IntegrityEntry>();
		List<string> list2 = new List<string>();
		if (vh48bXrymQ == null)
		{
			KuG8Q0PNNp?.Warn("integrity", "NO_PUBKEY", "没有内置完整性公钥，无法验签清单");
			return new IntegrityReport(IntegrityStatus.Unavailable, level != ProtectionLevel.Enforce, "没有内置完整性公钥，无法验签清单", Array.Empty<IntegrityEntry>(), new string[1] { "没有内置完整性公钥，无法验签清单" });
		}
		if (!string.Equals(jTA8ixwCMl.Alg, "ES256", StringComparison.Ordinal))
		{
			return Mpp8dH8RHi("清单 alg 不是 ES256：" + jTA8ixwCMl.Alg, level, list2);
		}
		if (jTA8ixwCMl.Files.Count == 0)
		{
			return Mpp8dH8RHi("清单没有文件", level, list2);
		}
		string s = IntegrityCanonical.Build(jTA8ixwCMl.Product, jTA8ixwCMl.Version, jTA8ixwCMl.CreatedAt, jTA8ixwCMl.Files);
		if (!Es256.Verify(vh48bXrymQ, Encoding.UTF8.GetBytes(s), jTA8ixwCMl.Signature))
		{
			return Mpp8dH8RHi("清单签名不匹配（可能被替换）", level, list2);
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (IntegrityFile file in jTA8ixwCMl.Files)
		{
			if (TryResolve(file.Path, out string full, out string error))
			{
				if (!hashSet.Add(file.Path))
				{
					list.Add(new IntegrityEntry(file.Path, EntryStatus.UnsafePath, file.Sha256, "", file.Critical, "清单内重复路径"));
					list2.Add("清单重复路径：" + file.Path);
				}
				else if (cEc86XeVeN.Contains<string>(file.Path, StringComparer.OrdinalIgnoreCase))
				{
					list.Add(new IntegrityEntry(file.Path, EntryStatus.Ok, file.Sha256, file.Sha256, file.Critical, "ignored"));
				}
				else if (File.Exists(full))
				{
					long length = new FileInfo(full).Length;
					string text = IntegrityCanonical.Sha256File(full);
					if (length != file.Size)
					{
						list.Add(new IntegrityEntry(file.Path, EntryStatus.SizeMismatch, file.Sha256, text, file.Critical, "大小 " + length + " != " + file.Size));
					}
					else if (!string.Equals(text, file.Sha256, StringComparison.OrdinalIgnoreCase))
					{
						list.Add(new IntegrityEntry(file.Path, EntryStatus.Mismatch, file.Sha256, text, file.Critical, "SHA-256 不一致"));
					}
					else
					{
						list.Add(new IntegrityEntry(file.Path, EntryStatus.Ok, file.Sha256, text, file.Critical, ""));
					}
				}
				else
				{
					list.Add(new IntegrityEntry(file.Path, EntryStatus.Missing, file.Sha256, "", file.Critical, "文件不存在"));
				}
			}
			else
			{
				list.Add(new IntegrityEntry(file.Path, EntryStatus.UnsafePath, file.Sha256, "", file.Critical, error));
				list2.Add("非法路径：" + file.Path);
			}
		}
		List<IntegrityEntry> list3 = list.Where((IntegrityEntry e) => e.Status != EntryStatus.Ok).ToList();
		List<IntegrityEntry> list4 = list3.Where((IntegrityEntry e) => e.Critical).ToList();
		IntegrityStatus integrityStatus = ((list3.Count != 0) ? ((list4.Count <= 0) ? IntegrityStatus.Degraded : IntegrityStatus.Tampered) : IntegrityStatus.Ok);
		bool flag;
		if (integrityStatus != IntegrityStatus.Ok)
		{
			flag = integrityStatus == IntegrityStatus.Degraded || level != ProtectionLevel.Enforce;
		}
		else
		{
			flag = true;
		}
		bool allowStart = flag;
		string text2 = integrityStatus switch
		{
			IntegrityStatus.Ok => "关键文件全部一致（" + list.Count + " 项）", 
			IntegrityStatus.Degraded => "非关键文件不一致：" + string.Join(", ", list3.Select((IntegrityEntry e) => e.Path)), 
			IntegrityStatus.Tampered => "关键文件校验失败：" + string.Join(", ", list4.Select((IntegrityEntry e) => e.Path)), 
			_ => "完整性校验不可用", 
		};
		if (integrityStatus != IntegrityStatus.Ok)
		{
			KuG8Q0PNNp?.Warn("integrity", integrityStatus.ToString().ToUpperInvariant(), text2);
		}
		return new IntegrityReport(integrityStatus, allowStart, text2, list, list2);
	}

	public IReadOnlyList<string> UnexpectedScripts(IEnumerable<string> relativeRoots, IEnumerable<string> extensions)
	{
		HashSet<string> hashSet = new HashSet<string>(jTA8ixwCMl.Files.Select((IntegrityFile f) => f.Path.Replace('\\', '/')), StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = new HashSet<string>(extensions.Select((string e) => e.ToLowerInvariant()), StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		foreach (string relativeRoot in relativeRoots)
		{
			if (!TryResolve(relativeRoot, out string full, out string _))
			{
				continue;
			}
			if (!Directory.Exists(full))
			{
				continue;
			}
			foreach (string item2 in Directory.EnumerateFiles(full, "*", SearchOption.AllDirectories))
			{
				if (hashSet2.Contains(Path.GetExtension(item2)))
				{
					string item = Path.GetRelativePath(Hk28OMQWXO, item2).Replace('\\', '/');
					if (!hashSet.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			SecurityLog? kuG8Q0PNNp = KuG8Q0PNNp;
			if (kuG8Q0PNNp == null)
			{
			}
			else
			{
				kuG8Q0PNNp.Warn("integrity", "UNEXPECTED_SCRIPT", string.Join(", ", list));
			}
		}
		return list;
	}

	private IntegrityReport Mpp8dH8RHi(string P_0, ProtectionLevel P_1, List<string> P_2)
	{
		P_2.Add(P_0);
		KuG8Q0PNNp?.Error("integrity", "MANIFEST_INVALID", P_0);
		return new IntegrityReport(IntegrityStatus.ManifestInvalid, P_1 != ProtectionLevel.Enforce, P_0, Array.Empty<IntegrityEntry>(), P_2);
	}

	public bool TryResolve(string relative, out string full, out string error)
	{
		full = "";
		error = "";
		if (string.IsNullOrWhiteSpace(relative))
		{
			error = "空路径";
			return false;
		}
		if (relative.Contains("..", StringComparison.Ordinal) || Path.IsPathRooted(relative) || relative.Contains(':', StringComparison.Ordinal))
		{
			error = "路径逃逸";
			return false;
		}
		string fullPath = Path.GetFullPath(Path.Combine(Hk28OMQWXO, relative.Replace('/', Path.DirectorySeparatorChar)));
		if (!fullPath.StartsWith(Hk28OMQWXO + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
		{
			error = "路径不在应用目录内";
			return false;
		}
		full = fullPath;
		return true;
	}

	static IntegrityVerifier()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
