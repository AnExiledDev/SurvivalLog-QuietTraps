using QuietTraps.Core;
using Xunit;

namespace QuietTraps.Tests;

public class PanelSqueakTests
{
    [Fact]
    public void With_the_setting_on_the_panel_gets_no_sound_and_the_game_does_not_pick_one()
    {
        string? path = PanelSqueak.RatSqueak;

        var isGamePicking = PanelSqueak.LetGamePick(isMuted: true, ref path);

        Assert.False(isGamePicking);
        Assert.Null(path);
    }

    [Fact]
    public void With_the_setting_off_the_game_picks_the_sound_as_usual()
    {
        string? path = PanelSqueak.RatSqueak;

        var isGamePicking = PanelSqueak.LetGamePick(isMuted: false, ref path);

        Assert.True(isGamePicking);
        Assert.Equal(PanelSqueak.RatSqueak, path);
    }

    [Fact]
    public void Muting_every_catch_sound_leaves_the_rats_around_the_house_squeaking()
    {
        // The panel squeak is the same sound as every rat in the house, so muting it by path would silence those too.
        var muted = CatchSounds.PathsToMute(new MuteChoice(true, true, true));

        Assert.False(CatchSounds.ShouldMute(PanelSqueak.RatSqueak, muted));
    }

    [Fact]
    public void The_squeak_is_the_one_the_game_plays()
    {
        // Copied from TrapManager.GetPreyCrySoundPath; the path test above means nothing if this is wrong.
        Assert.Equal("event:/UI/Event_Rat_Caught", PanelSqueak.RatSqueak);
    }
}
