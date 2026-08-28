using NUnit.Framework;

// Fixtures run in parallel; isolation comes from a fresh BrowserContext per test.
// Keep this at or below the number of available cores - more workers than cores
// makes tests slower and, worse, makes them flaky by starving timeouts.
[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(4)]
