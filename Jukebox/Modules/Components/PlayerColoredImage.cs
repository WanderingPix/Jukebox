using System;
using AmongUs.Data;
using UnityEngine;
using UnityEngine.UI;
using Action = Il2CppSystem.Action;

namespace Jukebox.Modules.Components;

public class PlayerColoredImage(IntPtr ptr) : MonoBehaviour(ptr)
{
    public Image rend;
    private void Start()
    {
        rend = GetComponent<Image>();
    }

    private void FixedUpdate()
    {
        rend.color = Palette.PlayerColors[DataManager.player.customization.colorID];
    }
}