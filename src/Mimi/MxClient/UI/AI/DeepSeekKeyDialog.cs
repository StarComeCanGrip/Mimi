using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Windows.Forms;
using MxClient.Core.Combat;

namespace MxClient.UI.Recovered;

internal static class DeepSeekKeyDialog
{
	internal static bool Configure(IWin32Window owner)
	{
		string? savedKey;
		try { savedKey = DeepSeekApiKeyStore.Load(); }
		catch (Exception error) when (error is CryptographicException or System.IO.IOException or UnauthorizedAccessException)
		{
			MessageBox.Show(owner, "无法读取之前保存的 DeepSeek key，请重新填写。", "DeepSeek API", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			savedKey = null;
		}

		using var dialog = new Form
		{
			Text = "DeepSeek API 设置",
			FormBorderStyle = FormBorderStyle.FixedDialog,
			StartPosition = FormStartPosition.CenterParent,
			MinimizeBox = false,
			MaximizeBox = false,
			ShowInTaskbar = false,
			ClientSize = new Size(470, 154),
			Font = SystemFonts.MessageBoxFont
		};
		var description = new Label
		{
			Text = "API 地址固定为 https://api.deepseek.com。请输入个人 API key。",
			AutoSize = false,
			Left = 16,
			Top = 16,
			Width = 438,
			Height = 28
		};
		var keyLabel = new Label { Text = "API key", Left = 16, Top = 55, Width = 64, Height = 26, TextAlign = ContentAlignment.MiddleLeft };
		var keyInput = new TextBox
		{
			Left = 84,
			Top = 55,
			Width = 370,
			Height = 26,
			UseSystemPasswordChar = true,
			Text = savedKey ?? "",
			ShortcutsEnabled = true,
			AccessibleName = "DeepSeek API key"
		};
		var security = new Label
		{
			Text = "仅保存在本机，并由当前 Windows 用户加密。",
			Left = 16,
			Top = 88,
			Width = 310,
			Height = 22,
			ForeColor = SystemColors.GrayText
		};
		var save = new Button { Text = "保存并继续", Left = 344, Top = 112, Width = 110, Height = 28, DialogResult = DialogResult.None };
		var cancel = new Button { Text = "取消", Left = 254, Top = 112, Width = 80, Height = 28, DialogResult = DialogResult.Cancel };
		save.Click += (_, _) =>
		{
			if (string.IsNullOrWhiteSpace(keyInput.Text))
			{
				MessageBox.Show(dialog, "请填写 DeepSeek API key。", "DeepSeek API", MessageBoxButtons.OK, MessageBoxIcon.Information);
				keyInput.Focus();
				return;
			}
			try
			{
				DeepSeekApiKeyStore.Save(keyInput.Text);
				dialog.DialogResult = DialogResult.OK;
				dialog.Close();
			}
			catch (Exception error) when (error is CryptographicException or System.IO.IOException or UnauthorizedAccessException or ArgumentException)
			{
				MessageBox.Show(dialog, "无法加密保存 API key，请检查本机权限后重试。", "DeepSeek API", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		};
		dialog.Controls.AddRange([description, keyLabel, keyInput, security, save, cancel]);
		dialog.AcceptButton = save;
		dialog.CancelButton = cancel;
		return dialog.ShowDialog(owner) == DialogResult.OK;
	}
}
