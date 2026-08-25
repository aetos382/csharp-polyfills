# Aetos.CSharpPolyfills

[![NuGet Version](https://img.shields.io/nuget/v/Aetos.CSharpPolyfills?color=%23004880)](https://www.nuget.org/packages/Aetos.CSharpPolyfills/)

A collection of polyfills that backport newer C# language features and .NET BCL APIs to older target frameworks (e.g. .NET Standard 2.0).

This is distributed as a **source-only package**. The types and extension members it provides are injected as `.cs` source directly into the consuming project's compilation, rather than shipped as a compiled assembly (most of the types are `internal`, so a normal DLL reference wouldn't be usable from the consumer anyway).

Each polyfill is guarded by a target-framework `#if` condition and is automatically excluded on frameworks where the real type/member already exists in the BCL.

## Install

```
dotnet add package Aetos.CSharpPolyfills
```

## Requirements

- **.NET SDK 10.0 or later** (the C# compiler bundled with your SDK must support C# 14)
- **`LangVersion` 14 or later** in your consuming project (e.g. `<LangVersion>14</LangVersion>`, `latest`, or `preview`)

Some polyfills use C# extension member (`extension(...)`) syntax, which requires both of the above. Since the polyfill source is injected directly into your project's compilation, your own project's SDK and `LangVersion` apply — not the package author's. The default `LangVersion` is below 14 for every target framework this package supports except .NET 10, so most consuming projects need to set it explicitly.

## What's included

| Polyfill | Injected for |
| --- | --- |
| `System.ArgumentNullException.ThrowIfNull` | .NET Standard 2.0, 2.1, .NET Framework 4.7 |
| `System.ArgumentOutOfRangeException.ThrowIfXxx` family | .NET Standard 2.0, 2.1, .NET Framework 4.7 |
| `System.Runtime.CompilerServices.CallerArgumentExpressionAttribute` | .NET Standard 2.0, 2.1, .NET Framework 4.7 |
| `System.Runtime.CompilerServices.CollectionBuilderAttribute` | .NET Standard 2.0, 2.1, .NET Framework 4.7 |
| `System.Runtime.CompilerServices.CompilerFeatureRequiredAttribute` | .NET Standard 2.0, 2.1, .NET Framework 4.7 |
| `System.Runtime.CompilerServices.IsExternalInit` | .NET Standard 2.0, 2.1, .NET Framework 4.7 |
| `System.Runtime.CompilerServices.RequiredMemberAttribute` | .NET Standard 2.0, 2.1, .NET Framework 4.7 |
| `System.Diagnostics.CodeAnalysis.DoesNotReturnAttribute` | .NET Standard 2.0, .NET Framework 4.7 |
| `System.Diagnostics.CodeAnalysis.DoesNotReturnIfAttribute` | .NET Standard 2.0, .NET Framework 4.7 |
| `System.Diagnostics.CodeAnalysis.MaybeNullWhenAttribute` | .NET Standard 2.0, .NET Framework 4.7 |
| `System.Diagnostics.CodeAnalysis.NotNullAttribute` | .NET Standard 2.0, .NET Framework 4.7 |
| `System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute` | .NET Standard 2.0, .NET Framework 4.7 |
| `System.Diagnostics.CodeAnalysis.NotNullWhenAttribute` | .NET Standard 2.0, .NET Framework 4.7 |
| `System.Diagnostics.CodeAnalysis.RequiresDynamicCodeAttribute` | .NET Standard 2.0, 2.1, .NET Framework 4.7 |
| `System.Diagnostics.CodeAnalysis.RequiresUnreferencedCodeAttribute` | .NET Standard 2.0, 2.1, .NET Framework 4.7 |
| `System.Collections.Generic.IEnumerable<T>.Index()` extension | .NET Standard 2.0, 2.1, .NET Framework 4.7, .NET 8 |
| `System.Collections.Generic.KeyValuePair` deconstruction extension | .NET Standard 2.0, .NET Framework 4.7 |
| `System.String.StartsWith(char)` extension | .NET Standard 2.0, .NET Framework 4.7 |
| `Microsoft.CodeAnalysis.EmbeddedAttribute` | all target frameworks |

`EmbeddedAttribute` is infrastructure rather than a BCL polyfill: the extension classes above are marked with it so that other compilations referencing the consuming assembly — e.g. through `InternalsVisibleTo` — ignore them instead of seeing duplicate extension members.

## Supported target frameworks

.NET Standard 2.0, .NET Standard 2.1, .NET Framework 4.7, .NET 8, .NET 9, .NET 10.

Target frameworks may be dropped in a future version. When a target is dropped, guards and overloads that existed only to preserve fidelity for it may be simplified or removed.

`ArgumentOutOfRangeException.ThrowIfZero`/`ThrowIfNegative`/`ThrowIfNegativeOrZero` are generic over `INumberBase<T>` in the real BCL (.NET 8 and later). `INumberBase<T>` relies on static abstract interface members, which require runtime support that .NET Standard 2.0, 2.1, and .NET Framework 4.7 do not have, so it cannot be polyfilled on those frameworks at all. Instead, the polyfill provides non-generic overloads for the common numeric types (`sbyte`, `byte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `nint`, `nuint`, `float`, `double`, `decimal`). Custom `INumberBase<T>`-implementing types are not supported on those frameworks.

## Notes

- The package is marked as a `development dependency`, so it won't appear as a dependency of your own published NuGet package.

## License

[MIT License](LICENSE)
