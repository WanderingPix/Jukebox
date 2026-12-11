using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace Jukebox.Modules.Components;

public class LineVisualizer(IntPtr ptr) : MonoBehaviour(ptr)
{
    public Il2CppValueField<float> MaximumHeight;
    private DynamicAudioSource _source;
    private List<RectTransform> _bars;
    private void Start()
    {
        _source = AudioTrackManager.GetAudioPlayer();
        _bars = new List<RectTransform>();
        for (int i = 0; i < transform.childCount; i++)
            _bars.Add(transform.GetChild(i).GetComponent<RectTransform>());
    }

    public void FixedUpdate()
    {
        var data = _source.audioSource.GetSpectrumData(64, 0, FFTWindow.Blackman);
        var i = 0;
        foreach (var bar in _bars)
        {
            bar.sizeDelta = new Vector2(bar.sizeDelta.x, Mathf.Clamp(Mathf.Lerp(bar.sizeDelta.y, data[i] * MaximumHeight.Value, Time.deltaTime * 5f), 0, MaximumHeight.Value));
            i++;
        }
    }
}