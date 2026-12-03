## CanvasNet Verification

This document provides the verification evidence for the CanvasNet OTS tool. Requirements for this
OTS tool are defined in the CanvasNet OTS Software Requirements document.

### Required Functionality

DemaConsulting.CanvasNet.Tool renders the diagram blocks and pictures of the Markdown documents
through its Pandoc filter (`docs/filters/canvasnet.lua`) in every Pandoc step of the build-docs job.

### Verification Approach

CanvasNet is verified by its self-validation. The CI build-docs job runs
`dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx` before the first
document is compiled, which exercises the built-in test suite and records the results for
ReqStream. Every Pandoc step of the job then runs the CanvasNet filter, and FileAssert checks each
generated document.

### Test Scenarios

#### CanvasNetTool_PandocFilter

**Scenario**: CanvasNet runs as a Pandoc filter on a document with a diagram block.

**Expected**: Renders the diagram into the document.

**Requirement coverage**: `Template-OTS-CanvasNet-PandocFilter`.

#### CanvasNetTool_RenderMermaid

**Scenario**: CanvasNet renders a Mermaid diagram.

**Expected**: Produces the rendered image.

**Requirement coverage**: `Template-OTS-CanvasNet-PandocFilter`.

#### CanvasNetTool_RenderSvg

**Scenario**: CanvasNet renders an SVG picture.

**Expected**: Produces the rendered image.

**Requirement coverage**: `Template-OTS-CanvasNet-PandocFilter`.

### Requirements Coverage

- **`Template-OTS-CanvasNet-PandocFilter`**: CanvasNetTool_PandocFilter, CanvasNetTool_RenderMermaid,
  CanvasNetTool_RenderSvg
