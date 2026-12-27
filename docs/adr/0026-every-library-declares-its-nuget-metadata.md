---
id: 26
title: Every library declares its NuGet metadata
status: accepted
date: 2026-12-08
deciders:
- Philippe Matray
tags:
- subject:packaging
---

# Every library declares its NuGet metadata

## Context and Problem Statement

A package without authors, description, license, repository URL or readme is hard to trust on nuget.org.

## Decision Outcome

Every library project sets `Authors`, `Description`, `PackageLicenseExpression`, `RepositoryUrl` and `PackageReadmeFile`.

```virgil
scope:
  stack: dotnet
  kind: [library, tool]
checks:
  - id: package-authors
    msbuild-property: { name: Authors, projects: packable }
  - id: package-description
    msbuild-property: { name: Description, projects: packable }
  - id: package-license
    msbuild-property: { name: PackageLicenseExpression, projects: packable }
  - id: package-repository-url
    msbuild-property: { name: RepositoryUrl, projects: packable }
  - id: package-readme
    msbuild-property: { name: PackageReadmeFile, projects: packable }
```

## Consequences

- Only projects that ship as a NuGet package are judged: library projects and dotnet tools (`projects: packable`). The scope keeps the decision to .NET repositories whose kind is library or tool.
- Ported from github-toolkit `ghs-repo-scan`.
