# Change Log

## 0.1.1

- **Nest under...** with several files selected offers every file in the folder as the parent, not only the selected ones. Symlinked files are listed, and folders in the selection are ignored.
- **Auto-nest** nests dist builds (`app.dist.js`, `app.dist.min.js`) and CSS source maps.
- Applying Auto-nest or nesting under files such as `package.json` no longer hides VS Code's built-in nesting for the same key (`.js.map`, `.d.ts`, compiled `.js`, lock files). Run **Auto-nest** again to repair existing workspaces.

## 0.1.0

Initial release.

- **Nest under...** — pick a parent for one or more selected files from the Explorer context menu.
- **Unnest** — remove exact-name nesting entries for the selected files (workspace and user settings).
- **Auto-nest** — apply the Nestify naming rules (C# interfaces, markdown documentation, minified/bundled JS) as glob patterns.
- **Remove auto-nest rules** — remove exactly the rules Auto-nest added.
- **Toggle file nesting** — flip `explorer.fileNesting.enabled`.
