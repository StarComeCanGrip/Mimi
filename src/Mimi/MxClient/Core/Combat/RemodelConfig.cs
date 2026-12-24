using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class RemodelConfig
{

	public bool Enabled { get; set; }

	public RemodelScope Scope { get; set; }

	public List<RemodelRule> Rules { get; set; }

	public RemodelLook MineLook { get; set; }

	public RemodelLook RivalLook { get; set; }

	public List<RemodelLookRule> Looks { get; set; }

	private static readonly JsonSerializerOptions kKbH6WqeFZk;

	[JsonIgnore]
	public bool Active
	{
		get
		{
			if (!ClientFeaturePolicy.ModelReplacementEnabled)
				return false;
			if ((!Enabled || Rules.Count <= 0) && MineLook == RemodelLook.Keep)
			{
				return RivalLook != RemodelLook.Keep;
			}
			return true;
		}
	}

	public static string DefaultPath => AppConfig.OwnPath("remodel.json");

	public bool AppliesTo(bool mine)
	{
		RemodelScope scope = Scope;
		bool result;
		if (scope == RemodelScope.Mine)
		{
			result = mine;
		}
		else if (scope != RemodelScope.Rival)
		{
			result = true;
		}
		else
		{
			result = !mine;
		}
		return result;
	}

	public uint Map(uint species)
	{
		if (!Enabled || species == 0)
		{
			return species;
		}
		foreach (RemodelRule rule in Rules)
		{
			if (rule.From != species || rule.To == 0)
			{
				continue;
			}
			return rule.To;
		}
		return species;
	}

	public ushort? SkinFor(bool mine, uint finalSpecies)
	{
		RemodelLook remodelLook = (mine ? MineLook : RivalLook);
		switch (remodelLook)
		{
		case RemodelLook.Apply:
			foreach (RemodelLookRule look in Looks)
			{
				if (look.Pet == finalSpecies)
				{
					return (ushort)Math.Clamp(look.Skin, 0, 65535);
				}
			}
			return null;
		case RemodelLook.Hide:
			return 0;
		default:
			return null;
		}
	}

	public string ToJson()
	{
		return JsonSerializer.Serialize(this, kKbH6WqeFZk);
	}

	public static RemodelConfig FromJson(string json)
	{
		return JsonSerializer.Deserialize<RemodelConfig>(json, kKbH6WqeFZk) ?? new RemodelConfig();
	}

	public static RemodelConfig Load(string? path = null)
	{
		try
		{
			string path2 = path ?? DefaultPath;
			if (File.Exists(path2))
			{
				RemodelConfig result = FromJson(File.ReadAllText(path2));
				return result;
			}
		}
		catch
		{
		}
		return new RemodelConfig();
	}

	public void Save(string? path = null)
	{
		try
		{
			string? path2 = path ?? DefaultPath;
			Directory.CreateDirectory(Path.GetDirectoryName(path2));
			File.WriteAllText(path2, ToJson());
		}
		catch
		{
		}
	}

	public RemodelConfig()
	{
		this.Rules = new List<RemodelRule>();
		this.Looks = new List<RemodelLookRule>();
	}

	static RemodelConfig()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		kKbH6WqeFZk = new JsonSerializerOptions
		{
			WriteIndented = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
			Converters = { (JsonConverter)new JsonStringEnumConverter() }
		};
	}
}
