# ![TemplateDotNetLibrary: Starter template for .NET class libraries][hero]

[![GitHub forks][badge-forks]][link-forks]
[![GitHub stars][badge-stars]][link-stars]
[![GitHub contributors][badge-contributors]][link-contributors]
[![License][badge-license]][link-license]
[![Build][badge-build]][link-build]
[![Quality Gate][badge-quality]][link-quality]
[![Security][badge-security]][link-security]
[![NuGet][badge-nuget]][link-nuget]

<!-- IMPORTANT: All links in this file must be absolute URLs.
     This file is distributed in packages and relative links will not resolve. -->

<!-- Downstream customization: make the H1 caption match the AGENTS.md project-tagline, customize
     docs/images/hero.svg (see its TEMPLATE-DIRECTIVE comments), and run docs/images/render-hero.ps1.
     Keep the Features bullets to 8-15 one-line user-visible capabilities, keep this README short, and put
     reference material (API details, formats, migration notes) in the user guide, linked from Learn More. -->

DEMA Consulting template project for DotNet Libraries, demonstrating best practices for building reusable .NET
libraries.

The diagram below is a placeholder: replace its TODO boxes to show how an application calls your library's
subsystems, which inputs it takes, and which outputs it produces.

![Placeholder architecture diagram: replace the TODO boxes for your application, library subsystems, support units, dependencies, inputs, and outputs with the real ones][architecture]

## Features

Template DotNet Library provides:

- 👋 **Greeting API**: `Demo.DemoMethod` returns a greeting such as `Hello, World!`
- 🏷️ **Custom Prefix**: `new Demo("Hi")` replaces the default `Hello` prefix
- 🔎 **Prefix Property**: `Prefix` reports the prefix an instance uses
- 🛑 **Argument Checks**: Rejects null or empty names and prefixes with standard exceptions
- 💬 **IntelliSense Docs**: XML documentation for every public member ships in the package
- 🐞 **Debuggable**: Symbol package and Source Link let you step into the library source
- 📋 **SBOM Included**: The package carries a software bill of materials
- 🧩 **No Dependencies**: Adds no runtime package dependencies to your application
- 🔄 **Broad Compatibility**: Works in .NET Framework and modern .NET applications
- 🖥️ **Cross-Platform**: Runs on Windows, Linux, and macOS
- 🛡️ **Continuous Compliance**: CI generates evidence using [Continuous Compliance][link-continuous-compliance]

## Installation

Targets .NET Standard 2.0 and .NET 8 or later; tested on .NET Framework 4.8.1 and .NET 8 or later.
Install the library using the .NET CLI:

```bash
dotnet add package DemaConsulting.TemplateDotNetLibrary
```

## Getting Started

```csharp
using TemplateDotNetLibrary;

// Greet with the default "Hello" prefix
var demo = new Demo();
Console.WriteLine(demo.DemoMethod("World")); // Hello, World!

// Greet with a custom prefix
var custom = new Demo("Hi");
Console.WriteLine(custom.DemoMethod("Alice")); // Hi, Alice!
Console.WriteLine(custom.Prefix);              // Hi
```

## Learn More

The [User Guide][link-guide] covers everything else:

- [Basic usage][link-guide-usage]
- [API reference for the `Demo` class][link-guide-api]
- [Examples, including error handling][link-guide-examples]

## Documentation

Generated documentation includes:

- **Build Notes**: Release information and changes
- **User Guide**: Comprehensive usage documentation
- **Code Quality Report**: CodeQL and SonarCloud analysis results
- **Requirements**: Functional and non-functional requirements
- **Requirements Justifications**: Detailed requirement rationale
- **Trace Matrix**: Requirements to test traceability

## Contributing

Contributions are welcome. See [CONTRIBUTING.md][link-contributing] for development setup, coding
standards, and the pull request process.

## License

Copyright (c) DEMA Consulting. Licensed under the MIT License. See [LICENSE][link-license] for details.

By contributing to this project, you agree that your contributions will be licensed under the MIT License.

<!-- Image References -->
[hero]: https://raw.githubusercontent.com/demaconsulting/TemplateDotNetLibrary/main/docs/images/hero.png
[architecture]: https://raw.githubusercontent.com/demaconsulting/TemplateDotNetLibrary/main/docs/images/architecture.png

<!-- Badge References -->
[badge-forks]: https://img.shields.io/github/forks/demaconsulting/TemplateDotNetLibrary?style=plastic
[badge-stars]: https://img.shields.io/github/stars/demaconsulting/TemplateDotNetLibrary?style=plastic
[badge-contributors]: https://img.shields.io/github/contributors/demaconsulting/TemplateDotNetLibrary?style=plastic
[badge-license]: https://img.shields.io/github/license/demaconsulting/TemplateDotNetLibrary?style=plastic
[badge-build]: https://img.shields.io/github/actions/workflow/status/demaconsulting/TemplateDotNetLibrary/build_on_push.yaml?style=plastic
[badge-quality]: https://sonarcloud.io/api/project_badges/measure?project=demaconsulting_TemplateDotNetLibrary&metric=alert_status
[badge-security]: https://sonarcloud.io/api/project_badges/measure?project=demaconsulting_TemplateDotNetLibrary&metric=security_rating
[badge-nuget]: https://img.shields.io/nuget/v/DemaConsulting.TemplateDotNetLibrary?style=plastic

<!-- Link References -->
[link-forks]: https://github.com/demaconsulting/TemplateDotNetLibrary/network/members
[link-stars]: https://github.com/demaconsulting/TemplateDotNetLibrary/stargazers
[link-contributors]: https://github.com/demaconsulting/TemplateDotNetLibrary/graphs/contributors
[link-license]: https://github.com/demaconsulting/TemplateDotNetLibrary/blob/main/LICENSE
[link-build]: https://github.com/demaconsulting/TemplateDotNetLibrary/actions/workflows/build_on_push.yaml
[link-quality]: https://sonarcloud.io/dashboard?id=demaconsulting_TemplateDotNetLibrary
[link-security]: https://sonarcloud.io/dashboard?id=demaconsulting_TemplateDotNetLibrary
[link-nuget]: https://www.nuget.org/packages/DemaConsulting.TemplateDotNetLibrary
[link-continuous-compliance]: https://github.com/demaconsulting/ContinuousCompliance
[link-contributing]: https://github.com/demaconsulting/TemplateDotNetLibrary/blob/main/CONTRIBUTING.md
[link-guide]: https://github.com/demaconsulting/TemplateDotNetLibrary/blob/main/docs/user_guide/introduction.md
[link-guide-usage]: https://github.com/demaconsulting/TemplateDotNetLibrary/blob/main/docs/user_guide/introduction.md#basic-usage
[link-guide-api]: https://github.com/demaconsulting/TemplateDotNetLibrary/blob/main/docs/user_guide/introduction.md#api-reference
[link-guide-examples]: https://github.com/demaconsulting/TemplateDotNetLibrary/blob/main/docs/user_guide/introduction.md#examples
