import { dotnet } from './_framework/dotnet.js'

const is_browser = typeof window != "undefined";
if (!is_browser) throw new Error(`Expected to be running in a browser`);

const dotnetRuntime = await dotnet
    .withDiagnosticTracing(false)
    .withApplicationArgumentsFromQuery()
    .create();

const config = dotnetRuntime.getConfig();

await dotnetRuntime.runMain(config.mainAssemblyName, [globalThis.location.href]);


const exports = await dotnetRuntime.getAssemblyExports(config.mainAssemblyName);
const diagnostics = exports.BrowserInspector;
window.addEventListener('popstate', () => diagnostics.OnHistoryChanged(window.location.href));
if (diagnostics.Attach?.()) {
    globalThis.avaloniaInspector = Object.freeze({
        request: request => JSON.parse(diagnostics.Request(JSON.stringify(request))),
    });
}
