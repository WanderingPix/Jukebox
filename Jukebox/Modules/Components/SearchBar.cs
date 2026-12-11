using System;
using System.Collections.Generic;
using UnityEngine;

namespace Jukebox.Modules.Components;

public class SearchBar : MonoBehaviour
{
    public SearchBar(IntPtr ptr) : base(ptr) { }
    public Dictionary<GameObject, string> Objects = new();
    public void OnEdit(string text)
    {
        foreach (var obj in Objects)
        {
            obj.Key?.SetActive(obj.Value.Contains(text) || text.Contains(obj.Value));
        }
    }
}