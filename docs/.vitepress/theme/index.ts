import { h } from 'vue'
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
import SectionCards from './components/SectionCards.vue'
import BlogIndex from './components/BlogIndex.vue'
import LatestPosts from './components/LatestPosts.vue'
import PostHeader from './components/PostHeader.vue'

export default {
  extends: DefaultTheme,

  // The post header goes above a page's own heading; it draws nothing unless the page is a blog post.
  Layout: () => h(DefaultTheme.Layout, null, { 'doc-before': () => h(PostHeader) }),

  enhanceApp({ app }) {
    app.component('Example', Example)
    app.component('Figure', Figure)
    app.component('Api', Api)
    app.component('Tokens', Tokens)
    app.component('ComponentIndex', ComponentIndex)
    app.component('SectionCards', SectionCards)
    app.component('BlogIndex', BlogIndex)
    app.component('LatestPosts', LatestPosts)
  },
} satisfies Theme
