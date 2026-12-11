using System;
using BepInEx.Configuration;
using UnityEngine;

namespace Jukebox.Modules.Components;

public class DynamicAudioSource(IntPtr ptr) : MonoBehaviour(ptr)
{
    private const float RestartThreshold = 3f;

    public AudioSource audioSource;
    private AudioMuffler _lowPassFilter;

    private bool _wasPlaying;
    private bool _paused;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        _lowPassFilter = gameObject.AddComponent<AudioMuffler>();
        _lowPassFilter.cutoff = 22000;
        audioSource.clip = AudioTrackManager.CurrentTrack.Clip;
        audioSource.Play();
    }
    private const int normalCutoff = 22000;
    private const int deadCutoff = 600;

    private void Update()
    {
        bool isDecreasedVolume = false;
        if (HudManager.InstanceExists && HudManager.Instance.KillOverlay.IsOpen) isDecreasedVolume = true;
        audioSource.volume = isDecreasedVolume ? Mathf.Lerp(audioSource.volume, 0.25f, Time.deltaTime * 5) : Mathf.Lerp(audioSource.volume, AmongUs.Data.DataManager.Settings.Audio.musicVolume, Time.deltaTime * 5);
        audioSource.pitch = Mathf.Lerp(audioSource.pitch, 1, Time.deltaTime * 25);
        if (JukeboxConfig.MuffleAfterDeath.Value && !isDecreasedVolume && PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.Data)
        {
            _lowPassFilter.cutoff = PlayerControl.LocalPlayer.Data.IsDead ? Mathf.Lerp(_lowPassFilter.cutoff, deadCutoff, Time.deltaTime * 10) : Mathf.Lerp(_lowPassFilter.cutoff, normalCutoff, Time.deltaTime * 100);
        }
        if (_wasPlaying && !audioSource.isPlaying && !_paused)
            OnTrackEnded();

        _wasPlaying = audioSource.isPlaying;
    }

    public void Pause()
    {
        _paused = true;
        audioSource.Pause();
    }

    public void Resume()
    {
        _paused = false;
        audioSource.UnPause();
    }

    private void OnTrackEnded()
    {
        var playlist = AudioTrackManager.CurrentPlaylist;
        if (playlist == null || playlist.Tracks.Count == 0)
            return;

        if (JukeboxConfig.RandomizeQueue.Value && playlist.Tracks.Count > 1)
        {
            int current = JukeboxConfig.LastTrackIndex.Value;
            var next = UnityEngine.Random.Range(0, playlist.Tracks.Count);
            while (next == current);

            PlayTrack(next);
        }
        else
        {
            NextTrack();
        }
    }

    public void NextTrack() => PlayTrack(JukeboxConfig.LastTrackIndex.Value + 1);

    public void PreviousTrack()
    {
        if (audioSource.clip != null && audioSource.time > RestartThreshold)
        {
            audioSource.time = 0f;
            return;
        }

        PlayTrack(JukeboxConfig.LastTrackIndex.Value - 1);
    }

    public void PlayTrack(int index)
    {
        var playlist = AudioTrackManager.CurrentPlaylist;
        if (playlist == null || playlist.Tracks.Count == 0)
            return;

        int count = playlist.Tracks.Count;
        index = (index % count + count) % count;

        JukeboxConfig.LastTrackIndex.Value = index;

        var clip = playlist.Tracks[index].Clip;
        if (clip == null)
            return;

        audioSource.clip = clip;
        audioSource.Play();

        _paused = false;
        _wasPlaying = true;
    }
}