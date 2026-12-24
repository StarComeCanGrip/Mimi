using System;
using System.Runtime.InteropServices;


namespace MxClient.Core.Audio;

public static class SessionMute
{
	private static readonly Type DeviceEnumeratorType = Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E"), true)!;

	[ComImport]
	[Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IMMDeviceEnumerator
	{
		[PreserveSig]
		int EnumAudioEndpoints(int dataFlow, int stateMask, out nint devices);

		[PreserveSig]
		int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice endpoint);

		[PreserveSig]
		int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice device);

		[PreserveSig]
		int RegisterEndpointNotificationCallback(nint client);

		[PreserveSig]
		int UnregisterEndpointNotificationCallback(nint client);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("D666063F-1587-4E43-81F1-B948E807363F")]
	private interface IMMDevice
	{
		[PreserveSig]
		int Activate(ref Guid iid, uint clsCtx, nint activationParams, [MarshalAs(UnmanagedType.IUnknown)] out object iface);

		[PreserveSig]
		int OpenPropertyStore(int access, out nint props);

		[PreserveSig]
		int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);

		[PreserveSig]
		int GetState(out int state);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F")]
	private interface IAudioSessionManager2
	{
		[PreserveSig]
		int GetAudioSessionControl(ref Guid sessionGuid, int streamFlags, out IAudioSessionControl sessionControl);

		[PreserveSig]
		int GetSimpleAudioVolume(ref Guid sessionGuid, int streamFlags, out ISimpleAudioVolume volume);

		[PreserveSig]
		int GetSessionEnumerator(out IAudioSessionEnumerator sessionEnum);

		[PreserveSig]
		int RegisterSessionNotification(nint client);

		[PreserveSig]
		int UnregisterSessionNotification(nint client);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8")]
	private interface IAudioSessionEnumerator
	{
		[PreserveSig]
		int GetCount(out int sessionCount);

		[PreserveSig]
		int GetSession(int index, out IAudioSessionControl session);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD")]
	private interface IAudioSessionControl
	{
		[PreserveSig]
		int GetState(out int state);

		[PreserveSig]
		int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string name);

		[PreserveSig]
		int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string name, ref Guid eventContext);

		[PreserveSig]
		int GetIconPath([MarshalAs(UnmanagedType.LPWStr)] out string path);

		[PreserveSig]
		int SetIconPath([MarshalAs(UnmanagedType.LPWStr)] string path, ref Guid eventContext);

		[PreserveSig]
		int GetGroupingParam(out Guid groupingParam);

		[PreserveSig]
		int SetGroupingParam(ref Guid groupingParam, ref Guid eventContext);

		[PreserveSig]
		int RegisterAudioSessionNotification(nint client);

		[PreserveSig]
		int UnregisterAudioSessionNotification(nint client);
	}

	[ComImport]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D")]
	private interface IAudioSessionControl2
	{
		[PreserveSig]
		int GetState(out int state);

		[PreserveSig]
		int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string name);

		[PreserveSig]
		int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string name, ref Guid eventContext);

		[PreserveSig]
		int GetIconPath([MarshalAs(UnmanagedType.LPWStr)] out string path);

		[PreserveSig]
		int SetIconPath([MarshalAs(UnmanagedType.LPWStr)] string path, ref Guid eventContext);

		[PreserveSig]
		int GetGroupingParam(out Guid groupingParam);

		[PreserveSig]
		int SetGroupingParam(ref Guid groupingParam, ref Guid eventContext);

		[PreserveSig]
		int RegisterAudioSessionNotification(nint client);

		[PreserveSig]
		int UnregisterAudioSessionNotification(nint client);

		[PreserveSig]
		int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string id);

		[PreserveSig]
		int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string id);

		[PreserveSig]
		int GetProcessId(out uint processId);

		[PreserveSig]
		int IsSystemSoundsSession();

		[PreserveSig]
		int SetDuckingPreference(bool enable);
	}

	[ComImport]
	[Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface ISimpleAudioVolume
	{
		[PreserveSig]
		int SetMasterVolume(float level, ref Guid eventContext);

		[PreserveSig]
		int GetMasterVolume(out float level);

		[PreserveSig]
		int SetMute(bool mute, ref Guid eventContext);

		[PreserveSig]
		int GetMute(out bool mute);
	}

	// GUID_NULL is Flash's default process-local render session. Set it before the first sound,
	// then cover any additional sessions Flash creates and any change of default output device.
	public static void MuteGame()
	{
		object? devices = null, managerObject = null;
		IMMDevice? device = null;
		IAudioSessionEnumerator? sessions = null;
		IAudioSessionControl? music = null;
		ISimpleAudioVolume? defaultVolume = null;
		Guid context = Guid.Empty;
		try
		{
			devices = Activator.CreateInstance(DeviceEnumeratorType);
			if (((IMMDeviceEnumerator)devices).GetDefaultAudioEndpoint(0, 1, out device) < 0)
				return;
			Guid iid = typeof(IAudioSessionManager2).GUID;
			if (device.Activate(ref iid, 23, IntPtr.Zero, out managerObject) < 0)
				return;
			var manager = (IAudioSessionManager2)managerObject;
			if (manager.GetSimpleAudioVolume(ref context, 0, out defaultVolume) >= 0)
				EnsureMuted(defaultVolume);
			// Session identifiers are opaque. Ask Windows for the music session on this endpoint.
			Guid musicGuid = MusicPlayback.SessionId;
			if (manager.GetAudioSessionControl(ref musicGuid, 0, out music) < 0 ||
				music is not IAudioSessionControl2 musicControl || musicControl.GetSessionIdentifier(out string musicId) < 0)
				return;
			if (manager.GetSessionEnumerator(out sessions) < 0 || sessions.GetCount(out int count) < 0)
				return;
			for (int i = 0; i < count; i++)
			{
				if (sessions.GetSession(i, out var session) < 0) continue;
				try
				{
					if (session is IAudioSessionControl2 control && control.GetProcessId(out uint pid) == 0 &&
						pid == Environment.ProcessId && session is ISimpleAudioVolume volume &&
						control.GetSessionIdentifier(out var id) >= 0 && id != musicId)
						EnsureMuted(volume);
				}
				finally { Release(session); }
			}
		}
		catch (COMException) { } // The endpoint can disappear when a headset is unplugged.
		finally
		{
			Release(sessions);
			Release(music);
			Release(defaultVolume);
			Release(managerObject);
			Release(device);
			Release(devices);
		}
	}

	private static void EnsureMuted(ISimpleAudioVolume volume)
	{
		if (volume.GetMute(out bool muted) >= 0 && !muted)
		{
			Guid context = Guid.Empty;
			volume.SetMute(true, ref context);
		}
	}

	private static void Release(object? comObject)
	{
		if (comObject != null) Marshal.ReleaseComObject(comObject);
	}
}
