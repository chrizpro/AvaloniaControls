import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const apiDirectory = path.join(root, 'docs', 'csharp')
const checkOnly = process.argv.includes('--check')

const avalonia = name => `https://api-docs.avaloniaui.net/docs/T_${name.replaceAll('.', '_')}`
const dotnet = name => `https://learn.microsoft.com/dotnet/api/${name.toLowerCase()}?view=net-9.0`

// These are the framework types that occur in the public inheritance chains.
// Kit types are discovered from their API pages below, so new Kit classes do not
// need to be added here.
const external = new Map([
  ['Object', dotnet('System.Object')],
  ['ValueType', dotnet('System.ValueType')],
  ['Enum', dotnet('System.Enum')],
  ['EventArgs', dotnet('System.EventArgs')],
  ['CancelEventArgs', dotnet('System.ComponentModel.CancelEventArgs')],
  ['AvaloniaObject', avalonia('Avalonia.AvaloniaObject')],
  ['Animatable', avalonia('Avalonia.Animation.Animatable')],
  ['AvaloniaList', avalonia('Avalonia.Collections.AvaloniaList_1')],
  ['StyledElement', avalonia('Avalonia.StyledElement')],
  ['Visual', avalonia('Avalonia.Visual')],
  ['Layoutable', avalonia('Avalonia.Layoutable')],
  ['Interactive', avalonia('Avalonia.Interactivity.Interactive')],
  ['InputElement', avalonia('Avalonia.Input.InputElement')],
  ['Control', avalonia('Avalonia.Controls.Control')],
  ['TemplatedControl', avalonia('Avalonia.Controls.Primitives.TemplatedControl')],
  ['ContentControl', avalonia('Avalonia.Controls.ContentControl')],
  ['HeaderedContentControl', avalonia('Avalonia.Controls.HeaderedContentControl')],
  ['ItemsControl', avalonia('Avalonia.Controls.ItemsControl')],
  ['HeaderedItemsControl', avalonia('Avalonia.Controls.HeaderedItemsControl')],
  ['SelectingItemsControl', avalonia('Avalonia.Controls.Primitives.SelectingItemsControl')],
  ['Panel', avalonia('Avalonia.Controls.Panel')],
  ['Button', avalonia('Avalonia.Controls.Button')],
  ['ToggleButton', avalonia('Avalonia.Controls.Primitives.ToggleButton')],
  ['ToggleSwitch', avalonia('Avalonia.Controls.ToggleSwitch')],
  ['CheckBox', avalonia('Avalonia.Controls.CheckBox')],
  ['RadioButton', avalonia('Avalonia.Controls.RadioButton')],
  ['ListBox', avalonia('Avalonia.Controls.ListBox')],
  ['ListBoxItem', avalonia('Avalonia.Controls.ListBoxItem')],
  ['ComboBox', avalonia('Avalonia.Controls.ComboBox')],
  ['TextBox', avalonia('Avalonia.Controls.TextBox')],
  ['TabControl', avalonia('Avalonia.Controls.TabControl')],
  ['TabItem', avalonia('Avalonia.Controls.TabItem')],
  ['TreeView', avalonia('Avalonia.Controls.TreeView')],
  ['TreeViewItem', avalonia('Avalonia.Controls.TreeViewItem')],
  ['RangeBase', avalonia('Avalonia.Controls.Primitives.RangeBase')],
  ['UserControl', avalonia('Avalonia.Controls.UserControl')],
  ['Carousel', avalonia('Avalonia.Controls.Carousel')],
  ['ContextMenu', avalonia('Avalonia.Controls.ContextMenu')],
  ['MenuFlyout', avalonia('Avalonia.Controls.MenuFlyout')],
  ['MenuFlyoutPresenter', avalonia('Avalonia.Controls.MenuFlyoutPresenter')],
  ['MenuItem', avalonia('Avalonia.Controls.MenuItem')],
  ['SplitButton', avalonia('Avalonia.Controls.SplitButton')],
  ['Styles', avalonia('Avalonia.Styling.Styles')],
  ['Avalonia.Controls.Button', avalonia('Avalonia.Controls.Button')],
  ['Avalonia.Controls.Carousel', avalonia('Avalonia.Controls.Carousel')],
  ['Avalonia.Controls.ContextMenu', avalonia('Avalonia.Controls.ContextMenu')],
  ['Avalonia.Controls.MenuFlyout', avalonia('Avalonia.Controls.MenuFlyout')],
  ['Avalonia.Controls.MenuFlyoutPresenter', avalonia('Avalonia.Controls.MenuFlyoutPresenter')],
  ['Avalonia.Controls.MenuItem', avalonia('Avalonia.Controls.MenuItem')],
  ['Avalonia.Controls.SplitButton', avalonia('Avalonia.Controls.SplitButton')],
  ['Avalonia.Controls.CheckBox', avalonia('Avalonia.Controls.CheckBox')],
  ['Avalonia.Controls.RadioButton', avalonia('Avalonia.Controls.RadioButton')],
  ['Avalonia.Controls.Slider', avalonia('Avalonia.Controls.Slider')],
  ['Avalonia.Controls.Primitives.TemplatedControl', avalonia('Avalonia.Controls.Primitives.TemplatedControl')],
  ['CategoryChartBase', 'https://github.com/chrizpro/AvaloniaControls/blob/main/AvaloniaControls.Kit/Controls/CategoryChartBase.cs'],
  ['TrendChartBase', 'https://github.com/chrizpro/AvaloniaControls/blob/main/AvaloniaControls.Kit/Controls/TrendChartBase.cs'],
])

function apiFiles() {
  return fs.readdirSync(apiDirectory, { withFileTypes: true })
    .filter(entry => entry.isFile() && entry.name.endsWith('.md'))
    .map(entry => path.join(apiDirectory, entry.name))
}

function kitTypes(files) {
  const types = new Map()
  for (const file of files) {
    const source = fs.readFileSync(file, 'utf8')
    const match = source.match(/^public (?:abstract |sealed |static )?(?:class|enum|interface|struct|record|delegate) ([A-Za-z][A-Za-z0-9_]*)/m)
    if (match) types.set(match[1], `/csharp/${path.basename(file, '.md')}`)
  }
  return types
}

function destination(type, types) {
  const name = typeName(type)
  return types.get(name) ?? external.get(name)
}

function typeName(type) {
  let plain = type.replaceAll('`', '').trim()
  const linkedLabels = [...plain.matchAll(/\[([^\[\]]+)]\([^)]*\)/g)].map(match => match[1])
  if (linkedLabels.length) return linkedLabels[0]
  // Make the transform idempotent and recover cleanly if an interrupted run
  // has already wrapped a link.
  while (/\[[^\]]+]\([^)]*\)/.test(plain)) plain = plain.replace(/\[([^\]]+)]\([^)]*\)/g, '$1')
  return plain.trim()
}

function link(type, types) {
  const name = typeName(type)
  const url = destination(name, types)
  if (!url) throw new Error(`No API documentation URL is configured for '${name}'.`)
  return `[${name}](${url})`
}

function updateInheritance(source, types) {
  return source.replace(/^(\*\*Inheritance:\*\* )(.+)$/gm, (_, prefix, chain) => {
    const linked = chain.trimEnd().split(' → ').map(type => {
      const name = typeName(type)
      return name === '…' ? '…' : link(name, types)
    }).join(' → ')
    return `${prefix}${linked}`
  })
}

function updateInheritedMembers(source, types) {
  return source.replace(/^From (?:Avalonia's )?(.*): see the documentation for the members it declares\.$/gm,
    (_, type) => `From ${link(type, types)}: see the documentation for the members it declares.`)
}

const files = apiFiles()
const types = kitTypes(files)
let changed = 0

for (const file of files) {
  const source = fs.readFileSync(file, 'utf8')
  let updated = updateInheritance(source, types)
  updated = updateInheritedMembers(updated, types)
  if (updated === source) continue
  if (checkOnly) {
    console.error(`API hierarchy links need updating in: ${path.relative(root, file)}`)
    process.exitCode = 1
    continue
  }
  fs.writeFileSync(file, updated)
  changed++
}

if (!checkOnly) console.log(`Linked API inheritance and inherited-member references in ${changed} documentation files.`)
