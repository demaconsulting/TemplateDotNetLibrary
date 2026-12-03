## LintMark

### Purpose

DemaConsulting.LintMark lints and auto-fixes the Markdown files of the repository. It was chosen so
that the documentation compiled into the release documents keeps a consistent structure and
formatting, with fixable problems repaired automatically.

### Features Used

- Linting of Markdown files against the rules in `.lintmark.yaml`
- Auto-fix that rewrites fixable problems to the canonical form in place
- Self-validation of the built-in test suite (`--validate --results`)

### Integration Pattern

LintMark is invoked as a `dotnet tool` (`dotnet lintmark`). `lint.ps1` runs it and fails the lint
gate on any finding; `fix.ps1` runs it in fix mode on the changed Markdown files, or on the whole
repository. The CI quality-checks job runs the self-validation and stores
`artifacts/lintmark-self-validation.trx` as OTS evidence.
