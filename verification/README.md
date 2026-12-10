# NuGet consumer verification

Open **`AvaloniaControls.Verification.slnx`** at the repository root. This is the manual pre-release
test solution. The original `AvaloniaControls.slnx` (`.sln` is its legacy equivalent) is for
developing the Kit and its documentation playground.

The solutions share the repository, but this solution has its own build properties and package
versions. The shared app references **AvaloniaControls.Kit 0.1.0-local through NuGet**. It has no
project reference to the library, inspector, documentation app, or their themes. Only `FluentTheme`
and the packaged `KitTheme` are registered. All four hosts display the same test pages.

## First run and subsequent package updates

From a PowerShell terminal at the repository root:

```powershell
.\scripts\refresh-verification.ps1 -Run
```

This repacks the local NuGet, refreshes its cache, forces restore in the desktop consumer, rebuilds,
and starts the app. The package version remains `0.1.0-local`; no version edits are needed.
Close the previous running test app before updating. Omit `-Run` to build without launching.
Building only a desktop host does not require mobile workloads.

Once the package is installed, you can edit the consumer examples and run **Verification.Desktop**
directly in Rider. You only need to repack when you change the library.

For the browser host:

```powershell
.\scripts\refresh-verification.ps1 -Platform Browser -Run
```

Or run `dotnet run --project verification/Verification.Browser`. Use the local URL printed by
the browser host. A browser refresh reloads the already-built app; repack and rebuild first when
the library changes. This host is independent of the published documentation site.

For Android, install the .NET Android workload and its SDK, select **Verification.Android** and
an emulator or device in Rider, then deploy/run. `-Platform Android` builds the APK.
For iOS, use a Mac with Xcode and the matching .NET iOS workload (or the IDE's supported Mac
connection), select **Verification.iOS**, and deploy/run on a simulator or device. iOS cannot
be built and run entirely on Windows. No platform build implies that visual behavior passed.

The current Android dependencies emit an SDK warning about 16 KB page-size support in the
transitive SkiaSharp 2.88.9 native libraries. The build succeeds, but compatibility on devices
requiring 16 KB pages remains a platform verification item.
See [known findings](KNOWN-ISSUES.md) for these and observations from the browser startup check.

## Pages and examples

Choose a component, then a property/example. The default filter shows Kit-specific properties
and handwritten integration scenarios. Switch to **Inherited properties** for Avalonia's public
properties, or **All examples** to see both. Searches filter the component list and example list.

Each selection creates a fresh seeded instance. Examples exercise boolean states, every named enum
value, nullable/empty states where supported, and concrete values for other writable properties.
Read-only properties have observation examples with a live value display. Init-only properties
have construction examples. Use the component with keyboard, mouse, and touch; inspect property
changes, named events, and command invocations in the log. Reset reconstructs the selected example.
Toggle the app's light/dark theme and resize the host to check layout.

The **Example code · C#** panel provides syntax highlighting, line numbers, selection, and a
**Copy code** button. Choose **Source file** to see the actual generated component file or
`IntegrationCases.cs`, positioned at the selected case. **Shared setup** and **Sample data**
show the supporting code. The source is embedded at build time, so it is available on every
platform. Edit files in Rider and rebuild to update the examples; editing or executing code
inside the viewer is not supported.

The starting inventory covers 134 exported concrete controls and flyouts, including public
presentation helpers. There are 11,380 public-property entries including inherited properties.
These counts include the same inherited property on multiple components. The pages are generated
**source files**, not a property editor: all assignments are written in C# and can be modified.

Edit:

- **`Verification/Pages/<Component>Cases.cs`**: explicit property assignments and observation cases.
- **`Verification/SampleSetup.cs`**: each component's starting state and its surrounding data.
- **`Verification/SampleData.cs`**: models, templates, commands, chart data, and async-provider samples.
- **`Verification/IntegrationCases.cs`**: handwritten combinations, bindings, and behavior scenarios.
- **`Verification/VerificationView.cs`**: the shared, deliberately plain page-navigation shell.

Individual property examples are a starting point for the manual verification pass. They do not
exhaust every value, property combination, content model, event sequence, or platform-specific
interaction. Public presentation helpers need their normal parent component to exercise their
complete behavior. Read-only collection observation examples show their seeded contents; edit
the setup to test additions/removals and mutations. Add deeper scenarios in `IntegrationCases`
when you find a behavior that needs specific setup. It is intentionally separate from generated
files, so those scenarios survive regeneration.

## Checklists and results

Every component has a Markdown checklist under **`checklists/`**. Every public readable instance
property, including inherited properties, has a row pointing to its editable example file,
with separate Desktop, Browser, Android, and iOS result columns. Indexers and static properties
are not instance properties and are excluded. A checked row means you manually verified the
relevant examples; leaving a row untested is preferable to assuming correctness.

In the app, mark each example **Pass**, **Fail**, **Blocked**, or **Untested** and add notes or an
issue URL. Results are held in the current session; **Export results before closing**. Export
copies a TSV report to the clipboard and also displays selectable report text for platforms
where clipboard access is unavailable. Paste the report into a file or spreadsheet. Update
the Markdown checklists with the reviewed results you want to share in a PR.

## Automated setup and coverage checks

```powershell
dotnet run --project verification/Verification.Checks -c Release
dotnet run --project verification/Verification.Checks -c Release -- --all
```

The first command initializes and lays out the Kit property and integration examples using the
NuGet assembly in a headless host. `--all` also checks the inherited examples. Both compare the
written inventory with the installed package API and fail if a public property has no example.
They also capture the navigation shell at desktop and phone widths under `artifacts/verification`.
These checks find setup/resource errors; they do not mark manual checklist entries as passed.
Use `--component=Button` to focus on a single component.
Use `--all --property=ItemsSource` to check one property across every component that exposes it.

If the installed package adds properties or controls, deliberately regenerate the inventory:

```powershell
dotnet run --project verification/tools/GenerateCases -- verification
```

**This overwrites the generated page files and property checklists.** Commit or preserve your
manual edits and results first. Generation is never run automatically by build or refresh.
The generator fails if it cannot supply a sample for a writable property type; add a concrete
sample expression to its `Expressions` function. Handwritten integration cases remain intact.

To test an official package later, set `KitPackageVersion` in `Directory.Build.props` or pass
`-p:KitPackageVersion=<version>` to restore/build. Then run the coverage checks to confirm the
example inventory still matches that version.
