using HarmonyLib;

namespace Jukebox;

[HarmonyPatch]
public class MusicPatch
{
    [HarmonyPatch(typeof(SoundStarter), nameof(SoundStarter.Awake))]
    [HarmonyPrefix]
    public static bool SoundStarterPrefix(SoundStarter __instance)
    {
        return __instance.gameObject.name != "MainMenuBgMusic";
    }
    
    [HarmonyPatch(typeof(SoundManager), nameof(SoundManager.PlayNamedSound))]
    [HarmonyPrefix]
    public static bool SoundStarterPrefix(SoundManager __instance, ref string name)
    {
        return name != "DropShipAmb";
    }
}