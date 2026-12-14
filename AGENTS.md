# Agent instructions

- Always use the ponytail skill in full mode.
- TECHNICAL_SPECIFICATION.md is the source of truth.
- Mandatory requirements take precedence over simplification.
- Follow KISS and YAGNI principles.
- Avoid excessive testing, refactoring and overengineering.
- Do not implement features outside the specification.

## Git and GitHub workflow

- Use GitHub CLI (`gh`) for GitHub operations.
- Follow Conventional Commits 1.0.0.
- Write commit messages, issue titles and branch names in English.
- Use the `<type>(<scope>): <description>` format for commits and issue titles.
- Use the `<type>/<issue-number>-<short-description>` format for branches when needed.
- Each issue must contain a description, acceptance criteria
  and dependencies, if any.
- Keep commits atomic and logically consistent.
- Reference the corresponding issue in commit messages.
- Use `Closes #N` only when all acceptance criteria are satisfied.
- Move issues to In Progress before starting implementation.
- Move issues to Done only after implementation and verification
  are complete and changes are integrated into the default branch.
- Do not close incomplete or unverified issues.
- Do not commit unrelated changes or Unity-generated files.
- Do not force push or rewrite Git history without explicit permission.
- Avoid unnecessary branches, pull requests and workflow automation.
- Keep Git and GitHub operations simple and proportionate
  to the project size.

  ## Branching strategy

- Keep the main branch stable and functional.
- Use one working branch per GitHub issue.
- Create branches from the latest main.
- Use the <type>/<issue-number>-<short-description> naming convention.
- Work on one issue at a time.
- Merge changes into main only after meeting the acceptance criteria
  and completing the necessary checks.
- Push changes and delete merged working branches.
- Do not create pull requests unless explicitly requested.
- Do not introduce Git Flow, develop, release or other permanent branches.
- Do not force push or rewrite Git history.
- Stop and report merge conflicts that cannot be safely resolved.
