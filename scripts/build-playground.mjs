// Publishes the Avalonia WebAssembly playground into docs/public/playground so the static site can
// embed it. Kept out of `docs:build` on purpose: publishing WebAssembly takes minutes, and editing
// prose should not pay for it. Run it when the playground app changes, and in CI before a deploy.
import { execFileSync } from 'node:child_process'
import { cpSync, existsSync, mkdirSync, readdirSync, rmSync, statSync } from 'node:fs'
import { dirname, join } from 'node:path'
import { fileURLToPath } from 'node:url'

const root = join(dirname(fileURLToPath(import.meta.url)), '..')
const staging = join(root, 'artifacts', 'playground-publish')
const destination = join(root, 'docs', 'public', 'playground')

rmSync(staging, { recursive: true, force: true })

execFileSync(
  'dotnet',
  [
    'publish',
    join(root, 'AvaloniaControls.Browser', 'AvaloniaControls.Browser.csproj'),
    '-c', 'Release',
    '-o', staging,
  ],
  { stdio: 'inherit' },
)

const published = join(staging, 'wwwroot')

if (!existsSync(published)) {
  throw new Error(`Expected published output at ${published}`)
}

rmSync(destination, { recursive: true, force: true })
mkdirSync(destination, { recursive: true })
cpSync(published, destination, { recursive: true })

// The publish output ships .br and .gz siblings for every asset. GitHub Pages compresses on the
// fly and never serves them, so they are pure weight in the deploy artifact.
let stripped = 0

for (const file of walk(destination)) {
  if (file.endsWith('.br') || file.endsWith('.gz')) {
    rmSync(file)
    stripped++
  }
}

function* walk(directory) {
  for (const entry of readdirSync(directory)) {
    const path = join(directory, entry)
    yield* statSync(path).isDirectory() ? walk(path) : [path]
  }
}

console.log(`Playground published to ${destination} (${stripped} precompressed files removed)`)
