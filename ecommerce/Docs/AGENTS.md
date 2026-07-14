# Agent instructions

Operating instructions for any AI coding agent (Claude Code, Cursor, Copilot, etc.) working in this repository. This file governs *how* to work; the other `.md` files govern *what* to build.

## Read this first, every session

1. Read `CURRENT_STATUS.md` to see what's already built and what module is next.
2. Read `MODULE_BREAKDOWN.md` to find that module's scope and dependencies.
3. Read only the sections of `PRD.md` / `ARCHITECTURE.md` / `UI_UX.md` relevant to that module — not the whole doc set.

Do not re-read or re-summarize the whole project on every request. Treat `CURRENT_STATUS.md` as the source of truth for what exists; don't assume something is missing just because it's not mentioned in the current prompt, and don't assume something exists that isn't checked off there.

## Build one module at a time

This project is being built module-by-module on purpose, per `MODULE_BREAKDOWN.md` — not generated all at once.

- **Build only the module asked for.** Do not scaffold later modules "while you're at it," even if it seems efficient. If a later module's code would make the current one easier, mention it instead of writing it.
- **Do not modify files outside the current module's scope** unless the module explicitly depends on changing them (e.g., adding a nav link to `_Layout.cshtml` when building a new page is fine; refactoring the cart service while building the Home page is not).
- **Stop at the module's "done when" criterion.** Don't add extra features, alternate designs, or "nice to haves" beyond what the module and its linked doc sections describe.
- When a module is finished and verified, update `CURRENT_STATUS.md` yourself: move it from "Not started"/"In progress" to "Done," and add a dated entry to the Decisions log if any choice was made that isn't already documented elsewhere.

## Don't re-litigate settled decisions

`UI_UX.md`, `ARCHITECTURE.md`, and `PRD.md` reflect decisions already made (e.g., soft sage palette over deep green, singular vs. plural controller naming, session-based cart, order ID + email tracking). Follow them as given. If something in a doc seems wrong or produces a bug, flag it in the response and ask before deviating — don't silently "improve" it.

## Stay inside scope

Per `PROJECT_OVERVIEW.md`, these are explicitly **out of scope** — do not add them even if it seems like good practice:
- Online payment / payment gateway integration
- Deployment or cloud hosting config
- Email/SMS notifications
- Multi-tier admin permissions
- Formal documentation deliverables (UML, written reports)

This is a local-only school project evaluated on code quality and correct business logic, not production-readiness. Don't add auth hardening, rate limiting, logging infrastructure, or cloud-config scaffolding unless a module explicitly calls for it.

## Conventions to follow without re-deriving them

- Controllers: singular on the customer side, plural on the admin side (see `ARCHITECTURE.md` naming conventions)
- Services go in `Services/`, interface + implementation, DI-registered in `Program.cs`
- Never pass EF entities directly to views — use ViewModels
- `Category` entity = "Collection" in UI/PRD language — one model, two names, don't create a separate `Collection` entity
- Use the CSS tokens/palette from `UI_UX.md`; don't introduce new colors ad hoc

## Commands

Add these once confirmed for this environment:

```
dotnet build
dotnet run
dotnet ef database update       # apply migrations + seed data
dotnet ef migrations add <Name> # after entity changes
```

## When something is genuinely ambiguous

If a module's requirements are underspecified in the docs, make the smallest reasonable assumption, implement it, and note the assumption in the response so it can be added to `CURRENT_STATUS.md`'s Decisions log — don't block on it, and don't guess silently.

## Related docs

- `CURRENT_STATUS.md` — what's built, what's next, decisions log
- `MODULE_BREAKDOWN.md` — build order and per-module scope
- `PROJECT_OVERVIEW.md`, `PRD.md`, `ARCHITECTURE.md`, `UI_UX.md` — what to build
