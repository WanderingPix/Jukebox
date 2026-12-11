using System;
using System.Linq;
using BepInEx.Configuration;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using Jukebox.Utilities;
using TMPro;
using UnityEngine;

namespace Jukebox.Modules.Components
{
    public class TrackBehavior : MonoBehaviour
    {
        public TrackBehavior(IntPtr ptr) : base(ptr) { }

        public Il2CppReferenceField<TextMeshProUGUI> text;
        public Il2CppReferenceField<SpinningObject> spinningObject;
        private AudioTrack _track;
        private Playlist _playlist;
        public void OnClick()
        {
            JukeboxConfig.LastPlaylistName.Value = _playlist.Name;
            JukeboxConfig.LastTrackIndex.Value = _playlist.Tracks.IndexOf(_track);
            var dynamicAudioSource = AudioTrackManager.GetAudioPlayer();
            dynamicAudioSource.audioSource.Stop();
            dynamicAudioSource.audioSource.clip = _track.Clip;
            dynamicAudioSource.audioSource.Play();
        }

        public void Initialize(AudioTrack track, Playlist playlist)
        {
            text.Value.text = track.Name.GetShortenedString(40);
            if (track.Name.Length > 40) text.Value.text = track.Name.Substring(0, 38) + "...";
            _track = track;
            _playlist = playlist;
        }
    }
}