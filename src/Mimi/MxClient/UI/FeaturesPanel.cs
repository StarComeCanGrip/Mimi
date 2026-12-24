using System.Drawing;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;

using MxClient.Startup;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed class FeaturesPanel : ClientSurfaceForm
{
	private readonly TextBox Q5jYfngwSi;

	public FeaturesPanel(GameForm game)
	{
		Q5jYfngwSi = new TextBox
		{
			Multiline = true,
			Dock = DockStyle.Fill,
			ScrollBars = ScrollBars.Vertical,
			Font = ClientFontManager.Xi3yi1K7ByU("Consolas", 9f)
		};
		Text = "运行状态";
		base.ClientSize = new Size(560, 420);
		base.Controls.Add(Q5jYfngwSi);
		_ = game.Tag;
		Q5jYfngwSi.AppendText("奶龙微端 运行状态\r\n");
		Q5jYfngwSi.AppendText("配置目录: " + AppConfig.OwnDir + "\r\n");
		Q5jYfngwSi.AppendText("速度因子: " + ApplicationStartup.GetConfig().SpeedFactor + "\r\n");
		Q5jYfngwSi.AppendText("场景码  : " + ApplicationStartup.GetConfig().BackgroundSceneCode + "\r\n");
		Q5jYfngwSi.AppendText("主 SWF  : https://res.17roco.qq.com/main.swf\r\n");
		Q5jYfngwSi.AppendText("ADF 帧头: [u16 len][u16 op][payload]\r\n");
	}

	static FeaturesPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
