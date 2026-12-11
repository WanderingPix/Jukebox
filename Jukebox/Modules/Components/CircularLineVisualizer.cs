using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace Jukebox.Modules.Components
{
    public class CircularLineVisualizer(IntPtr ptr) : MonoBehaviour(ptr)
    {
        public Il2CppValueField<float> radius;
        public Il2CppValueField<float> MaximumHeight;
        private List<RectTransform> children = new List<RectTransform>();
        private DynamicAudioSource _source;
        public void OnEnable()
        {
            _source = AudioTrackManager.GetAudioPlayer();
            children = new List<RectTransform>();
            for (int i = 0; i < transform.childCount; i++)
                    children.Add(transform.GetChild(i).GetComponent<RectTransform>());

            int count = children.Count;
            for (int i = 0; i < count; i++)
            {
                float angle = 2f * Mathf.PI * i / count;
                var child = children[i];

                child.pivot = new Vector2(0.5f, 0f);
                child.localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                child.localEulerAngles = new Vector3(0, 0, angle * Mathf.Rad2Deg - 90f);
            }
        }
        public void FixedUpdate()
        {
            var data = _source.audioSource.GetSpectrumData(256, 0, FFTWindow.Blackman);
            var i = 0;
            foreach (var bar in children)
            {
                bar.sizeDelta = new Vector2(bar.sizeDelta.x, Mathf.Clamp(Mathf.Lerp(bar.sizeDelta.y, data[i] * MaximumHeight.Value, Time.deltaTime * 5f), 0, MaximumHeight.Value));
                i++;
            }
        }
    }
}