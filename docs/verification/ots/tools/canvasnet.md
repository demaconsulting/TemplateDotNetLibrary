## CanvasNet Verification

This document provides the verification evidence for the CanvasNet OTS tool. Requirements for this
OTS tool are defined in the CanvasNet OTS Software Requirements document.

### Required Functionality

DemaConsulting.CanvasNet.Tool renders SVG drawings (such as the README banner) to PNG images and
compares images, which `docs/images/render-hero.ps1` uses to draw the README banner and to check
that the committed banner is current.

### Verification Approach

CanvasNet is verified by its self-validation. The CI build-docs job runs
`dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx` before the first
document is compiled, which exercises the built-in test suite and records the results for
ReqStream. The job then runs `pwsh docs/images/render-hero.ps1 -Check`, which uses the render and compare
features on the real banner: it draws `docs/images/hero.svg` again and compares it with the committed
`hero.png`, failing the build when they differ. A passing job is evidence that both features work against
the repository's own drawing.

### Test Scenarios

#### CanvasNetTool_RenderSvg

**Scenario**: Self-validation renders a drawing to SVG.

**Expected**: A valid SVG is written.

**Requirement coverage**: `Template-OTS-CanvasNet`.

#### CanvasNetTool_RenderPng

**Scenario**: Self-validation renders a drawing to PNG.

**Expected**: A valid PNG image is written.

**Requirement coverage**: `Template-OTS-CanvasNet`.

#### CanvasNetTool_Compare

**Scenario**: Self-validation compares two images against thresholds.

**Expected**: Identical images pass and different images are reported with their differences.

**Requirement coverage**: `Template-OTS-CanvasNet`.

### Requirements Coverage

- **`Template-OTS-CanvasNet`**: CanvasNetTool_RenderSvg, CanvasNetTool_RenderPng, CanvasNetTool_Compare
