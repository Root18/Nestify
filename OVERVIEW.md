<p align="center">
  <img src="https://raw.githubusercontent.com/Root18/Nestify/main/Nestify/Resources/nestify_icon.png" alt="Nestify logo" width="96" />
</p>


<p align="center">
  <h1 align="center">Nestify for Visual Studio</h1>
</p>

Smart file nesting for **Solution Explorer** in Visual Studio.

Nestify helps keep projects tidy by letting you **nest**, **unnest**, and **auto-nest** related files using practical naming rules.

<p align="center">
  <img src="https://raw.githubusercontent.com/Root18/Nestify/main/Nestify/Resources/nestify_preview.gif" alt="Nestify preview" />
</p>

## Highlights

- **Nest Files** — Manually nest one or multiple selected files under a parent file.
- **Unnest Files** — Quickly remove nesting relationships.
- **Auto-Nest** — Detect and apply parent-child relationships automatically.

## Built-in Auto-Nest Rules

- C# interface nesting (`UserService.cs` → `IUserService.cs`)
- JavaScript bundle nesting (`app.bundle.js` → `app.js`)
- JavaScript minified bundle nesting (`app.bundle.min.js` → `app.bundle.js`)
- JavaScript minified nesting (`app.min.js` → `app.js`)
- JavaScript dist nesting (`app.dist.js` → `app.js`, `app.dist.min.js` → `app.dist.js`)
- JavaScript nesting in ASP.NET Web Site projects, applied automatically
- Source map nesting (`app.min.js.map` → `app.min.js`)
- Markdown documentation nesting (`ClassName.md` → `ClassName.cs`; also pairs with `.vb`, `.ts`, `.tsx`, `.js`, `.jsx`)

Nesting never changes a file's build action, and Solution Explorer updates immediately. Legacy (non-SDK) projects need a reload after *unnesting*, which Nestify offers to do for you.

## Supported File Types

`.cs` `.vb` `.fs` `.js` `.jsx` `.ts` `.tsx` `.mjs` `.mts` `.cjs` `.cts` `.vue` `.css` `.scss` `.less` `.html` `.htm` `.json` `.xml` `.config` `.resx` `.xaml` `.razor` `.cshtml` `.md` `.map`

Images: `.ico` `.cur` `.png` `.apng` `.jpg` `.jpeg` `.jfif` `.gif` `.bmp` `.tif` `.tiff` `.svg` `.webp` `.avif` `.jxl` `.heic` `.heif`

## Compatibility

- Visual Studio **Community / Professional / Enterprise** (17.0+), amd64 and arm64
- .NET Framework **4.7.2**

## Links

- Source: https://github.com/Root18/Nestify
- Support: https://github.com/Root18/Nestify/blob/main/SUPPORT.md
- Issues: https://github.com/Root18/Nestify/issues
