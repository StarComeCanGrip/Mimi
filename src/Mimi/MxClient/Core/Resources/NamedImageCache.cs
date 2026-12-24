using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

using MxClient.Core.Resources;


namespace MxClient.Core.Resources;

internal static class NamedImageCache
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public string uLl0LcfxNH2;

		public CallbackScope2_0()
		{
		}

		static CallbackScope2_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Dictionary<string, Image> dj0zMblGl9;

	private static readonly ImageRetryBackoff k74zS9xa94;

	internal static bool iaAz6eqf2V(string P_0, out Image? image)
	{
		CallbackScope2_0 CS_0024_003C_003E8__locals5 = new CallbackScope2_0();
		CS_0024_003C_003E8__locals5.uLl0LcfxNH2 = P_0;
		image = null;
		string text = MarkIcons.ResourceNameOfPath(CS_0024_003C_003E8__locals5.uLl0LcfxNH2);
		if (text == null)
		{
			return false;
		}
		bool result;
		lock (dj0zMblGl9)
		{
			if (dj0zMblGl9.TryGetValue(text, out image))
			{
				result = true;
			}
			else
			{
				long tickCount = Environment.TickCount64;
				if (k74zS9xa94.kHvgzTbSOk8(text, tickCount))
				{
					image = uf6zoWbwT0(() => MarkIcons.OpenBundled(CS_0024_003C_003E8__locals5.uLl0LcfxNH2)) ?? uf6zoWbwT0(() => BattleMarkImageResources.cpEgzkhQpZm(CS_0024_003C_003E8__locals5.uLl0LcfxNH2)) ?? uf6zoWbwT0(() => File.OpenRead(Path.Combine(AppContext.BaseDirectory, CS_0024_003C_003E8__locals5.uLl0LcfxNH2.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar))));
					if (image != null)
					{
						dj0zMblGl9[text] = image;
						k74zS9xa94.A2lgz1X2iDc(text);
					}
					else
					{
						k74zS9xa94.LIUgzAsfSTe(text, Environment.TickCount64);
					}
					result = true;
				}
				else
				{
					result = true;
				}
			}
		}
		return result;
	}

	private static Image? uf6zoWbwT0(Func<Stream?> open)
	{
		try
		{
			using Stream stream = open();
			if (stream != null)
			{
				using Image original = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
				return new Bitmap(original);
			}
			return null;
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			bool flag = default(bool);
			if (!(ex is IOException) && !(ex is UnauthorizedAccessException))
			{
				if (!(ex is ArgumentException) && !(ex is ExternalException) && !(ex is NotSupportedException) && !(ex is OutOfMemoryException) && !(ex is FormatException) && !(ex is MissingManifestResourceException) && !(ex is InvalidOperationException) && !(ex is SecurityException))
				{
					flag = false;
					goto IL_00d6;
				}
			}
			flag = true;
			goto IL_00d6;
			IL_00d6:
			return flag;
		}).Invoke())
		{
			return null;
		}
	}

	static NamedImageCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		dj0zMblGl9 = new Dictionary<string, Image>(StringComparer.Ordinal);
		k74zS9xa94 = new ImageRetryBackoff();
	}
}
