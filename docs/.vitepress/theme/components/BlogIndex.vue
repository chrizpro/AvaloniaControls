<script setup lang="ts">
import { computed, ref } from 'vue'
import { withBase } from 'vitepress'
import { data as posts } from '../posts.data'

// The blog's front page: every post, newest first, with a tag filter. The first post is shown
// larger because it is the one most visitors came for.
const active = ref<string | null>(null)
const tags = computed(() => [...new Set(posts.flatMap(p => p.tags))].sort())
const shown = computed(() => (active.value ? posts.filter(p => p.tags.includes(active.value!)) : posts))

const format = (time: number) =>
  new Date(time).toLocaleDateString('en-GB', { day: 'numeric', month: 'long', year: 'numeric', timeZone: 'UTC' })
</script>

<template>
  <div class="blog-index">
    <div class="blog-index__filter" role="group" aria-label="Filter posts by tag">
      <button type="button" :class="{ on: !active }" :aria-pressed="!active" @click="active = null">All posts · {{ posts.length }}</button>
      <button v-for="tag in tags" :key="tag" type="button" :class="{ on: active === tag }" :aria-pressed="active === tag" @click="active = active === tag ? null : tag">{{ tag }}</button>
    </div>

    <ol class="blog-index__list">
      <li v-for="(post, i) in shown" :key="post.url" :class="{ first: i === 0 && !active }">
        <a :href="withBase(post.url)" class="blog-index__card">
          <div class="blog-index__meta">
            <time :datetime="post.date">{{ format(post.time) }}</time>
            <span aria-hidden="true">·</span>
            <span>{{ post.readingMinutes }} min read</span>
          </div>
          <h2>{{ post.title }}</h2>
          <p>{{ post.description }}</p>
          <ul v-if="post.tags.length" class="blog-index__tags">
            <li v-for="tag in post.tags" :key="tag">{{ tag }}</li>
          </ul>
        </a>
      </li>
    </ol>
  </div>
</template>

<style scoped>
.blog-index { margin-top: 24px; }
.blog-index__filter { display: flex; flex-wrap: wrap; gap: 8px; margin-bottom: 22px; }
.blog-index__filter button { padding: 5px 14px; border: 1px solid var(--vp-c-divider); border-radius: 999px; background: var(--vp-c-bg); color: var(--vp-c-text-2); font: inherit; font-size: 13px; font-weight: 600; cursor: pointer; }
.blog-index__filter button:hover { border-color: var(--kit-brush-primary); color: var(--vp-c-text-1); }
.blog-index__filter button.on { border-color: var(--kit-brush-primary); background: var(--kit-brush-primary-subtle); color: var(--kit-brush-primary-text); }
.blog-index__filter button:focus-visible { outline: 2px solid var(--kit-brush-focus-ring); outline-offset: 2px; }
.blog-index__list { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 16px; margin: 0; padding: 0; list-style: none; }
.blog-index__list li { margin: 0; display: flex; }
.blog-index__list li.first { grid-column: 1 / -1; }
.blog-index__card { display: flex; flex-direction: column; flex: 1; gap: 8px; padding: 20px 22px; border: 1px solid var(--vp-c-divider); border-radius: var(--kit-radius-lg, 14px); background: var(--vp-c-bg-soft); color: var(--vp-c-text-1); text-decoration: none; }
.blog-index__card:hover { border-color: var(--kit-brush-primary); }
.blog-index__card:focus-visible { outline: 2px solid var(--kit-brush-focus-ring); outline-offset: 2px; }
.blog-index__meta { display: flex; gap: 8px; color: var(--vp-c-text-2); font-size: 13px; }
.blog-index__card h2 { margin: 0; padding: 0; border: 0; font-size: 19px; line-height: 1.3; letter-spacing: 0; }
.first .blog-index__card h2 { font-size: 25px; }
.blog-index__card p { flex: 1; margin: 0; color: var(--vp-c-text-2); font-size: 14.5px; line-height: 1.6; }
.blog-index__tags { display: flex; flex-wrap: wrap; gap: 6px; margin: 4px 0 0; padding: 0; list-style: none; }
.blog-index__tags li { padding: 1px 9px; border-radius: 999px; background: var(--kit-brush-primary-subtle); color: var(--kit-brush-primary-text); font-size: 12px; font-weight: 600; }
@media (max-width: 720px) { .blog-index__list { grid-template-columns: 1fr; } }
</style>
