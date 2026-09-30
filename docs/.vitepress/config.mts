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
      { text: 'API design', link: '/guide/api-design' },
      { text: 'Components', link: '/components/button' },
      // This is a separately built Avalonia WASM document under public/, not a VitePress route.
      // The explicit filename prevents the client router and development server from treating it
      // as a missing Markdown page.
      { text: 'Playground', link: '/playground/index.html', target: '_self' },
    ],

    sidebar: [
      {
        text: 'Guide',
        items: [
          { text: 'Getting started', link: '/guide/getting-started' },
          { text: 'API design', link: '/guide/api-design' },
          { text: 'Extending controls', link: '/guide/extending-controls' },
          { text: 'Theming', link: '/guide/theming' },
          { text: 'Platforms', link: '/guide/platforms' },
          { text: 'Adaptive axis', link: '/guide/adaptive' },
        ],
      },
      {
        text: 'Components',
        items: [
          {
            text: 'Forms',
            collapsed: true,
            items: [
              { text: 'Button', link: '/components/button' },
              { text: 'Checkbox', link: '/components/checkbox' },
              { text: 'Radio button', link: '/components/radio-button' },
              { text: 'Text field', link: '/components/text-field' },
              { text: 'Text area', link: '/components/text-area' },
              { text: 'Password field', link: '/components/password-field' },
              { text: 'Search bar', link: '/components/search-bar' },
              { text: 'Numeric field', link: '/components/numeric-field' },
              { text: 'Switch', link: '/components/switch' },
              { text: 'Segmented button', link: '/components/segmented-button' },
              { text: 'Dropdown', link: '/components/dropdown' },
              { text: 'Slider', link: '/components/slider' },
              { text: 'Chip', link: '/components/chip' },
              { text: 'Segmented control', link: '/components/segmented-control' },
              { text: 'Stepper', link: '/components/stepper' },
              { text: 'PIN field', link: '/components/pin-field' },
              { text: 'Date and time fields', link: '/components/date-field' },
              { text: 'Dial', link: '/components/dial' },
              { text: 'Color picker', link: '/components/color-picker' },
            ],
          },
          {
            text: 'Mobile',
            collapsed: true,
            items: [
              { text: 'Top app bar', link: '/components/top-app-bar' },
              { text: 'Bottom navigation', link: '/components/bottom-navigation' },
              { text: 'Floating action button', link: '/components/floating-action-button' },
              { text: 'Swipe action row', link: '/components/swipe-action-row' },
              { text: 'Pull to refresh', link: '/components/pull-to-refresh' },
              { text: 'Navigation stack', link: '/components/navigation-stack' },
              { text: 'Navigation drawer', link: '/components/navigation-drawer' },
              { text: 'Tabs', link: '/components/tabs' },
              { text: 'Pager', link: '/components/pager' },
              { text: 'Action sheet', link: '/components/action-sheet' },
              { text: 'Sectioned list', link: '/components/sectioned-list' },
              { text: 'Toast host', link: '/components/toast-host' },
            ],
          },
          {
            text: 'Graphs',
            collapsed: true,
            items: [
              { text: 'Bar chart', link: '/components/bar-chart' },
              { text: 'Histogram', link: '/components/histogram' },
              { text: 'Line chart', link: '/components/line-chart' },
              { text: 'Pie chart', link: '/components/pie-chart' },
              { text: 'Area chart', link: '/components/area-chart' },
              { text: 'Scatter plot', link: '/components/scatter-plot' },
            ],
          },
          { text: 'Rating', link: '/components/rating' },
          { text: 'Avatar', link: '/components/avatar' },
          { text: 'Alert', link: '/components/alert' },
          { text: 'Snackbar', link: '/components/snackbar' },
          { text: 'Linear progress', link: '/components/linear-progress' },
          { text: 'Tooltip', link: '/components/tooltip' },
          { text: 'List item', link: '/components/list-item' },
          { text: 'Settings row', link: '/components/settings-row' },
          { text: 'Divider', link: '/components/divider' },
          { text: 'Badge', link: '/components/badge' },
          { text: 'Data grid', link: '/components/data-grid' },
          { text: 'Card', link: '/components/card' },
          { text: 'Rich text editor', link: '/components/rich-text-editor' },
          { text: 'Dialog', link: '/components/dialog' },
          { text: 'Sheet', link: '/components/sheet' },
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
