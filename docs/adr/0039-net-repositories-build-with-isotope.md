---
id: 39
title: .NET repositories build with Isotope
status: accepted
date: 2026-12-12
deciders:
- Philippe Matray
tags:
- subject:build
---

# .NET repositories build with Isotope

## Context and Problem Statement

The .NET repositories build in several ways: NUKE projects (`build/_build.csproj` with `build.sh` and `build.cmd` bootstraps), steps written straight into GitHub Actions workflows, and a few hand-written scripts. Each way has its own conventions, its own upkeep and its own failure modes, and a build written only in a workflow cannot run on the machine. NUKE in particular wraps every CLI, and keeping those wrappers current is what made it hard to maintain.

[Isotope](https://github.com/Atypical-Consulting/Isotope) is our own successor to NUKE: a build is one C# file, `build.cs` at the root, run with `dotnet run build.cs`, with typed targets, failures as values, no bootstrap script and Native AOT.

## Decision Outcome

Every .NET repository that builds something builds with Isotope: its root holds a `build.cs` that uses Isotope (`using Isotope;`, with the package brought in by `#:package Isotope.DotNet@…` or `#:package Isotope@…`), and its CI runs that file instead of carrying the build steps itself. A .NET repository that builds nothing is added to a `scope: except:` list in this block.

```virgil
scope:
  stack: dotnet
checks:
  - id: isotope-build
    file-matches: { file: build.cs, pattern: '^\s*using\s+Isotope\s*;' }
```

## Consequences

- Fix by adding `build.cs` with the targets the repository needs (restore, compile, test, pack), then pointing the workflows at `dotnet run build.cs -- <targets>`. Isotope's own [`build.cs`](https://github.com/Atypical-Consulting/Isotope/blob/main/build.cs) is the model.
- A NUKE project is removed in the same change: `build/_build.csproj`, `build.sh`, `build.cmd`, `.nuke/` and the `Nuke.Common` references. Virgil does not judge that the old build is gone, only that the Isotope one is there.
- Isotope needs the .NET 11 SDK to run the build; the projects it builds can stay on an older .NET.
- Virgil reads only the `using Isotope;` line of `build.cs`; whether the CI really runs `build.cs` is not judged.
- A repository with no .NET project is out of scope.
