using HarmonyLib;
using UnityEngine;

namespace Jukebox.Patches;

[HarmonyPatch]
public class HudManagerPatches
{
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    public static void Postfix(HudManager __instance)
    {
        var island = Object.Instantiate(JukeboxAssets.DynamicIslandPrefab);
        var rectTransform = island.transform.GetChild(0).GetComponent<RectTransform>();
        rectTransform.pivot = new Vector2(0.5f, 1f);
        rectTransform.transform.position = new Vector3(Screen.width / 2f, Screen.height - 25f, 0f);
    }
    
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.OnGameStart))]
    public static void OnGameStart(HudManager __instance)
    {
        if (JukeboxConfig.PlayMusicDuringGameRounds.Value) return;
        AudioTrackManager.GetAudioPlayer().Pause();
    }
    
    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
    public static void OnMeetingStart(MeetingHud __instance)
    {
        if (JukeboxConfig.PlayMusicDuringMeetings.Value) return;
        AudioTrackManager.GetAudioPlayer().Pause();
    }
    
    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Close))]
    public static void OnMeetingEnd(MeetingHud __instance)
    {

        var dynamicAudioSource = AudioTrackManager.GetAudioPlayer();
        if (JukeboxConfig.PlayMusicDuringGameRounds.Value)
        {
            dynamicAudioSource.Resume();
            return;
        }
        dynamicAudioSource.Pause();
    }
}