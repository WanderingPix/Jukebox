using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using TMPro;
using UnityEngine;

namespace Jukebox.Modules.Components;

public class MusicLibraryAdvancedView : MonoBehaviour
{
    public Il2CppReferenceField<GameObject> itemPrefab;
    public Il2CppReferenceField<Transform> container;
    public Il2CppReferenceField<TextMeshProUGUI> infoText;
    public List<TrackBehavior> buttons = new();
    public void Initialize(Playlist playlist)
    {
        foreach (var btn in buttons)
        {
            Destroy(btn.gameObject);
        }
        buttons.Clear();
        foreach (var playlistTrack in playlist.Tracks)
        {
            var trackBehavior = Instantiate(itemPrefab.Value, container.Value).GetComponent<TrackBehavior>();
            trackBehavior.Initialize(playlistTrack, playlist);
            buttons.Add(trackBehavior);
        }
        infoText.Value.text = $"<size=150%>{playlist.Name}</size>\n{playlist.Tracks.Count} Audio Tracks Present.";
    }
}