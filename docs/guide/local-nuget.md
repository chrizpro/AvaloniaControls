# Testing a local NuGet package

From a PowerShell terminal in the repository, run:

```powershell
.\scripts\pack-local.ps1
```

This builds **AvaloniaControls.Kit** in Release, creates its `.nupkg` and symbol package,
copies them to `%USERPROFILE%\.nuget\local-feed`, and registers **AvaloniaControls Local**
in your user NuGet configuration. It then builds the desktop playground using the package
instead of the library project and checks the restore result. Requires the .NET 10 SDK.
The inspector is a separate package and is not included in this command.

The feed is where installable packages live. NuGet restores installed packages into its usual
`%USERPROFILE%\.nuget\packages` cache (or your configured `NUGET_PACKAGES` location).
Let NuGet populate that cache during restore.

Every run uses the same local version, currently **`0.1.0-local`**, based on the repository's
base version. It replaces the package in the feed and removes only that ID/version from the
configured global packages cache so the next restore gets the new build. Close a running test
app before repacking if it holds the cached assembly open.
To use a different feed directory, pass `-FeedPath C:\MyNuGetFeed`.

## Install in Rider or another project

In Rider's NuGet tool window, select **AvaloniaControls Local**, enable prerelease packages,
search for **AvaloniaControls.Kit**, and install the version printed by the script.
Refresh the sources or reopen the solution if Rider was open when the source was registered.

Alternatively, in the consuming project's directory, run the install command printed by the script:

```powershell
dotnet add package AvaloniaControls.Kit --version 0.1.0-local
```

Or add this to the `.csproj`, substituting that version:

```xml
<ItemGroup>
  <PackageReference Include="AvaloniaControls.Kit" Version="0.1.0-local" />
</ItemGroup>
```

For a project using central package management, put a `PackageVersion` with that version in
`Directory.Packages.props` and a versionless `PackageReference` in the `.csproj`.
Projects with a `NuGet.Config` that clears inherited sources must add the local feed themselves;
projects using package source mapping must map `AvaloniaControls.Kit` to that source.

After the first installation, keep the same package reference. Repack, then run these commands
in the test solution's directory and launch the app again:

```powershell
dotnet restore --force
dotnet build --no-incremental
```

Refreshing Rider's package list alone does not reload an installed package with the same version.
The script clears the cache configured for its invocation. If the consumer uses a different
`globalPackagesFolder` or `NUGET_PACKAGES`, clear that consumer's
`avaloniacontrols.kit\0.1.0-local` cache directory too before restoring.
Official published packages should get a new version for each release.

Use .NET 10 and Avalonia 11.3.20 or a compatible version. Register the packaged theme in `App.axaml`:

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:kit="https://schemas.avaloniacontrols.dev/kit"
             x:Class="MyApp.App">
  <Application.Styles>
    <FluentTheme />
    <kit:KitTheme />
  </Application.Styles>
</Application>
```

## Two playground workflows

For rapid development, run the desktop playground normally from Rider or the CLI. Its default
project reference picks up library edits when you build:

```powershell
dotnet run --project AvaloniaControls.Desktop
```

To build a new package and launch the same playground against it:

```powershell
.\scripts\pack-local.ps1 -RunPlayground
```

This uses Release, with the library loaded from NuGet, including its compiled XAML and resources.
Check light/dark themes, sizing, interaction, popups, and the controls you changed. The script's
build check verifies package consumption and compilation; visual behavior still needs this run.
The printed `dotnet run` command lets you reopen the same packaged version without packing again.

For the final consumer check, install the package in an app outside this repository using the
instructions above. That also verifies that setup works without this repository's shared build
properties, package versions, or documentation styles. Mobile/browser behavior should be checked
in the corresponding real application as well.

Use `-SkipVerification` for packaging only once you are comfortable with the workflow.
To return to rapid development, run the normal command without `LocalKitPackageVersion`;
its build restores the project reference automatically. Build before using Rider's no-build run
option after switching modes.
