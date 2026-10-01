import DefaultTheme from 'vitepress/theme'
import type { Theme } from 'vitepress'

// Generated from the library's own resource dictionaries by
// AvaloniaControls.Kit.Tests/TokenCssExport.cs. The site's palette is a projection of the
// library's, not a copy of it.
import './tokens.generated.css'
import './custom.css'

import Example from './components/Example.vue'
import Figure from './components/Figure.vue'
import Api from './components/Api.vue'
import Tokens from './components/Tokens.vue'
import ComponentIndex from './components/ComponentIndex.vue'

export default {
  extends: DefaultTheme,
  enhanceApp({ app }) {
    app.component('Example', Example)
    app.component('Figure', Figure)
    app.component('Api', Api)
    app.component('Tokens', Tokens)
    app.component('ComponentIndex', ComponentIndex)
  },
} satisfies Theme
