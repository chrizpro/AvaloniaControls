import { defineConfig } from 'vitepress'
import { categories, extensionCategories, allCategories } from './components'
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

const extensionSlugs = extensionCategories.flatMap(category => category.items.map(item => item.slug))
const extensionMatch = extensionSlugs.join('|')

const extensionsSidebar = [
  {
    text: 'Extensions',
    items: [
      { text: 'Overview', link: '/extensions/' },
      { text: 'RichTextEditor', link: '/components/rich-text-editor' },
      { text: 'Graphs', link: '/extensions/graphs', collapsed: true, items:
        extensionCategories.find(category => category.text === 'Graphs')!.items.map(item => ({
          text: item.text, link: `/components/${item.slug}`,
        })),
      },
      { text: 'Validations', link: '/validation/' },
    ],
  },
]

const validationSidebar = [
  {
    text: 'Validation',
    items: [
      { text: 'Overview', link: '/validation/' },
      { text: 'Getting started', link: '/validation/getting-started' },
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
]

export default defineConfig({
  base,
  title: 'AvaloniaControls.Kit',
  description: 'A cross-platform Avalonia control library built on design tokens.',
  cleanUrls: true,
  lastUpdated: true,

  head: [
    ['link', { rel: 'icon', href: `${base}favicon.svg` }],
    // Apply reading preferences before paint; VitePress handles the color-mode bootstrap.
    ['script', {}, `(function(){try{var p=JSON.parse(localStorage.getItem('kit-docs-reading')||'{}');var d=document.documentElement;if(['comfortable','wide'].includes(p.width))d.dataset.readingWidth=p.width;if(['default','large'].includes(p.textSize))d.dataset.textSize=p.textSize}catch(e){}})()`],
  ],

  themeConfig: {
    outline: [2, 3],
    logo: '/favicon.svg',
    siteTitle: 'Avalonia Kit',
    search: {
      // Local index rather than a hosted service: the whole point of the static pages is that they
      // work without anything else running.
      provider: 'local',
      options: {
        // The names people search for are not always the names of the pages: "password" is the Text Field page,
        // "snackbar" the Toast page. Each component's aliases, from components.ts, are added to the text the
        // search indexes for its page, so the site search finds it by any of them.
        _render(src: string, env: { relativePath?: string }, md: { render: (src: string, env: unknown) => string }) {
          const html = md.render(src, env)
          const slug = /^components\/([^/]+)\.md$/.exec(env.relativePath ?? '')?.[1]
          const aliases = allCategories.flatMap(category => category.items).find(item => item.slug === slug)?.aliases
          return aliases?.length ? `${html}<p>Also known as ${aliases.join(', ')}.</p>` : html
        },
      },
    },

    nav: [
      { text: 'Guide', link: '/guide/getting-started', activeMatch: '/guide/' },
      { text: 'Components', link: '/components/', activeMatch: '/components/(?!' + extensionMatch + ')' },
      { text: 'Extensions', link: '/extensions/', activeMatch: '/extensions/|/validation/|/components/(' + extensionMatch + ')' },
      { text: 'Recipes', link: '/recipes/', activeMatch: '/recipes/' },
      { text: 'C# API', link: '/csharp/', activeMatch: '/csharp/' },
      { text: 'Project', activeMatch: '/(blog|releases)/', items: [
        { text: 'Release notes', link: '/releases/' },
        { text: 'Blog', link: '/blog/' },
        { text: 'Roadmap', link: '/releases/roadmap' },
      ] },
      // This is a separately built Avalonia WASM document under public/, not a VitePress route.
      // The explicit filename prevents the client router and development server from treating it
      // as a missing Markdown page.
      { text: 'Playground', link: '/playground/index.html', target: '_self' },
    ],

    sidebar: {
      '/extensions/': extensionsSidebar,
      '/validation/': [...extensionsSidebar, ...validationSidebar],
      ...Object.fromEntries(extensionSlugs.map(slug => [`/components/${slug}`, extensionsSidebar])),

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
          { text: 'Beta manual testing', link: '/releases/beta-testing' },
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
          { text: 'Class index', link: '/csharp/classes', collapsed: true, items: [
            { text: 'AvaloniaControls.Kit.Controls', link: '/csharp/namespaces/controls' },
            { text: 'AvaloniaControls.Kit.Primitives', link: '/csharp/namespaces/primitives' },
            { text: 'AvaloniaControls.Kit.Adaptive', link: '/csharp/namespaces/adaptive' },
            { text: 'AvaloniaControls.Kit.Validation', link: '/csharp/namespaces/validation' },
            { text: 'AvaloniaControls.Kit.Text', link: '/csharp/namespaces/text' },
            { text: 'AvaloniaControls.Kit.Themes', link: '/csharp/namespaces/themes' },
            { text: 'AvaloniaControls.Kit.Converters', link: '/csharp/namespaces/converters' },
          ] },
          { text: 'Control classes', collapsed: true, items: [
            { text: 'Accordion', link: '/csharp/accordion' },
            { text: 'Alert', link: '/csharp/alert' },
            { text: 'Avatar', link: '/csharp/avatar' },
            { text: 'Badge', link: '/csharp/badge' },
            { text: 'Breadcrumb', link: '/csharp/breadcrumb' },
            { text: 'Button', link: '/csharp/button' },
            { text: 'Calendar', link: '/csharp/calendar' },
            { text: 'Card', link: '/csharp/card' },
            { text: 'Carousel', link: '/csharp/carousel' },
            { text: 'CheckBox', link: '/csharp/check-box' },
            { text: 'Chip', link: '/csharp/chip' },
            { text: 'Compare', link: '/csharp/compare' },
            { text: 'DataGridProgressColumn', link: '/csharp/data-grid-progress-column' },
            { text: 'Dialog', link: '/csharp/dialog' },
            { text: 'Divider', link: '/csharp/divider' },
            { text: 'Dropdown', link: '/csharp/dropdown' },
            { text: 'EmptyState', link: '/csharp/empty-state' },
            { text: 'Form', link: '/csharp/form' },
            { text: 'List', link: '/csharp/list' },
            { text: 'ListItem', link: '/csharp/list-item' },
            { text: 'MeterGroup', link: '/csharp/meter-group' },
            { text: 'NumericField', link: '/csharp/numeric-field' },
            { text: 'PageIndicator', link: '/csharp/page-indicator' },
            { text: 'Progress', link: '/csharp/progress' },
            { text: 'RadarChart', link: '/csharp/radar-chart' },
            { text: 'RadioButton', link: '/csharp/radio-button' },
            { text: 'Rating', link: '/csharp/rating' },
            { text: 'SearchBar', link: '/csharp/search-bar' },
            { text: 'Sheet', link: '/csharp/sheet' },
            { text: 'Slider', link: '/csharp/slider' },
            { text: 'SlideToConfirm', link: '/csharp/slide-to-confirm' },
            { text: 'Sparkline', link: '/csharp/sparkline' },
            { text: 'SplitButton', link: '/csharp/split-button' },
            { text: 'Splitter', link: '/csharp/splitter' },
            { text: 'Steps', link: '/csharp/steps' },
            { text: 'Switch', link: '/csharp/switch' },
            { text: 'Tabs', link: '/csharp/tabs' },
            { text: 'TextArea', link: '/csharp/text-area' },
            { text: 'TextField', link: '/csharp/text-field' },
            { text: 'Timeline', link: '/csharp/timeline' },
            { text: 'Tooltip', link: '/csharp/tooltip' },
            { text: 'Tree', link: '/csharp/tree' },
            { text: 'ValidationSummary', link: '/csharp/validation-summary' },
          ] },
          { text: 'Enums and supporting types', collapsed: true, items: [
            { text: 'AccordionVariant', link: '/csharp/accordion-variant' },
            { text: 'ActionSheetInvokedEventArgs', link: '/csharp/action-sheet-invoked-event-args' },
            { text: 'AlertCloseReason', link: '/csharp/alert-close-reason' },
            { text: 'AlertPresentation', link: '/csharp/alert-presentation' },
            { text: 'AlertSeverity', link: '/csharp/alert-severity' },
            { text: 'Appearance', link: '/csharp/appearance' },
            { text: 'AutocompleteSelectionEventArgs', link: '/csharp/autocomplete-selection-event-args' },
            { text: 'AvatarShape', link: '/csharp/avatar-shape' },
            { text: 'AvatarStatus', link: '/csharp/avatar-status' },
            { text: 'BadgeVariant', link: '/csharp/badge-variant' },
            { text: 'BarChartLayout', link: '/csharp/bar-chart-layout' },
            { text: 'BreadcrumbEventArgs', link: '/csharp/breadcrumb-event-args' },
            { text: 'ButtonShape', link: '/csharp/button-shape' },
            { text: 'ButtonVariant', link: '/csharp/button-variant' },
            { text: 'CalendarMarker', link: '/csharp/calendar-marker' },
            { text: 'CardActionsAlignment', link: '/csharp/card-actions-alignment' },
            { text: 'CardMediaPlacement', link: '/csharp/card-media-placement' },
            { text: 'CardVariant', link: '/csharp/card-variant' },
            { text: 'ChartDataItem', link: '/csharp/chart-data-item' },
            { text: 'ChartInterpolation', link: '/csharp/chart-interpolation' },
            { text: 'ChartMarkerShape', link: '/csharp/chart-marker-shape' },
            { text: 'ChartOrientation', link: '/csharp/chart-orientation' },
            { text: 'ChartSeries', link: '/csharp/chart-series' },
            { text: 'ChipVariant', link: '/csharp/chip-variant' },
            { text: 'CompareEventArgs', link: '/csharp/compare-event-args' },
            { text: 'ControlSize', link: '/csharp/control-size' },
            { text: 'DataGridAggregate', link: '/csharp/data-grid-aggregate' },
            { text: 'DataGridCellEditEventArgs', link: '/csharp/data-grid-cell-edit-event-args' },
            { text: 'DataGridColumnGroup', link: '/csharp/data-grid-column-group' },
            { text: 'DataGridEditContext', link: '/csharp/data-grid-edit-context' },
            { text: 'DataGridFrozenPosition', link: '/csharp/data-grid-frozen-position' },
            { text: 'DataGridGroupDescriptor', link: '/csharp/data-grid-group-descriptor' },
            { text: 'DataGridLines', link: '/csharp/data-grid-lines' },
            { text: 'DataGridRowEventArgs', link: '/csharp/data-grid-row-event-args' },
            { text: 'DataGridRowGroup', link: '/csharp/data-grid-row-group' },
            { text: 'DataGridSelectionControl', link: '/csharp/data-grid-selection-control' },
            { text: 'DataGridSelectionMode', link: '/csharp/data-grid-selection-mode' },
            { text: 'DataGridSortDescriptor', link: '/csharp/data-grid-sort-descriptor' },
            { text: 'DataGridSortDirection', link: '/csharp/data-grid-sort-direction' },
            { text: 'DataGridSummaryContext', link: '/csharp/data-grid-summary-context' },
            { text: 'DataGridSummaryRow', link: '/csharp/data-grid-summary-row' },
            { text: 'DataGridSummaryScope', link: '/csharp/data-grid-summary-scope' },
            { text: 'DataViewLayout', link: '/csharp/data-view-layout' },
            { text: 'DateSelectionMode', link: '/csharp/date-selection-mode' },
            { text: 'DialogClosedEventArgs', link: '/csharp/dialog-closed-event-args' },
            { text: 'DialogClosingEventArgs', link: '/csharp/dialog-closing-event-args' },
            { text: 'DialogOpeningEventArgs', link: '/csharp/dialog-opening-event-args' },
            { text: 'DialogPlacement', link: '/csharp/dialog-placement' },
            { text: 'DialogSize', link: '/csharp/dialog-size' },
            { text: 'DropdownPresentation', link: '/csharp/dropdown-presentation' },
            { text: 'DropdownSelectionEventArgs', link: '/csharp/dropdown-selection-event-args' },
            { text: 'FieldVariant', link: '/csharp/field-variant' },
            { text: 'FileRejectedEventArgs', link: '/csharp/file-rejected-event-args' },
            { text: 'FileUploadEntry', link: '/csharp/file-upload-entry' },
            { text: 'FileUploadStatus', link: '/csharp/file-upload-status' },
            { text: 'IconPlacement', link: '/csharp/icon-placement' },
            { text: 'IndexSelectionChangedEventArgs', link: '/csharp/index-selection-changed-event-args' },
            { text: 'ISliderScale', link: '/csharp/i-slider-scale' },
            { text: 'MeterItem', link: '/csharp/meter-item' },
            { text: 'MeterLegendPlacement', link: '/csharp/meter-legend-placement' },
            { text: 'NavigationStackEventArgs', link: '/csharp/navigation-stack-event-args' },
            { text: 'NumericUpdateTrigger', link: '/csharp/numeric-update-trigger' },
            { text: 'NumericValueChangingEventArgs', link: '/csharp/numeric-value-changing-event-args' },
            { text: 'OtpCell', link: '/csharp/otp-cell' },
            { text: 'PickListMovedEventArgs', link: '/csharp/pick-list-moved-event-args' },
            { text: 'ProgressShape', link: '/csharp/progress-shape' },
            { text: 'ProgressVariant', link: '/csharp/progress-variant' },
            { text: 'RadarGridShape', link: '/csharp/radar-grid-shape' },
            { text: 'RangeSelectionEventArgs', link: '/csharp/range-selection-event-args' },
            { text: 'RangeValueCommittedEventArgs', link: '/csharp/range-value-committed-event-args' },
            { text: 'RichTextEditorMode', link: '/csharp/rich-text-editor-mode' },
            { text: 'RichTextTools', link: '/csharp/rich-text-tools' },
            { text: 'SegmentedControlVariant', link: '/csharp/segmented-control-variant' },
            { text: 'SheetClosedEventArgs', link: '/csharp/sheet-closed-event-args' },
            { text: 'SheetClosingEventArgs', link: '/csharp/sheet-closing-event-args' },
            { text: 'SheetDetent', link: '/csharp/sheet-detent' },
            { text: 'SkeletonVariant', link: '/csharp/skeleton-variant' },
            { text: 'SliderOrigin', link: '/csharp/slider-origin' },
            { text: 'SparklineKind', link: '/csharp/sparkline-kind' },
            { text: 'SpeedDialDirection', link: '/csharp/speed-dial-direction' },
            { text: 'SplitterEventArgs', link: '/csharp/splitter-event-args' },
            { text: 'SwipeRevealSide', link: '/csharp/swipe-reveal-side' },
            { text: 'TabActivationMode', link: '/csharp/tab-activation-mode' },
            { text: 'TabsVariant', link: '/csharp/tabs-variant' },
            { text: 'TimelineMode', link: '/csharp/timeline-mode' },
            { text: 'TimelineVariant', link: '/csharp/timeline-variant' },
            { text: 'ToastDismissedEventArgs', link: '/csharp/toast-dismissed-event-args' },
            { text: 'ToastEventArgs', link: '/csharp/toast-event-args' },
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
          { text: 'Desktop inspector', link: '/guide/desktop-inspector' },
          { text: 'API design', link: '/guide/api-design' },
          { text: 'Advanced controls', link: '/guide/advanced-controls' },
          { text: 'Data workflows', link: '/guide/data-workflows' },
          { text: 'Extending controls', link: '/guide/extending-controls' },
          { text: 'Theming', link: '/guide/theming' },
          { text: 'Styling', link: '/guide/styling' },
          { text: 'Platforms', link: '/guide/platforms' },
          { text: 'Adaptive axis', link: '/guide/adaptive' },
        ],
      },
      ],

      '/components/': [
      { text: 'Recent additions', items: [
        { text: 'Tree Selection and Hierarchy', link: '/components/tree-select' },
        { text: 'Tree Grid', link: '/components/tree-grid' },
        { text: 'Data View', link: '/components/data-view' },
        { text: 'Command Palette', link: '/components/command-palette' },
        { text: 'Date, Time and Timestamp Ranges', link: '/components/temporal-ranges' },
        { text: 'Data Paginator', link: '/components/data-paginator' },
        { text: 'Avatar Groups, Badges and Button Groups', link: '/components/composition-helpers' },
        { text: 'Popover', link: '/components/popover' },
      ] },
      {
        text: 'Components',
        items: [
          { text: 'All Components', link: '/components/' },
          ...categories.map(category => ({
            text: category.text,
            collapsed: true,
            items: category.items.map(item => ({ text: item.text, link: `/components/${item.slug}` })),
          })),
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
