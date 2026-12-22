---
description: Review the current changes with the api-reviewer agent and report its findings without fixing them. An optional argument names a commit range or a branch to review instead of the uncommitted changes.
---

Review the current changes with the `api-reviewer` agent and report what it finds. Do not fix anything in this run.

Review scope: `$ARGUMENTS`

When the scope is empty, review all uncommitted changes.

1. Determine the changed files for the scope. For uncommitted changes use `git status --short`, `git diff` and `git diff --staged`. For a commit range or branch use `git diff <range> --stat` and `git log <range> --oneline`.
2. State the intent of the change as you understand it.
3. Launch the `api-reviewer` agent as a subagent with the task tool (`subagent_type` `api-reviewer`). Its prompt must contain the scope, the changed files, the intent of the change and anything the user asked for in particular.
4. Wait for the agent to finish. Do not review the same change yourself in parallel.
5. Report the agent's verdict and findings as they are: severity, file and line, the rule, and the evidence. Then stop. Fixes need a separate request.
