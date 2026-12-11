using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using Jukebox.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Jukebox.Modules.Components
{
    public class BoolConfigOption(IntPtr ptr) : MonoBehaviour(ptr)
    {
        public Il2CppValueField<int> entryIndex;
        public Il2CppValueField<float> length;
        public Il2CppValueField<Color> offColor;
        public Il2CppValueField<Color> onColor;
        public Il2CppReferenceField<Image> graphic;
        private bool _isAnimating = false;
        private ConfigEntry<bool> _entry;

        private void OnEnable()
        {
            if (_entry != null) return;
            if (entryIndex.Value >= JukeboxConfig.Config.Values.Count)
            {
                Destroy(gameObject);
                return;
            }
            var configEntry = JukeboxConfig.Config.Values.ToArray()[entryIndex.Value];
            if (configEntry is not ConfigEntry<bool> boolEntry)
            {
                Destroy(gameObject);
                return;
            }
            _entry = boolEntry;
            if (_entry.Value)
            {
                graphic.Value.transform.position += new Vector3(length, 0, 0);
                graphic.Value.color = onColor;
            }
        }

        public void OnClick()
        {
            if (_isAnimating) return;
            StartCoroutine(AnimateToggle(0.4f).WrapToIl2Cpp());
        }

        public IEnumerator AnimateToggle(float duration)
        {
            _isAnimating = true;
            _entry.Value = !_entry.Value;
            var target = _entry.Value ? length.Value : -length.Value;
            var source = graphic.Value.transform.position;
            var sourceColor = graphic.Value.color;
            var targetColor = _entry.Value ? onColor : offColor;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float ratio = t / duration;
                var lerpAmount = MathUtilities.EaseInOutElastic(ratio);
                var x = source.x + Mathf.LerpUnclamped(0, target, (float)lerpAmount);
                graphic.Value.color = Color.LerpUnclamped(sourceColor, targetColor, (float)lerpAmount);
                graphic.Value.transform.position = new Vector3(x, source.y, source.z);
                
                yield return null;
            }
            graphic.Value.transform.position = source + new Vector3(target, 0, 0);
            graphic.Value.color = targetColor;
            _isAnimating = false;
        }
    }
}