using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using Jukebox.Modules.Components;
using Jukebox.Utilities;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jukebox;

public static class AudioTrackManager
{
    private const string DefaultResourcePrefix = "Jukebox.Resources.Defaults.";
    private static readonly string[] SupportedExtensions = [".mp3", ".wav", ".ogg"];

    public static readonly List<Playlist> Playlists = new();
    private static DynamicAudioSource _audioPlayer;

    private static string JukeboxPath => Path.Combine(
        OperatingSystem.IsAndroid()
            ? Environment.GetEnvironmentVariable("STAR_DATA_PATH") ?? Paths.GameRootPath
            : Paths.GameRootPath,
        "Jukebox");

    public static string DefaultPath => Path.Combine(JukeboxPath, "Among Us OST");

    public static Playlist CurrentPlaylist =>
        Playlists.FirstOrDefault(p => p.Name == JukeboxConfig.LastPlaylistName.Value);

    public static AudioTrack CurrentTrack
    {
        get
        {
            var playlist = CurrentPlaylist;
            var index = JukeboxConfig.LastTrackIndex.Value;
            if (playlist == null || index < 0 || index >= playlist.Tracks.Count)
                return null;
            return playlist.Tracks[index];
        }
    }

    public static DynamicAudioSource GetAudioPlayer()
    {
        if (_audioPlayer != null)
            return _audioPlayer;

        var gameObject = new GameObject("Jukebox AudioPlayer");
        Object.DontDestroyOnLoad(gameObject);
        _audioPlayer = gameObject.AddComponent<DynamicAudioSource>();
        return _audioPlayer;
    }

    internal static void ReleaseFromPlayer(AudioClip clip)
    {
        if (_audioPlayer == null || clip == null)
            return;

        var source = _audioPlayer.audioSource;
        if (source.clip != clip)
            return;

        source.Stop();
        source.clip = null;
    }

    public static void Initialize()
    {
        Directory.CreateDirectory(JukeboxPath);
        Reload();
    }

    public static void Reload()
    {
        foreach (var playlist in Playlists)
            foreach (var track in playlist.Tracks)
                track.Unload();
        Playlists.Clear();

        ExtractDefaults();

        var directories = Directory.GetDirectories(JukeboxPath)
            .OrderBy(d => d, StringComparer.OrdinalIgnoreCase);

        foreach (var directory in directories)
        {
            var playlist = new Playlist
            {
                FilePath = directory,
                Name = new DirectoryInfo(directory).Name,
                Tracks = []
            };

            var files = Directory.GetFiles(directory)
                .Where(f => SupportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

            foreach (var file in files)
            {
                var track = new AudioTrack
                {
                    Name = Path.GetFileNameWithoutExtension(file),
                    FilePath = file,
                };

                if (track.LoadClip())
                    playlist.Tracks.Add(track);
            }

            Playlists.Add(playlist);
        }
    }

    private static void ExtractDefaults()
    {
        Directory.CreateDirectory(DefaultPath);

        var assembly = typeof(JukeboxPlugin).Assembly;

        foreach (var resourceName in assembly.GetManifestResourceNames())
        {
            if (!resourceName.StartsWith(DefaultResourcePrefix, StringComparison.Ordinal))
                continue;

            // "Jukebox.Resources.Defaults.Song.wav" -> "Song.wav"
            var fileName = resourceName.Substring(DefaultResourcePrefix.Length);
            var filePath = Path.Combine(DefaultPath, fileName);

            if (File.Exists(filePath))
                continue;

            try
            {
                using var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream == null)
                    continue;

                using var file = File.Create(filePath);
                stream.CopyTo(file);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Jukebox] Failed to extract default track '{fileName}': {e}");
            }
        }
    }
}

public class Playlist
{
    public string Name;
    public string FilePath;
    public List<AudioTrack> Tracks;
}

public class AudioTrack
{
    public string Name;
    public string FilePath;
    public AudioClip Clip;

    public bool LoadClip()
    {
        try
        {
            Clip = Path.GetExtension(FilePath).ToLowerInvariant() switch
            {
                ".wav" => WavUtility.Load(FilePath),
                ".ogg" => OggUtility.Load(FilePath),
                ".mp3" => Mp3Utility.Load(FilePath),
                _ => null
            };
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[Jukebox] Failed to load '{FilePath}': {e}");
            Clip = null;
        }

        if (Clip == null)
            return false;

        Clip.name = Name;
        Clip.hideFlags = HideFlags.DontUnloadUnusedAsset;
        return true;
    }

    public void Unload()
    {
        if (Clip == null)
            return;

        AudioTrackManager.ReleaseFromPlayer(Clip);
        Object.Destroy(Clip);
        Clip = null;
    }
}