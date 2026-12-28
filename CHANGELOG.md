# Changelog
All notable changes to Valuify will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

# [Unreleased]

# [2.0.0] - 2026-12-28

## Changed

- **Breaking change** The minimum compiler is now Roslyn 5.6 (Visual Studio 2026 version 18.6 or .NET SDK 10.0.300). Generated code can still target earlier frameworks.
- Lock build dependencies and test the packed generator with the minimum supported .NET SDK.
- Update `MooVC.Syntax.CSharp` to `11.0.3` and use its type rendering for equality members whose type names end in `Attribute`.

# [1.11.2] - 2026-12-10

## Fixed

- Register Graphify’s bundled dependencies with Roslyn so Valuify builds can load the Graphify 1.3.2 generator without loading duplicate compiler-provided assemblies.
- Export analyzer dependencies without adding them as assembly references for consuming projects, fixing concurrent analyzer project builds.

## Changed

- Update the Graphify build-time bootstrap to `1.3.2` and `MooVC.Syntax.CSharp` to `10.1.1`.
- Raise the `System.Collections.Immutable` minimum to `10.0.16`, retaining the exclusive `11.0.0` upper bound.
- Update `SonarAnalyzer.CSharp` to `10.38.0.16364` and `TUnit` to `1.90.6`.

# [1.11.1] - 2026-11-24

## Fixed

- Reverted and pinned `System.Collections.Immutable` to `10.0.15`.

# [1.11.0] - 2026-11-23

## Changed

- Updated `System.Collections.Immutable` from `10.0.15` to `11.0.0`.
- Kept `System.Collections.Immutable` private to the generator when using project references.

# [1.10.0] - 2026-11-23

## Changed

- Generated source now uses fully qualified types to avoid build failures when consumers declare types that can potentially be ambiguous.

# [1.9.1] - 2026-11-14

## Fixed

- Generated hash codes follow the equality strategy for each property. Sequences hash their immediate elements using each element's own hash, and scalar properties use the value's own hash even when it implements `IEnumerable`.

# [1.9.0] - 2026-05-15

## Changed

- Removed unneccessary nullable preprocessor directives from generated code to improve readability.
 
## Fixed

- Derived properties are no longer duplicated in generated code.

# [1.8.0] - 2026-04-11

## Changed

- Equality generation now prefers `IEquatable<T>.Equals` for sequence-like properties when available, instead of always using `SequenceEqualityComparer`.

# [1.7.5] - 2026-04-04

## Fixed

- Deeply nested classes are now ordered correctly by Valuify.

# [1.7.4] - 2026-01-16

## Fixed

- Indexer properties are no longer treated as compatible properties when determining Valuify semantics.

# [1.7.3] - 2026-01-05

## Fixed

- Escaped braces in generated `ToString` output to prevent `FormatException` when rendering type braces.

# [1.7.2] - 2025-11-26

## Fixed

- Altered HashCode generation to account for positional members.

# [1.7.1] - 2025-11-16

## Fixed

- Static properties are no longer considered as part of equality checks.

# [1.7.0] - 2025-10-17

## Changed

- Reverted **Microsoft.CodeAnalysis.Analyzers** to Version **3.11.0** to maximize compatibility with Visual Studio 2022.
- Reverted **Microsoft.CodeAnalysis.CSharp** to Version **4.0.1** to maximize compatibility with Visual Studio 2022.
- Reverted **Microsoft.CodeAnalysis.CSharp.Workspaces** Version **4.0.1** to maximize compatibility with Visual Studio 2022.
- Reverted **Microsoft.CodeAnalysis.Workspaces.Common** Version **4.0.1** to maximize compatibility with Visual Studio 2022.

# [1.6.0] - 2025-05-17

## Changed

- Updated **Microsoft.CodeAnalysis.Analyzers** to Version **4.14.0** (#33).
- Updated **Microsoft.CodeAnalysis.CSharp** to Version **4.14.0** (#33).
- Updated **Microsoft.CodeAnalysis.CSharp.Workspaces** to Version **4.14.0** (#33).
- Updated **Microsoft.CodeAnalysis.Workspaces.Common** to Version **4.14.0** (#33).

# [1.5.0] - 2025-02-26

## Changed

- Updated **Microsoft.CodeAnalysis.CSharp** to Version **4.13.0** (#24).
- Updated **Microsoft.CodeAnalysis.CSharp.Workspaces** Version **4.13.0** (#24).
- Updated **Microsoft.CodeAnalysis.Workspaces.Common** Version **4.13.0** (#24).

# [1.4.0] - 2025-02-24

## Added

- A new `VALFY05` analyzer which will warn engineers whenever a type inherits from a base that marks `Equals` and/or `GetHashCode` with the `sealed` keyword.

# [1.3.0] - 2025-02-13

## Added

- A new `Ignore` attribute that allows engineers to mark properties that should be disregarded from equality checks (#14).
- A new `VALFY04` analyzer which will warn engineers whenever a property is annotated with the `Ignore` attribute but the `Valuify` attribute is missing from the `class`.

## Changed

- The `VALFY03` analyzer will now disregard properties annotated with `Ignore`.

# [1.2.2] - 2025-01-08

## Fixed

- Valuify will ignore properties that are defined as explicit implementations (#12).

# [1.2.1] - 2025-01-06

## Fixed

- `Object.Equals`, `Object.GetHashCode` and `Object.ToString` overrides are no longer generated if the base seals them (#8).

# [1.2.0] - 2024-12-28

## Changed

- The Equality operator now calls the `IEquatable.Equals` implementation.
- The `IEquatable.Equals` implementation now applies the equality conditions.

## Fixed

- Base properties are now included (#6).
- `Object.Equals`, `Object.GetHashCode` and `Object.ToString` overrides are no longer `sealed` (#7).

# [1.1.0] - 2024-12-12

## Changed

- Updated **Microsoft.CodeAnalysis.CSharp** to Version **4.12.0** (#3).
- Updated **Microsoft.CodeAnalysis.CSharp.Workspaces** Version **4.12.0** (#3).
- Updated **Microsoft.CodeAnalysis.Workspaces.Common** Version **4.12.0** (#3).

# [1.0.0] - 2024-11-23

- Initial Release