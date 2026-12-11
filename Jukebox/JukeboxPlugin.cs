using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Jukebox.Modules.Components;

namespace Jukebox;

[BepInAutoPlugin]
[BepInProcess("Among Us.exe")]
public partial class JukeboxPlugin : BasePlugin
{
    public Harmony Harmony { get; } = new(Id);

    public override void Load()
    {
        ClassInjector.RegisterTypeInIl2Cpp<AudioMuffler>();
        ClassInjector.RegisterTypeInIl2Cpp<CircularLineVisualizer>();
        ClassInjector.RegisterTypeInIl2Cpp<DynamicIsland>();
        ClassInjector.RegisterTypeInIl2Cpp<LineVisualizer>();
        ClassInjector.RegisterTypeInIl2Cpp<SpinningObject>();
        ClassInjector.RegisterTypeInIl2Cpp<DynamicAudioSource>();
        ClassInjector.RegisterTypeInIl2Cpp<MusicControls>();
        ClassInjector.RegisterTypeInIl2Cpp<PlayerColoredImage>();
        ClassInjector.RegisterTypeInIl2Cpp<SearchBar>();
        ClassInjector.RegisterTypeInIl2Cpp<PlaylistBehavior>();
        ClassInjector.RegisterTypeInIl2Cpp<TrackBehavior>();
        ClassInjector.RegisterTypeInIl2Cpp<MusicLibraryAdvancedView>();
        ClassInjector.RegisterTypeInIl2Cpp<MusicLibrary>();
        ClassInjector.RegisterTypeInIl2Cpp<BoolConfigOption>();
        JukeboxAssets.Initialize();
        JukeboxConfig.Initialize(Config);
        Harmony.PatchAll();
    }
}