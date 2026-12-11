using NVorbis;
using UnityEngine;

namespace Jukebox.Utilities;

public static class OggUtility
{
    public static AudioClip Load(string path, string name = "ogg")
    {
        using var vorbis = new VorbisReader(path);

        int channels = vorbis.Channels;
        int frames = (int)vorbis.TotalSamples;
        var samples = new float[frames * channels];

        int read = 0;
        while (read < samples.Length)
        {
            int n = vorbis.ReadSamples(samples, read, samples.Length - read);
            if (n <= 0) break;
            read += n;
        }

        AudioClip clip = AudioClip.Create(name, frames, channels, vorbis.SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}