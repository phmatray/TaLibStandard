---
id: 30
title: Every repository has a .gitattributes
status: accepted
date: 2026-12-09
deciders:
- Philippe Matray
tags:
- subject:github
---

# Every repository has a .gitattributes

## Context and Problem Statement

Without a `.gitattributes`, line endings depend on each contributor's Git settings.

## Decision Outcome

Every repository holds a `.gitattributes` at its root.

```virgil
checks:
  - id: gitattributes
    file-exists: .gitattributes
```

## Consequences

- Ported from github-toolkit `ghs-repo-scan`; the path is compared ignoring case and presence is all that is judged, not the content.
