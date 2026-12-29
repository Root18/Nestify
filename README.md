<p align="center">
  <img src="Nestify/Resources/nestify_icon.png" alt="Nestify logo" width="128" />
</p>

# Nestify

A Visual Studio extension that brings smart file nesting to Solution Explorer. Nest, unnest, and auto-nest files based on naming conventions — keeping your projects tidy and navigable. Supports Community, Professional, and Enterprise editions.

<p align="center">
  <img src="Nestify/Resources/nestify_preview.gif" alt="Nestify demo" />
</p>

## Features

- **Nest Files** — Manually nest one or more selected files under any file in the same folder using a picker dialog.
- **Unnest Files** — Remove nesting and restore files to the top level. Only files that are actually nested are touched.
- **Auto-Nest** — Automatically detect parent–child relationships using built-in rules:
  - C# implementations nest under their interfaces (`UserService.cs` → `IUserService.cs`)
  - Minified/bundled JS files nest under their source (`app.min.js` → `app.js`, `app.bundle.js` → `app.js`, `app.bundle.min.js` → `app.bundle.js`)
  - Dist builds and source maps nest level by level (`app.dist.js` → `app.js`, `app.dist.min.js` → `app.dist.js`, `app.dist.min.js.map` → `app.dist.min.js`)
  - ASP.NET Web Site projects (no project file) get these JavaScript rules automatically; manual nesting is not available there
  - Markdown documentation nests under the matching code file (`UserService.md` → `UserService.cs`; also `.vb`, `.ts`, `.tsx`, `.js`, `.jsx`)

Nesting never changes a file's build action or other item metadata, and Solution Explorer reflects it immediately. Unnesting is immediate in SDK-style projects; legacy (non-SDK) projects redraw the tree only after a reload, which Nestify offers to do for you.

## Supported File Types

`.cs` `.vb` `.fs` `.js` `.jsx` `.ts` `.tsx` `.mjs` `.mts` `.cjs` `.cts` `.vue` `.css` `.scss` `.less` `.html` `.htm` `.json` `.xml` `.config` `.resx` `.xaml` `.razor` `.cshtml` `.md` `.map`

Images: `.ico` `.cur` `.png` `.apng` `.jpg` `.jpeg` `.jfif` `.gif` `.bmp` `.tif` `.tiff` `.svg` `.webp` `.avif` `.jxl` `.heic` `.heif`

## Requirements

| Requirement    | Version                                      |
| -------------- | -------------------------------------------- |
| Visual Studio  | 2022 or later (17.0+) Community, Professional, or Enterprise — amd64 and arm64 |
| .NET Framework | 4.7.2                                        |

## Installation

Download and install the Nestify extension from the latest release.

## Usage

1. Right-click one or more files in **Solution Explorer**.
2. Choose one of the Nestify commands from the context menu:
   - **Nestify: Nest under...** — pick a parent file from the dialog.
   - **Nestify: Unnest** — remove the nesting relationship.
   - **Nestify: Auto-nest** — let Nestify find parents automatically based on naming rules.

To use Auto-nest, first enable it once via **Nestify: Enable Auto-nest** in the project node's context menu — the Auto-nest command then appears on project, folder, and file nodes.

## Nestify for VS Code

A companion extension for **Visual Studio Code** lives in [`vscode-extension/`](vscode-extension/). It brings the same workflow — **Nest under...**, **Unnest**, and **Auto-nest** with the same naming rules — to VS Code's native Explorer file nesting, writing plain `explorer.fileNesting.patterns` settings that work for teammates even without the extension. See its [README](vscode-extension/README.md) for details.

## Contributing

Contributions are welcome! Please read the [Contributing Guide](CONTRIBUTING.md) before submitting a pull request.

## Project Structure

| Project | Description |
| --- | --- |
| `Nestify` | Visual Studio extension (VSIX) — targets .NET Framework 4.7.2 |
| `Nestify.Tests` | Unit tests (MSTest) — targets .NET Framework 4.7.2 |
| `vscode-extension` | Nestify for VS Code (TypeScript) — builds with `npm run compile`, tests with `npm test` |

Run the tests with:

```bash
dotnet test Nestify.Tests\Nestify.Tests.csproj
```

## Code of Conduct

This project follows the [Contributor Covenant Code of Conduct](CODE_OF_CONDUCT.md). By participating, you are expected to uphold this code.

## Security

To report a vulnerability, please see [SECURITY.md](SECURITY.md).

## Support

Need help? Check out [SUPPORT.md](SUPPORT.md) for available resources.

## License

This project is licensed under the [MIT License](LICENSE).

## Sponsor

If you find Nestify useful, consider supporting its development:

<a href="https://github.com/sponsors/Root18" target="_blank">
  <img src="https://img.shields.io/badge/Sponsor-❤-ea4aaa?style=for-the-badge&logo=githubsponsors&logoColor=white"
       alt="GitHub Sponsors" height="41">
</a>

<a href="https://www.buymeacoffee.com/iroot18" target="_blank">
  <img src="https://cdn.buymeacoffee.com/buttons/default-orange.png"
       alt="Buy Me A Coffee" height="41" width="174">
</a>
