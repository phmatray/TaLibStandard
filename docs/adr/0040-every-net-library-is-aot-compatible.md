---
id: 40
title: Every .NET library is AOT-compatible
status: accepted
date: 2026-12-12
deciders:
- Philippe Matray
tags:
- subject:packaging
---

# Every .NET library is AOT-compatible

## Context and Problem Statement

An application published with Native AOT can only use libraries that survive trimming and ahead-of-time compilation: no unbounded reflection, no runtime code generation, no dynamic loading. A library that was never built for it fails late, in the consumer's publish, as a wall of trim and AOT warnings the consumer cannot fix. Isotope (ADR 0039) already compiles to Native AOT, and the libraries it and the other tools pull in have to follow.

## Decision Outcome

Every .NET library project sets `IsAotCompatible` to `true`. The property turns on the trim, AOT and single-file analyzers for the library itself, so with warnings as errors (ADR 0020) a library that would break a Native AOT consumer does not build.

The scope excepts `phmatray/FormCraft`: it closes generic components over the runtime type of each form field and reads models by reflection, so it does not work under Native AOT and must not declare that it does. It turns the trim, AOT and single-file analyzers on directly, and its entry points carry `[RequiresUnreferencedCode]` and `[RequiresDynamicCode]`, so a consumer who publishes with Native AOT is warned.

```virgil
scope:
  stack: dotnet
  kind: [library, tool]
  except:
    - "phmatray/FormCraft"
checks:
  - id: aot-compatible
    msbuild-property: { name: IsAotCompatible, equals: true, projects: library }
```

## Consequences

- Only library projects are judged: a csproj with a `PackageId` and no `OutputType` of `Exe`. Applications, tools and test projects are not; a repository with no library is not applicable. The scope keeps the decision to .NET repositories whose kind is library or tool.
- The value is read from the project, or else from its nearest `Directory.Build.props`, so setting it once there covers every library under it.
- Fix by adding `<IsAotCompatible>true</IsAotCompatible>`, then fixing the analyzer warnings it raises (`IL2026`, `IL3050` and their kin), by annotating or replacing the reflection behind them. A library that cannot become compatible is added to a `scope: except:` list in this block, with the reason in this section.
- `IsAotCompatible` needs a `net7.0` or later target. A library that also targets `netstandard2.0` sets it under a condition on its modern targets; Virgil ignores conditions and reads the value, so that library passes.
- Virgil reads only the property; whether a consumer's Native AOT publish succeeds is not judged.
