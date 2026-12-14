
using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using Jukebox.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// ReSharper disable once CheckNamespace
namespace Jukebox.Modules.Components
{
    public class DynamicIsland : MonoBehaviour
    {
        public DynamicIsland(IntPtr ptr) : base(ptr) { }

        public Il2CppReferenceField<CanvasGroup> minimized;
        public Il2CppReferenceField<CanvasGroup> glanced;
        public Il2CppReferenceField<CanvasGroup> maximized;
        public Il2CppReferenceField<RectTransform> rectTransform;

        public Il2CppValueField<Vector2> minimizedSize;
        public Il2CppValueField<Vector2> glanceSize;
        public Il2CppValueField<Vector2> maximizedSize;

        private bool isAnimating = false;
        public DynamicIsland Instance { get; private set; }

        public States state = States.Minimized;
        public Il2CppReferenceField<TextMeshPro> trackText1;
        public Il2CppReferenceField<TextMeshPro> trackText2;

        public void SetState(States state)
        {
            this.state = state;

            switch (state)
            {
                case States.Minimized:
                    StartCoroutine(AnimateMinimize(.6f).WrapToIl2Cpp());
                    break;

                case States.Maximized:
                    StartCoroutine(AnimateMaximize(.4f).WrapToIl2Cpp());
                    break;

                case States.Glance:
                    StartCoroutine(AnimateGlance(.85f).WrapToIl2Cpp());
                    break;
            }
        }

        public void SetMinimized() => SetState(States.Minimized);
        public void SetGlance() => SetState(States.Glance);
        public void SetMaximized() => SetState(States.Maximized);

        private void Awake()
        {
            rectTransform.Value = GetComponent<RectTransform>();
            OnClick();
            UpdateScale();
            ResolutionManager.add_ResolutionChanged((Action<float, int, int, bool>)OnResolutionChanged);

            var exampleButton = HudManager.InstanceExists ? HudManager.Instance.Chat.quickChatButton : FindObjectOfType<MainMenuManager>().newsButton;
            foreach (var btn in GetComponentsInChildren<Button>(true))
            {
                btn.onClick.AddListener(new Action(() => SoundManager.Instance.PlaySound(exampleButton.ClickSound, false)));
                var pressed = Color.Lerp(Palette.AcceptedGreen, Color.white, 0.7f);
                btn.colors = new()
                {
                    colorMultiplier = 1,
                    disabledColor = Color.gray,
                    fadeDuration = 0,
                    normalColor = Color.white,
                    highlightedColor = Palette.AcceptedGreen,
                    pressedColor = pressed,
                    selectedColor = pressed,
                };
            }
        }

        private void OnDestroy()
        {
            ResolutionManager.remove_ResolutionChanged((Action<float, int, int, bool>)OnResolutionChanged);
        }

        private void OnResolutionChanged(float aspect, int width, int height, bool fullscreen)
        {
            UpdateScale();
        }

        public void OnClick()
        {
            if (isAnimating) return;

            if (state == States.Minimized)
                SetState(States.Glance);
            else if (state == States.Glance)
                SetState(States.Minimized);
        }

        public IEnumerator AnimateGlance(float duration)
        {
            glanced.Value.gameObject.SetActive(true);
            Vector2 currentSize = rectTransform.Value.sizeDelta;
            isAnimating = true;

            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float ratio = t / duration;
                var lerpAmount = MathUtilities.EaseInOutBack(ratio);

                var width = Mathf.LerpUnclamped(
                    currentSize.x, glanceSize.Value.x, (float)lerpAmount);

                var height = Mathf.LerpUnclamped(
                    currentSize.y, glanceSize.Value.y, (float)lerpAmount);

                minimized.Value.alpha = Mathf.Lerp(1, 0, ratio * 4);
                maximized.Value.alpha = 0;
                glanced.Value.alpha = Mathf.Lerp(0, 1, ratio * 4);

                rectTransform.Value.sizeDelta = new Vector2(width, height);
                yield return null;
            }

            glanced.Value.alpha = 1;
            glanced.Value.interactable = true;

            minimized.Value.alpha = maximized.Value.alpha = 0;
            minimized.Value.interactable = maximized.Value.interactable = false;
            glanced.Value.gameObject.SetActive(true);
            maximized.Value.gameObject.SetActive(false);
            minimized.Value.gameObject.SetActive(false);

            rectTransform.Value.sizeDelta = glanceSize.Value;
            isAnimating = false;
        }

        public IEnumerator AnimateMinimize(float duration)
        {
            minimized.Value.gameObject.SetActive(true);
            Vector2 currentSize = rectTransform.Value.sizeDelta;
            isAnimating = true;

            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float ratio = t / duration;
                var lerpAmount = MathUtilities.EaseOutCubic(ratio);

                var width = Mathf.Lerp(
                    currentSize.x, minimizedSize.Value.x, (float)lerpAmount);

                var height = Mathf.Lerp(
                    currentSize.y, minimizedSize.Value.y, (float)lerpAmount);

                glanced.Value.alpha = Mathf.Lerp(1, 0, ratio * 4);
                maximized.Value.alpha = Mathf.Lerp(1, 0, ratio * 4);
                minimized.Value.alpha = Mathf.Lerp(0, 1, ratio * 4);

                rectTransform.Value.sizeDelta = new Vector2(width, height);

                yield return null;
            }

            glanced.Value.alpha = maximized.Value.alpha = 0;
            glanced.Value.interactable = maximized.Value.interactable = false;

            minimized.Value.alpha = 1;
            minimized.Value.interactable = true;
            
            glanced.Value.gameObject.SetActive(false);
            maximized.Value.gameObject.SetActive(false);
            minimized.Value.gameObject.SetActive(true);

            isAnimating = false;
            rectTransform.Value.sizeDelta = minimizedSize.Value;
        }

        public IEnumerator AnimateMaximize(float duration)
        {
            maximized.Value.gameObject.SetActive(true);
            Vector2 currentSize = rectTransform.Value.sizeDelta;
            isAnimating = true;

            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                float ratio = t / duration;
                var lerpAmount = MathUtilities.EaseOutCubic(ratio);

                var width = Mathf.LerpUnclamped(
                    currentSize.x, maximizedSize.Value.x, (float)lerpAmount);

                var height = Mathf.LerpUnclamped(
                    currentSize.y, maximizedSize.Value.y, (float)lerpAmount);

                glanced.Value.alpha = Mathf.Lerp(1, 0, ratio * 4);
                maximized.Value.alpha = Mathf.Lerp(0, 1, ratio * 4);

                rectTransform.Value.sizeDelta = new Vector2(width, height);

                yield return null;
            }

            glanced.Value.alpha = minimized.Value.alpha = 0;
            glanced.Value.interactable = minimized.Value.interactable = false;

            maximized.Value.alpha = 1;
            maximized.Value.interactable = true;
            
            glanced.Value.gameObject.SetActive(false);
            maximized.Value.gameObject.SetActive(true);
            minimized.Value.gameObject.SetActive(false);

            rectTransform.Value.sizeDelta = maximizedSize.Value;
            isAnimating = false;
        }

        private AudioTrack _cachedTrack;
        private void Update()
        {
            if (Input.GetKey(KeyCode.M))
                OnClick();
            if (Input.GetKey(KeyCode.Escape))
                SetMinimized();

            if (AudioTrackManager.CurrentTrack != _cachedTrack)
            {
                _cachedTrack = AudioTrackManager.CurrentTrack;
                trackText1.Value.text = trackText2.Value.text = _cachedTrack.Name.GetShortenedString(20);
                var musicControls = glanced.Value.GetComponent<MusicControls>();
                musicControls.pauseIcon.Value.SetActive(true);
                musicControls.playIcon.Value.SetActive(false);
            }
        }

        //The screen size this UI was originally designed for, 1080p
        private static readonly Vector2 ReferenceResolution = new Vector2(1920, 1080);

        private void UpdateScale()
        {
            var screenSize = new Vector2Int(Screen.width, Screen.height);

            float scale = Mathf.Min(screenSize.x / ReferenceResolution.x,
                screenSize.y / ReferenceResolution.y);
            rectTransform.Value.localScale = new Vector3(scale, scale, 1f);
            foreach (var toggle in GetComponentsInChildren<BoolConfigOption>(true))
            {
                toggle.length.Value *= scale;
            }
        }

        public enum States
        {
            Minimized,
            Glance,
            Maximized
        }
    }
}
