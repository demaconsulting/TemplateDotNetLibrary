## TextLint Verification

This document provides the verification evidence for the TextLint OTS tool. Requirements for this
OTS tool are defined in the TextLint OTS Software Requirements document.

### Required Functionality

DemaConsulting.TextLint.Tool spell-checks the files configured in `.textlint.yaml` in `lint.ps1`,
the CI merge gate, accepting the technical terms of the configured dictionary.

### Verification Approach

TextLint is verified by its self-validation. The CI quality-checks job runs
`dotnet textlint --validate --results artifacts/textlint-self-validation.trx`, which exercises the
built-in test suite and records the results for ReqStream. The same job then runs `lint.ps1 -All`,
which spell-checks the repository and fails the build on any reported issue.

### Test Scenarios

#### TextLintTool_CheckCleanFile

**Scenario**: TextLint checks a correctly spelled file.

**Expected**: Reports no issue.

**Requirement coverage**: `Template-OTS-TextLint-SpellCheck`.

#### TextLintTool_CheckMisspelling

**Scenario**: TextLint checks a file with a misspelled word.

**Expected**: Reports the misspelled word.

**Requirement coverage**: `Template-OTS-TextLint-SpellCheck`.

#### TextLintTool_CheckSettingsFile

**Scenario**: TextLint runs with a settings file.

**Expected**: Reads and applies the settings file.

**Requirement coverage**: `Template-OTS-TextLint-SpellCheck`.

#### TextLintTool_CheckTechnicalTerms

**Scenario**: TextLint checks a file that uses words of the configured technical-term dictionary.

**Expected**: Accepts the dictionary words.

**Requirement coverage**: `Template-OTS-TextLint-SpellCheck`.

### Requirements Coverage

- **`Template-OTS-TextLint-SpellCheck`**: TextLintTool_CheckCleanFile, TextLintTool_CheckMisspelling,
  TextLintTool_CheckSettingsFile, TextLintTool_CheckTechnicalTerms
