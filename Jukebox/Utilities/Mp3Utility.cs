using System;
using System.Collections.Generic;
using System.IO;
using NLayer;
using UnityEngine;

namespace Jukebox.Utilities;

public static class Mp3Utility
{
    public static AudioClip Load(string path, string name = "mp3")
    {
        using var mpeg = new MpegFile(path);

        int channels = mpeg.Channels;
        var all = new List<float>();
        var buf = new float[mpeg.SampleRate * channels];

        int n;
        while ((n = mpeg.ReadSamples(buf, 0, buf.Length)) > 0)
            all.AddRange(new ArraySegment<float>(buf, 0, n));

        if (all.Count == 0)
            throw new InvalidDataException($"No audio decoded from {path}");

        AudioClip clip = AudioClip.Create(name, all.Count / channels, channels, mpeg.SampleRate, false);
        clip.SetData(all.ToArray(), 0);
        return clip;
    }
}