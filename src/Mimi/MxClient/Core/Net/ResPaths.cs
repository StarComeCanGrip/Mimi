using System;
using System.IO;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;

public static class ResPaths
{
	public static string SceneDir(ushort scene, int ver)
	{
		if (ver <= 1)
		{
			return $"res/scene/{scene}/";
		}
		return $"res/scene/{scene}.{ver}/";
	}

	public static string SceneSwf(ushort scene, int ver)
	{
		return SceneDir(scene, ver) + "scene.swf";
	}

	public static string SceneNpc(ushort scene, int ver)
	{
		return SceneDir(scene, ver) + "npc.xml";
	}

	public static string? SceneMusic(string? bgMusic)
	{
		if (string.IsNullOrWhiteSpace(bgMusic))
		{
			return null;
		}
		string text = bgMusic.Split('|')[0].Trim();
		if (text.Length != 0)
		{
			return "res/music/" + text;
		}
		return null;
	}

	public static string Normalize(string? path)
	{
		return (path ?? "").Trim().TrimStart('/');
	}

	public static string UrlPath(string? url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			string text = url;
			int num = text.IndexOf("://", StringComparison.Ordinal);
			if (num >= 0)
			{
				int num2 = text.IndexOf('/', num + 3);
				object obj;
				if (num2 >= 0)
				{
					string text2 = text;
					int num3 = num2;
					obj = text2.Substring(num3, text2.Length - num3);
				}
				else
				{
					obj = "/";
				}
				text = (string)obj;
			}
			int num4 = text.IndexOfAny(new char[2] { '?', '#' });
			if (num4 < 0)
			{
				return text;
			}
			return text.Substring(0, num4);
		}
		return "";
	}

	public static string UrlExt(string? url)
	{
		return ExtOf(UrlPath(url));
	}

	internal static bool fNGgPPlF3Vr(string P_0)
	{
		ReadOnlySpan<char> span = P_0.AsSpan().TrimStart('/');
		if (!MemoryExtensions.Equals(span, "res/scene/144/scene.swf", StringComparison.OrdinalIgnoreCase))
		{
			return MemoryExtensions.Equals(span, "res/scene/144/npc.xml", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static string? SniffExt(byte[]? body)
	{
		if (body == null || body.Length <= 4)
		{
			return null;
		}
		byte b = body[0];
		if ((b == 67 || b == 70 || b == 90) && body[1] == 87 && body[2] == 83)
		{
			return ".swf";
		}
		if (body[0] == 137 && body[1] == 80 && body[2] == 78 && body[3] == 71)
		{
			return ".png";
		}
		if (body[0] == byte.MaxValue && body[1] == 216)
		{
			return ".jpg";
		}
		if (body[0] == 60)
		{
			return ".xml";
		}
		return null;
	}

	public static string ExtOf(string path)
	{
		string text = Path.GetExtension(path).ToLowerInvariant();
		int length = text.Length;
		if (length <= 0 || length > 6)
		{
			return ".bin";
		}
		return text;
	}

	public static bool LooksLike(string path, byte[] body)
	{
		if (body.Length < 4)
		{
			return false;
		}
		string text = ExtOf(path);
		if (!(text == ".swf"))
		{
			if (!(text == ".xml"))
			{
				switch (text)
				{
				case ".jpg":
				case ".jpeg":
					if (body[0] == byte.MaxValue)
					{
						return body[1] == 216;
					}
					return false;
				default:
					return true;
				case ".png":
					if (body[0] == 137 && body[1] == 80 && body[2] == 78)
					{
						return body[3] == 71;
					}
					return false;
				}
			}
			if (body[0] != 60)
			{
				if (body[0] == 239 && body[1] == 187)
				{
					return body[2] == 191;
				}
				return false;
			}
			return true;
		}
		bool flag = body.Length > 8;
		if (flag)
		{
			byte b = body[0];
			bool flag2 = ((b == 67 || b == 70 || b == 90) ? true : false);
			flag = flag2;
		}
		if (flag && body[1] == 87)
		{
			return body[2] == 83;
		}
		return false;
	}

	public static string ContentTypeOf(string ext)
	{
		switch (ext)
		{
		case ".png":
			return "image/png";
		default:
			return "application/octet-stream";
		case ".jpg":
		case ".jpeg":
			return "image/jpeg";
		case ".swf":
			return "application/x-shockwave-flash";
		case ".xml":
			return "text/xml";
		}
	}

	static ResPaths()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
