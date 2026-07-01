using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;

namespace Sts2MapLegendCount;

/// <summary>
/// Appends a per-type node count to each legend item's title label.
///
/// The map legend (<c>MapLegend/LegendItems</c> under <see cref="NMapScreen"/>) holds one
/// <see cref="NMapLegendItem"/> per shown room type: Unknown / Merchant / Treasure /
/// RestSite / Enemy / Elite. Boss and the starting node are drawn by their own classes and
/// have no legend entry, so they are intentionally not counted. Each item has a child
/// <c>MegaLabel</c> showing the localized type name; we rewrite it as "<name> ×<count>".
///
/// Only the label text is changed — <see cref="MapPoint.PointType"/> and the rooms' actual
/// contents are left untouched, so this is a pure display change with no gameplay/state/sync
/// effect. Rebuilding the title from the game's own <see cref="LocString"/> each act keeps
/// the operation idempotent (the count never accumulates across acts).
/// </summary>
internal static class LegendCountService
{
    private static readonly bool _disabled =
        System.Environment.GetEnvironmentVariable("STS2_LEGEND_COUNT_DISABLED") == "1";

    // Legend item container node path inside NMapScreen (sts2.dll:149204).
    private const string LegendItemsPath = "MapLegend/LegendItems";

    // Joins the localized legend title and the appended count, e.g. "Enemy  ×6".
    private const string CountJoin = "  ×";

    /// <summary>Called from the <c>NMapScreen.SetMap</c> postfix once per act. Idempotent.</summary>
    public static void UpdateCounts(NMapScreen screen, ActMap map)
    {
        if (_disabled || screen == null || map == null) return;

        try
        {
            var counts = CountByType(map);

            var container = screen.GetNodeOrNull<Control>(LegendItemsPath);
            if (container == null) return;

            foreach (var item in container.GetChildren().OfType<NMapLegendItem>())
            {
                if (!TryMap(item.Name.ToString(), out var type, out var locKey)) continue;

                var label = item.GetNodeOrNull<MegaLabel>("MegaLabel");
                if (label == null) continue;

                counts.TryGetValue(type, out int n);
                string title = new LocString("map", locKey + ".title").GetFormattedText();
                label.SetTextAutoSize($"{title}{CountJoin}{n}");
            }
        }
        catch (Exception ex)
        {
            MainFile.Logger.Warn($"[{MainFile.ModId}] legend count update failed: {ex.Message}");
        }
    }

    private static Dictionary<MapPointType, int> CountByType(ActMap map)
    {
        var counts = new Dictionary<MapPointType, int>();
        foreach (var p in map.GetAllMapPoints())
        {
            if (p == null) continue;
            counts.TryGetValue(p.PointType, out int c);
            counts[p.PointType] = c + 1;
        }
        return counts;
    }

    /// <summary>
    /// Legend child node name -&gt; (its <see cref="MapPointType"/>, its localization key).
    /// Mirrors <c>NMapLegendItem.SetMapPointType</c> / <c>SetLocalizedFields</c>
    /// (sts2.dll:147849 / 147863) exactly so we stay in sync with the game.
    /// </summary>
    private static bool TryMap(string name, out MapPointType type, out string locKey)
    {
        switch (name)
        {
            case "UnknownLegendItem":  type = MapPointType.Unknown;  locKey = "LEGEND_UNKNOWN";  return true;
            case "MerchantLegendItem": type = MapPointType.Shop;     locKey = "LEGEND_MERCHANT"; return true;
            case "TreasureLegendItem": type = MapPointType.Treasure; locKey = "LEGEND_TREASURE"; return true;
            case "RestSiteLegendItem": type = MapPointType.RestSite; locKey = "LEGEND_REST";     return true;
            case "EnemyLegendItem":    type = MapPointType.Monster;  locKey = "LEGEND_ENEMY";    return true;
            case "EliteLegendItem":    type = MapPointType.Elite;    locKey = "LEGEND_ELITE";    return true;
            default:                   type = default;               locKey = "";                return false;
        }
    }
}
