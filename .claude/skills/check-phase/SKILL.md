---
name: check-phase
description: Review the work of the current eTeren phase against the application, the specification and the RS II course rules before the phase is closed.
disable-model-invocation: true
---

Review the current phase before it is closed. Do not change code during the review; report first.

1. Read `PROGRESS.md` to find the current phase, then its row in `docs/SPEC.md` section 13.
2. Build and check: `dotnet build backend/eTeren.sln` and `flutter analyze` in each app the phase touched. Report the real output.
3. Use a subagent that has not seen this work to compare the changed files with:
   - the features in `docs/PRIJAVA.md` that belong to this phase (anything missing, anything extra);
   - `docs/RSII_UPUTE.md` sections 2 to 8 and appendix A;
   - `.claude/rules/backend.md` and `.claude/rules/flutter.md`;
   - the mockups for this phase.
4. Search the changed code for: TODO, NotImplementedException, commented-out code, `Console.WriteLine`, `DateTime.Now`, `.Result`, `.Wait()`, `new HttpClient(`, magic numbers for statuses, hard-coded URLs, ports or secrets, list endpoints without paging.
5. Give me in Bosnian:
   - a table: problem, file and line, rule it breaks, proposed fix, ordered by severity;
   - a manual test script for the "Done when" check, step by step, with the accounts from SPEC section 12.
6. Ask which problems to fix. Fix only those, then run step 2 again.
