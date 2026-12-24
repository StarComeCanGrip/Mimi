using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;

namespace MxClient.Core;

public sealed class MimiLicense
{
	public const int LicenseDays = 30;

	public string Key { get; set; }

	public DateTime Activated { get; set; }

	public DateTime Expires { get; set; }

	public string Device { get; set; }

	[JsonIgnore]
	public bool IsValid => Expires > DateTime.Now;

	[JsonIgnore]
	public int DaysLeft => DaysLeftAt(Expires, DateTime.Now);

	public static string Dir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji");

	public static string FilePath => Path.Combine(Dir, "license.json");

	public static int DaysLeftAt(DateTime expires, DateTime now)
	{
		TimeSpan timeSpan = expires - now;
		if (!(timeSpan <= TimeSpan.Zero))
		{
			return (int)Math.Ceiling(timeSpan.TotalDays);
		}
		return 0;
	}

	public static string Normalize(string? raw)
	{
		if (!string.IsNullOrEmpty(raw))
		{
			StringBuilder stringBuilder = new StringBuilder(raw.Length);
			foreach (char c in raw)
			{
				if (c >= '0' && c <= '9')
				{
					stringBuilder.Append(c);
				}
				else if (c >= 'A' && c <= 'Z')
				{
					stringBuilder.Append(c);
				}
				else if (c >= 'a' && c <= 'z')
				{
					stringBuilder.Append(char.ToUpperInvariant(c));
				}
			}
			return stringBuilder.ToString();
		}
		return "";
	}

	public static bool IsWellFormed(string? raw)
	{
		return Normalize(raw).Length == 16;
	}

	public static string Format(string? raw)
	{
		string text = Normalize(raw);
		if (text.Length == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder(text.Length + text.Length / 4);
		for (int i = 0; i < text.Length; i++)
		{
			if (i > 0 && i % 4 == 0)
			{
				stringBuilder.Append('-');
			}
			stringBuilder.Append(text[i]);
		}
		return stringBuilder.ToString();
	}

	public static string NewKey()
	{
		Span<byte> span = stackalloc byte[7];
		RandomNumberGenerator.Fill(span);
		return Format("TJ" + Convert.ToHexString(span));
	}

	public static string DeviceId()
	{
		string s = Environment.MachineName + "|" + Environment.UserName;
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).Substring(0, 12);
	}

	public static MimiLicense Create()
	{
		DateTime now = DateTime.Now;
		return new MimiLicense
		{
			Key = NewKey(),
			Activated = now,
			Expires = now.AddDays(30.0),
			Device = DeviceId()
		};
	}

	public static MimiLicense LoadOrCreate(bool allowCreate = true)
	{
		try
		{
			if (File.Exists(FilePath))
			{
				MimiLicense mimiLicense = JsonSerializer.Deserialize<MimiLicense>(File.ReadAllText(FilePath));
				if (mimiLicense != null && IsWellFormed(mimiLicense.Key))
				{
					return mimiLicense;
				}
			}
		}
		catch
		{
		}
		if (!allowCreate)
		{
			return new MimiLicense();
		}
		MimiLicense mimiLicense2 = Create();
		Save(mimiLicense2);
		return mimiLicense2;
	}

	public static MimiLicense Activate(string? key)
	{
		if (IsWellFormed(key))
		{
			DateTime now = DateTime.Now;
			MimiLicense mimiLicense = new MimiLicense
			{
				Key = Format(key),
				Activated = now,
				Expires = now.AddDays(30.0),
				Device = DeviceId()
			};
			Save(mimiLicense);
			return mimiLicense;
		}
		throw new ArgumentException("卡密格式应为 16 位字母或数字", "key");
	}

	public static void Save(MimiLicense lic)
	{
		try
		{
			Directory.CreateDirectory(Dir);
			File.WriteAllText(FilePath, JsonSerializer.Serialize(lic, new JsonSerializerOptions
			{
				WriteIndented = true
			}));
		}
		catch
		{
		}
	}

	public MimiLicense()
	{
		this.Key = "";
		this.Device = "";
	}

	static MimiLicense()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
