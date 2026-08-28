using Xunit;

// Avalonia's headless platform runs everything on a single UI thread, so xUnit's default of running
// test collections in parallel across threads is not safe here.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
