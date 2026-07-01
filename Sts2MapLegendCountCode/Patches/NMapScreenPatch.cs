using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;

namespace Sts2MapLegendCount.Patches;

/// <summary>
/// SetMap(ActMap, uint, bool) rebuilds the whole map for the current act — it is called
/// once per act with the freshly generated <c>ActMap</c> (sts2.dll:149247) and is where
/// the grid nodes are instantiated from <c>map.GetAllMapPoints()</c>. A postfix here has
/// both the screen (for its legend items) and the map (for the counts), so it is the
/// single, self-refreshing place to (re)write the legend counts each act.
/// </summary>
[HarmonyPatch(typeof(NMapScreen), nameof(NMapScreen.SetMap))]
internal static class NMapScreen_SetMap_Patch
{
    private static void Postfix(NMapScreen __instance, ActMap map) =>
        LegendCountService.UpdateCounts(__instance, map);
}
