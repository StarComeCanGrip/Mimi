using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Replay;
using MxClient.Core.Replay.Recovered;
using MxClient.Core.Server.Recovered;
using MxClient.Startup;

namespace MxClient.Core.Diag;

public static class BattleRecorder
{
	private struct Entry(int P_0, bool P_1, uint P_2, uint P_3, uint P_4, byte[]? P_5) : IEquatable<Entry>
	{
		[CompilerGenerated]
		private int HKP0plwNHKP = P_0;

		[CompilerGenerated]
		private bool HA70pIoq5nB = P_1;

		[CompilerGenerated]
		private uint Xd60pWJDlc1 = P_2;

		[CompilerGenerated]
		private uint olT0pqHB2Zm = P_3;

		[CompilerGenerated]
		private uint Etg0pvkhQuH = P_4;

		[CompilerGenerated]
		private byte[]? pmR0pBQFyHj = P_5;

		[SpecialName]
		[CompilerGenerated]
		public int fHv0progWFu()
		{
			return HKP0plwNHKP;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gre0p5V4YpG(int P_0)
		{
			HKP0plwNHKP = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool OZE0p86Y674()
		{
			return HA70pIoq5nB;
		}

		[SpecialName]
		[CompilerGenerated]
		public void a3O0pOLdMRa(bool P_0)
		{
			HA70pIoq5nB = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint zLo0pJygwYR()
		{
			return Xd60pWJDlc1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HOP0pdwSOep(uint P_0)
		{
			Xd60pWJDlc1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint eja0p4oa7f1()
		{
			return olT0pqHB2Zm;
		}

		[SpecialName]
		[CompilerGenerated]
		public void DJS0pe7mjbA(uint P_0)
		{
			olT0pqHB2Zm = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint DBx0pFhmlaC()
		{
			return Etg0pvkhQuH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void LKw0p7CQnm2(uint P_0)
		{
			Etg0pvkhQuH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte[]? Ufr0pamh3qq()
		{
			return pmR0pBQFyHj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void NSH0p39PkPd(byte[]? P_0)
		{
			pmR0pBQFyHj = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Entry");
			stringBuilder.Append(" { ");
			if (RL60px4UlKK(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool RL60px4UlKK(StringBuilder P_0)
		{
			P_0.Append("Ts = ");
			P_0.Append(fHv0progWFu().ToString());
			P_0.Append(", Sent = ");
			P_0.Append(OZE0p86Y674().ToString());
			P_0.Append(", Cmd = ");
			P_0.Append(zLo0pJygwYR().ToString());
			P_0.Append(", Uin = ");
			P_0.Append(eja0p4oa7f1().ToString());
			P_0.Append(", Serial = ");
			P_0.Append(DBx0pFhmlaC().ToString());
			P_0.Append(", Body = ");
			P_0.Append(Ufr0pamh3qq());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Entry P_0, Entry P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Entry P_0, Entry P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<int>.Default.GetHashCode(HKP0plwNHKP) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(HA70pIoq5nB)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Xd60pWJDlc1)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(olT0pqHB2Zm)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Etg0pvkhQuH)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(pmR0pBQFyHj);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Entry)
			{
				return Equals((Entry)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Entry P_0)
		{
			if (EqualityComparer<int>.Default.Equals(HKP0plwNHKP, P_0.HKP0plwNHKP) && EqualityComparer<bool>.Default.Equals(HA70pIoq5nB, P_0.HA70pIoq5nB) && EqualityComparer<uint>.Default.Equals(Xd60pWJDlc1, P_0.Xd60pWJDlc1) && EqualityComparer<uint>.Default.Equals(olT0pqHB2Zm, P_0.olT0pqHB2Zm) && EqualityComparer<uint>.Default.Equals(Etg0pvkhQuH, P_0.Etg0pvkhQuH))
			{
				return EqualityComparer<byte[]>.Default.Equals(pmR0pBQFyHj, P_0.pmR0pBQFyHj);
			}
			return false;
		}

		[CompilerGenerated]
		public void ub00pcgyavU(out int P_0, out bool P_1, out uint P_2, out uint P_3, out uint P_4, out byte[]? P_5)
		{
			P_0 = fHv0progWFu();
			P_1 = OZE0p86Y674();
			P_2 = zLo0pJygwYR();
			P_3 = eja0p4oa7f1();
			P_4 = DBx0pFhmlaC();
			P_5 = Ufr0pamh3qq();
		}

		static Entry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Session : IEquatable<Session>
	{
		[CompilerGenerated]
		private string qvY0pzuOrIn;

		[CompilerGenerated]
		private uint Qo60sb9svg4;

		[CompilerGenerated]
		private DateTimeOffset MEA0syJbITm;

		[CompilerGenerated]
		private Type oXE0pwhGZoj
		{
			[CompilerGenerated]
			get
			{
				return typeof(Session);
			}
		}

		public SharedDataPermit? drM0pTSZE7q { get; init; }

		[CompilerGenerated]
		private BattleRecordingWriter<Entry> y760sH0faq8;

		internal bool D5h0s0VIcrS;

		internal bool bAb0sERPbff;

		public Session(string P_0, uint P_1, DateTimeOffset P_2, SharedDataPermit? Permit, BattleRecordingWriter<Entry> P_4)
		{
			qvY0pzuOrIn = P_0;
			Qo60sb9svg4 = P_1;
			MEA0syJbITm = P_2;
			this.drM0pTSZE7q = Permit;
			y760sH0faq8 = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public string jqm0pCZBIP0()
		{
			return qvY0pzuOrIn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void TrZ0phaA9fI(string P_0)
		{
			qvY0pzuOrIn = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint Q280pR0R2IY()
		{
			return Qo60sb9svg4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ixB0pQml4i1(uint P_0)
		{
			Qo60sb9svg4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public DateTimeOffset c9U0p2pAdPG()
		{
			return MEA0syJbITm;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HCj0p9NMRKk(DateTimeOffset P_0)
		{
			MEA0syJbITm = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public BattleRecordingWriter<Entry> ANi0pAvyyon()
		{
			return y760sH0faq8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void C1K0p1TFuJ2(BattleRecordingWriter<Entry> P_0)
		{
			y760sH0faq8 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Session");
			stringBuilder.Append(" { ");
			if (kuZ0pZveFaw(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool kuZ0pZveFaw(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Path = ");
			P_0.Append((object?)jqm0pCZBIP0());
			P_0.Append(", Account = ");
			P_0.Append(Q280pR0R2IY().ToString());
			P_0.Append(", Started = ");
			P_0.Append(c9U0p2pAdPG().ToString());
			P_0.Append(", Permit = ");
			P_0.Append(drM0pTSZE7q);
			P_0.Append(", Writer = ");
			P_0.Append(ANi0pAvyyon());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Session? P_0, Session? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Session? P_0, Session? P_1)
		{
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((EqualityComparer<Type>.Default.GetHashCode(oXE0pwhGZoj) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(qvY0pzuOrIn)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Qo60sb9svg4)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(MEA0syJbITm)) * -1521134295 + EqualityComparer<SharedDataPermit>.Default.GetHashCode(this.drM0pTSZE7q)) * -1521134295 + EqualityComparer<BattleRecordingWriter<Entry>>.Default.GetHashCode(y760sH0faq8)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(D5h0s0VIcrS)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bAb0sERPbff);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Session);
		}

		[CompilerGenerated]
		public bool Equals(Session? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && oXE0pwhGZoj == P_0.oXE0pwhGZoj && EqualityComparer<string>.Default.Equals(qvY0pzuOrIn, P_0.qvY0pzuOrIn) && EqualityComparer<uint>.Default.Equals(Qo60sb9svg4, P_0.Qo60sb9svg4) && EqualityComparer<DateTimeOffset>.Default.Equals(MEA0syJbITm, P_0.MEA0syJbITm) && EqualityComparer<SharedDataPermit>.Default.Equals(this.drM0pTSZE7q, P_0.drM0pTSZE7q) && EqualityComparer<BattleRecordingWriter<Entry>>.Default.Equals(y760sH0faq8, P_0.y760sH0faq8) && EqualityComparer<bool>.Default.Equals(D5h0s0VIcrS, P_0.D5h0s0VIcrS))
				{
					return EqualityComparer<bool>.Default.Equals(bAb0sERPbff, P_0.bAb0sERPbff);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Session xeQ0pUx1ihZ()
		{
			return new Session(this);
		}

		[CompilerGenerated]
		private Session(Session P_0)
		{
			qvY0pzuOrIn = P_0.qvY0pzuOrIn;
			Qo60sb9svg4 = P_0.Qo60sb9svg4;
			MEA0syJbITm = P_0.MEA0syJbITm;
			this.drM0pTSZE7q = P_0.drM0pTSZE7q;
			y760sH0faq8 = P_0.y760sH0faq8;
			D5h0s0VIcrS = P_0.D5h0s0VIcrS;
			bAb0sERPbff = P_0.bAb0sERPbff;
		}

		[CompilerGenerated]
		public void PIs0pm6tEWq(out string P_0, out uint P_1, out DateTimeOffset P_2, out SharedDataPermit? Permit, out BattleRecordingWriter<Entry> P_4)
		{
			P_0 = jqm0pCZBIP0();
			P_1 = Q280pR0R2IY();
			P_2 = c9U0p2pAdPG();
			Permit = drM0pTSZE7q;
			P_4 = ANi0pAvyyon();
		}

		static Session()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_0
	{
		public string bI80s6qEG5b;

		public string S5m0so2yHAT;

		public string gMT0sMtDCJ8;

		public DateTimeOffset Y1F0sS6ZIMD;

		static CallbackScope15_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct StopAndUploadAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		private Session _003Csession_003E5__2;

		private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_0029;
				}
				if (num == 1)
				{
					goto IL_0125;
				}
				object jWlgMRDsjgZ = BattleRecorder.jWlgMRDsjgZ;
				bool lockTaken = false;
				try
				{
					Monitor.Enter(jWlgMRDsjgZ, ref lockTaken);
					_003Csession_003E5__2 = BJXgMQng0KM;
					BJXgMQng0KM = null;
					if ((object)_003Csession_003E5__2 != null)
					{
						JFMgMNeb1SH = _003Csession_003E5__2.ANi0pAvyyon().Dropped;
					}
				}
				finally
				{
					if (num < 0 && lockTaken)
					{
						Monitor.Exit(jWlgMRDsjgZ);
					}
				}
				if ((object)_003Csession_003E5__2 != null)
				{
					goto IL_0029;
				}
				goto end_IL_0018;
				IL_0125:
				try
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter;
					if (num != 1)
					{
						awaiter = ReplayUploader.uKygrvL4VfF(_003Csession_003E5__2.jqm0pCZBIP0(), _003Csession_003E5__2.drM0pTSZE7q).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							_003C_003E1__state = 1;
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
					}
					awaiter.GetResult();
				}
				catch
				{
				}
				goto end_IL_0018;
				IL_0029:
				bool result;
				try
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter awaiter2;
					if (num != 0)
					{
						awaiter2 = _003Csession_003E5__2.ANi0pAvyyon().iJgHjM7MqYj(TimeSpan.FromSeconds(5.0)).ConfigureAwait(continueOnCapturedContext: false)
							.GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 0;
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					result = awaiter2.GetResult();
				}
				catch
				{
					goto end_IL_0018;
				}
				if (result && _003Csession_003E5__2.bAb0sERPbff && (object)_003Csession_003E5__2.drM0pTSZE7q != null)
				{
					goto IL_0125;
				}
				end_IL_0018:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csession_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csession_003E5__2 = null;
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

		static StopAndUploadAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly object jWlgMRDsjgZ;

	private static Session? BJXgMQng0KM;

	private static long JFMgMNeb1SH;

	public static bool Recording
	{
		get
		{
			lock (jWlgMRDsjgZ)
			{
				return BJXgMQng0KM?.ANi0pAvyyon().nHSHjcp7C1P() ?? false;
			}
		}
	}

	public static string? CurrentPath
	{
		get
		{
			lock (jWlgMRDsjgZ)
			{
				return BJXgMQng0KM?.jqm0pCZBIP0();
			}
		}
	}

	public static long Dropped
	{
		get
		{
			lock (jWlgMRDsjgZ)
			{
				return BJXgMQng0KM?.ANi0pAvyyon().Dropped ?? JFMgMNeb1SH;
			}
		}
	}

	public static string RootDir => RecordingStorage.Current.ReplayDirectory;

	public static void EnsureStarted(string tag, uint uin, bool allowUpload = true)
	{
		Start(tag, uin, allowUpload);
	}

	public static void Start(string tag, uint uin, bool allowUpload = true)
	{
		CallbackScope15_0 CS_0024_003C_003E8__locals14 = new CallbackScope15_0();
		CS_0024_003C_003E8__locals14.bI80s6qEG5b = tag;
		lock (jWlgMRDsjgZ)
		{
			if (uin == 0)
			{
				return;
			}
			ndxgMmxykBd(uin);
			if ((object)BJXgMQng0KM != null)
			{
				return;
			}
			try
			{
				CS_0024_003C_003E8__locals14.Y1F0sS6ZIMD = DateTimeOffset.Now;
				CS_0024_003C_003E8__locals14.S5m0so2yHAT = Path.Combine(ReplayAccountStorage.AccountFolder(RootDir, uin), CS_0024_003C_003E8__locals14.Y1F0sS6ZIMD.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
				int num = 3;
				string path = null;
				SharedDataPermit permit = null;
				BattleRecordingWriter<Entry> battleRecordingWriter = null;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 5:
							return;
						case 2:
							CS_0024_003C_003E8__locals14.gMT0sMtDCJ8 = Path.Combine(CS_0024_003C_003E8__locals14.S5m0so2yHAT, path);
							if (!allowUpload)
							{
								goto case 0;
							}
							obj = SharedDataConsentManager.iDRyAcUN9Lu(ApplicationStartup.GetConfig(), uin, SharedDataAccess.ReplayUpload);
							goto IL_01d1;
						case 3:
							path = CS_0024_003C_003E8__locals14.Y1F0sS6ZIMD.ToString("HHmmss") + "-" + njdgMXyv2eq(CS_0024_003C_003E8__locals14.bI80s6qEG5b) + "-" + Guid.NewGuid().ToString("N").Substring(0, 6) + ".jsonl";
							goto case 2;
						case 13:
							JFMgMNeb1SH = 0L;
							break;
						case 0:
							obj = null;
							goto IL_01d1;
						case 993:
							continue;
						case 4:
							goto end_IL_026e;
							IL_01d1:
							permit = (SharedDataPermit)obj;
							battleRecordingWriter = new BattleRecordingWriter<Entry>(4096, () => frygMtOEDFn(CS_0024_003C_003E8__locals14.S5m0so2yHAT, CS_0024_003C_003E8__locals14.gMT0sMtDCJ8), () => V2hgMwpCmv3(CS_0024_003C_003E8__locals14.Y1F0sS6ZIMD, CS_0024_003C_003E8__locals14.bI80s6qEG5b), GQXgMCjP5rA, IS7gMh63PDc);
							goto end_IL_026e;
						}
						battleRecordingWriter.iNOHjPUdRsb();
						return;
						end_IL_026e:
						break;
					}
					BJXgMQng0KM = new Session(CS_0024_003C_003E8__locals14.gMT0sMtDCJ8, uin, CS_0024_003C_003E8__locals14.Y1F0sS6ZIMD, permit, battleRecordingWriter);
					num = 13;
				}
			}
			catch
			{
				BJXgMQng0KM = null;
			}
		}
	}

	internal static void ndxgMmxykBd(uint P_0)
	{
		lock (jWlgMRDsjgZ)
		{
			Session bJXgMQng0KM = BJXgMQng0KM;
			if ((object)bJXgMQng0KM != null && bJXgMQng0KM.Q280pR0R2IY() != P_0)
			{
				BJXgMQng0KM = null;
				JFMgMNeb1SH = bJXgMQng0KM.ANi0pAvyyon().Dropped;
				bJXgMQng0KM.ANi0pAvyyon().eFbHjoD87IP();
			}
		}
	}

	private static TextWriter frygMtOEDFn(string P_0, string P_1)
	{
		Directory.CreateDirectory(P_0);
		return new StreamWriter(P_1, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
		{
			AutoFlush = false
		};
	}

	private static string V2hgMwpCmv3(DateTimeOffset P_0, string P_1)
	{
		return JsonSerializer.Serialize(new
		{
			t = "meta",
			at = P_0.ToString("O"),
			tag = P_1,
			ver = typeof(BattleRecorder).Assembly.GetName().Version?.ToString(),
			device = MimiLicense.DeviceId()
		});
	}

	private static string GQXgMCjP5rA(Entry P_0)
	{
		return JsonSerializer.Serialize(new
		{
			ts = P_0.fHv0progWFu(),
			dir = (P_0.OZE0p86Y674() ? "s" : "r"),
			cmd = "0x" + P_0.zLo0pJygwYR().ToString("X6"),
			uin = P_0.eja0p4oa7f1(),
			serial = P_0.DBx0pFhmlaC(),
			hex = ((P_0.Ufr0pamh3qq() == null) ? "" : Convert.ToHexString(P_0.Ufr0pamh3qq()))
		});
	}

	private static void IS7gMh63PDc(BattleRecordingWriter<Entry> P_0)
	{
		lock (jWlgMRDsjgZ)
		{
			if (BJXgMQng0KM?.ANi0pAvyyon() == P_0)
			{
				JFMgMNeb1SH = P_0.Dropped;
				BJXgMQng0KM = null;
			}
		}
	}

	public static void Frame(uint cmd, byte[]? body, bool sent, uint uin = 0u, uint serial = 0u)
	{
		lock (jWlgMRDsjgZ)
		{
			Session bJXgMQng0KM = BJXgMQng0KM;
			if ((object)bJXgMQng0KM != null && cmd >= 720896 && cmd <= 724991)
			{
				Entry hdZTv6Hj6CKQtPEDCfUW = new Entry((int)(DateTimeOffset.Now - bJXgMQng0KM.c9U0p2pAdPG()).TotalMilliseconds, sent, cmd, uin, serial, body);
				if (bJXgMQng0KM.ANi0pAvyyon().SjNHjGAvQak(hdZTv6Hj6CKQtPEDCfUW) && !bJXgMQng0KM.D5h0s0VIcrS)
				{
					bJXgMQng0KM.D5h0s0VIcrS = true;
					bJXgMQng0KM.bAb0sERPbff = BattleStartResponseClassifier.Po2Hj0KTDTd(cmd, body ?? Array.Empty<byte>(), sent);
				}
			}
		}
	}

	[AsyncStateMachine(typeof(StopAndUploadAsyncStateMachine))]
	public static Task StopAndUploadAsync()
	{
		StopAndUploadAsyncStateMachine stateMachine = default(StopAndUploadAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static string njdgMXyv2eq(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(P_0.Length);
		foreach (char c in P_0)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			bool flag = char.IsLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '_') ? true : false);
				flag = flag2;
			}
			stringBuilder2.Append(flag ? c : '_');
		}
		return stringBuilder.ToString();
	}

	static BattleRecorder()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		jWlgMRDsjgZ = new object();
	}
}
