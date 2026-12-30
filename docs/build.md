# Readme for future me. How to recompile parts of your code

Setting this up since this is as bare bones of a setup as you can get, and I want it that way.
No Package.json.
All commands run on demand via `npx` so the site folder stays plain HTML, CSS, and JS.

## Prerequisites (one-time install)

```bash
npm install -g sass
```

> Only needed once. After that, `sass` is on your PATH and no `npx` is required for SCSS compilation.

---

## Build CSS (current workflow)

```bash
sass --style compressed index.scss index.css
```

**What this does:**
- Reads `index.scss` (which `@import "tailwind.min.css";` at the top)
- Compiles all custom component classes + Tailwind into a single minified `index.css`
- Output is ~20 KB compressed

> **Note:** Dart Sass does **not** process `@apply` directives. All custom classes in `index.scss` are written as plain CSS (with nested `@media` queries). Tailwind utilities are pulled in via the `@import "tailwind.min.css";` statement, not via `@apply`.

---

## Extract Tailwind CSS (regenerate `tailwind.min.css`)

Only needed when you change the Tailwind config (`tailwind.base.js`) or want to upgrade Tailwind.

```bash
npx -y tailwindcss@3 -c ./tailwind.base.js -i ./tailwind.base.css -o ./tailwind.min.css --minify
```

**Important:** `tailwind.base.js` must include a `content` array pointing at the HTML/JS files so Tailwind generates the utility classes you actually use.

```js
// tailwind.base.js
module.exports = {
  darkMode: 'class',
  content: ['./index.html', './index.js'],
  theme: {
    extend: {
      fontFamily: {
        sans: ['Inter', '-apple-system', 'BlinkMacSystemFont', '"SF Pro Display"', '"SF Pro Text"', 'system-ui', 'sans-serif'],
        mono: ['"JetBrains Mono"', 'ui-monospace', 'SFMono-Regular', 'Menlo', 'monospace']
      },
      colors: {
        obsidian: { 950: '#000000', 900: '#0a0a0c', 850: '#111114', 800: '#16161a' }
      },
      letterSpacing: { tightest: '-0.04em', tighter: '-0.03em' }
    }
  }
}
```

```css
/* tailwind.base.css */
@tailwind base;
@tailwind components;
@tailwind utilities;
```

---

## Minify JS

```bash
npx -y terser index.js -o index.min.js -c -m --module
```

---

## Summary of file roles

| File | Purpose |
|------|---------|
| `tailwind.base.js` | Tailwind 3 config (content paths, theme extensions) |
| `tailwind.base.css` | Tailwind 3 entry point (`@tailwind` directives) |
| `tailwind.min.css` | **Generated** minified Tailwind utilities (committed) |
| `index.scss` | **Source** — imports Tailwind + all custom component classes |
| `index.css` | **Generated** final compressed CSS for production (committed) |
| `index.html` | References `index.css` only (single class per element) |
| `images/` | All SVGs extracted (`frost.svg`, `frost-small.svg`, `github.svg`, `download.svg`, `close.svg`, `minimize.svg`, `maximize.svg`) |

---

## One-command rebuild (CSS only)

```bash
sass --style compressed index.scss index.css
```

That's it. No watchers, no dev server, no `package.json`.