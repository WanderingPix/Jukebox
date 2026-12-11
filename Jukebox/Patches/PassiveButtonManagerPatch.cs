using HarmonyLib;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jukebox.Patches;

[HarmonyPatch]
public class PassiveButtonManagerPatch
{
    [HarmonyPatch(typeof(PassiveButtonManager), nameof(PassiveButtonManager.HandleMouseOver))]
    [HarmonyPatch(typeof(PassiveButtonManager), nameof(PassiveButtonManager.HandleMouseOut))]
    [HarmonyPatch(typeof(PassiveButtonManager), nameof(PassiveButtonManager.HandleFocus))]
    [HarmonyPatch(typeof(PassiveButtonManager), nameof(PassiveButtonManager.Update))]
    public static bool Prefix(PassiveButtonManager __instance)
    {
        if (EventSystem.current.IsPointerOverGameObject()) return false;
        return true;
    }
}