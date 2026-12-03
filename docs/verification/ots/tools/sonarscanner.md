## SonarScanner Verification

This document provides the verification evidence for the SonarScanner OTS tool. Requirements for
this OTS tool are defined in the SonarScanner OTS Software Requirements document.

### Required Functionality

SonarScanner for .NET (`dotnet-sonarscanner`) wraps the CI build and test run and submits the
static analysis and coverage of the build to SonarCloud.

### Verification Approach

SonarScanner has no self-validation, so it is verified by the evidence of its CI run. After the
`dotnet dotnet-sonarscanner end` step, the CI build job runs
`dotnet fileassert --results artifacts/fileassert-sonarscanner-{os}.trx sonarscanner`, which
asserts that the scanner wrote its `report-task.txt` file with the identifier of the analysis task
it submitted to SonarCloud. SonarMark then reports the quality gate of that analysis in the Code
Quality document.

### Test Scenarios

#### SonarScanner_AnalysisSubmitted

**Scenario**: SonarScanner uploads the analysis of the build to SonarCloud.

**Expected**: `.sonarqube/**/report-task.txt` exists and records the submitted task (`ceTaskId=`).

**Requirement coverage**: `Template-OTS-SonarScanner-Analysis`.

### Requirements Coverage

- **`Template-OTS-SonarScanner-Analysis`**: SonarScanner_AnalysisSubmitted
