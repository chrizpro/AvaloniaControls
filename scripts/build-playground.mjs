// Publishes the Avalonia WebAssembly playground into docs/public/playground so the static site can
// embed it. Kept out of `docs:build` on purpose: publishing WebAssembly takes minutes, and editing
// prose should not pay for it. Run it when the playground app changes, and in CI before a deploy.
import { execFileSync } from 'node:child_process'
import { createHash } from 'node:crypto'
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs'
import { dirname, join } from 'node:path'
import { fileURLToPath } from 'node:url'

const root = join(dirname(fileURLToPath(import.meta.url)), '..')
const staging = join(root, 'artifacts', 'playground-publish')
const destination = join(root, 'docs', 'public', 'playground')

// The code samples shown under examples that do not generate their own are the ones in the docs.
execFileSync('node', [join(root, 'scripts', 'build-example-code.mjs')], { stdio: 'inherit' })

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

// `main.js` and `dotnet.js` are deliberately stable filenames, while the runtime assets they select
// are fingerprinted. Without a version on these two bootstrap requests, a cached older loader can
// ask a freshly deployed site for runtime filenames that no longer exist and the .NET startup loop
// waits forever on `wasm-instantiate`.
const version = createHash('sha256')
  .update(readFileSync(join(destination, '_framework', 'dotnet.js')))
  .digest('hex')
  .slice(0, 12)
const main = join(destination, 'main.js')
writeFileSync(main, readFileSync(main, 'utf8').replace('./_framework/dotnet.js', `./_framework/dotnet.js?v=${version}`))
const index = join(destination, 'index.html')
writeFileSync(index, readFileSync(index, 'utf8').replace('./main.js', `./main.js?v=${version}`))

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
