<script setup lang="ts">
import { computed, onMounted, onBeforeUnmount } from 'vue'
import { useRoute, useRouter, withBase } from 'vitepress'
import { ordered, categories, extensionCategories } from '../../components'

// A slim bar above each component page: the previous and next component in the sidebar's order, and
// where this one sits in its category. It saves scrolling to the foot of a long page to move on.
// The [ and ] keys do the same, unless the person is typing.
const route = useRoute()
const router = useRouter()

const position = computed(() => {
  const match = /\/components\/([^/.]+?)(?:\.html)?$/.exec(route.path)
  if (!match) return null
  const extension = extensionCategories.some(category => category.items.some(item => item.slug === match[1]))
  const catalog = extension ? extensionCategories : categories
  const items = extension ? catalog.flatMap(category => category.items.map(item => ({ ...item, category: category.text }))) : ordered
  const index = items.findIndex(item => item.slug === match[1])
  if (index < 0) return null
  const current = items[index]
  const category = catalog.find(c => c.text === current.category)!
  return {
    previous: index > 0 ? items[index - 1] : null,
    next: index < items.length - 1 ? items[index + 1] : null,
    category: current.category,
    indexLink: extension ? '/extensions/' : '/components/',
    number: category.items.findIndex(item => item.slug === current.slug) + 1,
    count: category.items.length,
  }
})

function onKey(event: KeyboardEvent) {
  if (!position.value || event.ctrlKey || event.metaKey || event.altKey) return
  const target = event.target as HTMLElement | null
  if (target && (target.isContentEditable || ['INPUT', 'TEXTAREA', 'SELECT'].includes(target.tagName))) return
  const to = event.key === '[' ? position.value.previous : event.key === ']' ? position.value.next : null
  if (to) router.go(withBase(`/components/${to.slug}`))
}

onMounted(() => window.addEventListener('keydown', onKey))
onBeforeUnmount(() => window.removeEventListener('keydown', onKey))
</script>

<template>
  <nav v-if="position" class="component-nav" aria-label="Component navigation">
    <a v-if="position.previous" class="component-nav__link" :href="withBase(`/components/${position.previous.slug}`)" title="Previous component ( [ )" rel="prev">
      <span aria-hidden="true">‹</span> {{ position.previous.text }}
    </a>
    <span v-else class="component-nav__link component-nav__link--none" />
    <a class="component-nav__here" :href="withBase(position.indexLink)" title="Browse section">
      {{ position.category }} · {{ position.number }} of {{ position.count }}
    </a>
    <a v-if="position.next" class="component-nav__link component-nav__link--next" :href="withBase(`/components/${position.next.slug}`)" title="Next component ( ] )" rel="next">
      {{ position.next.text }} <span aria-hidden="true">›</span>
    </a>
    <span v-else class="component-nav__link component-nav__link--none" />
  </nav>
</template>

<style scoped>
.component-nav { display: grid; grid-template-columns: 1fr auto 1fr; align-items: center; gap: 12px; margin: 0 0 14px; padding: 6px 0; border-bottom: 1px solid var(--vp-c-divider); font-size: 13px; }
.component-nav a { text-decoration: none; }
.component-nav__link { min-width: 0; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; color: var(--vp-c-brand-1); font-weight: 600; }
.component-nav__link--next { text-align: right; }
.component-nav__link:hover, .component-nav__here:hover { text-decoration: underline; }
.component-nav__here { color: var(--vp-c-text-2); white-space: nowrap; }
@media (max-width: 520px) { .component-nav { grid-template-columns: 1fr 1fr; } .component-nav__here { grid-column: 1 / -1; grid-row: 2; justify-self: center; } .component-nav__link { padding: 6px 0; } }
</style>
