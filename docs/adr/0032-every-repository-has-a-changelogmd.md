---
id: 32
title: Every repository has a CHANGELOG.md
status: accepted
date: 2026-12-09
deciders:
- Philippe Matray
tags:
- subject:release
---

# Every repository has a CHANGELOG.md

## Context and Problem Statement

A reader cannot tell what changed between two releases without a changelog.

## Decision Outcome

Every repository holds a `CHANGELOG.md` at its root.

```virgil
checks:
  - id: changelog
    file-exists: CHANGELOG.md
```

## Consequences

- Ported from github-toolkit `ghs-repo-scan`; the path is compared ignoring case and presence is all that is judged, not the content.
- `docs/CHANGELOG.md` does not satisfy it.
