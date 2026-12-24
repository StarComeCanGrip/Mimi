using System;

namespace MxClient.Core;

internal static class CommunityLinks
{
    public const string DefaultGroupNumber = "1084767128";
    public const string DefaultGroupUrl = "mqqapi://card/show_pslcard?src_type=internal&version=1&uin=" + DefaultGroupNumber + "&card_type=group&source=qrcode";

    internal static void MigrateLegacyDefaults(AppConfig config)
    {
        if (config.QqGroup == "1125266802")
        {
            config.QqGroup = DefaultGroupNumber;
            config.QqGroupKey = "";
        }
        if (config.QqGroupUrl?.Trim() is "https://qm.qq.com/q/UvdB0sNTyK" or "https://qm.qq.com/q/IicIrycziU")
            config.QqGroupUrl = "";
    }

    internal static string ResolveInvitation(AppConfig config)
    {
        string url = config.QqGroupUrl?.Trim() ?? "";
        if (url.Length > 0)
            return url;

        string key = config.QqGroupKey?.Trim() ?? "";
        if (key.Length > 0)
            return "https://qm.qq.com/cgi-bin/qm/qr?k=" + Uri.EscapeDataString(key);

        string group = config.QqGroup?.Trim() ?? "";
        if (group.Length == 0)
            return DefaultGroupUrl;

        return "mqqapi://card/show_pslcard?src_type=internal&version=1&uin=" + Uri.EscapeDataString(group) + "&card_type=group&source=qrcode";
    }
}
