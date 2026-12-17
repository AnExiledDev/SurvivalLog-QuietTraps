namespace QuietTraps.Core;

/// <summary>
/// The squeak the trap panel plays when it opens on a trap holding a rat or mouse (Survival Log 1.2 and newer).
/// TrapManager.ResolvePanelPreySoundPath picks the sound, and each of the four places that open the panel plays it
/// only when that path is not empty. Rats around the house play the same sound, so it is muted by skipping the
/// panel's pick, never by its path.
/// </summary>
public static class PanelSqueak
{
    /// <summary>The sound the panel plays, from TrapManager.GetPreyCrySoundPath. Also every rat squeak in the house.</summary>
    public const string RatSqueak = "event:/UI/Event_Rat_Caught";

    /// <summary>
    /// Runs before the game picks the panel sound. True lets the game pick it as usual. False skips the game's pick
    /// and leaves <paramref name="path"/> null, so the panel opens without a sound.
    /// </summary>
    public static bool LetGamePick(bool isMuted, ref string? path)
    {
        if (!isMuted) return true;

        path = null;

        return false;
    }
}
