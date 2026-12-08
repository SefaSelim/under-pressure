using System;
using UnityEngine;

namespace UnderPressure.Voice
{
    /// <summary>Which codec a voice chunk was made with.</summary>
    public enum VoiceCodecId : byte
    {
        /// <summary>Steam voice (Opus inside), decoded with <c>SteamUser.DecompressVoice</c>.</summary>
        Steam = 0,
        /// <summary>The fallback without Steam: 16 kHz mono IMA-ADPCM, one self-contained 20 ms frame per chunk.</summary>
        Adpcm = 1,
    }

    /// <summary>
    /// The fallback voice codec (IMA-ADPCM, 4 bits a sample) and the chunk framing shared by both codecs.
    /// A packet's payload is a run of chunks, each <c>[ushort length][bytes]</c>, so a lost packet loses only its own
    /// chunks. Pure C#, no Unity calls except Mathf; safe to use from any thread.
    /// </summary>
    public static class VoiceCodec
    {
        public const int AdpcmRate = 16000;
        /// <summary>Samples in one fallback frame (20 ms at 16 kHz).</summary>
        public const int AdpcmFrameSamples = 320;
        /// <summary>Bytes of one encoded fallback frame: predictor (2) + step index (1) + 2 samples a byte.</summary>
        public const int AdpcmFrameBytes = 3 + AdpcmFrameSamples / 2;

        static readonly int[] IndexTable = { -1, -1, -1, -1, 2, 4, 6, 8, -1, -1, -1, -1, 2, 4, 6, 8 };

        static readonly int[] StepTable =
        {
            7, 8, 9, 10, 11, 12, 13, 14, 16, 17, 19, 21, 23, 25, 28, 31, 34, 37, 41, 45, 50, 55, 60, 66, 73, 80, 88, 97,
            107, 118, 130, 143, 157, 173, 190, 209, 230, 253, 279, 307, 337, 371, 408, 449, 494, 544, 598, 658, 724, 796,
            876, 963, 1060, 1166, 1282, 1411, 1552, 1707, 1878, 2066, 2272, 2499, 2749, 3024, 3327, 3660, 4026, 4428,
            4871, 5358, 5894, 6484, 7132, 7845, 8630, 9493, 10442, 11487, 12635, 13899, 15289, 16818, 18500, 20350,
            22385, 24623, 27086, 29794, 32767
        };

        /// <summary>Encodes one frame of <see cref="AdpcmFrameSamples"/> samples (-1..1) into <paramref name="dst"/>.</summary>
        public static void EncodeAdpcm(float[] src, int srcOffset, byte[] dst, int dstOffset)
        {
            int predictor = ToShort(src[srcOffset]);
            int index = 0;
            // Start the step near the signal's size so the frame does not ramp up from silence.
            int first = Math.Abs(ToShort(src[srcOffset + 1]) - predictor);
            while (index < 88 && StepTable[index] < first / 2)
                index++;
            dst[dstOffset] = (byte)(predictor & 0xFF);
            dst[dstOffset + 1] = (byte)((predictor >> 8) & 0xFF);
            dst[dstOffset + 2] = (byte)index;
            int o = dstOffset + 3;
            for (int i = 0; i < AdpcmFrameSamples; i += 2)
            {
                int lo = EncodeNibble(ToShort(src[srcOffset + i]), ref predictor, ref index);
                int hi = EncodeNibble(ToShort(src[srcOffset + i + 1]), ref predictor, ref index);
                dst[o++] = (byte)(lo | (hi << 4));
            }
        }

        /// <summary>Decodes one encoded frame into <see cref="AdpcmFrameSamples"/> samples (-1..1).</summary>
        public static bool DecodeAdpcm(byte[] src, int srcOffset, int length, float[] dst, int dstOffset)
        {
            if (length < AdpcmFrameBytes)
                return false;
            int predictor = (short)(src[srcOffset] | (src[srcOffset + 1] << 8));
            int index = Mathf.Clamp(src[srcOffset + 2], 0, 88);
            int o = dstOffset;
            for (int i = 0; i < AdpcmFrameSamples / 2; i++)
            {
                byte b = src[srcOffset + 3 + i];
                dst[o++] = DecodeNibble(b & 0x0F, ref predictor, ref index) / 32768f;
                dst[o++] = DecodeNibble(b >> 4, ref predictor, ref index) / 32768f;
            }
            return true;
        }

        static int ToShort(float v) => (int)(Mathf.Clamp(v, -1f, 1f) * 32767f);

        static int EncodeNibble(int sample, ref int predictor, ref int index)
        {
            int step = StepTable[index];
            int diff = sample - predictor;
            int code = 0;
            if (diff < 0)
            {
                code = 8;
                diff = -diff;
            }
            int delta = step >> 3;
            if (diff >= step) { code |= 4; diff -= step; delta += step; }
            step >>= 1;
            if (diff >= step) { code |= 2; diff -= step; delta += step; }
            step >>= 1;
            if (diff >= step) { code |= 1; delta += step; }
            predictor += (code & 8) != 0 ? -delta : delta;
            predictor = Mathf.Clamp(predictor, -32768, 32767);
            index = Mathf.Clamp(index + IndexTable[code], 0, 88);
            return code;
        }

        static int DecodeNibble(int code, ref int predictor, ref int index)
        {
            int step = StepTable[index];
            int delta = step >> 3;
            if ((code & 4) != 0) delta += step;
            if ((code & 2) != 0) delta += step >> 1;
            if ((code & 1) != 0) delta += step >> 2;
            predictor += (code & 8) != 0 ? -delta : delta;
            predictor = Mathf.Clamp(predictor, -32768, 32767);
            index = Mathf.Clamp(index + IndexTable[code], 0, 88);
            return predictor;
        }

        // ------------------------------------------------------------------ chunk framing

        /// <summary>Appends one chunk (<c>[ushort length][bytes]</c>) to <paramref name="buffer"/> at <paramref name="at"/>.</summary>
        public static int WriteChunk(byte[] buffer, int at, byte[] data, int offset, int length)
        {
            buffer[at] = (byte)(length & 0xFF);
            buffer[at + 1] = (byte)((length >> 8) & 0xFF);
            Buffer.BlockCopy(data, offset, buffer, at + 2, length);
            return at + 2 + length;
        }

        /// <summary>Reads the chunk at <paramref name="at"/>; false when the payload is malformed.</summary>
        public static bool ReadChunk(ArraySegment<byte> payload, ref int at, out int offset, out int length)
        {
            offset = length = 0;
            if (at + 2 > payload.Count)
                return false;
            byte[] a = payload.Array;
            int p = payload.Offset + at;
            length = a[p] | (a[p + 1] << 8);
            if (length <= 0 || at + 2 + length > payload.Count)
                return false;
            offset = p + 2;
            at += 2 + length;
            return true;
        }

        /// <summary>RMS of samples, mapped to a 0..1 meter (about -50 dBFS … -6 dBFS).</summary>
        public static float Level(float[] samples, int offset, int count)
        {
            if (count <= 0)
                return 0f;
            double sum = 0;
            for (int i = 0; i < count; i++)
            {
                float s = samples[offset + i];
                sum += s * s;
            }
            float rms = (float)Math.Sqrt(sum / count);
            float db = 20f * Mathf.Log10(Mathf.Max(rms, 1e-6f));
            return Mathf.Clamp01((db + 50f) / 44f);
        }
    }
}
