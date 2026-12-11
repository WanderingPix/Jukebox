using System;
using UnityEngine;

namespace Jukebox.Utilities;

public static class MathUtilities
{
    public static double EaseInOutBack(float x) {
        const float c1 = 1.70158f;
        const float c2 = c1 * 1.525f;

        return x < 0.5f
            ? (Math.Pow(2 * x, 2) * ((c2 + 1) * 2 * x - c2)) / 2
            : (Math.Pow(2 * x - 2, 2) * ((c2 + 1) * (x * 2 - 2) + c2) + 2) / 2f;
    }
    public static double EaseOutCubic(float x) {
        return 1 - Math.Pow(1 - x, 3);
    }
    public static double EaseInOutElastic(float x) {
        const double c5 = 2 * Math.PI / 4.5;

        return x == 0
            ? 0
            : Mathf.Approximately(x, 1)
                ? 1
                : x < 0.5
                    ? -(Math.Pow(2, 20 * x - 10) * Math.Sin((20 * x - 11.125) * c5)) / 2
                    : Math.Pow(2, -20 * x + 10) * Math.Sin((20 * x - 11.125) * c5) / 2 + 1;

    }
}