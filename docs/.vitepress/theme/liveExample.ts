import { ref } from 'vue'

/**
 * Which embedded example currently owns the page's one live runtime.
 *
 * Module scope on purpose: `<script setup>` runs per component instance, so a ref declared there
 * would give every example its own copy and the whole point — at most one Avalonia WebAssembly
 * runtime alive per page — would be lost.
 */
export const liveExample = ref<string | null>(null)
