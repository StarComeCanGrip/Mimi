using System.Runtime.InteropServices;

namespace MxClient.UI;

[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("D27CDB6D-AE6D-11cf-96B8-444553540000")]
[ComVisible(true)]
public interface IFlashEvents
{
	[DispId(-609)]
	void OnReadyStateChange(int newState);

	[DispId(1958)]
	void OnProgress(int percentDone);

	[DispId(150)]
	void FSCommand([MarshalAs(UnmanagedType.BStr)] string command, [MarshalAs(UnmanagedType.BStr)] string args);

	[DispId(197)]
	void FlashCall([MarshalAs(UnmanagedType.BStr)] string request);
}
