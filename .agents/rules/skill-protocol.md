---
trigger: always_on
---

# UniChrist — Mandatory Skill Execution Protocol (Every Run)

Because Antigravity's auto-injected `<skills>` block caps at ~20k tokens and marks 3,100+ global skills `Excluded`, all agents MUST bypass that limit on **every run**:

1. **Discover**: Check `memory/SKILL_ROUTING.md` and query `memory/SKILL_REGISTRY.json` (3,657 indexed skills) for every skill relevant to the current task domain (UI/UX, frontend, Razor/MVC, accessibility, security, QA, architecture, DB, docs).
2. **Load Explicitly**: Use `read_file` on the exact `SKILL.md` paths of all relevant skills—including skills marked `Excluded` in the system prompt—before designing, editing, or auditing.
3. **Apply & Verify**: Follow the loaded skills' checklists and standards; never claim a skill was used unless its `SKILL.md` was actually read in that run.
4. **Log**: Append a row to `memory/SKILL_USAGE_LOG.md` recording the task, agent, `SKILL.md` files read, and applied outcome.
