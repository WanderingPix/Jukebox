using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using Jukebox.Utilities;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jukebox.Patches;

[HarmonyPatch]
public class MainMenuPatch
{
    [HarmonyPatch(typeof(SplashManager), nameof(SplashManager.Start))]
    public static void Postfix()
    {
        AudioTrackManager.Initialize();
    }
    
    [HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
    public static void Postfix(MainMenuManager __instance)
    {
        var island = Object.Instantiate(JukeboxAssets.DynamicIslandPrefab);
        var rectTransform = island.transform.GetChild(0).GetComponent<RectTransform>();
        rectTransform.pivot = new Vector2(1f, 0f);
        var screenSize = new Vector2Int(Screen.width, Screen.height);
        float scale = Mathf.Min(screenSize.x / ReferenceResolution.x,
            screenSize.y / ReferenceResolution.y);
        rectTransform.position = new Vector3(Screen.width - (rectTransform.sizeDelta.x / 2 * scale), (Camera.main.WorldToScreenPoint(__instance.ejectMenu.ejectButton.transform.position, Camera.MonoOrStereoscopicEye.Right).y + 275) * scale, 0f);
        island.transform.FindChild("Content/Maximized/Tab Buttons/Home/Image").localEulerAngles = new Vector3(0f, 0f, -135f);
    }
    
    private static readonly Vector2 ReferenceResolution = new Vector2(1920, 1080);
}
