---
id: 1
title: Target .NET 11
status: accepted
date: 2026-12-06
deciders:
- Philippe Matray
tags:
- subject:build
---

# Target .NET 11

## Context and Problem Statement

Axis 7 targeted `net10.0`, with `net8.0;net10.0` for NuGet libraries. .NET 8 and 9 left support in November 2026, the month .NET 11 shipped.

## Decision Outcome

Products (apps, services, dotnet tools, tests, samples) target `net11.0`. Libraries (a `PackageId`, no `<OutputType>Exe</OutputType>`) target `net10.0;net11.0`, declared in their csproj. Nothing targets a framework out of support. Supersedes axis 7 of repo-audit's `standard-portefeuille.md`.

The scope excepts `phmatray/duel-ia-tests`: its projects are the evidence and the frozen bench of a published experiment, run in containers pinned to the .NET 10 SDK.

```virgil
scope:
  stack: dotnet
  except:
    - "phmatray/duel-ia-tests"
checks:
  - builtin: tfm
    argument: net11.0
  - builtin: tfm-library
    argument: net10.0+net11.0
```

## Consequences

- The C# bump changes overload resolution (`CS0121` on types with implicit conversions to both `string` and `byte[]`): cast to pin the old overload and comment the cast.
- A subfolder `Directory.Build.props` also covers demo apps.
- `repo-audit/bump_tfm.py` is broken; do not use it.
