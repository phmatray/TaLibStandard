---
id: 27
title: Every library publishes its repository URL for SourceLink
status: accepted
date: 2026-12-08
deciders:
- Philippe Matray
tags:
- subject:packaging
---

# Every library publishes its repository URL for SourceLink

## Context and Problem Statement

Without `PublishRepositoryUrl` a debugger cannot step into a package's source.

## Decision Outcome

Every library project sets `PublishRepositoryUrl` to `true`.

```virgil
scope:
  stack: dotnet
  kind: [library, tool]
checks:
  - id: publish-repository-url
    msbuild-property: { name: PublishRepositoryUrl, equals: true, projects: packable }
```

## Consequences

- Only projects that ship as a NuGet package are judged: library projects and dotnet tools (`projects: packable`). The scope keeps the decision to .NET repositories whose kind is library or tool.
- Ported from github-toolkit `ghs-repo-scan`.
