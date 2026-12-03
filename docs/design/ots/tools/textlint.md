## TextLint

### Purpose

DemaConsulting.TextLint.Tool spell-checks the documentation, configuration, and source files of the
repository. It was chosen because it accepts a project dictionary of technical terms and runs on
.NET alongside the other pipeline tools, so spelling errors do not reach the release documents.

### Features Used

- Spell checking of the files selected by the `files` globs of `.textlint.yaml`
- Technical-term dictionary from the `words` list of `.textlint.yaml`
- Self-validation of the built-in test suite (`--validate --results`)

### Integration Pattern

TextLint is invoked as a `dotnet tool` (`dotnet textlint`). `lint.ps1` runs it with the settings of
`.textlint.yaml` and fails the lint gate on any reported issue. The CI quality-checks job runs the
self-validation and stores `artifacts/textlint-self-validation.trx` as OTS evidence.
