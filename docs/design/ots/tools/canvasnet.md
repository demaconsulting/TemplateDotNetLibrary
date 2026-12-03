## CanvasNet

### Purpose

DemaConsulting.CanvasNet.Tool draws diagrams and pictures for the documentation. It was chosen
because its Pandoc filter renders diagram sources (such as Mermaid or SVG pictures) directly during
the Pandoc conversion, so the compiled documents need no separately rendered images.

### Features Used

- Pandoc filter (`canvasnet pandoc-filter`) that renders diagram blocks and pictures into the HTML
- Self-validation of the built-in test suite (`--validate --results`)

### Integration Pattern

CanvasNet is invoked as a `dotnet tool`. Every document definition lists `docs/filters/canvasnet.lua`
as a Pandoc filter, and that filter starts `canvasnet pandoc-filter` once per document, so each
Pandoc step of the build-docs job uses it. The build-docs job runs the self-validation before the
first document is compiled and stores `artifacts/canvasnet-self-validation.trx` as OTS evidence.
