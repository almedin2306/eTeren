---
name: start-phase
description: Start an eTeren development phase from SPEC section 13. Use when the user types /start-phase with a phase number.
disable-model-invocation: true
argument-hint: [phase-number]
---

Start phase $ARGUMENTS of eTeren.

1. Read `PROGRESS.md`. If the previous phase is not marked Done, stop and tell me what is still open.
2. Read the row for phase $ARGUMENTS in `docs/SPEC.md` section 13, and every SPEC section and `docs/PRIJAVA.md` part that this phase touches.
3. If the phase has screens, open each mockup listed for it in the mockup map in `CLAUDE.md` with the Read tool and describe in two or three lines what each screen contains.
4. Look at the current code that this phase builds on.
5. Write the plan in Bosnian:
   - the goal and the "Done when" check, word for word;
   - the files you will create or change;
   - numbered steps in the order API and service, desktop, mobile, seed data, manual test;
   - assumptions, and anything in SPEC or PRIJAVA that is unclear or conflicting.
6. Mark the phase In progress in `PROGRESS.md`.
7. Wait for my OK before writing code.
