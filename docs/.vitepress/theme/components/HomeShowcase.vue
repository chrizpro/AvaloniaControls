<script setup lang="ts">
import { onBeforeUnmount, ref } from 'vue'
import { withBase } from 'vitepress'

const selected = ref(0)
const copied = ref(false)
const copyFailed = ref(false)
let feedbackTimer: ReturnType<typeof setTimeout> | undefined
onBeforeUnmount(() => clearTimeout(feedbackTimer))
const examples = [
  { name: 'Buttons', image: 'button-emphasis', link: 'button', caption: 'The right emphasis for every action.', code: '<kit:Button Content="Save changes" Variant="Filled" />' },
  { name: 'Cards', image: 'card-surfaces', link: 'card', caption: 'A surface for whatever your app needs.', code: '<kit:Card Title="Quarterly report" Variant="Outlined" />' },
  { name: 'Charts', image: 'fig-line-chart', link: 'line-chart', caption: 'Bring your data into the conversation.', code: '<kit:LineChart Values="{Binding WeeklyActiveUsers}" />' },
]
const paths = [
  { title: 'Explore the controls', text: 'Forms, navigation, feedback, and data visualization. Find the piece your app needs.', link: '/components/', icon: 'M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z' },
  { title: 'Build a complete feature', text: 'Connect controls with validation, MVVM dialogs, and practical application recipes.', link: '/recipes/', icon: 'M4 4h16v16H4zM8 9l3 3-3 3M13 15h4' },
  { title: 'Make it your own', text: 'Design tokens, replaceable templates, and focused hooks. Keep the behavior; shape the experience.', link: '/guide/theming', icon: 'M4 6h16M4 12h16M4 18h16M9 3v6M15 9v6M9 15v6' },
]
async function copyInstall() {
  try {
    await navigator.clipboard.writeText('dotnet add package AvaloniaControls.Kit')
    copied.value = true
    copyFailed.value = false
  } catch { copyFailed.value = true }
  clearTimeout(feedbackTimer)
  feedbackTimer = setTimeout(() => { copied.value = false; copyFailed.value = false }, 3000)
}
</script>

<template>
  <section class="kit-home-hero" aria-labeledby="kit-home-title">
    <div class="kit-home-intro">
      <p class="kit-home-platforms">Built for Avalonia <span>Desktop / Mobile / WebAssembly</span></p>
      <h1 id="kit-home-title">Your app.<br/>Every screen.<br/>Still Avalonia.</h1>
      <p class="kit-home-description">Thoughtful controls with bindable state, useful methods, and room to make them yours. One token-driven library, from a desktop window to a phone.</p>
      <div class="kit-home-actions">
        <a class="kit-home-primary" :href="withBase('/guide/getting-started')">Start building</a>
        <a class="kit-home-secondary" :href="withBase('/components/')">Browse components</a>
      </div>
      <div class="kit-install">
        <code>dotnet add package AvaloniaControls.Kit</code>
        <button type="button" :aria-label="copied ? 'Install command copied' : 'Copy install command'" @click="copyInstall">
          <svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7"><path v-if="copied" d="m5 12 4 4L19 6"/><template v-else><rect x="8" y="8" width="12" height="12" rx="2"/><path d="M16 8V4H4v12h4"/></template></svg>
        </button>
      </div>
      <span class="kit-copy-status" role="status">{{ copied ? 'Copied to clipboard.' : copyFailed ? 'Select the command to copy it manually.' : '' }}</span>
    </div>
    <div class="kit-workbench">
      <div class="kit-workbench__header"><span class="kit-workbench__mark" aria-hidden="true">K</span><strong>A closer look</strong><a :href="withBase('/playground/index.html')">Open playground ↗</a></div>
      <div class="kit-workbench__tabs" aria-label="Preview a control family">
        <button v-for="(example, index) in examples" :key="example.name" type="button" :aria-pressed="selected === index" @click="selected = index">{{ example.name }}</button>
      </div>
      <div class="kit-workbench__preview">
        <img class="kit-preview-light" :src="withBase(`/snapshots/${examples[selected].image}-light.png`)" :alt="`${examples[selected].name} rendered by AvaloniaControls.Kit in light mode`" width="800" height="500"/>
        <img class="kit-preview-dark" :src="withBase(`/snapshots/${examples[selected].image}-dark.png`)" :alt="`${examples[selected].name} rendered by AvaloniaControls.Kit in dark mode`" width="800" height="500"/>
      </div>
      <div class="kit-workbench__caption"><span>{{ examples[selected].caption }}</span><a :href="withBase(`/components/${examples[selected].link}`)">View guide ↗</a></div>
      <div class="kit-workbench__code"><span>XAML</span><code>{{ examples[selected].code }}</code></div>
      <p class="kit-workbench__note"><span aria-hidden="true">●</span> Real controls, rendered by the test suite.</p>
    </div>
  </section>
  <nav class="kit-home-paths" aria-label="Find your way into the documentation">
    <a v-for="path in paths" :key="path.link" :href="withBase(path.link)">
      <svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path :d="path.icon"/></svg>
      <strong>{{ path.title }}</strong><p>{{ path.text }}</p>
    </a>
  </nav>
</template>
