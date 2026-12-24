using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Mimi.Deobfuscation;
using PacketDotNet;
using SharpPcap;
using SharpPcap.LibPcap;

namespace MxClient.Core.Sniff;

public sealed class AdfSniffer : IDisposable
{
	private sealed class TcpStreamReassemblyState
	{
		public readonly AdfStream B8o0Vm73IoA;

		public bool dvd0Vt16DIM;

		public bool tex0Vw4cOwP;

		public uint oD90VC8ce2v;

		public readonly SortedDictionary<uint, byte[]> S4v0VhVMve8;

		public TcpStreamReassemblyState()
		{
			B8o0Vm73IoA = new AdfStream();
			S4v0VhVMve8 = new SortedDictionary<uint, byte[]>();
		}

		static TcpStreamReassemblyState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_0
	{
		public IPAddress oOh0V2DqjTH;

		static CallbackScope28_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly List<ILiveDevice> SHsyUoHWFCT;

	private readonly Dictionary<string, TcpStreamReassemblyState> lORyUMJPEKn;

	private long ibwyUSU6HPx;

	private long tbnyUx6Lugr;

	private long ynRyUc9oO2p;

	private long dZvyUrG7RpH;

	[CompilerGenerated]
	private Action<Adf.Frame>? JCJyU5oxgOo;

	[CompilerGenerated]
	private Action<Adf.Frame, bool>? xpgyULnwRVr;

	public Action<string>? Log;

	public string LastError { get; private set; }

	public long Packets => Interlocked.Read(in ibwyUSU6HPx);

	public uint MaxClientSerial => (uint)Interlocked.Read(in tbnyUx6Lugr);

	public long LastClientFrameAt => Interlocked.Read(in ynRyUc9oO2p);

	public long Frames => Interlocked.Read(in dZvyUrG7RpH);

	public event Action<Adf.Frame>? Frame
	{
		[CompilerGenerated]
		add
		{
			Action<Adf.Frame> action = JCJyU5oxgOo;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref JCJyU5oxgOo, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Adf.Frame> action = JCJyU5oxgOo;
			Action<Adf.Frame> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame> value2 = (Action<Adf.Frame>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref JCJyU5oxgOo, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Adf.Frame, bool>? FrameWithDir
	{
		[CompilerGenerated]
		add
		{
			Action<Adf.Frame, bool> action = xpgyULnwRVr;
			Action<Adf.Frame, bool> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame, bool> value2 = (Action<Adf.Frame, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref xpgyULnwRVr, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Adf.Frame, bool> action = xpgyULnwRVr;
			Action<Adf.Frame, bool> action2;
			do
			{
				action2 = action;
				Action<Adf.Frame, bool> value2 = (Action<Adf.Frame, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref xpgyULnwRVr, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void BumpSerial()
	{
		Interlocked.Increment(ref tbnyUx6Lugr);
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "SetDllDirectory", SetLastError = true)]
	private static extern bool vdiyUEyOXy7(string P_0);

	public bool Start(string filter = "tcp port 443")
	{
		try
		{
			CallbackScope28_0 CS_0024_003C_003E8__locals4 = new CallbackScope28_0();
			vdiyUEyOXy7("C:\\Windows\\System32\\Npcap");
			CS_0024_003C_003E8__locals4.oOh0V2DqjTH = DDsyUu5kMHa();
			CaptureDeviceList instance = CaptureDeviceList.Instance;
			Log?.Invoke("local=" + (CS_0024_003C_003E8__locals4.oOh0V2DqjTH?.ToString() ?? "?") + " devices=" + instance.Count);
			foreach (ILiveDevice item in instance)
			{
				if (SHsyUoHWFCT.Count == 0 && Log != null)
				{
					Log("dev " + item.Name + " | " + item.Description);
				}
				if (CS_0024_003C_003E8__locals4.oOh0V2DqjTH != null && item is LibPcapLiveDevice libPcapLiveDevice)
				{
					if (SHsyUoHWFCT.Count == 0 && Log != null)
					{
						foreach (PcapAddress address in libPcapLiveDevice.Addresses)
						{
							Log("   addr " + (address.Addr?.ToString() ?? "?"));
						}
					}
					if (!libPcapLiveDevice.Addresses.Any(delegate(PcapAddress a)
					{
						Sockaddr addr = a.Addr;
						return addr != null && string.Equals(addr.ToString(), CS_0024_003C_003E8__locals4.oOh0V2DqjTH.ToString(), StringComparison.OrdinalIgnoreCase);
					}))
					{
						Log?.Invoke("   skip: no local match");
						continue;
					}
				}
				try
				{
					item.Open(new DeviceConfiguration
					{
						Mode = DeviceModes.Promiscuous,
						ReadTimeout = 200,
						Snaplen = 65535
					});
					item.Filter = filter;
					item.OnPacketArrival += UuPyUKYTTiC;
					item.StartCapture();
					SHsyUoHWFCT.Add(item);
					Log?.Invoke("   opened");
				}
				catch (Exception ex)
				{
					LastError = ex.Message;
					Log?.Invoke("   open failed: " + ex.Message);
				}
			}
			if (SHsyUoHWFCT.Count == 0)
			{
				Log?.Invoke("fallback: open every device with a routable IPv4");
				foreach (ILiveDevice item2 in instance)
				{
					if (item2 is LibPcapLiveDevice libPcapLiveDevice2 && libPcapLiveDevice2.Addresses.Any(delegate(PcapAddress a)
					{
						Sockaddr addr = a.Addr;
						return addr != null && addr.ToString().Contains('.') && !addr.ToString().StartsWith("169.254");
					}))
					{
						try
						{
							item2.Open(new DeviceConfiguration
							{
								Mode = DeviceModes.Promiscuous,
								ReadTimeout = 200,
								Snaplen = 65535
							});
							item2.Filter = filter;
							item2.OnPacketArrival += UuPyUKYTTiC;
							item2.StartCapture();
							SHsyUoHWFCT.Add(item2);
							Log?.Invoke("   fallback opened " + item2.Name);
						}
						catch (Exception ex2)
						{
							LastError = ex2.Message;
						}
					}
				}
			}
		}
		catch (Exception ex3)
		{
			LastError = ex3.Message;
			Log?.Invoke("start failed: " + ex3.Message);
		}
		return SHsyUoHWFCT.Count > 0;
	}

	private static IPAddress? DDsyUu5kMHa()
	{
		try
		{
			using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, System.Net.Sockets.ProtocolType.Udp);
			socket.Connect("223.5.5.5", 53);
			return (socket.LocalEndPoint as IPEndPoint)?.Address;
		}
		catch
		{
			return null;
		}
	}

	private void UuPyUKYTTiC(object P_0, PacketCapture P_1)
	{
		try
		{
			RawCapture packet = P_1.GetPacket();
			Packet packet2 = Packet.ParsePacket(packet.LinkLayerType, packet.Data);
			TcpPacket tcpPacket = packet2.Extract<TcpPacket>();
			IPPacket iPPacket = packet2.Extract<IPPacket>();
			if (tcpPacket == null || iPPacket == null)
			{
				return;
			}
			byte[] payloadData = tcpPacket.PayloadData;
			if (payloadData != null && payloadData.Length != 0)
			{
				Interlocked.Increment(ref ibwyUSU6HPx);
				string key = iPPacket.SourceAddress?.ToString() + ":" + tcpPacket.SourcePort + ">" + iPPacket.DestinationAddress?.ToString() + ":" + tcpPacket.DestinationPort;
				if (!lORyUMJPEKn.TryGetValue(key, out var value))
				{
					value = new TcpStreamReassemblyState
					{
						tex0Vw4cOwP = (tcpPacket.SourcePort != 443)
					};
					lORyUMJPEKn[key] = value;
				}
				uint sequenceNumber = tcpPacket.SequenceNumber;
				if (!value.dvd0Vt16DIM)
				{
					value.dvd0Vt16DIM = true;
					value.oD90VC8ce2v = sequenceNumber;
				}
				if (sequenceNumber == value.oD90VC8ce2v)
				{
					QqGyUGZB9IA(value, payloadData);
					value.oD90VC8ce2v += (uint)payloadData.Length;
					zM0yUPPL3M1(value);
				}
				else if (sequenceNumber > value.oD90VC8ce2v)
				{
					value.S4v0VhVMve8[sequenceNumber] = payloadData;
				}
			}
		}
		catch
		{
		}
	}

	private void zM0yUPPL3M1(TcpStreamReassemblyState P_0)
	{
		byte[] value;
		while (P_0.S4v0VhVMve8.TryGetValue(P_0.oD90VC8ce2v, out value))
		{
			P_0.S4v0VhVMve8.Remove(P_0.oD90VC8ce2v);
			QqGyUGZB9IA(P_0, value);
			P_0.oD90VC8ce2v += (uint)value.Length;
		}
	}

	private void QqGyUGZB9IA(TcpStreamReassemblyState P_0, byte[] P_1)
	{
		foreach (Adf.Frame item in P_0.B8o0Vm73IoA.Push(P_1))
		{
			Interlocked.Increment(ref dZvyUrG7RpH);
			if (P_0.tex0Vw4cOwP && item.Head.Serial > (uint)Interlocked.Read(in tbnyUx6Lugr))
			{
				Interlocked.Exchange(ref tbnyUx6Lugr, item.Head.Serial);
				Interlocked.Exchange(ref ynRyUc9oO2p, Environment.TickCount64);
			}
			JCJyU5oxgOo?.Invoke(item);
			xpgyULnwRVr?.Invoke(item, P_0.tex0Vw4cOwP);
		}
	}

	public void Dispose()
	{
		foreach (ILiveDevice item in SHsyUoHWFCT)
		{
			try
			{
				item.StopCapture();
				item.Close();
			}
			catch
			{
			}
		}
		SHsyUoHWFCT.Clear();
	}

	public AdfSniffer()
	{
		SHsyUoHWFCT = new List<ILiveDevice>();
		lORyUMJPEKn = new Dictionary<string, TcpStreamReassemblyState>();
		this.LastError = "";
	}

	static AdfSniffer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
