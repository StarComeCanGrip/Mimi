using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server;

public static class MimiIdentity
{
	private static string? oV0y2oHu1um;

	[CompilerGenerated]
	private static Action<string>? J25y2MYtppl;

	[CompilerGenerated]
	private static string? qyKy2S2S6N8;

	public static string? Qq => oV0y2oHu1um;

	public static string? GameUin
	{
		[CompilerGenerated]
		get
		{
			return qyKy2S2S6N8;
		}
		[CompilerGenerated]
		private set
		{
			qyKy2S2S6N8 = value;
		}
	}

	public static event Action<string>? QqChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = J25y2MYtppl;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref J25y2MYtppl, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = J25y2MYtppl;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref J25y2MYtppl, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static void SetQq(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return;
		}
		string text = new string(raw.Where(char.IsDigit).ToArray());
		int length = text.Length;
		if (length < 5 || length > 12 || string.Equals(oV0y2oHu1um, text, StringComparison.Ordinal))
		{
			return;
		}
		oV0y2oHu1um = text;
		try
		{
			J25y2MYtppl?.Invoke(text);
		}
		catch
		{
		}
	}

	public static void SetQq(uint uin)
	{
		SetQq(uin.ToString(CultureInfo.InvariantCulture));
	}

	public static void SetGameUin(uint uin)
	{
		if (uin >= 10000)
		{
			GameUin = uin.ToString(CultureInfo.InvariantCulture);
		}
	}

	static MimiIdentity()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
