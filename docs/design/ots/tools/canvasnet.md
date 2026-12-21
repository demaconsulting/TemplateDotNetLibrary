## CanvasNet

### Purpose

DemaConsulting.CanvasNet.Tool draws the pictures of the repository at authoring time: it renders the
SVG source of the README banner (`docs/images/hero.svg`) to the PNG image that the README shows, and
compares a fresh drawing with the committed PNG. The documents of the repository are compiled by
PrintMark, which embeds the CanvasNet drawing library itself, so the CanvasNet command-line tool is
not a part of the document pipeline.

### Features Used

- SVG picture rendering to PNG (`canvasnet render`)
- Image comparison with thresholds (`canvasnet compare`)
- Self-validation of the built-in test suite (`--validate --results`)

### Integration Pattern

CanvasNet is invoked as a `dotnet tool`. `docs/images/render-hero.ps1` runs `dotnet canvasnet render`
to draw the banner, and `dotnet canvasnet compare` to check that the committed banner is current. The
build-docs job runs the self-validation before the first document is compiled and stores
`artifacts/canvasnet-self-validation.trx` as OTS evidence. It then runs
`pwsh docs/images/render-hero.ps1 -Check`, which draws the banner again and fails the build when the committed
`hero.png` differs.
