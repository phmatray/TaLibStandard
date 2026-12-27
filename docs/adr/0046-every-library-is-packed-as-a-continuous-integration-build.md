---
id: 46
title: Every library is packed as a continuous integration build
status: accepted
date: 2026-12-13
deciders:
- Philippe Matray
tags:
- subject:packaging
---

# Every library is packed as a continuous integration build

## Context and Problem Statement

`Deterministic` (ADR 0022) and `PublishRepositoryUrl` (ADR 0027) are not enough for a reproducible package: without `ContinuousIntegrationBuild` the PDB keeps the runner's absolute paths and SourceLink cannot map them.

## Decision Outcome

Every library project sets `ContinuousIntegrationBuild` to `true` when it is built in CI, conventionally `<ContinuousIntegrationBuild Condition="'$(GITHUB_ACTIONS)' == 'true'">true</ContinuousIntegrationBuild>` in the root `Directory.Build.props`.

```virgil
scope:
  stack: dotnet
  kind: [library, tool]
checks:
  - id: continuous-integration-build
    msbuild-property: { name: ContinuousIntegrationBuild, equals: true, projects: packable }
```

## Consequences

- Only projects that ship as a NuGet package are judged: library projects and dotnet tools (`projects: packable`). The scope keeps the decision to .NET repositories whose kind is library or tool.
- The check ignores MSBuild conditions: a value set under the `GITHUB_ACTIONS` condition passes. Never set it unconditionally: a local build would then lose its local paths for debugging.
