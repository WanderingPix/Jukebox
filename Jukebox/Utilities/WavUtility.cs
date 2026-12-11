using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace Jukebox.Utilities;

public static class WavUtility
{
    public static AudioClip Load(string path, string name = "wav")
    {
        var bytes = File.ReadAllBytes(path);
        return Load(bytes, name);
    }

    public static AudioClip Load(byte[] bytes, string name = "wav")
    {
        using (MemoryStream ms = new MemoryStream(bytes))
        using (BinaryReader reader = new BinaryReader(ms))
        {
            if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "RIFF")
                throw new Exception("Invalid WAV: Missing RIFF.");

            reader.ReadInt32();

            if (Encoding.ASCII.GetString(reader.ReadBytes(4)) != "WAVE")
                throw new Exception("Invalid WAV: Missing WAVE.");

            ushort format = 0;
            ushort channels = 0;
            int sampleRate = 0;
            ushort bitsPerSample = 0;
            byte[] audioData = null;

            while (reader.BaseStream.Position + 8 <= reader.BaseStream.Length)
            {
                string chunkID = Encoding.ASCII.GetString(
                    reader.ReadBytes(4));

                uint chunkSize = reader.ReadUInt32();

                long chunkEnd = reader.BaseStream.Position + chunkSize;

                if (chunkEnd > reader.BaseStream.Length)
                    throw new Exception("Invalid WAV chunk size.");

                if (chunkID == "fmt ")
                {
                    format = reader.ReadUInt16();
                    channels = reader.ReadUInt16();
                    sampleRate = reader.ReadInt32();

                    reader.ReadInt32();
                    reader.ReadUInt16();

                    bitsPerSample = reader.ReadUInt16();

                }
                else if (chunkID == "data")
                {
                    audioData = reader.ReadBytes((int)chunkSize);
                }

                reader.BaseStream.Position = chunkEnd + (chunkSize & 1);
            }

            if (audioData == null)
                throw new Exception("WAV data chunk not found.");

            if (channels == 0 || sampleRate <= 0)
                throw new Exception("Invalid WAV format.");

            if (format != 1 && format != 3)
                throw new Exception("Only PCM and IEEE float WAV are supported.");

            if (format == 3 && bitsPerSample != 32)
                throw new Exception("Only 32-bit IEEE float WAV is supported.");

            if (format == 1 &&
                bitsPerSample != 8 &&
                bitsPerSample != 16 &&
                bitsPerSample != 24 &&
                bitsPerSample != 32)
                throw new Exception("Unsupported PCM bit depth.");

            int bytesPerSample = bitsPerSample / 8;

            if (audioData.Length % (bytesPerSample * channels) != 0)
                throw new Exception("Invalid WAV sample data.");

            int sampleCount = audioData.Length / bytesPerSample;
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                int offset = i * bytesPerSample;

                switch (bitsPerSample)
                {
                    case 8:
                        samples[i] =
                            (audioData[offset] - 128) / 128f;
                        break;

                    case 16:
                        samples[i] =
                            BitConverter.ToInt16(audioData, offset) / 32768f;
                        break;

                    case 24:
                        int value =
                            audioData[offset] |
                            (audioData[offset + 1] << 8) |
                            (audioData[offset + 2] << 16);

                        if ((value & 0x800000) != 0)
                            value |= unchecked((int)0xFF000000);

                        samples[i] = value / 8388608f;
                        break;

                    case 32:
                        if (format == 3)
                        {
                            samples[i] = BitConverter.ToSingle(
                                audioData, offset);
                        }
                        else
                        {
                            samples[i] =
                                BitConverter.ToInt32(
                                    audioData, offset) / 2147483648f;
                        }

                        break;
                }
            }

            AudioClip clip = AudioClip.Create(
                name,
                sampleCount / channels,
                channels,
                sampleRate,
                false
            );

            clip.SetData(samples, 0);

            return clip;
        }
    }

    public static bool Write(string path, AudioClip clip)
    {
        int channels = clip.channels;
        int total = clip.samples * channels; // clip.samples is per channel

        var samples = new Il2CppStructArray<float>(total);
        if (!clip.GetData(samples, 0))
            return false;

        using var w = new BinaryWriter(File.Create(path + ".wav"));
        int dataLen = total * 2;

        w.Write("RIFF"u8); w.Write(36 + dataLen); w.Write("WAVE"u8);
        w.Write("fmt "u8); w.Write(16);
        w.Write((short)1);
        w.Write((short)channels);
        w.Write(clip.frequency);
        w.Write(clip.frequency * channels * 2);
        w.Write((short)(channels * 2));
        w.Write((short)16);
        w.Write("data"u8); w.Write(dataLen);

        for (int i = 0; i < total; i++)
            w.Write((short)(Math.Clamp(samples[i], -1d, 1d) * short.MaxValue));
        return true;
    }
}