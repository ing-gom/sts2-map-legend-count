using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace Sts2MapLegendCount;

/// <summary>
/// Entry point. Installs a single Harmony patch on <c>NMapScreen.SetMap</c> that appends
/// a per-type node count to each item in the map legend (e.g. "Enemy ×6"). Purely a
/// client-side display overlay: no map data, room contents, RNG, or multiplayer sync is
/// touched. Disable at runtime via env var <c>STS2_LEGEND_COUNT_DISABLED=1</c>.
/// </summary>
[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "Sts2MapLegendCount";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; }
        = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        try
        {
            var harmony = new Harmony(ModId);
            harmony.PatchAll(typeof(MainFile).Assembly);
            Logger.Info($"[{ModId}] Harmony patches applied.");
            Logger.Info($"[{ModId}] initialized (v0.1.0).");
        }
        catch (Exception ex)
        {
            Logger.Warn($"[{ModId}] init failed: {ex.Message}");
        }
    }
}
