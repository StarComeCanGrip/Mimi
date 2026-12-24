using System.Windows.Forms;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private void ShowCommunityAndQueryNotice()
    {
        MessageBox.Show(this, "高素质软件无需查询交流", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
