using System.Collections.Generic;

using Microsoft.CodeAnalysis;

namespace System.Linq;

[Embedded]
internal static partial class EnumerableExtensions
{
#if !NET9_0_OR_GREATER
    public static IEnumerable<(int Index, TSource Item)> Index<TSource>(
        this IEnumerable<TSource> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return Core(source);

        static IEnumerable<(int Index, TSource Item)> Core(
            IEnumerable<TSource> source)
        {
            using var enumerator = source.GetEnumerator();
            var index = 0;

            while (enumerator.MoveNext())
            {
                yield return (index++, enumerator.Current);
            }
        }
    }
#endif
}
