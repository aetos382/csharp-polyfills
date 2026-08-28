#if !NETSTANDARD2_1_OR_GREATER && !NETCOREAPP2_0_OR_GREATER

using Microsoft.CodeAnalysis;

namespace System;

[Embedded]
internal static partial class StringExtensions
{
    public static bool StartsWith(this string s, char c)
    {
        return s.Length > 0 && s[0] == c;
    }
}

#endif
