## YamlLint Verification

This document provides the verification evidence for the YamlLint OTS tool. Requirements for this
OTS tool are defined in the YamlLint OTS Software Requirements document.

### Required Functionality

DemaConsulting.YamlLint.Tool lints every YAML file of the repository in `lint.ps1`, the CI merge
gate, and repairs fixable problems in `fix.ps1`.

### Verification Approach

YamlLint is verified by its self-validation. The CI quality-checks job runs
`dotnet yamllint --validate --results artifacts/yamllint-self-validation.trx`, which exercises the
built-in test suite and records the results for ReqStream. The same job then runs `lint.ps1 -All`,
which lints every YAML file of the repository and fails the build on any reported problem.

### Test Scenarios

#### YamlLintTool_LintDetectsProblems

**Scenario**: YamlLint lints a file with rule violations.

**Expected**: Reports the problems and exits 1.

**Requirement coverage**: `Template-OTS-YamlLint-Lint`.

#### YamlLintTool_LintAcceptsCleanFile

**Scenario**: YamlLint lints a clean file.

**Expected**: Reports nothing and exits 0.

**Requirement coverage**: `Template-OTS-YamlLint-Lint`.

#### YamlLintTool_LintHonorsConfiguration

**Scenario**: YamlLint lints a file with a configuration file that changes the rule levels.

**Expected**: Applies the configured rule levels.

**Requirement coverage**: `Template-OTS-YamlLint-Lint`.

#### YamlLintTool_FixRepairsProblems

**Scenario**: YamlLint runs with `--fix` on a file with fixable problems.

**Expected**: Repairs the problems so the file then lints clean.

**Requirement coverage**: `Template-OTS-YamlLint-Fix`.

### Requirements Coverage

- **`Template-OTS-YamlLint-Lint`**: YamlLintTool_LintDetectsProblems, YamlLintTool_LintAcceptsCleanFile,
  YamlLintTool_LintHonorsConfiguration
- **`Template-OTS-YamlLint-Fix`**: YamlLintTool_FixRepairsProblems
