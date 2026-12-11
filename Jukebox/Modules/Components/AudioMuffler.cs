using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

public class AudioMuffler(IntPtr ptr) : MonoBehaviour(ptr)
{
    public float cutoff = 22000f;
    public static int CallCount;

    private readonly float[] _state = new float[8];
    private int _sampleRate;

    private void Awake() => _sampleRate = AudioSettings.outputSampleRate;

    private void OnAudioFilterRead(Il2CppStructArray<float> data, int channels)
    {
        System.Threading.Interlocked.Increment(ref CallCount);
        float a = 1f - Mathf.Exp(-2f * Mathf.PI * cutoff / _sampleRate);
        for (int i = 0; i < data.Length; i += channels)
        for (int c = 0; c < channels; c++)
        {
            _state[c] += a * (data[i + c] - _state[c]);
            data[i + c] = _state[c];
        }
    }
}