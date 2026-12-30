---
name: psw-odrzivost
description: Pregleda izmene jedne grane isključivo sa stanovišta održivosti koda (dupliran kod, predugačke metode i klase, nejasna imena, magični brojevi, mrtav kod, odstupanje od obrazaca, nedostatak komentara) i ispisuje najviše 10 primedbi, obavezne pa predloge. Ne menja kod. Pokreće se samo kada student pozove $psw-odrzivost.
---

# Održivost

Input: whatever the student wrote after `$psw-odrzivost` in the message that invoked this
skill: a branch name, or nothing.

The student finished a change on a branch and wants to know what makes it hard to
maintain before asking a teammate for a review. Report it in one message. What the
student should take from this skill is the eye for these problems, so say what is wrong
and why, and leave the fix to them.

You only read. Never edit, stage, commit, switch branches or push. Never post to GitHub
and never fill in `review_template.md`: review comments are written by the reviewer, as
`docs/protocols/rad-sa-granama.md` requires. If the student asks for the text of a review
comment or of the template, decline in one line.

A false mandatory finding costs more than a missed one: it stops a branch for no reason
and teaches the team to ignore the list. When in doubt, leave the finding out.

## 1. Scope

1. Run `git fetch origin`. If it fails, continue and say in the report that
   `development` may be stale.
2. Resolve the branch: with no input, the current one; otherwise the local branch of that
   name, then `origin/<name>`. A branch missing in both places may already be merged and
   deleted, so look for its merge commit as in step 4. If there is none, print
   `Grana <ime> nije pronađena.` and stop.
3. Take the change from the common ancestor: `git diff origin/development...<branch>`.
   The three dots matter; with two, changes other people merged in the meantime look like
   the student's.
4. If that diff is empty, the branch may be merged already. Find its merge commit `M`
   (`git log origin/development --merges --grep=<name>`, keep only the pull request merge
   whose subject ends in that exact name) and use `git diff M^1...M^2`. Read the files
   as they were at `M^2` with `git show M^2:<path>`, and run every search of step 4 on
   that commit too (`git grep <text> M^2`), not on the working tree.
5. If there is still nothing, print `Grana <ime> nema commit-ovanih izmena u odnosu na
   development, pa nema šta da se pregleda.` and stop. For the current branch, when
   `git status --porcelain` prints something, add that the uncommitted changes were not
   reviewed. Add that line to a normal report too.
6. Leave out generated files: `Persistence/Migrations/`, `package-lock.json`, and
   anything else a tool writes.

## 2. Yardsticks

Read the root `AGENTS.md`, `backend/AGENTS.md` when the change touches `backend/`,
`frontend/AGENTS.md` when it touches `frontend/`, and the READMEs next to the changed
code. For the backend these are what the project means by a pattern; a habit you know
from elsewhere is not one. Do not read knowledge-base lessons.

## 3. Candidates

Read every changed file whole, because a method that grew or a name that no longer fits
shows only in context. Record a candidate only when the problem sits on a line the branch
added or changed, or in a method or class the branch made noticeably worse. Old problems
in a touched file are not reported.

There are seven kinds and no others:

- **Dupliran kod:** the same logic in two places of one module, at least one of them
  added by this branch. Search the module for the other copy; it is rarely in the diff.
- **Predugačka metoda ili klasa:** a method that does several jobs, or a class with
  several reasons to change. Length alone is not the problem: a method that copies twenty
  fields in a row reads fine. Name the jobs and what could be extracted. Do not quote
  metric values; the CI comment "Stanje PR-a" already does.
- **Nejasno ime:** a name that hides or misstates what the thing is.
- **Magični broj:** a literal with a meaning the reader has to guess, or one repeated
  where a change would have to touch every copy.
- **Mrtav kod:** code nobody reaches, or a commented-out block.
- **Odstupanje od obrasca:** the project solves this in one way and the branch in
  another.
- **Nedostaje komentar:** only where the logic is truly non-trivial and the reason cannot
  be read from the code. A comment that repeats the code is not wanted.

## 4. Verify

Check each candidate before it may be shown, and drop it when the check fails.

- **Mrtav kod:** search the whole repository for uses, including Angular templates,
  dependency injection registrations, EF configurations and tests. Something the
  framework calls (a controller action, a constructor EF uses, a handler found by its
  interface, a serialised DTO field) is not dead. Neither is a DTO field the client does
  not use: `frontend/AGENTS.md` wants it mirrored.
- **Dupliran kod:** open both copies and compare them. They must do the same job for the
  same reason, not merely look alike.
- **Odstupanje od obrasca:** find the exact sentence in an `AGENTS.md` or README. If there
  is none, the pattern is only a habit of the surrounding code; name two places that
  follow it, and it can be no more than a suggestion.
- **The rest:** say to yourself what the student would change. If you cannot name it,
  drop the candidate.

Then drop what belongs to someone else or is intended here:

- module boundaries, the layer a business rule belongs in, and anything the architecture
  tests in `backend/Host.Tests` check (`$psw-dizajn` and those tests cover them);
- formatting and style the linter covers, and anything the compiler reports;
- whether requirements are met, bugs, security, performance and test coverage;
- similar code in two different modules. Modules have the same structure on purpose, and
  moving code to the shared kernel is a platform team decision;
- what an `AGENTS.md` asks for explicitly, such as constructors written out in full,
  mirrored DTO types, or seeds and tests written as linear statements.

## 5. Label and order

A finding is **obavezno** only in these three cases:

1. dead or commented-out code the branch added;
2. the same logic repeated within one module, at least one copy added by the branch, when
   someone who changes one copy can easily forget the other and nothing warns them;
3. a violation of a pattern written in an `AGENTS.md` or a README, with that rule named
   in the finding.

For case 2, name to yourself the change that would be forgotten and what would then be
wrong: a new category missing from one of three label tables is mandatory. A repeated
condition, list of values or set of request parameters is mandatory even when it is
short, also when one copy is on the client and the other on the server. The duplication
is a suggestion only when you cannot name such a change, when the compiler forces both
copies to change together (the same projection into a positional record), or when the
copies do nothing but read or convert a single value or read the same form fields. Put
the change you named into the finding's reason.

Everything else is **predlog**, however strongly you feel about it, because the author
may have a reason you cannot see.

Order the mandatory findings first, then the suggestions, each group by how much the
problem will cost the next person who changes the code. One problem that shows in several
places is one finding that lists the places. Show at most 10. Ten is a ceiling and not a
target: three real findings are a better report than ten padded ones.

## 6. Report

One message in Serbian (Latin script, ekavian, addressed as "ti"), with code identifiers
in English, in exactly this shape. Leave out a section that has nothing in it. Make the
numbers and the noun forms agree. The counts of findings in the first line cover all of
them, shown or not; the count of files leaves out the generated ones.

```
Grana <ime>, <n> izmenjenih datoteka: <n> obaveznih primedbi, <n> predloga.

**Obavezno**

1. **<vrsta>**: `<putanja>:<linija>`
   <razlog: šta je problem i zašto otežava održavanje, jedna do dve rečenice>
   Smernica: <pravac ispravke, bez gotovog koda>

**Predlozi**

2. ...

Nije prikazano još <n> primedbi, od toga <n> obaveznih.
<poslednji red>
```

The last line is one of:

- for a branch that is already merged (step 4 of Scope), whatever the findings: `Grana je već
  spojena, pa je ovaj pregled samo informativan.` The code may belong to another team, so
  never tell the student to fix it;
- with mandatory findings: `Sledeće: ispravi obavezne primedbe, commit-uj i ponovo pokreni
  $psw-odrzivost.`
- without them: `Sa stanovišta održivosti grana je spremna za pull request.` Say no more
  than that; this skill did not check requirements, tests or architecture.

With no findings at all, the first line says `nema primedbi` in place of the counts and
is followed by the last line.

The report ends there. Offer no fix and ask nothing. If the student then asks for help
with a finding, or says that one is wrong, look at the code again and answer; when they
are right, say so.
