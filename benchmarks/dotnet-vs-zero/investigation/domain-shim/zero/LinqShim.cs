global using System;
global using System.Linq;

namespace System.Linq
{
    public static class StringEnumerableShim
    {
        public static bool Any(this string source, Func<char, bool> predicate)
        {
            for (int i = 0; i < source.Length; i++)
                if (predicate(source[i])) return true;
            return false;
        }
    }
}
