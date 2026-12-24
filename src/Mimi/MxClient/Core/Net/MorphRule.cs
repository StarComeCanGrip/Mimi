using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;

public sealed class MorphRule
{

	[JsonPropertyName("id")]
	public string Id { get; set; }

	[JsonPropertyName("name")]
	public string Name { get; set; }

	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; }

	[JsonPropertyName("match")]
	public string Match { get; set; }

	[JsonPropertyName("mode")]
	public string Mode { get; set; }

	[JsonPropertyName("localPath")]
	public string LocalPath { get; set; }

	[JsonPropertyName("remoteUrl")]
	public string RemoteUrl { get; set; }

	[JsonIgnore]
	internal Regex? C7wgKI3ySfJ { get; set; }

	[JsonIgnore]
	public string Problem
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Match))
			{
				return "匹配串为空";
			}
			if (C7wgKI3ySfJ == null)
			{
				return "匹配串不是合法正则";
			}
			string mode = Mode;
			if (mode == "local")
			{
				if (string.IsNullOrWhiteSpace(LocalPath))
				{
					return "本地模式未选择文件";
				}
				if (!File.Exists(LocalPath))
				{
					return "本地文件不存在";
				}
			}
			else if (mode == "remote")
			{
				if (!Regex.IsMatch(RemoteUrl ?? "", "^https?://", RegexOptions.IgnoreCase))
				{
					return "远程地址格式不正确";
				}
				if (xbVgKaq53AS(Match, RemoteUrl))
				{
					return "远程地址和匹配地址相同，等于没替换";
				}
			}
			return "";
		}
	}

	private static bool xbVgKaq53AS(string? P_0, string? P_1)
	{
		string text = blBgK3tsBl5(P_0);
		if (text.Length != 0)
		{
			return text == blBgK3tsBl5(P_1);
		}
		return false;
	}

	public void Recompile()
	{
		C7wgKI3ySfJ = MorphRuleSet.ws0gKwJNyC5(Match);
	}

	public MorphRule()
	{
		this.Id = "";
		this.Name = "";
		this.Enabled = true;
		this.Match = "";
		this.Mode = "local";
		this.LocalPath = "";
		this.RemoteUrl = "";
	}

	[CompilerGenerated]
	internal static string blBgK3tsBl5(string? s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return "";
		}
		string text = s.Trim();
		int num = text.IndexOf('?');
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		return text.TrimEnd('/').ToLowerInvariant();
	}

	static MorphRule()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
