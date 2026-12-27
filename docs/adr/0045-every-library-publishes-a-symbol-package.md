---
id: 45
title: Every library publishes a symbol package
status: accepted
date: 2026-12-13
deciders:
- Philippe Matray
tags:
- subject:packaging
---

# Every library publishes a symbol package

## Context and Problem Statement

Without symbols a debugger stops at the package boundary, even when SourceLink points at the source.

## Decision Outcome

Every library project sets `IncludeSymbols` to `true` and `SymbolPackageFormat` to `snupkg`, so `dotnet pack` produces a `.snupkg` next to the `.nupkg` and `dotnet nuget push` sends it to the nuget.org symbol server.

```virgil
scope:
  stack: dotnet
  kind: [library, tool]
checks:
  - id: include-symbols
    msbuild-property: { name: IncludeSymbols, equals: true, projects: packable }
  - id: symbol-package-format
    msbuild-property: { name: SymbolPackageFormat, equals: snupkg, projects: packable }
```

## Consequences

- Only projects that ship as a NuGet package are judged: library projects and dotnet tools (`projects: packable`). The scope keeps the decision to .NET repositories whose kind is library or tool.
- A `Directory.Build.props` at the root satisfies every library at once.
- A workflow that pushes `*.nupkg` by name must push the `.snupkg` too: `dotnet nuget push` picks it up when it sits beside the package.
