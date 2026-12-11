using System;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace Jukebox.Modules.Components;

public class MusicLibrary : MonoBehaviour
{
    public MusicLibrary(IntPtr ptr) : base(ptr) { }

    public Il2CppReferenceField<GameObject> cardPrefab;
    public Il2CppReferenceField<Transform> container;
    public Il2CppReferenceField<SearchBar> searchBar;
    public Il2CppReferenceField<GameObject> playlistsPage;
    public Il2CppReferenceField<MusicLibraryAdvancedView> advancedView;

    private void Start()
    {
        playlistsPage.Value.SetActive(true);
        advancedView.Value.gameObject.SetActive(false);
        foreach (var playlist in AudioTrackManager.Playlists)
        {
            var card = Instantiate(cardPrefab.Value, container.Value).GetComponent<PlaylistBehavior>();
            card.Initialize(playlist, this);
            searchBar.Value.Objects.TryAdd(card.gameObject, playlist.Name);
        }
    }
}