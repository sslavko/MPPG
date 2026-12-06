using System;

namespace MPPG
{
    internal class ArrayUtils
    {
        /* 
         * Find difference (spacing) between maximum and minimum values in the array
         */
        public static float FindSpacing(float[] arr)
        {
            var maxSpace = 0.0f;
            var minSpace = 1000.0f;
            for (int n = 1; n < arr.Length; n++)
            {
                var f = arr[n] - arr[n - 1];
                if (maxSpace < f) maxSpace = f;
                if (minSpace > f) minSpace = f;
            }
            return maxSpace - minSpace;
        }

        /* 
         * Fill array with linearly spaced values starting from the value in the first element and ending with the value in the last element of the array
         */
        public static void FillLinearlySpaced(float[] arr)
        {
            // Note: increment can be negative if array is in reverse order
            var inc = (arr[^1] - arr[0]) / (arr.Length - 1);
            var first = arr[0];
            for (int i = 0; i < arr.Length; i++)
                arr[i] = first + i * inc;
        }

        /* 
         * Fill array with given value
         */
        public static void FillArray(float[] arr, float val)
        {
            for (int i = 0; i < arr.Length; i++)
                arr[i] = val;
        }

        /* 
         * Find the most common value in the array.
         * If there are multiple values with the same number of occurencces then return the largest one
         */
        public static float FindArrayMode(float[] arr)
        {
            var mode = arr.GroupBy(i => i)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefault();

            return mode;
        }

        /*
         * Find the index of the array element with the value nearest to given val. Array must be sorted.
         * Returns -1 if first and last elements have the same value
         */
        public static int FindNearestIndex(float[] arr, float val)
        {
            if (arr[0] < arr[^1])
            {
                // Ascending array
                if (val <= arr[0])
                    return 0;

                if (val >= arr[^1])
                    return arr.Length - 1;

                for (int i = 0; i < arr.Length - 1; i++)
                    if (val >= arr[i] && val < arr[i + 1])
                    {
                        if (val - arr[i] < arr[i + 1] - val)
                            return i;
                        else
                            return i + 1;
                    }
            }
            else
            {
                // Descending array
                if (val >= arr[0])
                    return 0;

                if (val <= arr[^1])
                    return arr.Length - 1;

                for (int i = 0; i < arr.Length - 1; i++)
                    if (val <= arr[i] && val > arr[i + 1])
                    {
                        if (arr[i] - val < val - arr[i + 1])
                            return i;
                        else
                            return i + 1;
                    }
            }

            return -1;
        }
    }
}
