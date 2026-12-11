using System;
using AmongUs.Data;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;
using UnityEngine.UI;

namespace Jukebox.Modules.Components;

public class MusicControls(IntPtr ptr) : MonoBehaviour(ptr)
{
    public Il2CppReferenceField<Slider> volumeSlider;
    public Il2CppReferenceField<Slider> timelineSlider;
    public Il2CppReferenceField<GameObject> playIcon;
    public Il2CppReferenceField<GameObject> pauseIcon;
    public Il2CppReferenceField<Image> randomizeGraphic;
    private DynamicAudioSource _audioSource;
    private void OnEnable()
    {
        _audioSource = AudioTrackManager.GetAudioPlayer();
        volumeSlider.Value.Set(DataManager.Settings.audio.musicVolume);
        randomizeGraphic.Value.gameObject.SetActive(false);
    }

    public void Pause()
    {
        if (_audioSource.audioSource.isPlaying) _audioSource.Pause();
        else _audioSource.Resume();
        playIcon.Value.SetActive(!_audioSource.audioSource.isPlaying);
        pauseIcon.Value.SetActive(_audioSource.audioSource.isPlaying);
        StartCoroutine(Effects.ScaleIn(playIcon.Value.transform, 1.3f, 1, 0.3f));
        StartCoroutine(Effects.ScaleIn(pauseIcon.Value.transform, 1.3f, 1, 0.3f));
    }

    public void NextTrack()
    {
        _audioSource.NextTrack();
    }

    public void PreviousTrack()
    {
        _audioSource.PreviousTrack();
    }

    public void ChangeTimeline(float time)
    {
        _audioSource.audioSource.time = Mathf.Clamp(_audioSource.audioSource.clip.length * time, 0.1f, _audioSource.audioSource.clip.length - 0.2f);
    }

    private void Update()
    {
        _audioSource.audioSource.mute = timelineSlider.Value.isPointerDown;
        float perc = _audioSource.audioSource.time / _audioSource.audioSource.clip.length;
        if (!_audioSource.audioSource.mute) timelineSlider.Value.Set(perc, false);
    }

    public void ChangeVolume(float volume)
    {
        DataManager.Settings.audio.musicVolume = volume;
    }
}