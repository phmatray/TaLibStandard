---
id: 20
title: Every project treats warnings as errors
status: accepted
date: 2026-12-08
deciders:
- Philippe Matray
tags:
- subject:build
---

# Every project treats warnings as errors

## Context and Problem Statement

A warning nobody reads is a defect that ships.

## Decision Outcome

Every project sets `TreatWarningsAsErrors` to `true`.

```virgil
checks:
  - id: treat-warnings-as-errors
    msbuild-property:
      name: TreatWarningsAsErrors
      equals: true
```

## Consequences

- A `Directory.Build.props` at the root satisfies every project at once.
- A value computed by MSBuild (`$(`) is `unknown`.
- Ported from github-toolkit `ghs-repo-scan`.
