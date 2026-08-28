import DefaultTheme from 'vitepress/theme'
import type { Theme } from 'vitepress'

// Generated from the library's own resource dictionaries by
// AvaloniaControls.Kit.Tests/TokenCssExport.cs. The site's palette is a projection of the
// library's, not a copy of it.
import './tokens.generated.css'
import './custom.css'

import Playground from './components/Playground.vue'
import Figure from './components/Figure.vue'
import Api from './components/Api.vue'
import Tokens from './components/Tokens.vue'

export default {
  extends: DefaultTheme,
  enhanceApp({ app }) {
    app.component('Playground', Playground)
    app.component('Figure', Figure)
    app.component('Api', Api)
    app.component('Tokens', Tokens)
  },
} satisfies Theme
