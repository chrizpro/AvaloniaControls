import { defineConfig } from 'vitepress'
import fs from 'node:fs'
import path from 'node:path'

/** The blog's posts as sidebar items, newest first, read from each file's front matter. */
function blogPosts() {
  const dir = path.resolve(__dirname, '../blog')

  if (!fs.existsSync(dir)) return []

  return fs.readdirSync(dir)
    .filter(file => file.endsWith('.md') && file !== 'index.md')
    .map(file => {
      const text = fs.readFileSync(path.join(dir, file), 'utf-8')
      const title = /^title:\s*"?(.+?)"?\s*$/m.exec(text)?.[1]
      const date = /^date:\s*(\S+)/m.exec(text)?.[1]
      return { text: title ?? file, link: `/blog/${file.replace(/\.md$/, '')}`, date: date ?? '' }
    })
    .sort((a, b) => b.date.localeCompare(a.date))
    .map(({ text, link }) => ({ text, link }))
}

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
      { text: 'Guide', link: '/guide/getting-started', activeMatch: '/guide/' },
      { text: 'Components', link: '/components/', activeMatch: '/components/' },
      { text: 'Validation', link: '/validation/', activeMatch: '/validation/' },
      { text: 'Recipes', link: '/recipes/', activeMatch: '/recipes/' },
      { text: 'C# API', link: '/csharp/', activeMatch: '/csharp/' },
      { text: 'Release notes', link: '/releases/', activeMatch: '/releases/' },
      { text: 'Blog', link: '/blog/', activeMatch: '/blog/' },
      // This is a separately built Avalonia WASM document under public/, not a VitePress route.
      // The explicit filename prevents the client router and development server from treating it
      // as a missing Markdown page.
      { text: 'Playground', link: '/playground/index.html', target: '_self' },
    ],

    sidebar: {
      '/validation/': [
      {
        text: 'Validation',
        items: [
          { text: 'Overview', link: '/validation/' },
          { text: 'Getting started', link: '/validation/getting-started' },
          { text: 'Coming from VeeValidate', link: '/validation/veevalidate' },
        ],
      },
      {
        text: 'Concepts',
        items: [
          { text: 'Rules', link: '/validation/rules' },
          { text: 'Interaction modes', link: '/validation/modes' },
          { text: 'Messages and styling', link: '/validation/messages' },
          { text: 'Forms', link: '/validation/forms' },
        ],
      },
      {
        text: 'Guides',
        items: [
          { text: 'Supported controls', link: '/validation/controls' },
          { text: 'Fields that depend on each other', link: '/validation/cross-field' },
          { text: 'Asynchronous and server rules', link: '/validation/async' },
          { text: 'Writing your own rules', link: '/validation/custom-rules' },
          { text: 'Testing validation', link: '/validation/testing' },
        ],
      },
      {
        text: 'Examples',
        items: [
          { text: 'A sign-up form', link: '/validation/sign-up-form' },
          { text: 'Settings with unsaved changes', link: '/validation/unsaved-changes' },
        ],
      },
      {
        text: 'API reference',
        items: [
          { text: 'Overview', link: '/validation/api/' },
          { text: 'Validation (attached)', link: '/validation/api/validation' },
          { text: 'Rule classes', link: '/validation/api/rules' },
          { text: 'Form and its companions', link: '/validation/api/form' },
          { text: 'Supporting types', link: '/validation/api/types' },
        ],
      },
      ],

      '/releases/': [
      {
        text: 'Release notes',
        items: [
          { text: 'All releases', link: '/releases/' },
          { text: '0.1.0 — first release', link: '/releases/0.1.0' },
          { text: 'Changelog', link: '/releases/changelog' },
        ],
      },
      {
        text: 'Planning',
        items: [
          { text: 'Compatibility', link: '/releases/compatibility' },
          { text: 'Versioning and upgrading', link: '/releases/versioning' },
          { text: 'Roadmap and known gaps', link: '/releases/roadmap' },
        ],
      },
      ],

      // Built from the posts themselves, newest first, so a new post needs no entry here.
      '/blog/': [
        {
          text: 'Blog',
          items: [
            { text: 'All posts', link: '/blog/' },
            ...blogPosts(),
          ],
        },
      ],

      '/csharp/': [
      {
        text: 'C# API',
        collapsed: false,
        items: [
          { text: 'Overview', link: '/csharp/' },
          { text: 'Code-first setup', link: '/csharp/code-first' },
          { text: 'Control classes', items: [
            { text: 'Button', link: '/csharp/button' },
            { text: 'Dialog', link: '/csharp/dialog' },
          ] },
          { text: 'Supporting types', items: [
            { text: 'Chart data types', link: '/csharp/chart-data' },
            { text: 'KitAdaptive', link: '/csharp/kit-adaptive' },
            { text: 'Markdown helpers', link: '/csharp/markdown' },
          ] },
        ],
      },
      ],

      '/recipes/': [
      {
        text: 'Recipes',
        collapsed: false,
        items: [
          { text: 'All recipes', link: '/recipes/' },
          { text: 'Application patterns', collapsed: false, items: [
            { text: 'Content states', link: '/recipes/content-states' },
            { text: 'MVVM dialog', link: '/recipes/mvvm-dialog' },
            { text: 'Settings form', link: '/recipes/settings-form' },
            { text: 'Touch-friendly layout', link: '/recipes/touch-layout' },
          ] },
          { text: 'Customization patterns', collapsed: false, items: [
            { text: 'Behavior overrides', link: '/recipes/behavior-overrides' },
            { text: 'Control themes', link: '/recipes/control-themes' },
            { text: 'Custom dropdown items', link: '/recipes/custom-items' },
          ] },
        ],
      },
      ],

      '/guide/': [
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
      ],

      '/components/': [
      {
        text: 'Components',
        items: [
          { text: 'All components', link: '/components/' },
          {
            text: 'Forms',
            collapsed: true,
            items: [
              { text: 'Button', link: '/components/button' },
              { text: 'Checkbox', link: '/components/checkbox' },
              { text: 'Chip', link: '/components/chip' },
              { text: 'Color picker', link: '/components/color-picker' },
              { text: 'Date and time fields', link: '/components/date-field' },
              { text: 'Dial', link: '/components/dial' },
              { text: 'Dropdown', link: '/components/dropdown' },
              { text: 'Knob', link: '/components/knob' },
              { text: 'Numeric field', link: '/components/numeric-field' },
              { text: 'Password field', link: '/components/password-field' },
              { text: 'PIN field', link: '/components/pin-field' },
              { text: 'Radio button', link: '/components/radio-button' },
              { text: 'Search bar', link: '/components/search-bar' },
              { text: 'Segmented button', link: '/components/segmented-button' },
              { text: 'Segmented control', link: '/components/segmented-control' },
              { text: 'Slider', link: '/components/slider' },
              { text: 'Stepper', link: '/components/stepper' },
              { text: 'Switch', link: '/components/switch' },
              { text: 'Text area', link: '/components/text-area' },
              { text: 'Text field', link: '/components/text-field' },
            ],
          },
          {
            text: 'Graphs',
            collapsed: true,
            items: [
              { text: 'Area chart', link: '/components/area-chart' },
              { text: 'Bar chart', link: '/components/bar-chart' },
              { text: 'Box plot', link: '/components/box-plot' },
              { text: 'Bubble map', link: '/components/bubble-map' },
              { text: 'Heat map', link: '/components/heat-map' },
              { text: 'Histogram', link: '/components/histogram' },
              { text: 'Line chart', link: '/components/line-chart' },
              { text: 'Pie chart', link: '/components/pie-chart' },
              { text: 'Scatter plot', link: '/components/scatter-plot' },
            ],
          },
          {
            text: 'Mobile',
            collapsed: true,
            items: [
              { text: 'Action sheet', link: '/components/action-sheet' },
              { text: 'Bottom navigation', link: '/components/bottom-navigation' },
              { text: 'Floating action button', link: '/components/floating-action-button' },
              { text: 'Navigation drawer', link: '/components/navigation-drawer' },
              { text: 'Navigation stack', link: '/components/navigation-stack' },
              { text: 'Pager', link: '/components/pager' },
              { text: 'Pull to refresh', link: '/components/pull-to-refresh' },
              { text: 'Sectioned list', link: '/components/sectioned-list' },
              { text: 'Swipe action row', link: '/components/swipe-action-row' },
              { text: 'Tabs', link: '/components/tabs' },
              { text: 'Toast host', link: '/components/toast-host' },
              { text: 'Top app bar', link: '/components/top-app-bar' },
            ],
          },
          {
            text: 'Navigation and collections',
            collapsed: true,
            items: [
              { text: 'Breadcrumb', link: '/components/breadcrumb' },
              { text: 'Context menu', link: '/components/context-menu' },
              { text: 'File upload', link: '/components/file-upload' },
              { text: 'Pick list', link: '/components/pick-list' },
              { text: 'Speed dial', link: '/components/speed-dial' },
              { text: 'Split button', link: '/components/split-button' },
              { text: 'Steps', link: '/components/steps' },
              { text: 'Timeline', link: '/components/timeline' },
              { text: 'Tree', link: '/components/tree' },
            ],
          },
          { text: 'Accordion', link: '/components/accordion' },
          { text: 'Alert', link: '/components/alert' },
          { text: 'Avatar', link: '/components/avatar' },
          { text: 'Badge', link: '/components/badge' },
          { text: 'Card', link: '/components/card' },
          { text: 'Data grid', link: '/components/data-grid' },
          { text: 'Dialog', link: '/components/dialog' },
          { text: 'Divider', link: '/components/divider' },
          { text: 'Empty state', link: '/components/empty-state' },
          { text: 'Expansion panel', link: '/components/expansion-panel' },
          { text: 'Linear progress', link: '/components/linear-progress' },
          { text: 'List', link: '/components/list' },
          { text: 'List item', link: '/components/list-item' },
          { text: 'Page indicator', link: '/components/page-indicator' },
          { text: 'Progress ring', link: '/components/progress-ring' },
          { text: 'Rating', link: '/components/rating' },
          { text: 'Rich text editor', link: '/components/rich-text-editor' },
          { text: 'Settings row', link: '/components/settings-row' },
          { text: 'Sheet', link: '/components/sheet' },
          { text: 'Skeleton', link: '/components/skeleton' },
          { text: 'Snackbar', link: '/components/snackbar' },
          { text: 'Sparkline', link: '/components/sparkline' },
          { text: 'Tooltip', link: '/components/tooltip' },
        ],
      },
      ],
    },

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
