# Playwright + C# UI Automation Reference Framework

A small, complete test automation framework showing how I structure UI suites: layered
architecture, configuration that works the same locally and in CI, structured logging,
and failure artifacts you can actually debug from.

It runs against [saucedemo.com](https://www.saucedemo.com), a public demo application.
No employer code, data or test cases are used anywhere in this repository.

![UI Regression](https://github.com/USERNAME/playwright-csharp-reference-framework/actions/workflows/ci.yml/badge.svg)

---

## Why this exists

Most public automation samples are a single file with a hard-coded URL and a `Thread.Sleep`.
This one is meant to show the decisions that matter once a suite has to survive a year of
product churn and run on every pull request:

- **One browser, many contexts.** Launching a browser per test is the single most common
  cause of slow suites. A process-wide browser with a fresh `BrowserContext` per test gives
  full isolation — separate cookies, storage and session — at a fraction of the cost.
- **Locators that survive redesigns.** Role- and label-based locators first, `data-test`
  attributes where the app gives no accessible name, generated CSS class names never.
- **No custom wait helpers.** Playwright locators already auto-wait and retry. Wrapping every
  action in a bespoke `WaitForElement` adds indirection and hides the real failure.
- **Retries are a scalpel, not a policy.** `[Retry]` appears exactly once, on a test with a
  known third-party flake, with a comment saying so. A suite that needs blanket retries has a
  synchronisation bug that retries are hiding.
- **Failures come with evidence.** Every failure writes a full-page screenshot and a Playwright
  trace, and CI uploads both. A red pipeline should be diagnosable without re-running it.

## Layout

```
src/Framework/              Reusable engine - no test knowledge
  Configuration/            Strongly typed settings, JSON + env-var overrides
  Core/BrowserFactory.cs    Process-wide Playwright and Browser lifecycle
  Core/BaseTest.cs          Per-test context, tracing, artifacts on failure
  Pages/BasePage.cs         Navigation and readiness contract for page objects
  Support/Log.cs            Structured logging to console and rolling file

tests/UiTests/              The suite - no browser plumbing
  Pages/                    Page objects, one per screen
  Tests/                    Test fixtures
  GlobalSetUp.cs            Assembly-level teardown (see note below)
  appsettings.json          Defaults, overridable per environment
```

The split is the point. `src/Framework` knows nothing about SauceDemo; `tests/UiTests` knows
nothing about how a browser is launched. Pointing this at a different application means adding
page objects and changing `BaseUrl` — nothing else.

## Running it

```bash
git clone https://github.com/USERNAME/playwright-csharp-reference-framework.git
cd playwright-csharp-reference-framework

dotnet build

# One-time: download the browser binaries
pwsh tests/UiTests/bin/Debug/net8.0/playwright.ps1 install --with-deps

dotnet test
```

Watch it run in a real browser:

```bash
TEST__HEADLESS=false TEST__SLOWMOMS=250 dotnet test
```

Run one category:

```bash
dotnet test --filter TestCategory=Smoke
```

Open the trace from a failure:

```bash
pwsh tests/UiTests/bin/Debug/net8.0/playwright.ps1 show-trace \
  tests/UiTests/bin/Debug/net8.0/artifacts/traces/ValidCredentials_LandOnInventory.zip
```

## Configuration

Resolution order, last wins:

1. `appsettings.json` — committed defaults
2. `appsettings.{TEST_ENV}.json` — per-environment overrides, e.g. `TEST_ENV=ci`
3. Environment variables prefixed `TEST__`

Nesting uses the standard double underscore, so `Credentials.Password` becomes
`TEST__CREDENTIALS__PASSWORD`. That is what keeps real credentials out of the repository —
in CI they come from the GitHub secret store, and the committed file only ever holds the
public SauceDemo demo login.

| Setting | Env var | Default |
|---|---|---|
| BaseUrl | `TEST__BASEURL` | https://www.saucedemo.com |
| Browser | `TEST__BROWSER` | chromium |
| Headless | `TEST__HEADLESS` | true |
| SlowMoMs | `TEST__SLOWMOMS` | 0 |
| TraceOnFailure | `TEST__TRACEONFAILURE` | true |

## CI

`.github/workflows/ci.yml` runs the suite on every push and pull request, plus nightly at
02:00 UTC, across a Chromium and Firefox matrix. NuGet packages are cached, results are
published as TRX, and on failure the traces, screenshots and logs are uploaded as artifacts.

## One design note worth reading

Global teardown lives in `tests/UiTests/GlobalSetUp.cs`, not in `BaseTest`. `[OneTimeTearDown]`
on a base class runs **once per fixture**, so disposing the shared browser there would close it
as soon as the first fixture finished and every later fixture would fail with a closed-browser
error. A `[SetUpFixture]` outside any namespace scope runs exactly once per assembly, which is
the only correct home for disposing a process-wide resource.

This is the kind of bug that passes locally with one test class and fails the moment the suite
grows — which is exactly why it is worth writing down.

## Roadmap

- API test project sharing the same configuration layer, for setting up state via REST rather
  than clicking through the UI
- Allure reporting alongside TRX
- Visual comparison on a small set of critical screens

## Licence

MIT — see [LICENSE](LICENSE).
