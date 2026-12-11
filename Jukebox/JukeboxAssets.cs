using System;
using System.Reflection;
using Cpp2IL.Core.Extensions;
using UnityEngine;

namespace Jukebox;

public static class JukeboxAssets
{
    private static AssetBundle _bundle;
    public static GameObject DynamicIslandPrefab;

    public static void Initialize()
    {
        string plat = "win";
        if (OperatingSystem.IsAndroid()) plat = "android";
        if (OperatingSystem.IsIOS()) plat = "ios";
        var fs = Assembly.GetAssembly(typeof(JukeboxPlugin))?.GetManifestResourceStream($"Jukebox.Resources.jukebox-{plat}.bundle");
        _bundle = AssetBundle.LoadFromMemory(fs.ReadBytes());
        DynamicIslandPrefab = _bundle.LoadAsset("DynamicIslandCanvas").TryCast<GameObject>();
        DynamicIslandPrefab?.hideFlags = HideFlags.DontUnloadUnusedAsset;
    }
}