using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Diagnostics;
using MxClient.UI.Recovered;

namespace MxClient.Startup;

internal static class StartupUserNotice
{
	[SpecialName]
	private static string Gi3TFmUW6k()
	{
		return Path.Combine(AppConfig.OwnDir, "launcher-user-notice.dismissed");
	}

	[SpecialName]
	internal static bool S6QTn7Zbow()
	{
		return File.Exists(Gi3TFmUW6k());
	}

	internal static bool YFZTeGxMvL(bool P_0)
	{
		Exception ex = null;
		try
		{
			if (!P_0)
			{
				if (File.Exists(Gi3TFmUW6k()))
				{
					File.Delete(Gi3TFmUW6k());
				}
			}
			else
			{
				Directory.CreateDirectory(AppConfig.OwnDir);
				using (new FileStream(Gi3TFmUW6k(), FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete))
				{
				}
			}
			return true;
		}
		catch (Exception ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj = ex2;
			return ((Func<bool>)delegate
			{
				Exception ex3 = obj;
				int value = default(int);
				Unsafe.SkipInit<int>(out value);
				if (ex3 != null)
				{
					ex = ex3;
					bool flag = ((ex is IOException || ex is UnauthorizedAccessException) ? true : false);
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
			ExceptionDiagnostics.mnOgxveYiC5(ex, "launcher_user_notice_save", P_2: false);
			return false;
		}
	}

	internal static bool vPDTiy5yBX(IWin32Window P_0)
	{
		if (S6QTn7Zbow())
		{
			return true;
		}
		TaskDialogVerificationCheckBox taskDialogVerificationCheckBox = new TaskDialogVerificationCheckBox("下次启动不再显示");
		TaskDialogButton taskDialogButton = new TaskDialogButton("继续启动");
		TaskDialogPage page = new TaskDialogPage
		{
			Caption = "奶龙微端 · 用户须知",
			Heading = "只显示你想看的对战信息",
			Text = "隐藏标记图标\r\n打开「对战助手 → 战斗显示」，在「通用图标」「奶龙计数」或「血脉标记」里，取消勾选不想看的标记。\r\n\r\n精简战斗播报\r\n在同一页点「战斗播报」，可分别关闭「我方摘要」「对方摘要」，也可取消勾选「隐式结算」「异常提醒」等提示。\r\n\r\n调整标记和摘要\r\n打开「对战助手 → 快捷 → 标记排序」，把常看的标记移到前面，或在「摘要设置」里只勾选想看的类别，最后点「应用」。",
			Verification = taskDialogVerificationCheckBox,
			Buttons = 
			{
				taskDialogButton,
				TaskDialogButton.Cancel
			},
			DefaultButton = taskDialogButton,
			AllowCancel = true
		};
		if (!(TaskDialog.ShowDialog(P_0, page) != taskDialogButton))
		{
			if (taskDialogVerificationCheckBox.Checked && !YFZTeGxMvL(P_0: true))
			{
				ThemedMessageBox.KxVDa71I1h(P_0, "未能保存「下次启动不再显示」。本次可以继续启动。", "用户须知");
			}
			return true;
		}
		return false;
	}

	static StartupUserNotice()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
