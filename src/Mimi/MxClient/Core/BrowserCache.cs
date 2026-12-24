using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core;

public static class BrowserCache
{
	[CompilerGenerated]
	private sealed class ProfilesIterator : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string userDataDir;

		public string _003C_003E3__userDataDir;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public ProfilesIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = Path.Combine(userDataDir, "Default");
				_003C_003E1__state = 2;
				return true;
			case 3:
				_003C_003E1__state = -1;
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = Path.Combine(userDataDir, "EBWebView", "Default");
				_003C_003E1__state = 1;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = userDataDir;
				_003C_003E1__state = 3;
				return true;
			default:
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			ProfilesIterator profilesIterator;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				profilesIterator = this;
			}
			else
			{
				profilesIterator = new ProfilesIterator(0);
			}
			profilesIterator.userDataDir = _003C_003E3__userDataDir;
			return profilesIterator;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}

		static ProfilesIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public static readonly string[] Targets;

	private static readonly string[] BntyvRdyfgW;

	public static bool IsProtected(string path)
	{
		string text = Path.GetFileName(path.TrimEnd('\\', '/')).ToLowerInvariant();
		string[] bntyvRdyfgW = BntyvRdyfgW;
		int num = 11;
		int i = 0;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				int num4 = num3;
				if (num4 <= 3)
				{
					if (num4 == 2)
					{
						goto IL_0066;
					}
					if (num4 == 3)
					{
						return true;
					}
				}
				else if (num4 != 11)
				{
					if (num4 == 991)
					{
						continue;
					}
				}
				else
				{
					i = 0;
				}
				for (; i < bntyvRdyfgW.Length; i++)
				{
					string text2 = bntyvRdyfgW[i];
					if (text == text2)
					{
						goto end_IL_00a5;
					}
				}
				goto IL_0066;
				IL_0066:
				return false;
				end_IL_00a5:
				break;
			}
			num = 3;
		}
	}

	public static List<string> Plan(string userDataDir)
	{
		List<string> list = new List<string>();
		foreach (string item in PNCyvXn9Oho(userDataDir))
		{
			string[] targets = Targets;
			string[] array = targets;
			foreach (string text in array)
			{
				string text2 = Path.Combine(item, text.Replace('/', Path.DirectorySeparatorChar));
				if (!IsProtected(text2) && (Directory.Exists(text2) || File.Exists(text2)))
				{
					list.Add(text2);
				}
			}
		}
		return list;
	}

	[IteratorStateMachine(typeof(ProfilesIterator))]
	private static IEnumerable<string> PNCyvXn9Oho(string P_0)
	{
		//yield-return decompiler failed: Unable to find 'return true' for yield return
		return new ProfilesIterator(-2)
		{
			_003C_003E3__userDataDir = P_0
		};
	}

	public static int Clear(string userDataDir, Action<string>? log = null)
	{
		int num = 0;
		foreach (string item in Plan(userDataDir))
		{
			try
			{
				if (Directory.Exists(item))
				{
					Directory.Delete(item, recursive: true);
				}
				else if (File.Exists(item))
				{
					File.Delete(item);
				}
				num++;
			}
			catch (Exception ex)
			{
				log?.Invoke(Path.GetFileName(item) + ": " + ex.Message);
			}
		}
		return num;
	}

	static BrowserCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Targets = new string[15]
		{
			"Cache", "Code Cache", "GPUCache", "ShaderCache", "GrShaderCache", "DawnCache", "DawnGraphiteCache", "DawnWebGPUCache", "Media Cache", "Service Worker/CacheStorage",
			"History", "History-journal", "Visited Links", "Top Sites", "Session Storage"
		};
		BntyvRdyfgW = new string[9] { "cookies", "cookies-journal", "login data", "login data-journal", "local storage", "indexeddb", "web data", "preferences", "network" };
	}
}
