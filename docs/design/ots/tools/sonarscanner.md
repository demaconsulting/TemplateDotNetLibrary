## SonarScanner

### Purpose

SonarScanner for .NET (`dotnet-sonarscanner`) submits the static analysis and code coverage of the
build to SonarCloud. It was chosen because it is the scanner SonarCloud provides for .NET builds;
SonarMark then reports the resulting quality gate, issues, and hot-spots in the Code Quality
document.

### Features Used

- Begin step, which configures the build to collect analyzer results and OpenCover coverage files
- End step, which collects the analysis data, uploads it to SonarCloud, and writes a
  `report-task.txt` file that identifies the submitted analysis task

### Integration Pattern

SonarScanner is invoked as a `dotnet tool`. The CI build job runs `dotnet dotnet-sonarscanner begin`
before the build and `end` after the tests, authenticated by the `SONAR_TOKEN` secret. The tool has
no self-validation, so the build job then runs `dotnet fileassert sonarscanner`, which asserts that
`report-task.txt` exists under `.sonarqube/` and names the analysis task, and stores the results as
OTS evidence.
