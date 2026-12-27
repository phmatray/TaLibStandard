---
id: 38
title: Run CI locally with local-ci
status: accepted
date: 2026-12-09
deciders:
- Philippe Matray
tags:
- subject:ci
---

# Run CI locally with local-ci

## Context and Problem Statement

Every repository has a pull request workflow (ADR 0007), and every push to find out whether it is green spends GitHub Actions minutes. [local-ci](https://github.com/Atypical-Consulting/local-ci) runs the same `.github/workflows` on the machine with nektos/act, with the workflow YAML as the only pipeline, and its `act_drift.py` says when the local files no longer match the workflows.

## Decision Outcome

Every repository is set up with local-ci wherever act can run its workflows: it commits an `.actrc` mapping each `runs-on` label to an image, and its `.gitignore` ignores `.secrets`. A repository with nothing act can run (only macOS or Windows jobs, or only OIDC publishing) is added to a `scope: except:` list in this block.

```virgil
checks:
  - id: actrc
    file-exists: .actrc
  - id: act-secrets-ignored
    file-matches: { file: .gitignore, pattern: '^/?\.secrets\s*$' }
```

## Consequences

- Fix by running the local-ci skill in the repository (*"set up local CI for this repo"*); it writes `.actrc`, `.github/act/<event>.json` and the `.gitignore` line.
- Virgil only sees that the files exist; whether they still match the workflows is `act_drift.py`'s job, run locally.
- The GitHub workflows stay: branch protection, required checks and automerge read only GitHub's checks. local-ci never changes a trigger.
- A repository with no workflow already fails ADR 0007 and fails this one too, until it has a workflow to run.
