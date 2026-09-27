import { defineConfig } from 'vitepress'

// The site is served from a GitHub Pages project URL, so everything hangs off /<repo>/.
// DOCS_BASE lets CI pass the repository name in without this file hard-coding it.
const base = process.env.DOCS_BASE ?? '/'

export default defineConfig({
  base,
  title: 'AvaloniaControls.Kit',
  description: 'A cross-platform Avalonia control library built on design tokens.',
  cleanUrls: true,
  lastUpdated: true,

  head: [
    ['link', { rel: 'icon', href: `${base}favicon.svg` }],
  ],

  themeConfig: {
    search: {
      // Local index rather than a hosted service: the whole point of the static pages is that they
      // work without anything else running.
      provider: 'local',
    },

    nav: [
      { text: 'Guide', link: '/guide/getting-started' },
      { text: 'Components', link: '/components/button' },
      { text: 'Playground', link: '/playground/', target: '_self' },
    ],

    sidebar: [
      {
        text: 'Guide',
        items: [
          { text: 'Getting started', link: '/guide/getting-started' },
          { text: 'Theming', link: '/guide/theming' },
          { text: 'Platforms', link: '/guide/platforms' },
          { text: 'Adaptive axis', link: '/guide/adaptive' },
        ],
      },
      {
        text: 'Components',
        items: [
          { text: 'Button', link: '/components/button' },
          { text: 'Checkbox', link: '/components/checkbox' },
          { text: 'Radio button', link: '/components/radio-button' },
          { text: 'Rating', link: '/components/rating' },
          { text: 'Avatar', link: '/components/avatar' },
          { text: 'Alert', link: '/components/alert' },
          { text: 'Text fields', link: '/components/text-field' },
          { text: 'Numeric field', link: '/components/numeric-field' },
          { text: 'Switch', link: '/components/switch' },
          { text: 'Segmented button', link: '/components/segmented-button' },
          { text: 'Card', link: '/components/card' },
          { text: 'Dropdown', link: '/components/dropdown' },
          { text: 'Rich text editor', link: '/components/rich-text-editor' },
          { text: 'Sheet', link: '/components/sheet' },
          { text: 'Slider', link: '/components/slider' },
        ],
      },
    ],

    socialLinks: [
      { icon: 'github', link: 'https://github.com/cbfwilliams/AvaloniaControls' },
    ],

    footer: {
      message: 'Released under the MIT License.',
      copyright: 'Copyright © Christopher Williams',
    },
  },

  vite: {
    server: {
      fs: {
        // The playground build output is copied into docs/public at build time.
        strict: false,
      },
    },
  },
})
