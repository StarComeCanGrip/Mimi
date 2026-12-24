using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Privacy;
using MxClient.Core.Server;

namespace MxClient.Core.Update;

public static class SelfUpdate
{
	public sealed class Package : IEquatable<Package>
	{

		[CompilerGenerated]
		private Type Nb50VlnMjW5
		{
			[CompilerGenerated]
			get
			{
				return typeof(Package);
			}
		}

		public string Version { get; init; }

		public string Path { get; init; }

		public string Sha256 { get; init; }

		public long Size { get; init; }

		public Package(string Version, string Path, string Sha256, long Size)
		{
			this.Version = Version;
			this.Path = Path;
			this.Sha256 = Sha256;
			this.Size = Size;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Package");
			stringBuilder.Append(" { ");
			if (U0u0V3itJbE(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool U0u0V3itJbE(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Version = ");
			P_0.Append((object?)Version);
			P_0.Append(", Path = ");
			P_0.Append((object?)Path);
			P_0.Append(", Sha256 = ");
			P_0.Append((object?)Sha256);
			P_0.Append(", Size = ");
			P_0.Append(Size.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Package? left, Package? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Package? left, Package? right)
		{
			if ((object)left == right)
			{
				return true;
			}
			return left?.Equals(right) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(Nb50VlnMjW5) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Version)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Path)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Sha256)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Size);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Package);
		}

		[CompilerGenerated]
		public bool Equals(Package? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && Nb50VlnMjW5 == other.Nb50VlnMjW5 && EqualityComparer<string>.Default.Equals(this.Version, other.Version) && EqualityComparer<string>.Default.Equals(this.Path, other.Path) && EqualityComparer<string>.Default.Equals(this.Sha256, other.Sha256))
				{
					return EqualityComparer<long>.Default.Equals(this.Size, other.Size);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Package(Package original)
		{
			this.Version = original.Version;
			this.Path = original.Path;
			this.Sha256 = original.Sha256;
			this.Size = original.Size;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Version, out string Path, out string Sha256, out long Size)
		{
			Version = this.Version;
			Path = this.Path;
			Sha256 = this.Sha256;
			Size = this.Size;
		}

		static Package()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CheckAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<(string Version, string Notes)?> _003C_003Et__builder;

		public string channel;

		public CancellationToken ct;

		public string localVersion;

		private ConfiguredTaskAwaitable<(string Base, string Text)?>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			(string, string)? result;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<(string, string)?>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<(string, string)?>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_00c4;
					}
					if (MimiServerConfig.UpdateBaseUrls().Count != 0)
					{
						awaiter = GetManifestTextAsync(channel, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00c4;
					}
					result = null;
					goto end_IL_000b;
					IL_00c4:
					(string, string)? result2 = awaiter.GetResult();
					if (!result2.HasValue)
					{
						result = null;
					}
					else
					{
						JsonDocument jsonDocument = JsonDocument.Parse(result2.GetValueOrDefault().Item2);
						try
						{
							JsonElement rootElement = jsonDocument.RootElement;
							JsonElement value;
							string text = ((rootElement.TryGetProperty("version", out value) && value.ValueKind == JsonValueKind.String) ? value.GetString() : null);
							JsonElement value2;
							string text2 = ((rootElement.TryGetProperty("notes", out value2) && value2.ValueKind == JsonValueKind.String) ? value2.GetString() : null);
							result = (string.IsNullOrWhiteSpace(text) ? (((string, string)?)null) : ((!Version.TryParse(text, out Version result3) || !Version.TryParse(localVersion, out Version result4) || !(result3 <= result4)) ? new(string, string)?((text, text2 ?? "")) : (((string, string)?)null)));
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)jsonDocument)?.Dispose();
							}
						}
					}
					end_IL_000b:;
				}
				catch
				{
					result = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

		static CheckAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DownloadAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<Package> _003C_003Et__builder;

		public string channel;

		public CancellationToken ct;

		public IProgress<(long Done, long Total)> progress;

		private JsonDocument _003Cdoc_003E5__2;

		private string _003Cversion_003E5__3;

		private string _003Csha_003E5__4;

		private long _003Csize_003E5__5;

		private string _003Ctarget_003E5__6;

		private HttpResponseMessage _003Cresp_003E5__7;

		private long _003Ctotal_003E5__8;

		private ConfiguredTaskAwaitable<(string Base, string Text)?>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter _003C_003Eu__2;

		private Stream _003Csrc_003E5__9;

		private ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter _003C_003Eu__3;

		private object _003C_003E7__wrap9;

		private int _003C_003E7__wrap10;

		private FileStream _003Cdst_003E5__12;

		private object _003C_003E7__wrap12;

		private int _003C_003E7__wrap13;

		private byte[] _003Cbuffer_003E5__15;

		private long _003Cdone_003E5__16;

		private int _003Cread_003E5__17;

		private ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter _003C_003Eu__4;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__5;

		private ValueTaskAwaiter _003C_003Eu__6;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__7;

		private void MoveNext()
		{
			(string, string) tuple = default((string, string));
			int num = _003C_003E1__state;
			Package result2;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<(string, string)?>.ConfiguredTaskAwaiter awaiter;
					if (num != 0)
					{
						if ((uint)(num - 1) <= 6u)
						{
							goto IL_0109;
						}
						awaiter = GetManifestTextAsync(channel, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<(string, string)?>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					(string, string)? result = awaiter.GetResult();
					if (result.HasValue)
					{
						tuple = result.GetValueOrDefault();
						string item = tuple.Item2;
						_003Cdoc_003E5__2 = JsonDocument.Parse(item);
						goto IL_0109;
					}
					result2 = null;
					goto end_IL_0011;
					IL_0109:
					try
					{
						ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter awaiter2;
						if (num == 1)
						{
							awaiter2 = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable<HttpResponseMessage>.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0a47;
						}
						if ((uint)(num - 2) <= 5u)
						{
							goto IL_03c1;
						}
						JsonElement rootElement = _003Cdoc_003E5__2.RootElement;
						if (!rootElement.TryGetProperty("version", out var value))
						{
							result2 = null;
						}
						else
						{
							_003Cversion_003E5__3 = value.GetString() ?? "";
							if (rootElement.TryGetProperty("files", out var value2) && value2.ValueKind == JsonValueKind.Array)
							{
								string text = null;
								_003Csha_003E5__4 = null;
								_003Csize_003E5__5 = 0L;
								JsonElement.ArrayEnumerator enumerator = value2.EnumerateArray().GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										JsonElement current = enumerator.Current;
										if ((current.TryGetProperty("path", out var value3) ? (value3.GetString() ?? "") : "").EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
										{
											text = (current.TryGetProperty("url", out var value4) ? value4.GetString() : null);
											_003Csha_003E5__4 = (current.TryGetProperty("sha256", out var value5) ? value5.GetString() : null);
											_003Csize_003E5__5 = ((current.TryGetProperty("size", out var value6) && value6.TryGetInt64(out var value7)) ? value7 : 0);
											break;
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator).Dispose();
									}
								}
								if (text != null)
								{
									string text2 = Path.Combine(Path.GetTempPath(), "tianji-update", _003Cversion_003E5__3);
									Directory.CreateDirectory(text2);
									_003Ctarget_003E5__6 = Path.Combine(text2, "Mimi.exe");
									string text3 = (text.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? text : (tuple.Item1 + text));
									string requestUri = text3;
									awaiter2 = UpdateHttpClient.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = awaiter2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_0a47;
								}
								result2 = null;
							}
							else
							{
								result2 = null;
							}
						}
						goto end_IL_0109;
						IL_03c1:
						try
						{
							ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter4;
							ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter awaiter3;
							ValueTaskAwaiter awaiter5;
							Stream result3;
							object obj;
							switch (num)
							{
							case 6:
								awaiter5 = _003C_003Eu__6;
								_003C_003Eu__6 = default(ValueTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_08c9;
							case 7:
								awaiter4 = _003C_003Eu__7;
								_003C_003Eu__7 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
								break;
							case 2:
								awaiter3 = _003C_003Eu__3;
								_003C_003Eu__3 = default(ConfiguredTaskAwaitable<Stream>.ConfiguredTaskAwaiter);
								num = (_003C_003E1__state = -1);
								goto IL_08a4;
							case 3:
							case 4:
							case 5:
								try
								{
									if ((uint)(num - 3) > 1u)
									{
										if (num == 5)
										{
											awaiter5 = _003C_003Eu__6;
											_003C_003Eu__6 = default(ValueTaskAwaiter);
											num = (_003C_003E1__state = -1);
											goto IL_0724;
										}
										_003Cdst_003E5__12 = File.Create(_003Ctarget_003E5__6);
										_003C_003E7__wrap12 = null;
										_003C_003E7__wrap13 = 0;
									}
									try
									{
										ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter awaiter6;
										if (num != 3)
										{
											if (num == 4)
											{
												awaiter6 = _003C_003Eu__5;
												_003C_003Eu__5 = default(ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter);
												num = (_003C_003E1__state = -1);
												goto IL_05c5;
											}
											_003Cbuffer_003E5__15 = new byte[81920];
											_003Cdone_003E5__16 = 0L;
											goto IL_0553;
										}
										ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter awaiter7 = _003C_003Eu__4;
										_003C_003Eu__4 = default(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter);
										num = (_003C_003E1__state = -1);
										goto IL_0668;
										IL_05c5:
										int result4 = awaiter6.GetResult();
										if ((_003Cread_003E5__17 = result4) > 0)
										{
											awaiter7 = _003Cdst_003E5__12.WriteAsync(_003Cbuffer_003E5__15.AsMemory(0, _003Cread_003E5__17), ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
											if (!awaiter7.IsCompleted)
											{
												num = (_003C_003E1__state = 3);
												_003C_003Eu__4 = awaiter7;
												_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
												return;
											}
											goto IL_0668;
										}
										_003Cbuffer_003E5__15 = null;
										goto end_IL_04cc;
										IL_0668:
										awaiter7.GetResult();
										_003Cdone_003E5__16 += _003Cread_003E5__17;
										progress?.Report((_003Cdone_003E5__16, _003Ctotal_003E5__8));
										goto IL_0553;
										IL_0553:
										awaiter6 = _003Csrc_003E5__9.ReadAsync(_003Cbuffer_003E5__15, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
										if (!awaiter6.IsCompleted)
										{
											num = (_003C_003E1__state = 4);
											_003C_003Eu__5 = awaiter6;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
											return;
										}
										goto IL_05c5;
										end_IL_04cc:;
									}
									catch (Exception ex)
									{
										_003C_003E7__wrap12 = ex;
									}
									if (_003Cdst_003E5__12 != null)
									{
										awaiter5 = _003Cdst_003E5__12.DisposeAsync().GetAwaiter();
										if (!awaiter5.IsCompleted)
										{
											num = (_003C_003E1__state = 5);
											_003C_003Eu__6 = awaiter5;
											_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
											return;
										}
										goto IL_0724;
									}
									goto IL_072f;
									IL_0724:
									awaiter5.GetResult();
									goto IL_072f;
									IL_072f:
									obj = _003C_003E7__wrap12;
									if (obj != null)
									{
										ExceptionDispatchInfo.Capture((obj as Exception) ?? throw (obj as Exception) ?? ((obj == null) ? ((Exception)new NullReferenceException()) : ((Exception)new RuntimeWrappedException(obj)))).Throw();
									}
									_003C_003E7__wrap12 = null;
									_003Cdst_003E5__12 = null;
								}
								catch (Exception ex2)
								{
									_003C_003E7__wrap9 = ex2;
								}
								if (_003Csrc_003E5__9 == null)
								{
									goto IL_08d4;
								}
								awaiter5 = _003Csrc_003E5__9.DisposeAsync().GetAwaiter();
								if (!awaiter5.IsCompleted)
								{
									num = (_003C_003E1__state = 6);
									_003C_003Eu__6 = awaiter5;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
									return;
								}
								goto IL_08c9;
							default:
								{
									_003Cresp_003E5__7.EnsureSuccessStatusCode();
									_003Ctotal_003E5__8 = _003Cresp_003E5__7.Content.Headers.ContentLength.GetValueOrDefault(_003Csize_003E5__5);
									awaiter3 = _003Cresp_003E5__7.Content.ReadAsStreamAsync(ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
									if (!awaiter3.IsCompleted)
									{
										num = (_003C_003E1__state = 2);
										_003C_003Eu__3 = awaiter3;
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
										return;
									}
									goto IL_08a4;
								}
								IL_08a4:
								result3 = awaiter3.GetResult();
								_003Csrc_003E5__9 = result3;
								_003C_003E7__wrap9 = null;
								_003C_003E7__wrap10 = 0;
								goto case 3;
								IL_08c9:
								awaiter5.GetResult();
								goto IL_08d4;
								IL_08d4:
								obj = _003C_003E7__wrap9;
								if (obj != null)
								{
									ExceptionDispatchInfo.Capture((obj as Exception) ?? throw (obj as Exception) ?? ((obj == null) ? ((Exception)new NullReferenceException()) : ((Exception)new RuntimeWrappedException(obj)))).Throw();
								}
								_003C_003E7__wrap9 = null;
								_003Csrc_003E5__9 = null;
								awaiter4 = PPgyZz2EnCC(_003Ctarget_003E5__6, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
								if (awaiter4.IsCompleted)
								{
									break;
								}
								num = (_003C_003E1__state = 7);
								_003C_003Eu__7 = awaiter4;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
								return;
							}
							string result5 = awaiter4.GetResult();
							if (string.IsNullOrWhiteSpace(_003Csha_003E5__4) || string.Equals(result5, _003Csha_003E5__4, StringComparison.OrdinalIgnoreCase))
							{
								result2 = ((_003Csize_003E5__5 > 0 && new FileInfo(_003Ctarget_003E5__6).Length != _003Csize_003E5__5) ? null : new Package(_003Cversion_003E5__3, _003Ctarget_003E5__6, result5, new FileInfo(_003Ctarget_003E5__6).Length));
							}
							else
							{
								try
								{
									File.Delete(_003Ctarget_003E5__6);
								}
								catch
								{
								}
								result2 = null;
							}
						}
						finally
						{
							if (num < 0 && _003Cresp_003E5__7 != null)
							{
								((IDisposable)_003Cresp_003E5__7).Dispose();
							}
						}
						goto end_IL_0109;
						IL_0a47:
						HttpResponseMessage result6 = awaiter2.GetResult();
						_003Cresp_003E5__7 = result6;
						goto IL_03c1;
						end_IL_0109:;
					}
					finally
					{
						if (num < 0 && _003Cdoc_003E5__2 != null)
						{
							((IDisposable)_003Cdoc_003E5__2).Dispose();
						}
					}
					end_IL_0011:;
				}
				catch
				{
					result2 = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

		static DownloadAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}


	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Sha256AsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public string path;

		public CancellationToken ct;

		private FileStream _003Cfs_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private string _003C_003E7__wrap4;

		private ConfiguredValueTaskAwaitable<byte[]>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private ValueTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			string result = null;
			try
			{
				ValueTaskAwaiter awaiter;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default(ValueTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_0198;
					}
					_003Cfs_003E5__2 = File.OpenRead(path);
					_003C_003E7__wrap2 = null;
					_003C_003E7__wrap3 = 0;
				}
				try
				{
					ConfiguredValueTaskAwaitable<byte[]>.ConfiguredValueTaskAwaiter awaiter2;
					if (num == 0)
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredValueTaskAwaitable<byte[]>.ConfiguredValueTaskAwaiter);
						_003C_003E1__state = -1;
					}
					else
					{
						awaiter2 = SHA256.HashDataAsync(_003Cfs_003E5__2, ct).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					byte[] result2 = awaiter2.GetResult();
					_003C_003E7__wrap4 = Convert.ToHexString(result2).ToLowerInvariant();
					_003C_003E7__wrap3 = 1;
				}
				catch (Exception ex)
				{
					_003C_003E7__wrap2 = ex;
				}
				if (_003Cfs_003E5__2 == null)
				{
					goto IL_01a3;
				}
				awaiter = _003Cfs_003E5__2.DisposeAsync().GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					_003C_003E1__state = 1;
					_003C_003Eu__2 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_0198;
				IL_0198:
				awaiter.GetResult();
				goto IL_01a3;
				IL_01a3:
				object obj = _003C_003E7__wrap2;
				if (obj != null)
				{
					ExceptionDispatchInfo.Capture((obj as Exception) ?? throw (obj as Exception) ?? ((obj == null) ? ((Exception)new NullReferenceException()) : ((Exception)new RuntimeWrappedException(obj)))).Throw();
				}
				int num2 = _003C_003E7__wrap3;
				if (num2 != 1)
				{
					_003C_003E7__wrap2 = null;
					_003C_003E7__wrap4 = null;
					_003Cfs_003E5__2 = null;
				}
				else
				{
					result = _003C_003E7__wrap4;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cfs_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cfs_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

		static Sha256AsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly HttpClient UpdateHttpClient;

	[SpecialName]
	private static string P6pyUb1P7BB()
	{
		return (MimiServerConfig.UpdateBaseUrl ?? MimiServerConfig.LicenseBaseUrl ?? "").TrimEnd('/');
	}

	private static async Task<(string, string)?> GetManifestTextAsync(string channel, CancellationToken ct)
	{
		foreach (string candidate in MimiServerConfig.UpdateBaseUrls())
		{
			string requestUri = candidate + "/api/update/manifest?channel=" + Uri.EscapeDataString(channel) + "&schema=1";
			try
			{
				string text = await UpdateHttpClient.GetStringAsync(requestUri, ct).ConfigureAwait(false);
				MimiServerConfig.RuntimePreferredUpdateBaseUrl = candidate;
				return (candidate, text);
			}
			catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException) && !ct.IsCancellationRequested)
			{
			}
		}
		return null;
	}

	[AsyncStateMachine(typeof(CheckAsyncStateMachine))]
	public static Task<(string Version, string Notes)?> CheckAsync(string localVersion, string channel = "stable", CancellationToken ct = default(CancellationToken))
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Task.FromResult<(string, string)?>(null);
		}
		CheckAsyncStateMachine stateMachine = default(CheckAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<(string, string)?>.Create();
		stateMachine.localVersion = localVersion;
		stateMachine.channel = channel;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(DownloadAsyncStateMachine))]
	public static Task<Package?> DownloadAsync(string channel, IProgress<(long Done, long Total)>? progress, CancellationToken ct = default(CancellationToken))
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Task.FromResult<Package>(null);
		}
		DownloadAsyncStateMachine stateMachine = default(DownloadAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<Package>.Create();
		stateMachine.channel = channel;
		stateMachine.progress = progress;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void CleanupOldDownloads()
	{
		try
		{
			string path = Path.Combine(Path.GetTempPath(), "tianji-update");
			if (!Directory.Exists(path))
			{
				return;
			}
			string[] directories = Directory.GetDirectories(path);
			string[] array = directories;
			foreach (string text in array)
			{
				try
				{
					string b = Path.Combine(text, "Mimi.exe");
					if (!string.Equals(Environment.ProcessPath, b, StringComparison.OrdinalIgnoreCase))
					{
						Directory.Delete(text, recursive: true);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	public static bool ApplyAndRestart(Package pkg)
	{
		if (LocalTestPrivacy.OperatorServicesDisabled)
		{
			return false;
		}
		try
		{
			string p_ = Environment.ProcessPath ?? Application.ExecutablePath;
			int processId = Environment.ProcessId;
			Process.Start(new ProcessStartInfo
			{
				FileName = pkg.Path,
				Arguments = "--apply-update " + processId + " " + cFqyZf4dSOc(p_),
				UseShellExecute = false
			});
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static int ApplyFromCommandLine(string[] args)
	{
		return AutoUpdate.ApplyFromCommandLine(args, null);
	}

	private static string cFqyZf4dSOc(string P_0)
	{
		return "\"" + P_0 + "\"";
	}

	[AsyncStateMachine(typeof(Sha256AsyncStateMachine))]
	private static Task<string> PPgyZz2EnCC(string P_0, CancellationToken P_1)
	{
		Sha256AsyncStateMachine stateMachine = default(Sha256AsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<string>.Create();
		stateMachine.path = P_0;
		stateMachine.ct = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	static SelfUpdate()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		UpdateHttpClient = new OperatorServiceHttpClient(new HttpClientHandler
		{
			UseProxy = false
		})
		{
			Timeout = TimeSpan.FromMinutes(10.0)
		};
	}
}
