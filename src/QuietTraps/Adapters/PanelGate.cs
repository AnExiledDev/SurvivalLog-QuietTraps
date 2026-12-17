using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate.Battle.Logic;
using QuietTraps.Core;

namespace QuietTraps.Adapters;

/// <summary>
/// Harmony prefix on TrapManager.ResolvePanelPreySoundPath, which picks the squeak the trap panel plays when it opens
/// on a trap holding a rat or mouse. PlayPanelPreySound, OnNormalClickTrap, OnRequestTrapDetail and OnPickupTrapPrey
/// all call it and play nothing when it comes back empty, so this one hook covers every way the panel opens. The
/// method does nothing but pick the path. First branch at byte 20 on 1.2.24330, so it passes the Dobby rule.
/// </summary>
internal static class PanelGate
{
    // Set and read on the main thread only.
    private static bool _isMuted;
    private static PatchKit? _patches;

    public static void Apply(PatchKit patches)
    {
        _patches = patches;

        patches.Patch(typeof(PanelGate), typeof(TrapManager), "ResolvePanelPreySoundPath", prefix: nameof(SkipIfMuted),
            done: "hooked TrapManager.ResolvePanelPreySoundPath", consequence: "the squeak when you open the trap panel still plays");
    }

    public static void Mute(bool isMuted) => _isMuted = isMuted;

    private static bool SkipIfMuted(ref string? __result)
    {
        try
        {
            return PanelSqueak.LetGamePick(_isMuted, ref __result);
        }
        catch (Exception ex)
        {
            _patches?.Fail("checking the trap panel sound", ex);

            return true;
        }
    }
}
