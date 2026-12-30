using System;
using System.Collections.Generic;

namespace ExtensionMethods
{
    public static class MyExtensions
    {
        /// <summary>
        /// Turns a string into a number that is always the same for that string and is spread evenly,
        /// so that it can be used to pick one of the voices (32 bit FNV-1a hash).
        /// </summary>
        public static uint GetIntFromString(this string theString)
        {
            uint hash = 2166136261;

            foreach (char character in theString)
            {
                hash = unchecked((hash ^ character) * 16777619);
            }

            // The low bits decide which voice is used, so mix the high ones into them.
            return hash ^ (hash >> 16);
        }

        public static T PickRandom<T>(this IReadOnlyList<T> source)
        {
            return source[Random.Shared.Next(source.Count)];
        }
    }
}
