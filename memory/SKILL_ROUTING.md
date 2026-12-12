# UniChrist Skill Routing & Discovery Protocol

Specialist agents can discover and explicitly read any of the **3,657** installed skills indexed in `memory/SKILL_REGISTRY.json` without modifying or deleting global skills.

## Task-to-Skill Category Routing
| Specialist Agent | Primary Skill Categories | Recommended Explicit `SKILL.md` Reads |
|---|---|---|
| `context-engineer` | `Context_Documentation` | `context-engineering`, `memory-systems`, `spec-driven-development` |
| `university-researcher` | `Context_Documentation` | `deep-research`, `citation-management` |
| `solution-architect` | `Architecture_Backend` | `dotnet-architect`, `architecture-patterns`, `karpathy-simplicity` |
| `uiux-director` | `Frontend_UI_UX` | `taste-skill`, `impeccable-ui`, `emil-kowalski-design`, `ui-ux-pro-max`, `web-design-guidelines` |
| `frontend-engineer` | `Frontend_UI_UX` | `frontend-design`, `ui-a11y`, `responsive-table-scroll-boundaries` |
| `interaction-engineer` | `Frontend_UI_UX`, `Testing_QA` | `ux-flow`, `ux-feedback`, `ui-states` |
| `backend-engineer` | `Architecture_Backend` | `dotnet-backend-patterns`, `api-design-principles` *(Review-only in Phase 1)* |
| `database-architect` | `Database_DBMS` | `mysql`, `database-design`, `sql-optimization-patterns` *(Review-only in Phase 1)* |
| `security-engineer` | `Security_Privacy` | `security-audit`, `security-review`, `wcag-audit-patterns` |
| `qa-engineer` | `Testing_QA` | `playwright-cli`, `webapp-testing`, `e2e-testing-patterns` |
| `visual-qa-engineer` | `Testing_QA`, `Frontend_UI_UX` | `ui-visual-validator`, `ui-review` |
| `academic-compliance` | `Context_Documentation` | `requirements-writing`, `verification-before-completion` |
| `documentation-engineer` | `Context_Documentation` | `documentation-and-adrs`, `mermaid-expert` |
| `independent-critic` | `Testing_QA`, `Security_Privacy` | `code-reviewer`, `anti-ai-auditor`, `independent-review` |

## Priority Explicit Skill Paths (Bypassing System-Prompt Exclusion)

Antigravity's automatic `<skills>` system-prompt block has a platform-enforced context budget, so skills beyond that budget show `Excluded` from auto-injection. **None of those skills are deleted or lost**: all 3,657 skills remain on disk and are indexed in `memory/SKILL_REGISTRY.json`. Specialist agents must load any required skill below explicitly via `read_file` using its exact verified path:

| Skill | Verified `SKILL.md` Path |
|---|---|
| `transitions-dev` | `/home/mayankr/.gemini/config/skills/transitions-dev/SKILL.md` |
| `transitions-polish` | `/home/mayankr/.gemini/config/skills/transitions-polish/SKILL.md` |
| `fix-layout-shift` | `/home/mayankr/.gemini/config/skills/fix-layout-shift/SKILL.md` |
| `extract-design` | `/home/mayankr/.gemini/config/skills/extract-design/SKILL.md` |
| `impeccable` | `/home/mayankr/.gemini/config/skills/impeccable/SKILL.md` |
| `emil-design-eng` | `/home/mayankr/.gemini/config/skills/emil-design-eng/SKILL.md` |
| `apple-design` | `/home/mayankr/.gemini/config/skills/apple-design/SKILL.md` |
| `ui-ux-pro-max` | `/home/mayankr/.gemini/config/skills/ui-ux-pro-max/SKILL.md` |
| `frontend-design` | `/home/mayankr/.gemini/config/skills/frontend-design/SKILL.md` |
| `frontend-architecture` | `/home/mayankr/.gemini/config/skills/frontend-architecture/SKILL.md` |
| `frontend-ui-engineering` | `/home/mayankr/.gemini/config/skills/frontend-ui-engineering/SKILL.md` |
| `ui-motion` | `/home/mayankr/.gemini/config/skills/ui-motion/SKILL.md` |
| `ui-states` | `/home/mayankr/.gemini/config/skills/ui-states/SKILL.md` |
| `ui-diff` | `/home/mayankr/.gemini/config/skills/ui-diff/SKILL.md` |
| `ui-score` | `/home/mayankr/.gemini/config/skills/ui-score/SKILL.md` |
| `baseline-ui` | `/home/mayankr/.gemini/config/skills/baseline-ui/SKILL.md` |
| `dotnet-architect` | `/home/mayankr/.gemini/config/skills/dotnet-architect/SKILL.md` |
| `dotnet-backend-patterns` | `/home/mayankr/.gemini/config/skills/dotnet-backend-patterns/SKILL.md` |
| `mysql` | `/home/mayankr/.gemini/config/skills/mysql/SKILL.md` |
| `database-design` | `/home/mayankr/.gemini/config/skills/database-design/SKILL.md` |
| `playwright-skill` | `/home/mayankr/.gemini/config/skills/playwright-skill/SKILL.md` |
| `security-audit` | `/home/mayankr/Documents/Course Projects/UniChrist/.agents/skills/security-audit/SKILL.md` |
| `security-review` | `/home/mayankr/.gemini/config/skills/security-review/SKILL.md` |
| `systematic-debugging` | `/home/mayankr/.gemini/config/skills/systematic-debugging/SKILL.md` |
| `verification-before-completion` | `/home/mayankr/.gemini/config/skills/verification-before-completion/SKILL.md` |
| `context-engineering` | `/home/mayankr/.gemini/config/skills/context-engineering/SKILL.md` |
| `memory-systems` | `/home/mayankr/.gemini/config/skills/memory-systems/SKILL.md` |
