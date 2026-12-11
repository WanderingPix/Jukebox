using System;
using System.Linq;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using Jukebox.Utilities;
using TMPro;
using UnityEngine;

namespace Jukebox.Modules.Components
{
    public class PlaylistBehavior : MonoBehaviour
    {
        public PlaylistBehavior(IntPtr ptr) : base(ptr) { }

        public Il2CppReferenceField<TextMeshProUGUI> text;
        public Il2CppReferenceField<SpinningObject> spinningObject;
        private MusicLibrary _library;
        private Playlist _playlist;
        public void OnClick()
        {
            _library.advancedView.Value.gameObject.SetActive(true);
            _library.advancedView.Value.Initialize(_playlist);
            _library.playlistsPage.Value.gameObject.SetActive(false);
        }

        public void Initialize(Playlist playlist, MusicLibrary lib)
        {
            text.Value.text = playlist.Name.GetShortenedString(40);
            _playlist = playlist;
            _library = lib;
        }
    }
}