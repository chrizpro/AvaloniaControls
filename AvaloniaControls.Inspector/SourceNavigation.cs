using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Markup.Xaml.Diagnostics;

namespace AvaloniaControls.Inspector;

public enum SourceTarget { ControlClass, XamlDeclaration, DataContextClass }
public sealed record SourceLocation(string FilePath, int Line = 1, int Column = 1);
public sealed record SourceResolution(SourceLocation? Location, string? Error);

public sealed class InspectorOptions
{
    /// <summary>Exposes live, read-only inspection of the attached desktop window to a same-user MCP client.</summary>
    public bool EnableMcp { get; init; }
    /// <summary>Allows a configured trace condition to pause execution when a debugger is already attached.</summary>
    public bool PauseDebuggerOnBreakpoint { get; init; }
    /// <summary>Optional providers of application context and explicitly reported dependencies.</summary>
    public IReadOnlyList<IInspectorContextProvider> ContextProviders { get; init; } = [];
    /// <summary>Shared fixture store used by the Network editor and the application's debug HttpClients.</summary>
    public InspectorHttpMocks? HttpMocks { get; init; }
    /// <summary>Additional assemblies to include in the component and asset inventories.</summary>
    public IReadOnlyList<System.Reflection.Assembly> ComponentAssemblies { get; init; } = [];
    /// <summary>
    /// Where the workbench layout and filters are remembered. Defaults to the AVALONIA_INSPECTOR_SETTINGS
    /// environment variable, then to inspector.json in the user's local application data folder.
    /// </summary>
    public string? SettingsPath { get; init; }

    /// <summary>Optional Rider executable (or Unix launcher) path. Otherwise detects running Rider or an executable on PATH.</summary>
    public string? RiderExecutablePath { get; init; }
    /// <summary>Maps a build-time source path to a local file, e.g. after moving a checkout.</summary>
    public Func<string, string?>? ResolveSourcePath { get; init; }
    /// <summary>Optional editor integration. Replaces Rider launching.</summary>
    public Action<SourceLocation>? OpenSource { get; init; }
}

/// <summary>Resolves exact XAML metadata and local C# source from matching portable PDBs.</summary>
public sealed class SourceNavigator
{
    private readonly InspectorOptions _options;
    public SourceNavigator(InspectorOptions? options = null) => _options = options ?? new();

    public SourceResolution Resolve(Control control, SourceTarget target)
    {
        ArgumentNullException.ThrowIfNull(control);
        try
        {
            if (target == SourceTarget.XamlDeclaration)
            {
                var info = XamlSourceInfo.GetXamlSourceInfo(control);
                return info?.SourceUri is { IsFile: true } uri
                    ? Local(uri.LocalPath, info.LineNumber, info.LinePosition)
                    : new(null, "No XAML source location is recorded for this control. Build its XAML project with AvaloniaXamlCreateSourceInfo=true (the Debug default). Code-created controls have no XAML declaration.");
            }
            var type = target == SourceTarget.ControlClass ? control.GetType() : control.DataContext?.GetType();
            if (type == null) return new(null, "This control has no DataContext.");
            return ResolveType(type);
        }
        catch (Exception ex)
        { return new(null, $"Could not read source information: {ex.Message}"); }
    }

    private SourceResolution ResolveType(Type type)
    {
        if (type.IsConstructedGenericType) type = type.GetGenericTypeDefinition();
        var handle = (TypeDefinitionHandle)MetadataTokens.Handle(type.MetadataToken);
        return ResolveSymbols(type.Module, type.FullName,
            (metadata, _) => metadata.GetTypeDefinition(handle).GetMethods(),
            location => FindDeclaration(type, location));
    }

    internal SourceResolution ResolveHandler(MethodInfo method)
    {
        try
        {
            var handle = (MethodDefinitionHandle)MetadataTokens.Handle(method.MetadataToken);
            return ResolveSymbols(method.Module, method.Name, (_, pdb) => HandlerMethods(handle, pdb));
        }
        catch (Exception ex)
        {
            return new(null, $"Could not read handler source information: {ex.Message}");
        }
    }

    private static IEnumerable<MethodDefinitionHandle> HandlerMethods(MethodDefinitionHandle original, MetadataReader pdb)
    {
        yield return original;
        // Async/iterator bodies can keep their sequence points in the generated state machine.
        foreach (var candidate in pdb.MethodDebugInformation)
            if (pdb.GetMethodDebugInformation(candidate).GetStateMachineKickoffMethod() == original)
                yield return MetadataTokens.MethodDefinitionHandle(MetadataTokens.GetRowNumber(candidate));
    }

    private SourceResolution ResolveSymbols(Module module, string? symbol,
        Func<MetadataReader, MetadataReader, IEnumerable<MethodDefinitionHandle>> selectMethods,
        Func<SourceLocation, SourceLocation>? adjust = null)
    {
        var assemblyPath = module.FullyQualifiedName;
        if (!File.Exists(assemblyPath)) return new(null, $"The assembly file for {symbol} is unavailable.");
        using var stream = File.OpenRead(assemblyPath);
        using var pe = new PEReader(stream);
        if (!pe.TryOpenAssociatedPortablePdb(assemblyPath, path => File.Exists(path) ? File.OpenRead(path) : null,
                out var provider, out _) || provider == null)
            return new(null, $"No matching portable PDB is available for {symbol}. Keep its .pdb alongside the assembly, or build with DebugType=embedded.");
        using (provider)
        {
            var pdb = provider.GetMetadataReader();
            var metadata = pe.GetMetadataReader();
            SourceResolution? missing = null;
            foreach (var method in selectMethods(metadata, pdb))
            {
                var debug = pdb.GetMethodDebugInformation(method);
                foreach (var point in debug.GetSequencePoints())
                {
                    if (point.IsHidden) continue;
                    var document = point.Document.IsNil ? debug.Document : point.Document;
                    if (document.IsNil) continue;
                    var path = pdb.GetString(pdb.GetDocument(document).Name);
                    var result = Local(path, point.StartLine, point.StartColumn);
                    if (result.Location is { } location)
                        return adjust == null ? result : new(adjust(location), null);
                    missing ??= result;
                }
            }
            return missing ?? new(null, $"No local source sequence points are available for {symbol}.");
        }
    }

    private SourceResolution Local(string path, int line, int column)
    {
        var local = _options.ResolveSourcePath?.Invoke(path) ?? path;
        return File.Exists(local)
            ? new(new(Path.GetFullPath(local), Math.Max(1, line), Math.Max(1, column)), null)
            : new(null, $"Source file is not available locally: {local}. Configure ResolveSourcePath if the checkout moved. External library sources are not downloaded.");
    }

    private static SourceLocation FindDeclaration(Type type, SourceLocation fallback)
    {
        // PDBs describe executable statements. Prefer a nearby type declaration in that document.
        // If none is found, keep the reliable sequence-point location instead of guessing another file.
        var name = type.Name.Split('`')[0];
        var expression = new Regex(@"^\s*(?:(?:public|private|protected|internal|abstract|sealed|static|partial|new|readonly|ref|unsafe|file)\s+)*(?:class|struct|interface|enum|record(?:\s+(?:class|struct))?)\s+@?" + Regex.Escape(name) + @"\b");
        var lines = File.ReadAllLines(fallback.FilePath);
        for (var i = Math.Min(fallback.Line, lines.Length) - 1; i >= 0; i--)
        {
            var match = expression.Match(lines[i]);
            if (match.Success) return fallback with { Line = i + 1, Column = match.Index + 1 };
        }
        return fallback;
    }

    public bool TryOpen(SourceLocation location, out string? error)
    {
        error = null;
        try
        {
            if (!File.Exists(location.FilePath)) { error = $"Source file no longer exists: {location.FilePath}"; return false; }
            if (_options.OpenSource is { } open) { open(location); return true; }
            var executable = _options.RiderExecutablePath ?? FindRider();
            if (executable == null)
            { error = "Rider was not found. Start Rider, add its bin directory to PATH, or set InspectorOptions.RiderExecutablePath."; return false; }
            using var process = Process.Start(CreateRiderStartInfo(executable, location));
            if (process == null) { error = "Rider could not be started."; return false; }
            return true;
        }
        catch (Exception ex)
        { error = $"Could not open source: {ex.Message}"; return false; }
    }

    public static ProcessStartInfo CreateRiderStartInfo(string executable, SourceLocation location)
    {
        // ArgumentList passes paths as data; no shell commands are built from source paths.
        var info = new ProcessStartInfo(executable) { UseShellExecute = false, CreateNoWindow = true };
        info.ArgumentList.Add("--line"); info.ArgumentList.Add(Math.Max(1, location.Line).ToString(System.Globalization.CultureInfo.InvariantCulture));
        info.ArgumentList.Add("--column"); info.ArgumentList.Add(Math.Max(1, location.Column).ToString(System.Globalization.CultureInfo.InvariantCulture));
        info.ArgumentList.Add(Path.GetFullPath(location.FilePath));
        return info;
    }

    private static string? FindRider()
    {
        foreach (var name in new[] { "rider64", "rider" })
            foreach (var process in Process.GetProcessesByName(name))
                using (process)
                    try
                    {
                        if (process.MainModule?.FileName is { } path && File.Exists(path)) return path;
                    }
                    catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or NotSupportedException) { }
        var names = OperatingSystem.IsWindows() ? new[] { "rider64.exe", "rider.exe" } : new[] { "rider", "rider.sh" };
        foreach (var directory in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
            if (!string.IsNullOrWhiteSpace(directory))
            foreach (var name in names)
            {
                var candidate = Path.Combine(directory.Trim('"'), name);
                if (File.Exists(candidate)) return candidate;
            }
        return null;
    }
}
