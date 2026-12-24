using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Diagnostics;

public sealed class SecurityLog
{
	private readonly object rotxPE74lw;

	private readonly long wf9xr47udZ;

	private readonly int AJYxclP50j;

	public string Path { get; }

	private static readonly Regex Pf6xEb3ovw;

	private static readonly Regex DKixmCXJw2;

	private static readonly Regex BlPxz7rQkw;

	private static readonly Regex voAeqSiRte;

	public SecurityLog(string path, long maxBytes = 2097152L, int keep = 3)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		rotxPE74lw = new object();
		this.Path = path;
		wf9xr47udZ = Math.Max(65536L, maxBytes);
		AJYxclP50j = Math.Clamp(keep, 1, 10);
	}

	public void Info(string category, string code, string detail)
	{
		Write(category, code, detail, SecuritySeverity.Info);
	}

	public void Warn(string category, string code, string detail)
	{
		Write(category, code, detail, SecuritySeverity.Warn);
	}

	public void Error(string category, string code, string detail)
	{
		Write(category, code, detail, SecuritySeverity.Error);
	}

	public void Write(string category, string code, string detail, SecuritySeverity severity)
	{
		string text = JsonSerializer.Serialize(new
		{
			at = DateTimeOffset.UtcNow.ToString("O"),
			sev = severity.ToString(),
			cat = category,
			code = code,
			detail = Redact(detail ?? ""),
			pid = Environment.ProcessId
		});
		lock (rotxPE74lw)
		{
			try
			{
				Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
				qt7xuJEdNI();
				File.AppendAllText(Path, text + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch
			{
			}
		}
	}

	public IReadOnlyList<string> Tail(int lines)
	{
		lock (rotxPE74lw)
		{
			try
			{
				if (!File.Exists(Path))
				{
					return Array.Empty<string>();
				}
				using FileStream stream = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
				Queue<string> queue = new Queue<string>(Math.Max(1, lines));
				while (true)
				{
					string text = streamReader.ReadLine();
					if (text == null)
					{
						break;
					}
					queue.Enqueue(text);
					if (queue.Count > lines)
					{
						queue.Dequeue();
					}
				}
				return queue.ToArray();
			}
			catch
			{
				return Array.Empty<string>();
			}
		}
	}

	private void qt7xuJEdNI()
	{
		FileInfo fileInfo = new FileInfo(Path);
		if (!fileInfo.Exists)
		{
			return;
		}
		if (fileInfo.Length < wf9xr47udZ)
		{
			return;
		}
		string path = Path + "." + AJYxclP50j + ".bak";
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
		int num2 = AJYxclP50j - 1;
		while (num2 >= 1)
		{
			string text = Path + "." + num2 + ".bak";
			string destFileName = Path + "." + (num2 + 1) + ".bak";
			try
			{
				if (File.Exists(text))
				{
					File.Move(text, destFileName, overwrite: true);
				}
			}
			catch
			{
			}
			num2--;
		}
		File.Move(Path, Path + ".1.bak", overwrite: true);
	}

	public static string Redact(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			string input = Pf6xEb3ovw.Replace(text, (Match m) => "<token:" + ShortHash(m.Value) + ">");
			input = voAeqSiRte.Replace(input, (Match m) => m.Groups[1].Value + "=<redacted:" + ShortHash(m.Groups[2].Value) + ">");
			input = BlPxz7rQkw.Replace(input, delegate(Match m)
			{
				string value = m.Value;
				int length = value.Length;
				int num2 = length - 6;
				return "tj1:***" + value.Substring(num2, length - num2);
			});
			return DKixmCXJw2.Replace(input, delegate(Match m)
			{
				string value = m.Value;
				int length = value.Length;
				int num2 = length - 4;
				string text2 = value.Substring(num2, length - num2);
				bool flag;
				switch (value.Substring(0, 4).ToUpperInvariant())
				{
				case "0000":
				case "TJ**":
				case "XXXX":
				{
					flag = true;
					break;
				}
				default:
					flag = false;
					break;
				}
				if (flag)
				{
					return value;
				}
				return "****-****-****-" + text2.ToUpperInvariant();
			});
		}
		return text;
	}

	public static string ShortHash(string value)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).Substring(0, 8).ToLowerInvariant();
	}

	static SecurityLog()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		Pf6xEb3ovw = new Regex("ey[A-Za-z0-9_-]{6,}\\.[A-Za-z0-9_-]{6,}\\.[A-Za-z0-9_-]{4,}", RegexOptions.Compiled);
		DKixmCXJw2 = new Regex("\\b([0-9A-Za-z]{4})-?([0-9A-Za-z]{4})-?([0-9A-Za-z]{4})-?([0-9A-Za-z]{4})\\b", RegexOptions.Compiled);
		BlPxz7rQkw = new Regex("tj1:[0-9a-fA-F]{8,}", RegexOptions.Compiled);
		voAeqSiRte = new Regex("(?i)\\b(key|token|secret|password|pepper|hmac)\\b\\s*[=:]\\s*\"?([^\"\\s,]{6,})\"?", RegexOptions.Compiled);
	}
}
