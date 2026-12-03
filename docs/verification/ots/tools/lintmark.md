## LintMark Verification

This document provides the verification evidence for the LintMark OTS tool. Requirements for this
OTS tool are defined in the LintMark OTS Software Requirements document.

### Required Functionality

DemaConsulting.LintMark lints every Markdown file of the repository in `lint.ps1`, the CI merge
gate, and rewrites fixable problems in `fix.ps1`.

### Verification Approach

LintMark is verified by its self-validation. The CI quality-checks job runs
`dotnet lintmark --validate --results artifacts/lintmark-self-validation.trx`, which exercises the
built-in test suite and records the results for ReqStream. The same job then runs `lint.ps1 -All`,
which lints every Markdown file of the repository and fails the build on any finding.

### Test Scenarios

#### LintMark_CleanFileNoFindings

**Scenario**: LintMark lints a clean file.

**Expected**: Reports no finding.

**Requirement coverage**: `Template-OTS-LintMark-Lint`.

#### LintMark_ViolationsReported

**Scenario**: LintMark lints a file with rule violations.

**Expected**: Reports the violations.

**Requirement coverage**: `Template-OTS-LintMark-Lint`.

#### LintMark_ConfigurationHonored

**Scenario**: LintMark lints a file with a configuration file.

**Expected**: Applies the settings of the configuration file.

**Requirement coverage**: `Template-OTS-LintMark-Lint`.

#### LintMark_FixRewritesToCanonicalForm

**Scenario**: LintMark runs in fix mode on a file with fixable problems.

**Expected**: Rewrites the problems to the canonical form.

**Requirement coverage**: `Template-OTS-LintMark-Fix`.

### Requirements Coverage

- **`Template-OTS-LintMark-Lint`**: LintMark_CleanFileNoFindings, LintMark_ViolationsReported,
  LintMark_ConfigurationHonored
- **`Template-OTS-LintMark-Fix`**: LintMark_FixRewritesToCanonicalForm
