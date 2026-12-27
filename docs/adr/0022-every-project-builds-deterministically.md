---
id: 22
title: Every project builds deterministically
status: accepted
date: 2026-12-08
deciders:
- Philippe Matray
tags:
- subject:build
---

# Every project builds deterministically

## Context and Problem Statement

A build that is not reproducible cannot be verified against its package.

## Decision Outcome

Every project sets `Deterministic` to `true`.

```virgil
checks:
  - id: deterministic
    msbuild-property:
      name: Deterministic
      equals: true
```

## Consequences

- A `Directory.Build.props` at the root satisfies every project at once.
- Stricter than github-toolkit, which only refused `false`: a project that leaves the property unset fails.
- Ported from github-toolkit `ghs-repo-scan`.
