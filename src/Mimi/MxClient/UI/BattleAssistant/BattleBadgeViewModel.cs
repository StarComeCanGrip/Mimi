using System.Drawing;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Startup;

namespace MxClient.UI.Recovered;

internal sealed record BattleBadgeViewModel(string Text, Color Back, string? Icon = null, string Tip = "",
	string? Count = null, string? Key = null, Color? CountColor = null, bool HoverOnly = false, string? Summary = null)
{
	private static readonly Color TextBackground = Color.FromArgb(138, 75, 8);
	public bool ActualStatus { get; init; }
	public MarkOrigin Origin { get; init; }
	public int Priority => BattleMarkCatalog.GetDisplayPriority(Key, HoverOnly, ActualStatus, ApplicationStartup.GetConfig());
	public bool ShowIcon => !HoverOnly && BattleMarkGroupCatalog.IsMarkGroupVisible(Key, ApplicationStartup.GetConfig().MarkGroupVisibility)
		&& (Icon != null || !string.IsNullOrEmpty(Text) || !string.IsNullOrEmpty(Tip));

	public static BattleBadgeViewModel Mark(string key, string label, string? count = null, Color? countColor = null,
		string? tip = null, bool hoverOnly = false, string? summary = null)
	{
		string? icon = MarkIcons.PathOf(key);
		return new(label, icon == null ? TextBackground : Color.Transparent, icon, tip ?? (label.Length > 0 ? label : MarkIcons.NameOf(key)),
			BattleMarkTextNormalizer.XIpHINxBr0R(count), key, countColor, hoverOnly || TalentMarkDisplayPolicy.FWqHvqu26aL(key), summary);
	}

	public static BattleBadgeViewModel FromIcon(string? icon, string tip) => new("", icon == null ? TextBackground : Color.Transparent, icon, tip);
	public static BattleBadgeViewModel FromText(string text, Color background, string? tip = null) => new(text, background, Tip: tip ?? text);

	public override string ToString() =>
		$"BadgeVm {{ Text = {Text}, Back = {Back}, Icon = {Icon}, Tip = {Tip}, Count = {Count}, Key = {Key}, CountColor = {CountColor}, HoverOnly = {HoverOnly}, Summary = {Summary}, ActualStatus = {ActualStatus}, Origin = {Origin}, Priority = {Priority}, ShowIcon = {ShowIcon} }}";
}
