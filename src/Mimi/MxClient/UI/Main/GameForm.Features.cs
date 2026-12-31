using System;
using MxClient.Startup;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core;
using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private static IEnumerable<ToggleRegionLayout> AvailableAssistantTabs() => BuildAssistantTabs(false);

    private string AssistantTabLabel(string name) => name switch
    {
        "AI助手" when _autoMatch != null => "AI·挂机中",
        "AI助手" when _adviceLink.Enabled => "AI·联动中",
        "AI助手" => "AI助手",
        _ => ClientAppearanceSettings.B0j6xLJZHg(name)
    };

    private static IEnumerable<ToggleRegionLayout> BuildAssistantTabs(bool concise)
    {
        var row = ClientControlLayoutDefaults.j3NyH470GU9;
        var tabs = ClientControlLayoutDefaults.jkLyHa4fPe6.Where(tab =>
            tab.TabName is not ("加入社群" or "查询助手" or "外观助手" or "折叠顶栏") &&
            (!concise || tab.TabName is not ("改模助手" or "娱乐助手" or "回放助手")) &&
            (ClientFeaturePolicy.ModelReplacementEnabled || tab.TabName != "改模助手"));
        var items = tabs.ToList();
        items.Insert(items.FindIndex(tab => tab.TabName == "宠物助手") + 1, new ToggleRegionLayout { TabName = "AI助手" });
        items.Add(new ToggleRegionLayout { TabName = "学习声明" });
        items.Add(new ToggleRegionLayout { TabName = "致谢" });
        int width = Math.Min(72, row.Width / items.Count);
        return items.Select((tab, index) => new ToggleRegionLayout
            {
                TabName = tab.TabName,
                foOygTYYTL0 = tab.foOygTYYTL0,
                qw3ygsFxW1V = new MxRect(index * width, row.Y, width, row.Height)
            });
    }

    private void RefreshAssistantTabs()
    {
        string previous = _selectedAssistantTabIndex >= 0 && _selectedAssistantTabIndex < _assistantTabs.Length
            ? _assistantTabs[_selectedAssistantTabIndex].TabName : "基础设置";
        _assistantTabs = BuildAssistantTabs(ApplicationStartup.GetConfig().ConciseState != 0).ToArray();
        _selectedAssistantTabIndex = Math.Max(0, Array.FindIndex(_assistantTabs, tab => tab.TabName == previous));
        PExmz2B2o6 = -1;
        rQSUAayTSL.CckDyTrlav();
    }
}
