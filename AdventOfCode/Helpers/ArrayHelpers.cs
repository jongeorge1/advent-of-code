namespace AdventOfCode.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;

    public static class ArrayHelpers
    {
        public static IEnumerable<IEnumerable<T>> GetPermutations<T>(this IEnumerable<T> list) => list.GetPermutations(list.Count());

        public static IEnumerable<IEnumerable<T>> GetPermutations<T>(this IEnumerable<T> list, int length)
        {
            if (length == 1)
            {
                return list.Select(t => new T[] { t });
            }

            return GetPermutations(list, length - 1)
                .SelectMany(
                    t => list.Where(e => !t.Contains(e)),
                    (t1, t2) => t1.Concat(new T[] { t2 }));
        }

        /// <summary>
        /// Gets every combination with a number of elements in the given range, without repeating an element or changing the order.
        /// Smaller combinations come first.
        /// </summary>
        /// <typeparam name="T">The type of the elements.</typeparam>
        /// <param name="list">The elements to choose from. They are treated as distinct, even if their values match.</param>
        /// <param name="minLength">The smallest number of elements in a combination. Use 0 to include the empty set.</param>
        /// <param name="maxLength">The largest number of elements in a combination. Anything above the size of the list has no further effect.</param>
        /// <returns>The combinations.</returns>
        public static IEnumerable<T[]> GetCombinations<T>(this T[] list, int minLength, int maxLength)
        {
            for (int length = Math.Max(0, minLength); length <= maxLength && length <= list.Length; length++)
            {
                int[] indices = Enumerable.Range(0, length).ToArray();
                int position;

                do
                {
                    yield return indices.Select(i => list[i]).ToArray();

                    // Find the last index that can still move right, then place the ones after it directly behind it.
                    position = length - 1;
                    while (position >= 0 && indices[position] == list.Length - length + position)
                    {
                        position--;
                    }

                    if (position >= 0)
                    {
                        indices[position]++;
                        for (int i = position + 1; i < length; i++)
                        {
                            indices[i] = indices[i - 1] + 1;
                        }
                    }
                }
                while (position >= 0);
            }
        }

        public static int Product(this IEnumerable<int> list)
        {
            return list.Aggregate(1, (a, b) => a * b);
        }

        public static long Product(this IEnumerable<long> list)
        {
            return list.Aggregate(1, (long a, long b) => a * b);
        }

        public static bool IsIdenticalTo<T>(this T[] list, T[] comparison)
        {
            if (list.Length != comparison.Length)
            {
                return false;
            }

            for (int i = 0; i < list.Length; i++)
            {
                if (!EqualityComparer<T>.Default.Equals(list[i], comparison[i]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
