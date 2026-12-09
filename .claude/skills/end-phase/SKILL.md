---
name: end-phase
description: Close the current eTeren phase after the user confirmed it works, update PROGRESS.md and commit.
disable-model-invocation: true
---

Close the current phase. Only run this after I confirmed that the "Done when" check passes.

1. Update `PROGRESS.md`:
   - mark the phase Done in the table and set Current phase to the next one;
   - add decisions made in this phase under Decisions (one line each);
   - update Open issues;
   - replace Last session with today's date, what was done, and the next step.
   Keep the file under 100 lines; shorten old entries if needed.
2. If the phase changed how to run or test the app, update `README.md`.
3. Run `git status`. Make sure `.env`, build folders, `data/` and other ignored files are not staged.
4. Commit everything with a message `Phase N: <phase name>` and a short list of what was added.
5. Give me in Bosnian five to eight questions a professor could ask about this phase at the defence, each with a short answer.
6. Tell me to run `/clear` and then `/start-phase <next>` in a fresh session.
