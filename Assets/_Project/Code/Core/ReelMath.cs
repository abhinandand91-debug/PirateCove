using System;

namespace PirateCove.Core
{
    // Positions along a reel strip, measured in symbols. A reel turns towards lower positions.
    public static class ReelMath
    {
        public static int Wrap(int value, int length)
        {
            int remainder = value % length;
            return remainder < 0 ? remainder + length : remainder;
        }

        // How far to turn from one stop to another: at least minimum, ending exactly on the target
        public static float TravelTo(float from, int target, int length, float minimum)
        {
            float travel = (from - target) % length;
            if (travel < 0f)
            {
                travel += length;
            }

            float missing = minimum - travel;
            if (missing > 0f)
            {
                travel += (float)Math.Ceiling(missing / length) * length;
            }

            return travel;
        }
    }
}
