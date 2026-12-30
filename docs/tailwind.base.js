module.exports = {
      darkMode: 'class',
      content: ['./index.html', './index.js'],
      theme: {
        extend: {
          fontFamily: {
            sans: ['Inter', '-apple-system', 'BlinkMacSystemFont', '"SF Pro Display"', '"SF Pro Text"', 'system-ui', 'sans-serif'],
            mono: ['"JetBrains Mono"', 'ui-monospace', 'SFMono-Regular', 'Menlo', 'monospace'],
          },
          colors: {
            obsidian: {
              950: '#000000',
              900: '#0a0a0c',
              850: '#111114',
              800: '#16161a',
            },
          },
          letterSpacing: {
            tightest: '-0.04em',
            tighter: '-0.03em',
          },
        },
      },
    };