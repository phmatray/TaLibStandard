---
id: 31
title: Every repository has a CODEOWNERS
status: accepted
date: 2026-12-09
deciders:
- Philippe Matray
tags:
- subject:github
---

# Every repository has a CODEOWNERS

## Context and Problem Statement

Without a `CODEOWNERS`, nobody is asked to review a change by default.

## Decision Outcome

Every repository holds a `CODEOWNERS` at the root, in `.github/` or in `docs/`.

```virgil
checks:
  - id: codeowners
    file-exists: [CODEOWNERS, .github/CODEOWNERS, docs/CODEOWNERS]
```

## Consequences

- Ported from github-toolkit `ghs-repo-scan`; the path is compared ignoring case and presence is all that is judged, not the content.
