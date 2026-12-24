using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;
using Mimi.Deobfuscation;

namespace MxClient.UI.Wallpaper;

internal static class WallpaperProjectStore
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope10_0
	{
		public CancellationToken LbH05DpvMOU;

		public string M5c05JURou0;

		public List<string> L7q05dG8KqX;
	}

	public static WallpaperProject? UIqAThsc2B(string P_0)
	{
		if (!File.Exists(P_0))
		{
			return null;
		}
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
		if (fileStream.Length > 65536)
		{
			return null;
		}
		using JsonDocument jsonDocument = JsonDocument.Parse(fileStream);
		JsonElement rootElement = jsonDocument.RootElement;
		if (rootElement.ValueKind != JsonValueKind.Object)
		{
			return null;
		}
		string text = lZy1PWZPLT(rootElement, "Preview") ?? lZy1PWZPLT(rootElement, "bUhNbMCPbg");
		string text2 = lZy1PWZPLT(rootElement, "Video") ?? lZy1PWZPLT(rootElement, "VaqNF5WJ1r");
		if (!rootElement.TryGetProperty("Version", out var value) && !rootElement.TryGetProperty("Preview", out value) && !rootElement.TryGetProperty("Video", out value))
		{
			string[] source = rootElement.EnumerateObject().Where(delegate(JsonProperty p)
			{
				JsonProperty jsonProperty = p;
				return jsonProperty.Value.ValueKind == JsonValueKind.String;
			}).Select(delegate(JsonProperty p)
			{
				JsonProperty jsonProperty = p;
				return jsonProperty.Value.GetString();
			})
				.Where(UvD1MaKpnL)
				.Distinct<string>(StringComparer.OrdinalIgnoreCase)
				.ToArray();
			string[] array = source.Where((string p) => QqNA1VpxE0(p)).ToArray();
			string[] array2 = source.Where((string p) => n7YAf3X82K(p)).ToArray();
			if (text == null)
			{
				text = ((array.Length == 1) ? array[0] : null);
			}
			if (text2 == null)
			{
				text2 = ((array2.Length == 1) ? array2[0] : null);
			}
		}
		if (text == null && text2 == null)
		{
			return null;
		}
		return new WallpaperProject(lZy1PWZPLT(rootElement, "Title") ?? "Wallpaper Engine", lZy1PWZPLT(rootElement, "Kind") ?? ((text2 == null) ? "预览" : "视频"), text, text2, lZy1PWZPLT(rootElement, "SourcePreview"), lZy1PWZPLT(rootElement, "SourceVideo"));
	}

	public static void Cv6AAmZPlu(string P_0, WallpaperProject P_1)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(P_0));
		string text = P_0 + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			using (FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write))
			{
				using Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(fileStream);
				utf8JsonWriter.WriteStartObject();
				utf8JsonWriter.WriteNumber("Version", 2);
				utf8JsonWriter.WriteString("Title", P_1.Title);
				utf8JsonWriter.WriteString("Kind", P_1.Kind);
				utf8JsonWriter.WriteString("Preview", P_1.Preview);
				utf8JsonWriter.WriteString("Video", P_1.Video);
				utf8JsonWriter.WriteString("SourcePreview", P_1.SourcePreview);
				utf8JsonWriter.WriteString("SourceVideo", P_1.SourceVideo);
				utf8JsonWriter.WriteEndObject();
				utf8JsonWriter.Flush();
				if (fileStream.Length > 65536)
				{
					throw new InvalidDataException("壁纸设置过长。");
				}
			}
			File.Move(text, P_0, overwrite: true);
		}
		finally
		{
			File.Delete(text);
		}
	}

	private static bool QqNA1VpxE0(string P_0)
	{
		return new string[4] { ".jpg", ".jpeg", ".png", ".gif" }.Contains<string>(Path.GetExtension(P_0), StringComparer.OrdinalIgnoreCase);
	}

	private static bool n7YAf3X82K(string P_0)
	{
		return string.Equals(Path.GetExtension(P_0), ".mp4", StringComparison.OrdinalIgnoreCase);
	}

	private static string gNNAz9Sqxj(string P_0)
	{
		return Path.Combine(Path.GetDirectoryName(Path.GetFullPath(P_0)), "launcher-wallpaper-cache");
	}

	public static WallpaperProject hJW1bqh7dE(WallpaperProject P_0)
	{
		WallpaperProject wallpaperProject = P_0.jOwAVxQ2V6();
		wallpaperProject.Preview = (ynZ1yk590V(P_0.Preview, P_1: false) ? P_0.Preview : (ynZ1yk590V(P_0.SourcePreview, P_1: false) ? P_0.SourcePreview : P_0.Preview));
		wallpaperProject.Video = (ynZ1yk590V(P_0.Video, P_1: true) ? P_0.Video : (ynZ1yk590V(P_0.SourceVideo, P_1: true) ? P_0.SourceVideo : P_0.Video));
		return wallpaperProject;
	}

	private static bool ynZ1yk590V(string? P_0, bool P_1)
	{
		if (!string.IsNullOrWhiteSpace(P_0) && UvD1MaKpnL(P_0) && (P_1 ? n7YAf3X82K(P_0) : QqNA1VpxE0(P_0)))
		{
			return File.Exists(P_0);
		}
		return false;
	}

	public static bool kUL1gisVtA(string P_0, WallpaperProject P_1)
	{
		if ((P_1.Preview != null || P_1.Video != null) && (P_1.Preview == null || (BsO1HxhFxV(P_0, P_1.Preview) && ynZ1yk590V(P_1.Preview, P_1: false))))
		{
			if (P_1.Video != null)
			{
				if (BsO1HxhFxV(P_0, P_1.Video))
				{
					return ynZ1yk590V(P_1.Video, P_1: true);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool BsO1HxhFxV(string P_0, string P_1)
	{
		if (UvD1MaKpnL(P_1))
		{
			if (string.Equals(Path.GetDirectoryName(Path.GetFullPath(P_1)), gNNAz9Sqxj(P_0), StringComparison.OrdinalIgnoreCase))
			{
				return Regex.IsMatch(Path.GetFileName(P_1), "\\A[0-9a-f]{32}\\.(?:png|jpe?g|gif|mp4)\\z", RegexOptions.IgnoreCase);
			}
			return false;
		}
		return false;
	}

	public static WallpaperProject Vie10Qj3yo(string P_0, WallpaperProject P_1, CancellationToken P_2 = default(CancellationToken))
	{
		CallbackScope10_0 P_3 = new CallbackScope10_0
		{
			LbH05DpvMOU = P_2
		};
		P_1 = hJW1bqh7dE(P_1);
		P_3.M5c05JURou0 = gNNAz9Sqxj(P_0);
		Directory.CreateDirectory(P_3.M5c05JURou0);
		if ((File.GetAttributes(P_3.M5c05JURou0) & FileAttributes.ReparsePoint) != FileAttributes.None)
		{
			throw new IOException("壁纸缓存目录不可用。");
		}
		P_3.L7q05dG8KqX = new List<string>();
		bool flag = false;
		try
		{
			WallpaperProject wallpaperProject = P_1.jOwAVxQ2V6();
			wallpaperProject.Preview = vVH1cYn5NF(P_1.Preview, P_1: false, ref P_3);
			wallpaperProject.Video = vVH1cYn5NF(P_1.Video, P_1: true, ref P_3);
			wallpaperProject.SourcePreview = P_1.SourcePreview ?? P_1.Preview;
			wallpaperProject.SourceVideo = P_1.SourceVideo ?? P_1.Video;
			WallpaperProject wallpaperProject2 = wallpaperProject;
			if (wallpaperProject2.Preview != null || wallpaperProject2.Video != null)
			{
				if (P_1.Video == null || wallpaperProject2.Video != null)
				{
					P_3.LbH05DpvMOU.ThrowIfCancellationRequested();
					Cv6AAmZPlu(P_0, wallpaperProject2);
					flag = true;
					return wallpaperProject2;
				}
				throw new FileNotFoundException("壁纸视频暂时无法读取，请确认文件所在磁盘可用。");
			}
			throw new FileNotFoundException("壁纸原文件已不存在，请重新选择一次。");
		}
		finally
		{
			if (!flag)
			{
				foreach (string item in P_3.L7q05dG8KqX)
				{
					try
					{
						File.Delete(item);
					}
					catch (Exception p_) when (Vmi1xufxfK(p_))
					{
					}
				}
			}
		}
	}

	public static void Uxn1ElNhZw(string selectionPath, WallpaperProject? P_1, WallpaperProject? P_2 = null)
	{
		if ((object)P_1 == null)
		{
			return;
		}
		string[] array = new string[2] { P_1.Preview, P_1.Video };
		foreach (string text in array)
		{
			if (text == null || string.Equals(text, P_2?.Preview, StringComparison.OrdinalIgnoreCase) || string.Equals(text, P_2?.Video, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			try
			{
				if (BsO1HxhFxV(selectionPath, text) && File.Exists(text) && (File.GetAttributes(gNNAz9Sqxj(selectionPath)) & FileAttributes.ReparsePoint) == 0)
				{
					File.Delete(text);
				}
			}
			catch (Exception p_) when (Vmi1xufxfK(p_))
			{
			}
		}
	}

	public static List<WallpaperProject> Sc11uaktvh()
	{
		Exception obj2 = default(Exception);
		Unsafe.SkipInit<Exception>(out obj2);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		S0q1oSoCJD(hashSet, FtV1SOe40A(RegistryHive.CurrentUser, RegistryView.Default, "SteamPath"));
		S0q1oSoCJD(hashSet, FtV1SOe40A(RegistryHive.LocalMachine, RegistryView.Registry32, "InstallPath"));
		S0q1oSoCJD(hashSet, FtV1SOe40A(RegistryHive.LocalMachine, RegistryView.Registry64, "InstallPath"));
		S0q1oSoCJD(hashSet, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam"));
		string[] array = hashSet.ToArray();
		Exception obj3 = default(Exception);
		foreach (string path in array)
		{
			try
			{
				string text = Path.Combine(path, "steamapps", "libraryfolders.vdf");
				if (!File.Exists(text) || new FileInfo(text).Length > 1048576)
				{
					continue;
				}
				foreach (Match item in Regex.Matches(File.ReadAllText(text), "\"path\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase))
				{
					S0q1oSoCJD(hashSet, item.Groups[1].Value.Replace("\\\\", "\\"));
				}
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				obj3 = ex;
				return ((Func<bool>)delegate
				{
					obj2 = obj3;
					return obj2 != null && Vmi1xufxfK(obj2);
				})();
			}).Invoke())
			{
			}
		}
		List<WallpaperProject> list = new List<WallpaperProject>();
		foreach (string item2 in hashSet)
		{
			string path2 = Path.Combine(item2, "steamapps");
			string path3 = Path.Combine(path2, "common", "wallpaper_engine", "projects");
			TTU16vJ4DP(Path.Combine(path2, "workshop", "content", "431960"), list);
			TTU16vJ4DP(Path.Combine(path3, "myprojects"), list);
			TTU16vJ4DP(Path.Combine(path3, "defaultprojects"), list);
		}
		list.Sort((WallpaperProject a, WallpaperProject b) => StringComparer.CurrentCultureIgnoreCase.Compare(a.Title, b.Title));
		return list;
	}

	public static WallpaperProject? hdN1KE7A4F(string P_0)
	{
		try
		{
			if (!UvD1MaKpnL(P_0))
			{
				return null;
			}
			string directoryName = Path.GetDirectoryName(Path.GetFullPath(P_0));
			if (((File.GetAttributes(directoryName) | File.GetAttributes(P_0)) & FileAttributes.ReparsePoint) == 0)
			{
				using (FileStream fileStream = File.OpenRead(P_0))
				{
					if (fileStream.Length <= 1048576)
					{
						using (JsonDocument jsonDocument = JsonDocument.Parse(fileStream))
						{
							JsonElement rootElement = jsonDocument.RootElement;
							if (rootElement.ValueKind != JsonValueKind.Object)
							{
								return null;
							}
							string text = lZy1PWZPLT(rootElement, "type")?.ToLowerInvariant();
							string text2 = text switch
							{
								"video" => "视频", 
								"scene" => "场景预览", 
								"web" => "网页预览", 
								_ => null, 
							};
							if (text2 == null)
							{
								return null;
							}
							string text3 = KWP1GxNMRq(directoryName, lZy1PWZPLT(rootElement, "preview"), ".jpg", ".jpeg", ".png", ".gif");
							string text4 = ((text == "video") ? KWP1GxNMRq(directoryName, lZy1PWZPLT(rootElement, "file"), ".mp4") : null);
							if (text3 == null && text4 == null)
							{
								return null;
							}
							string text5 = lZy1PWZPLT(rootElement, "title")?.Trim();
							return new WallpaperProject(string.IsNullOrEmpty(text5) ? Path.GetFileName(directoryName) : text5, text2, text3, text4);
						}
					}
					return null;
				}
			}
			return null;
		}
		catch (Exception ex) when (Vmi1xufxfK(ex) || ex is JsonException)
		{
			return null;
		}
	}

	private static string? lZy1PWZPLT(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString();
	}

	private static string? KWP1GxNMRq(string P_0, string? relative, params string[] extensions)
	{
		if (string.IsNullOrWhiteSpace(relative) || Path.IsPathRooted(relative) || relative.Contains(':') || !extensions.Contains<string>(Path.GetExtension(relative), StringComparer.OrdinalIgnoreCase))
		{
			return null;
		}
		string fullPath = Path.GetFullPath(relative, P_0);
		string relativePath = Path.GetRelativePath(P_0, fullPath);
		if (!Path.IsPathRooted(relativePath) && !(relativePath == "..") && !relativePath.StartsWith("..\\", StringComparison.Ordinal) && File.Exists(fullPath))
		{
			string text = fullPath;
			while (!string.Equals(text, P_0, StringComparison.OrdinalIgnoreCase))
			{
				if ((File.GetAttributes(text) & FileAttributes.ReparsePoint) != FileAttributes.None)
				{
					return null;
				}
				text = Path.GetDirectoryName(text);
			}
			return fullPath;
		}
		return null;
	}

	private static void TTU16vJ4DP(string P_0, List<WallpaperProject> P_1)
	{
		try
		{
			if (!Directory.Exists(P_0))
			{
				return;
			}
			foreach (string item in Directory.EnumerateDirectories(P_0))
			{
				WallpaperProject wallpaperProject = hdN1KE7A4F(Path.Combine(item, "project.json"));
				if ((object)wallpaperProject != null)
				{
					P_1.Add(wallpaperProject);
				}
			}
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj = ex;
			return ((Func<bool>)delegate
			{
				Exception ex2 = obj;
				return ex2 != null && Vmi1xufxfK(ex2);
			})();
		}).Invoke())
		{
		}
	}

	private static void S0q1oSoCJD(HashSet<string> P_0, string? path)
	{
		if (path == null || !UvD1MaKpnL(path))
		{
			return;
		}
		try
		{
			P_0.Add(Path.TrimEndingDirectorySeparator(Path.GetFullPath(path)));
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj = ex;
			return ((Func<bool>)delegate
			{
				Exception ex2 = obj;
				return ex2 != null && Vmi1xufxfK(ex2);
			})();
		}).Invoke())
		{
		}
	}

	internal static bool UvD1MaKpnL(string P_0)
	{
		if (P_0.Length >= 3 && char.IsAsciiLetter(P_0[0]) && P_0[1] == ':')
		{
			return Path.IsPathFullyQualified(P_0);
		}
		return false;
	}

	private static string? FtV1SOe40A(RegistryHive P_0, RegistryView P_1, string P_2)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(P_0, P_1);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Valve\\Steam");
			return registryKey2?.GetValue(P_2) as string;
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj = ex;
			return ((Func<bool>)delegate
			{
				Exception ex2 = obj;
				return ex2 != null && Vmi1xufxfK(ex2);
			})();
		}).Invoke())
		{
			return null;
		}
	}

	private static bool Vmi1xufxfK(Exception P_0)
	{
		if (!(P_0 is IOException) && !(P_0 is UnauthorizedAccessException) && !(P_0 is ArgumentException) && !(P_0 is NotSupportedException) && !(P_0 is SecurityException))
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	internal static string? vVH1cYn5NF(string? P_0, bool P_1, ref CallbackScope10_0 P_2)
	{
		if (ynZ1yk590V(P_0, P_1))
		{
			P_2.LbH05DpvMOU.ThrowIfCancellationRequested();
			string text = Path.Combine(P_2.M5c05JURou0, Guid.NewGuid().ToString("N") + Path.GetExtension(P_0).ToLowerInvariant());
			using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
			using FileStream fileStream2 = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None);
			P_2.L7q05dG8KqX.Add(text);
			byte[] array = new byte[131072];
			int count;
			while ((count = fileStream.Read(array, 0, array.Length)) > 0)
			{
				P_2.LbH05DpvMOU.ThrowIfCancellationRequested();
				fileStream2.Write(array, 0, count);
			}
			return text;
		}
		return null;
	}

	static WallpaperProjectStore()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
