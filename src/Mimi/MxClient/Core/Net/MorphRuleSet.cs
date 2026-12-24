using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;

public sealed class MorphRuleSet
{
	private readonly List<MorphRule> xh7gKhCjFcG;

	public IReadOnlyList<MorphRule> Rules => xh7gKhCjFcG;

	public string Path { get; }

	public int Hits;

	private static MorphRuleSet? nPggKR54d1H;

	private static readonly JsonSerializerOptions UZfgKQlfi0I;

	private static readonly Dictionary<string, string> CJegKNZiUaN;

	public static MorphRuleSet Current => nPggKR54d1H ?? (nPggKR54d1H = Load());

	public static string DefaultPath => System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji", "morph-rules.json");

	public MorphRuleSet(string path)
	{
		xh7gKhCjFcG = new List<MorphRule>();
		this.Path = path;
	}

	public static void Reload()
	{
		nPggKR54d1H = Load();
	}

	public bool TryRewrite(string url, ref byte[] body, ref string ext)
	{
		MorphRule morphRule = Match(url);
		if (morphRule == null)
		{
			return false;
		}
		string mode = morphRule.Mode;
		if (mode == "local")
		{
			try
			{
				body = File.ReadAllBytes(morphRule.LocalPath);
				string text = System.IO.Path.GetExtension(morphRule.LocalPath).TrimStart('.');
				if (text.Length != 0)
				{
					ext = text;
				}
				return true;
			}
			catch
			{
				return false;
			}
		}
		if (!(mode == "remote"))
		{
			return false;
		}
		try
		{
			using HttpClient httpClient = new HttpClient
			{
				Timeout = TimeSpan.FromSeconds(8.0)
			};
			body = httpClient.GetByteArrayAsync(morphRule.RemoteUrl).GetAwaiter().GetResult();
			string text2 = System.IO.Path.GetExtension(new Uri(morphRule.RemoteUrl).AbsolutePath).TrimStart('.');
			if (text2.Length != 0)
			{
				ext = text2;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static MorphRuleSet Load(string? path = null)
	{
		MorphRuleSet morphRuleSet = new MorphRuleSet(path ?? DefaultPath);
		MorphRuleSet result;
		try
		{
			if (!File.Exists(morphRuleSet.Path))
			{
				result = morphRuleSet;
				goto IL_00a9;
			}
			List<MorphRule> list = JsonSerializer.Deserialize<List<MorphRule>>(File.ReadAllText(morphRuleSet.Path), UZfgKQlfi0I);
			if (list == null)
			{
				result = morphRuleSet;
				goto IL_00a9;
			}
			foreach (MorphRule item in list)
			{
				fm7gKtXxSfZ(item);
				morphRuleSet.xh7gKhCjFcG.Add(item);
			}
		}
		catch
		{
		}
		return morphRuleSet;
		IL_00a9:
		return result;
	}

	public static bool TryLoadForMutation(out MorphRuleSet set, out string error, string? path = null)
	{
		set = new MorphRuleSet(path ?? DefaultPath);
		error = "";
		try
		{
			string json;
			try
			{
				json = File.ReadAllText(set.Path);
			}
			catch (FileNotFoundException)
			{
				return true;
			}
			catch (DirectoryNotFoundException)
			{
				return true;
			}
			foreach (MorphRule item in JsonSerializer.Deserialize<List<MorphRule>>(json, UZfgKQlfi0I) ?? throw new JsonException("规则文件不是有效数组。"))
			{
				if (item == null)
				{
					throw new JsonException("规则含空记录。");
				}
				fm7gKtXxSfZ(item);
				set.xh7gKhCjFcG.Add(item);
			}
			return true;
		}
		catch (Exception ex3)
		{
			error = ex3.Message;
			return false;
		}
	}

	public void ReplaceAll(IEnumerable<MorphRule> rules)
	{
		xh7gKhCjFcG.Clear();
		foreach (MorphRule rule in rules)
		{
			if (string.IsNullOrWhiteSpace(rule.Id))
			{
				rule.Id = "rule-" + Guid.NewGuid().ToString("N").Substring(0, 10);
			}
			rule.Match = (rule.Match ?? "").Trim();
			MorphRule morphRule = rule;
			string mode = rule.Mode;
			bool flag = ((mode == "remote" || mode == "block") ? true : false);
			morphRule.Mode = (flag ? rule.Mode : "local");
			rule.Recompile();
			xh7gKhCjFcG.Add(rule);
		}
	}

	public bool Save()
	{
		try
		{
			string directoryName = System.IO.Path.GetDirectoryName(Path);
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string text = Path + ".tmp-" + Guid.NewGuid().ToString("N");
			try
			{
				File.WriteAllText(text, JsonSerializer.Serialize(xh7gKhCjFcG, UZfgKQlfi0I));
				File.Move(text, Path, overwrite: true);
			}
			finally
			{
				try
				{
					File.Delete(text);
				}
				catch
				{
				}
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public MorphRule? Match(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		foreach (MorphRule item in xh7gKhCjFcG)
		{
			if (item.Enabled && item.C7wgKI3ySfJ != null && item.Problem.Length == 0 && item.C7wgKI3ySfJ.IsMatch(url))
			{
				Hits++;
				return item;
			}
		}
		return null;
	}

	private static void fm7gKtXxSfZ(MorphRule P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0.Id))
		{
			P_0.Id = "rule-" + Guid.NewGuid().ToString("N").Substring(0, 10);
		}
		P_0.Match = (P_0.Match ?? "").Trim();
		string mode = P_0.Mode;
		bool flag = ((mode == "remote" || mode == "block") ? true : false);
		P_0.Mode = (flag ? P_0.Mode : "local");
		P_0.C7wgKI3ySfJ = W7MgKClHrPg(P_0.Match);
	}

	internal static Regex? ws0gKwJNyC5(string P_0)
	{
		return W7MgKClHrPg(P_0);
	}

	private static Regex? W7MgKClHrPg(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		string text = P_0.Trim();
		Regex result;
		try
		{
			if (text.Length >= 2 && text[0] == '/' && text[text.Length - 1] == '/')
			{
				string text2 = text;
				result = new Regex(text2.Substring(1, text2.Length - 1 - 1), RegexOptions.CultureInvariant);
			}
			else
			{
				result = new Regex(Regex.Escape(text), RegexOptions.CultureInvariant);
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	public static string MimeOfPath(string path)
	{
		string extension = System.IO.Path.GetExtension(path ?? "");
		if (extension.Length == 0 || !CJegKNZiUaN.TryGetValue(extension, out var value))
		{
			return "application/octet-stream";
		}
		return value;
	}

	static MorphRuleSet()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		UZfgKQlfi0I = new JsonSerializerOptions
		{
			WriteIndented = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		CJegKNZiUaN = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			[".swf"] = "application/x-shockwave-flash",
			[".png"] = "image/png",
			[".jpg"] = "image/jpeg",
			[".jpeg"] = "image/jpeg",
			[".gif"] = "image/gif",
			[".webp"] = "image/webp",
			[".xml"] = "text/xml",
			[".json"] = "application/json",
			[".txt"] = "text/plain",
			[".mp3"] = "audio/mpeg",
			[".mp4"] = "video/mp4"
		};
	}
}
