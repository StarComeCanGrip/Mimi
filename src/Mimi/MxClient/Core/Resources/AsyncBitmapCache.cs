using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;

namespace MxClient.Core.Resources;

internal sealed class AsyncBitmapCache
{
	private sealed class BitmapCacheEntry
	{
		public Bitmap? mNf0FjgXZK6;

		public Task A9C0FZcX5lI;

		public long qbS0FU8FhBB;

		public readonly HashSet<Action> sBX0FmGRoas;

		public BitmapCacheEntry()
		{
			A9C0FZcX5lI = Task.CompletedTask;
			sBX0FmGRoas = new HashSet<Action>();
		}

		static BitmapCacheEntry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope6_0
	{
		public AsyncBitmapCache y2k0FwW275n;

		public int PBD0FCBbeQ0;

		public BitmapCacheEntry wYf0FhDuDZV;

		static CallbackScope6_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public string OB60FQ2rd60;

		public AsyncBitmapCache pKX0FN4lP8E;

		public int aWS0F2v6ZRD;

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_1
	{
		public byte[] TPf0Fk5rtou;

		static CallbackScope7_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ResolveAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public AsyncBitmapCache _003C_003E4__this;

		public int id;

		private CallbackScope7_1 _003C_003E8__1;

		private CallbackScope7_0 _003C_003E8__2;

		public BitmapCacheEntry entry;

		private Bitmap _003Cimage_003E5__2;

		private ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			AsyncBitmapCache asyncBitmapCache = _003C_003E4__this;
			int num2 = 0;
			Action[] array = null;
			Action[] array2 = null;
			Action action = null;
			Dictionary<int, BitmapCacheEntry> obj = null;
			bool lockTaken = false;
			bool flag = false;
			try
			{
				int num9;
				if ((uint)num <= 1u)
				{
					num9 = 7;
					goto IL_00cf;
				}
				goto IL_04b6;
				IL_006e:
				ResolveAsyncStateMachine callbackState1 = this;
				ResolveAsyncStateMachine callbackState2 = this;
				_003Cimage_003E5__2 = XDxydTWKADu(() => File.OpenRead(callbackState1._003C_003E8__2.OB60FQ2rd60)) ?? XDxydTWKADu(() => callbackState2._003C_003E8__2.pKX0FN4lP8E.YQJydfhdU1N(callbackState2._003C_003E8__2.aWS0F2v6ZRD));
				if (_003Cimage_003E5__2 == null)
				{
					goto IL_0289;
				}
				goto IL_0278;
				IL_00cf:
				int num10 = num9;
				while (true)
				{
					switch (num10)
					{
					case 3:
						break;
					case 8:
						num2 = 0;
						goto case 12;
					case 4:
						if (_003Cimage_003E5__2 != null)
						{
							array = array2;
							goto case 8;
						}
						goto end_IL_0048;
					case 2:
						try
						{
							action();
						}
						catch (InvalidOperationException)
						{
						}
						num2++;
						goto case 12;
					case 1:
						try
						{
							Monitor.Enter(obj, ref lockTaken);
							entry.mNf0FjgXZK6 = _003Cimage_003E5__2;
							if (_003Cimage_003E5__2 == null)
							{
								entry.qbS0FU8FhBB = Environment.TickCount64 + 30000;
							}
							array2 = entry.sBX0FmGRoas.ToArray();
							entry.sBX0FmGRoas.Clear();
						}
						finally
						{
							if (num < 0 && lockTaken)
							{
								Monitor.Exit(obj);
							}
						}
						goto case 4;
					case 20:
						lockTaken = false;
						goto case 1;
					case 12:
						if (num2 < array.Length)
						{
							action = array[num2];
							goto case 2;
						}
						goto end_IL_0048;
					case 11:
						goto end_IL_0048;
					case 1000:
						continue;
					case 9:
						goto IL_0262;
					case 5:
						goto IL_0278;
					case 7:
					case 10:
						goto IL_0289;
					case 6:
						goto IL_0470;
					default:
						goto IL_04b6;
					}
					break;
				}
				goto IL_006e;
				IL_04b6:
				_003C_003E8__2 = new CallbackScope7_0();
				goto IL_0262;
				IL_0278:
				obj = asyncBitmapCache.MuuyYbNfQKj;
				num9 = 20;
				goto IL_00cf;
				IL_0289:
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0414;
						}
						_003C_003E8__1 = new CallbackScope7_1();
						awaiter2 = asyncBitmapCache.myYydzg4EOB(_003C_003E8__2.aWS0F2v6ZRD).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<byte[]>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					byte[] result = awaiter2.GetResult();
					_003C_003E8__1.TPf0Fk5rtou = result;
					ResolveAsyncStateMachine callbackState3 = this;
					_003Cimage_003E5__2 = XDxydTWKADu(() => new MemoryStream(callbackState3._003C_003E8__1.TPf0Fk5rtou, writable: false));
					if (_003Cimage_003E5__2 != null)
					{
						awaiter = NtSydACO7s6(_003C_003E8__2.OB60FQ2rd60, _003C_003E8__1.TPf0Fk5rtou).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0414;
					}
					goto IL_041d;
					IL_0414:
					awaiter.GetResult();
					goto IL_041d;
					IL_041d:
					_003C_003E8__1 = null;
				}
				catch (Exception ex2) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					Exception ex3 = ex2;
					return ((Func<bool>)delegate
					{
						if (!(ex3 is HttpRequestException) && !(ex3 is OperationCanceledException))
						{
							if (!(ex3 is IOException) && !(ex3 is UnauthorizedAccessException))
							{
								flag = false;
								goto IL_0097;
							}
						}
						flag = true;
						goto IL_0097;
						IL_0097:
						return flag;
					})();
				}).Invoke())
				{
				}
				goto IL_0278;
				IL_0470:
				_003C_003E8__2.aWS0F2v6ZRD = id;
				_003C_003E8__2.OB60FQ2rd60 = Path.Combine(asyncBitmapCache.arSyd1MInVH, _003C_003E8__2.aWS0F2v6ZRD + "_small.png");
				goto IL_006e;
				IL_0262:
				_003C_003E8__2.pKX0FN4lP8E = _003C_003E4__this;
				goto IL_0470;
				end_IL_0048:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__2 = null;
				_003Cimage_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__2 = null;
			_003Cimage_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static ResolveAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SaveAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public byte[] bytes;

		private string _003Ctemp_003E5__2;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					Directory.CreateDirectory(Path.GetDirectoryName(path));
					_003Ctemp_003E5__2 = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
				}
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = File.WriteAllBytesAsync(_003Ctemp_003E5__2, bytes).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
					File.Move(_003Ctemp_003E5__2, path, overwrite: true);
				}
				finally
				{
					if (num < 0)
					{
						File.Delete(_003Ctemp_003E5__2);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctemp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctemp_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static SaveAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private string arSyd1MInVH;

	[CompilerGenerated]
	private Func<int, Stream?> YQJydfhdU1N;

	[CompilerGenerated]
	private Func<int, Task<byte[]>> myYydzg4EOB;

	private readonly Dictionary<int, BitmapCacheEntry> MuuyYbNfQKj;

	public AsyncBitmapCache(string P_0, Func<int, Stream?> openBundled, Func<int, Task<byte[]>> P_2)
	{
		arSyd1MInVH = P_0;
		YQJydfhdU1N = openBundled;
		myYydzg4EOB = P_2;
		MuuyYbNfQKj = new Dictionary<int, BitmapCacheEntry>();
	}

	internal Task Request(int id, Action? onReady, out Bitmap? image)
	{
		CallbackScope6_0 CS_0024_003C_003E8__locals15 = new CallbackScope6_0();
		CS_0024_003C_003E8__locals15.y2k0FwW275n = this;
		CS_0024_003C_003E8__locals15.PBD0FCBbeQ0 = id;
		lock (MuuyYbNfQKj)
		{
			if (!MuuyYbNfQKj.TryGetValue(CS_0024_003C_003E8__locals15.PBD0FCBbeQ0, out CS_0024_003C_003E8__locals15.wYf0FhDuDZV))
			{
				MuuyYbNfQKj[CS_0024_003C_003E8__locals15.PBD0FCBbeQ0] = (CS_0024_003C_003E8__locals15.wYf0FhDuDZV = new BitmapCacheEntry());
			}
			image = CS_0024_003C_003E8__locals15.wYf0FhDuDZV.mNf0FjgXZK6;
			if (image == null && Environment.TickCount64 >= CS_0024_003C_003E8__locals15.wYf0FhDuDZV.qbS0FU8FhBB)
			{
				if (onReady != null)
				{
					CS_0024_003C_003E8__locals15.wYf0FhDuDZV.sBX0FmGRoas.Add(onReady);
				}
				if (CS_0024_003C_003E8__locals15.wYf0FhDuDZV.A9C0FZcX5lI.IsCompleted)
				{
					CS_0024_003C_003E8__locals15.wYf0FhDuDZV.A9C0FZcX5lI = Task.Run(() => CS_0024_003C_003E8__locals15.y2k0FwW275n.HDOydsrCo2b(CS_0024_003C_003E8__locals15.PBD0FCBbeQ0, CS_0024_003C_003E8__locals15.wYf0FhDuDZV));
				}
				return CS_0024_003C_003E8__locals15.wYf0FhDuDZV.A9C0FZcX5lI;
			}
			return Task.CompletedTask;
		}
	}

	[AsyncStateMachine(typeof(ResolveAsyncStateMachine))]
	private Task HDOydsrCo2b(int P_0, BitmapCacheEntry P_1)
	{
		ResolveAsyncStateMachine stateMachine = default(ResolveAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.id = P_0;
		stateMachine.entry = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static Bitmap? XDxydTWKADu(Func<Stream?> open)
	{
		try
		{
			using Stream stream = open();
			if (stream == null)
			{
				return null;
			}
			using Image image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
			if (image.RawFormat.Guid != ImageFormat.Png.Guid || image.Width <= 1 || image.Height <= 1)
			{
				return null;
			}
			using Bitmap bitmap = new Bitmap(image);
			Color pixel = bitmap.GetPixel(0, 0);
			for (int i = 0; i < bitmap.Height; i++)
			{
				for (int j = 0; j < bitmap.Width; j++)
				{
					Color pixel2 = bitmap.GetPixel(j, i);
					if (pixel2 != pixel && (pixel2.A != 0 || pixel.A != 0))
					{
						return (Bitmap)bitmap.Clone();
					}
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
				int value = default(int);
				Unsafe.SkipInit<int>(out value);
				if (ex2 != null)
				{
					Exception ex3 = ex2;
					bool flag = ((ex3 is IOException || ex3 is UnauthorizedAccessException || ex3 is ArgumentException || ex3 is ExternalException || ex3 is OutOfMemoryException) ? true : false);
					value = (flag ? 1 : 0);
				}
				else
				{
					value = 0;
				}
				return (byte)value != 0;
			})();
		}).Invoke())
		{
		}
		return null;
	}

	[AsyncStateMachine(typeof(SaveAsyncStateMachine))]
	private static Task NtSydACO7s6(string P_0, byte[] P_1)
	{
		SaveAsyncStateMachine stateMachine = default(SaveAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine.path = P_0;
		stateMachine.bytes = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	static AsyncBitmapCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
