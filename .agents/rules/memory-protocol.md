---
trigger: always_on
---

# UniChrist — Permanent Memory & Context Protocol

## Startup Protocol (Every New Task / Conversation)
1. Read `AGENTS.md`.
2. Read `memory/PROJECT_CONTEXT.md`, `memory/USER_REQUIREMENTS.md`, `memory/DECISIONS.md`, `memory/PROGRESS.md`, `memory/KNOWN_ISSUES.md`, and `memory/SESSION_HANDOFF.md`.
3. Read the relevant files in `docs/requirements/` for the current task.
4. Inspect relevant implementation files and `git status` before making changes.

## End-of-Task Protocol
Before finishing any implementation task, update:
- `memory/PROGRESS.md` (phase, completed/remaining work, commit, build/test status)
- `memory/KNOWN_ISSUES.md` (newly discovered or resolved issues)
- `memory/SESSION_HANDOFF.md` (last task, modified files, decisions, exact next action)
- `memory/USER_REQUIREMENTS.md` and `memory/DECISIONS.md` if requirements or decisions changed.

Never store passwords, API keys, or private credentials in `memory/` files.
