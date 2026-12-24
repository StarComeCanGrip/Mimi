using System;
using System.IO;
using Mimi.Deobfuscation;


namespace MxClient.Core.Resources;

internal sealed class ActiveFileLease : IDisposable
{
	private readonly FileStream NQdgMWrTn8m;

	public ActiveFileLease(string P_0)
	{
		Directory.CreateDirectory(P_0);
		string path = Path.Combine(P_0, Guid.NewGuid().ToString("N") + ".active");
		NQdgMWrTn8m = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Delete);
	}

	public static bool wRLgMIpKsLL(string P_0)
	{
		bool result = false;
		try
		{
			foreach (string item in Directory.EnumerateFiles(P_0, "*.active"))
			{
				try
				{
					using (new FileStream(item, FileMode.Open, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose))
					{
						result = true;
					}
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return result;
	}

	public void Dispose()
	{
		try
		{
			File.Delete(NQdgMWrTn8m.Name);
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		finally
		{
			NQdgMWrTn8m.Dispose();
		}
	}

	static ActiveFileLease()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
