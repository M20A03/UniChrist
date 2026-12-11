# UniChrist 2.0 — Project Management: COCOMO, Function Points, PERT & Gantt

## 1. COCOMO (Basic Organic Model) Estimation
- **Estimated Delivered Source Instructions**: ~8.5 KLOC (ASP.NET Core C# Controllers, Services, Models, Razor Views, MySQL DDL/Procedures/Triggers/Cursor, CSS/JS).
- **Organic Mode Coefficients**: $a_b = 2.4$, $b_b = 1.05$, $c_b = 2.5$, $d_b = 0.38$.
- **Effort ($E$)**: $E = 2.4 \times (8.5)^{1.05} \approx 22.7\text{ Person-Months}$ (academic equivalent across 3 team members).
- **Development Time ($D$)**: $D = 2.5 \times (22.7)^{0.38} \approx 8.2\text{ Months}$ (compressed into intensive 12-week semester milestones).

## 2. Function Point Analysis (FPA) Summary
| Component | Low | Average | High | Total Weight |
|---|---|---|---|---|
| External Inputs (EI) — Login, Order, Grievance, Parking, Override | 2 | 4 | 1 | 28 |
| External Outputs (EO) — Tokens, SLA Reports, Audit Logs | 1 | 3 | 1 | 22 |
| External Inquiries (EQ) — Faculty Search, OPAC, Slot Status | 2 | 3 | 0 | 18 |
| Internal Logical Files (ILF) — Core MySQL Tables | 4 | 6 | 2 | 118 |
| **Unadjusted Function Points (UFP)** | | | | **186** |

With Value Adjustment Factor $VAF \approx 1.05$, Adjusted Function Points $AFP \approx 195.3$.

## 3. PERT & Gantt Schedule
```mermaid
flowchart LR
    T1["1. Requirements & SRS"] --> T2["2. ERD & Normalization (BCNF)"]
    T2 --> T3["3. MySQL Schema, SPs, Triggers, Cursor"]
    T3 --> T4["4. ASP.NET Core Services & Auth"]
    T4 --> T5["5. Public & 4 Role Portals (Razor)"]
    T5 --> T6["6. Testing, Security & Docs"]
```

| Phase | Milestone | Duration | Owner |
|---|---|---|---|
| Phase 1 | Synopsis, SRS & Stakeholder Analysis | Weeks 1–2 | Full Team |
| Phase 2 | ERD, Functional Dependencies & BCNF Schema | Weeks 3–4 | Mayank & Aslesha |
| Phase 3 | MySQL SPs, Triggers, Views & Cursor | Weeks 5–6 | Mayank |
| Phase 4 | ASP.NET Core MVC Services, Cookie Auth & RBAC | Weeks 7–8 | Mayank & Aadiya |
| Phase 5 | Institutional Public Site & 4 Role Portals | Weeks 9–10 | Aadiya & Aslesha |
| Phase 6 | xUnit Tests, Playwright QA & Final Report | Weeks 11–12 | Full Team |
