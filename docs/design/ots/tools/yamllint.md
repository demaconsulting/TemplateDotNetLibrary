## YamlLint

### Purpose

DemaConsulting.YamlLint.Tool lints and auto-fixes the YAML files of the repository (workflows,
requirements, review, and tool configuration). It was chosen because it reads the standard
`.yamllint.yaml` configuration and runs on .NET, so the toolchain needs no Python environment.

### Features Used

- Linting of YAML files against the rules in `.yamllint.yaml` (`dotnet yamllint .`)
- Auto-fix of fixable problems in place with LF line endings (`--fix`)
- Self-validation of the built-in test suite (`--validate --results`)

### Integration Pattern

YamlLint is invoked as a `dotnet tool` (`dotnet yamllint`). `lint.ps1` runs `dotnet yamllint .` and
fails the lint gate on any reported problem; `fix.ps1` runs `dotnet yamllint --fix` on the changed
YAML files, or on the whole repository. The `ignore` globs of `.yamllint.yaml` exclude vendored and
generated YAML in both cases. The CI quality-checks job runs the self-validation and stores
`artifacts/yamllint-self-validation.trx` as OTS evidence.
