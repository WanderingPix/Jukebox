using BepInEx.Configuration;

namespace Jukebox;

public class JukeboxConfig
{
    public static ConfigEntry<bool> PlayMusicDuringMeetings;
    public static ConfigFile Config;
    public static ConfigEntry<bool> RandomizeQueue;
    public static ConfigEntry<bool> MuffleAfterDeath;
    public static ConfigEntry<bool> PlayMusicDuringGameRounds;
    public static ConfigEntry<int> LastTrackIndex;
    public static ConfigEntry<string> LastPlaylistName;

    public static void Initialize(ConfigFile config)
    {
        LastPlaylistName = config.Bind("Data", "Last Playlist Name", "Among Us OST");
        PlayMusicDuringGameRounds = config.Bind("Gameplay Settings", "Music play-back During Game Rounds", false);
        PlayMusicDuringMeetings = config.Bind("Gameplay Settings", "Music play-back During Meetings", true);
        MuffleAfterDeath = config.Bind("Gameplay Settings", "Muffle Music After Death", true);
        RandomizeQueue = config.Bind("Playlist Settings", "Randomize Queue", false);
        LastTrackIndex = config.Bind("Data", "Last Track Index", 0);

        Config = config;
    }
}