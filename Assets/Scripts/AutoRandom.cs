using UnityEngine;

namespace Games.JumpingJoe
{
    public static class AutoRandom
    {
        public static uint initialSeed;
        private static uint seed;
        private static uint counter;
        private static bool hasExternalSeed;


        public static int Range(int min, int max)
        {
            UpdateSeed();
            return (int)Remap(seed, int.MinValue, int.MaxValue, min, max);
        }


        public static float Range(float min, float max)
        {
            UpdateSeed();
            return Remap(seed, int.MinValue, int.MaxValue, min, max);
        }


        public static float Value()
        {
            UpdateSeed();
            return Remap(seed, int.MinValue, int.MaxValue, 0f, 1f);
        }


        private static void UpdateSeed()
        {
            seed = MixSeed(seed, ++counter);
        }


        public static void ResetSeed()
        {
            seed = initialSeed;
            counter = 0;
        }

        // A host that needs every player to get the same layout (a tournament) sets the seed
        // through here. Once set, RandomizeSeed leaves it alone for the rest of the app run.
        public static void SetExternalSeed(uint value)
        {
            initialSeed = value;
            hasExternalSeed = true;
        }

        // initialSeed used to be left at its default 0, so ResetSeed rewound every run to the same
        // point and each restart replayed the identical level. Pick a fresh seed per run instead.
        public static void RandomizeSeed()
        {
            if (hasExternalSeed)
            {
                return;
            }

            initialSeed = (uint)Random.Range(int.MinValue, int.MaxValue);
        }

        private static uint MixSeed(uint seed, uint counter)
        {
            uint mixedSeed = seed ^ counter;
            mixedSeed ^= (mixedSeed << 13);
            mixedSeed ^= (mixedSeed >> 17);
            mixedSeed ^= (mixedSeed << 5);
            return mixedSeed;
        }

        private static float Remap(uint value, int originalMin, int originalMax, float newMin, float newMax)
        {
            float normalizedValue = Mathf.InverseLerp(originalMin, originalMax, (int)value);
            return Mathf.Lerp(newMin, newMax, normalizedValue);
        }
    }
}