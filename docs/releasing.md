# Building, checking, and releasing the package

### .NET 11 release 0.12.0

All six packages ship `net10.0` and `net11.0` assets at the same version.
Builds and samples use the .NET 11 SDK. Validate both target frameworks against
the exact package artifacts before publishing. Publication still requires
explicit approval with the disclosure that live Jev compatibility is unverified.

### Microsoft.Extensions.AI decision adapter release 0.11.0

Version 0.11.0 adds experimental `AsIDecisionClient()` support with
Microsoft.Extensions.AI 11.1.0, an offline-capable typed decision sample,
and focused adapter tests. All six packages use the same release version.
The maintainer approved publication with the disclosure that live Jev
compatibility remains unverified. Offline results are not evidence of
production readiness.

### Decisions release 0.9.0

The maintainer requested publication of 0.9.0 and stated that Jev works.
This is not independent live-test evidence; live Jev compatibility remains
unverified by this repository's opt-in suite. Version 0.9.0 adds the Foundry
Local provider and dependency upgrades while retaining tentative early-access
disclosures. Publication requires the existing protected manual workflow.

### Foundry initialization release 0.8.0

The maintainer authorized tentative **0.8.0** publication on November 3, 2026,
after successful builds and tests. The new public constructors justify a minor
version. All four package versions remain synchronized.

This release adds endpoint-first Foundry initialization with explicit
deployment and credential selection. Recognized Foundry project endpoints
resolve to the resource-scoped SystemOne route; Azure OpenAI Decisions rejects
them while preserving its existing resource-root and custom URL handling.
The options and caller-managed transport APIs remain supported.

All four **0.8.0** packages and adjacent symbols were published by the existing
protected [trusted-publishing workflow](https://github.com/elbruno/ElBruno.AI.Decisions/actions/runs/41660481306)
on November 3, 2026, from immutable commit
`dc46fc812629723ea2f20ab785bd73ae29a67780`. Both Linux and Windows release
validation passed. Exact-version restores from public NuGet, offline consumer
execution, and matching validated assembly hashes passed for every package.
The [0.8.0 release](https://github.com/elbruno/ElBruno.AI.Decisions/releases/tag/v0.8.0)
contains the original validated packages and symbols.

Local validation passed 615 tests, all offline samples, formatting, and the
coverage gates (99.68% lines and 98.69% branches for Jev). Five live tests
remained opt-in and skipped. Offline endpoint tests and package-consumer checks
do not add new live service verification. Live Jev compatibility remains
unverified, and the tentative early-access notice remains required.

### Previous 0.7.0 publication

The **0.7.0** package family was verified from public NuGet
by [publication run 40374040985](https://github.com/elbruno/ElBruno.AI.Decisions/actions/runs/40374040985)
on October 26, 2026. All four packages passed exact-version public-feed
restore/consumer checks against the validated release artifacts after indexing.
The [0.7.0 release](https://github.com/elbruno/ElBruno.AI.Decisions/releases/tag/v0.7.0)
includes the package and symbol artifacts and is marked tentative early access.
An additional standalone consumer restored the exact Foundry 0.7.0 package
from nuget.org and compiled and ran both sample 12 offline modes without any
project references.

Version 0.6.3 previously introduced provider-reported token usage across the
shared decision results. That API remains available in 0.7.0.

### Foundry release 0.7.0

The additive Azure OpenAI Decisions API is released as minor version
**0.7.0**, rather than republishing an immutable package version.
It adds `FoundryDecisionApi.OpenAIDecisions`, typed `DecideAsync` batches,
text/image input, question-level refusals, and optional model/usage metadata.
Microsoft-Decision-1 keeps its default SystemOne contract.
Both contracts passed live Azure CLI/Entra source checks on October 26, 2026;
see [the precise scope](testing.md#live-foundry-test).

The release integrates the existing 0.6.3 token-usage changes from `main`,
preserving that public API for all providers and for the OpenAI convenience
methods. The shared version, four package installation examples, changelog,
and exact-version release policy are updated together. The maintainer
authorized publication on October 26, 2026. The tentative early-access notice
remains because live Jev compatibility is unverified.

Build and validate all four synchronized packages from an immutable release
commit, run both sample 12 offline modes, and use the existing protected
trusted-publishing workflow. A source smoke test is not a substitute
for public-feed package/consumer verification.

### Previous 0.6.2 validation

Version `0.6.2` of all four packages was published and verified from the public
NuGet feed on October 10, 2026 (UTC), including an exact-version consumer restore
against the validated release artifacts. See the successful
[publication workflow](https://github.com/elbruno/ElBruno.AI.Decisions/actions/runs/38012730953).
Each NuGet page now displays its package-specific README.
Foundry Choice, Score and Assess were also smoke-tested live with API-key
authentication. Published Ollama `0.6.2` passed a live `nimble` smoke test on
Ollama `0.35.1` on October 13, 2026. Other Ollama models/versions and live Jev
compatibility remain unverified. See [validation scope and results](testing.md#live-ollama-smoke-test).

The release contains four packages: `ElBruno.AI.Decisions`,
`ElBruno.AI.Decisions.Jev`, `ElBruno.AI.Decisions.Foundry`, and
`ElBruno.AI.Decisions.Ollama`. Pack all four before running `Test-Package.ps1`.
By default the script checks every package, including its assembly hash, version,
symbols, dependencies and metadata, using a fresh exact-version consumer restore.
Use `-PackageId` to select one package. The consumer references all four packages;
its behavioral checks currently exercise Jev. Provider unit tests and synthetic
offline samples do not establish live service compatibility; the separate
live smoke tests above supply that evidence only for their tested configurations.

Do not deprecate `ElBruno.AI.Jev` before the replacement packages are publicly
available and verified. Review NuGet trusted-publishing package scopes before
publishing these new IDs; an existing policy may only authorize the old package.

Preparing this infrastructure does **not** authorize a publication. Ordinary
builds, CI, and package-consumer checks need no Jev credentials and make no Jev
service calls. NuGet dependency restore requires network access. Live service
validation remains necessary before claiming production readiness. The maintainer
has explicitly authorized **tentative 0.6.0** while live checks are deferred.
The maintainer also authorized **tentative 0.6.1** on October 9, 2026 to publish
the native Ollama System One correction. Local Ollama decision-model and Jev
live compatibility remain unverified.
Manual publication of any valid version requires explicit approval acknowledging
that live Jev compatibility is unverified.
The maintainer authorized tentative `0.6.2` to correct package-specific NuGet
READMEs. NuGet package contents are immutable; this requires a new version.
The maintainer authorized tentative `0.6.3` on October 14, 2026 for
provider-reported token usage (issue #4), using the existing trusted-publishing
workflow. This authorization does not claim new live Jev/Ollama verification.

## Local package check

Use PowerShell 7 on Windows, Linux, or macOS and the .NET SDK selected by
`global.json`: 11.0.100 with `latestPatch` roll-forward. The isolated consumers
need both .NET 10 and .NET 11 runtimes. Hosted package-check jobs install the
`10.0.4xx` and `11.0.1xx` SDK bands.

From the repository root:

```powershell
dotnet restore ElBruno.AI.Decisions.slnx
dotnet build ElBruno.AI.Decisions.slnx --configuration Release --no-restore
dotnet format ElBruno.AI.Decisions.slnx --verify-no-changes --no-restore

$libraries = Get-ChildItem .\src -Filter *.csproj -Recurse -File
$packages = Join-Path (Join-Path $PWD artifacts) packages
foreach ($library in $libraries) {
    dotnet pack $library.FullName --configuration Release --no-build --output $packages
    if ($LASTEXITCODE -ne 0) { throw "Pack failed: $($library.Name)" }
}
.\scripts\Test-Package.ps1 -PackageDirectory $packages
```

`Test-Package.ps1` reads the version from `Directory.Build.props` by default.
For an explicitly selected version, pass the **same** override to pack and
the package check; do not use `--no-build` against assemblies of another version:

```powershell
$version = '0.12.0'
foreach ($library in $libraries) {
    dotnet pack $library.FullName --configuration Release --output $packages "-p:Version=$version"
    if ($LASTEXITCODE -ne 0) { throw "Pack failed: $($library.Name)" }
}
.\scripts\Test-Package.ps1 -PackageDirectory $packages -Version $version
```

The check:

- Requires the metadata owner's root README to exist; never creates it.
- Opens the exact `.nupkg` and `.snupkg` as ZIP archives, checking identity,
  version, authors, description, tags, dependency entries, README/icon metadata,
  MIT expression and license file, DLL/XML and portable PDB assets for both
  `net10.0` and `net11.0`, and a
  128 x 128 PNG icon below 1 MB.
- Confirms the archive's root `README.md` matches the package-specific source:
  `docs\nuget-core-readme.md`, `docs\nuget-foundry-readme.md`,
  `docs\nuget-foundry-local-readme.md`, `docs\nuget-ollama-readme.md`,
  `docs\nuget-llama-readme.md`, or Jev's `docs\nuget-readme.md`.
  Checks the package heading and version-neutral installation command,
  ignoring UTF-8 BOM and CRLF/LF differences. This preserves the dedicated
  NuGet page instead of accidentally packing the repository README's relative
  hero image. Check downloaded artifacts from their matching release checkout.
- Requires unverified live-compatibility notices in the actual Jev package description,
  release notes, and packaged README, not just in the repository.
- Copies the standalone consumer into a uniquely named directory under
  `tests\ElBruno.AI.Decisions.Jev.PackageTests\.work`. Its only SDK dependency is an
  **exact-version PackageReference**, never a ProjectReference. Do not add this
  unreleased-package-dependent project to the solution.
- Creates an explicit NuGet configuration with only the local package directory
  and the dependency feed (nuget.org by default). Source mapping restricts all
  `ElBruno.AI.Decisions` packages to the local directory in local mode.
  Separate package, HTTP, and plugin caches prevent machine-cache false positives.
- Restores, builds, and runs the consumer for both frameworks, checking the
  selected assembly's target framework, hash, assembly/file/informational
  versions, and matching portable-PDB identity.
  Public API checks cover Choice, fractional Score, Noul, structured state,
  nullable usage, model discovery, cancellation, and Foundry endpoint-first
  project/resource URI and credential handling through fake
  `HttpMessageHandler` at a reserved `.invalid` host. No actual HTTP handler
  is constructed for service requests.
- Restores the original process environment and deletes only that specific
  generated test-run directory. It never clears machine-wide NuGet caches.

The version policy is SemVer `major.minor.patch[-prerelease]`; numeric
prerelease identifiers cannot have leading zeroes. Build metadata is rejected
because it is not part of NuGet's package-version identity. Assembly and file
versions must be `major.minor.patch.0`; the informational version retains the
full prerelease and may append a source commit after `+`.

### Package-check parameters

| Parameter | Behavior |
| --- | --- |
| `-PackageDirectory` | Existing directory holding both exact-version package artifacts; defaults to `artifacts\packages`. |
| `-Version` | Exact SemVer; defaults to the repository's version property. |
| `-RequireSourceLink` | Requires actual repository metadata, project URL/release notes, immutable commit, and matching Source Link mappings in the symbol PDB. |
| `-ExpectedRepositoryUrl` | Use the confirmed `https://github.com/elbruno/ElBruno.AI.Decisions` identity; required with `-RequireSourceLink`. |
| `-UsePublicFeed` | Restores the exact package **only from public nuget.org**, with a new isolated cache for each attempt; still compares its DLL with the validated local artifact. |
| `-DependencySource` | Optional HTTPS feed for local dependency restores when nuget.org is unreachable. Not permitted with `-UsePublicFeed`. |
| `-IndexAttempts` | Bounded public restore attempts, 1–20; default 10. Local feed checks make one attempt. |
| `-IndexDelaySeconds` | Delay between public restore failures, 1–60 seconds; default 30. |

## Offline tests and coverage

```powershell
$env:JEV_RUN_LIVE = '0'
$tests = (Resolve-Path .\tests\ElBruno.AI.Decisions.Jev.Tests\ElBruno.AI.Decisions.Jev.Tests.csproj).Path
$results = Join-Path (Join-Path $PWD artifacts) ("coverage-" + [Guid]::NewGuid().ToString('N'))
dotnet test $tests --configuration Release --no-build --no-restore `
    --settings coverage.runsettings --collect 'XPlat Code Coverage' `
    --logger trx --results-directory $results
.\scripts\Test-Coverage.ps1 -ReportDirectory $results
```

The enforced gates are **90% lines** and **85% branches**.
`coverage.runsettings` measures the library, excludes only its generated
`JevJsonContext` serialization context, and includes handwritten transport,
response parsing, wire DTOs, validation, and Microsoft.Extensions.AI integration.
Do not exclude those implementations to make a gate pass. Automatic-property
coverage is retained.

The coverage script requires exactly one distinct Cobertura report from a dedicated
unit test run. Byte-identical attachment copies made by the TRX logger are
deduplicated by SHA-256; different reports still fail rather than being merged
or silently selected. The script verifies that the library is present and fails
on missing/empty data or either threshold. It uses the raw counts rather than
rounded percentages. `scripts\Test-Coverage.Tests.ps1` exercises these gates.
Optional `-MinimumLineCoverage` and `-MinimumBranchCoverage` arguments are for
diagnostic experimentation; both workflows deliberately use the defaults.
Do not mix integration-test reports or stale runs into that directory.

`ci.yml` runs restore, Release build, formatting/analyzers, offline tests,
coverage, sample compilation, package validation, and the isolated consumer on
Linux and Windows. Every sample also runs with explicit synthetic `--offline`
fixtures. macOS runs a build/unit-test smoke job. Live integration tests remain visibly skipped with
`JEV_RUN_LIVE=0`. Reports and package artifacts are retained with
`actions/upload-artifact@v4`.

## Authorized release workflow

`publish.yml` supports:

1. A **published GitHub release** with a tag such as `v0.6.0` or
   `0.6.0`; the tag resolves the exact source commit. This runs
   validation only and never automatically publishes to NuGet.
2. **Manual dispatch** with a required `version` input. For an exact SemVer
   without a `v` prefix, `ref` must be the corresponding version tag, optionally
   prefixed `v`, or a full 40-character commit SHA. Tags are resolved specifically
   as tags, and arbitrary moving branch names are not accepted. Alternatively,
   set `version` to `latest`, leave `ref` empty, and dispatch from the default
   branch. This means the single `Version` in `Directory.Build.props` at the
   immutable dispatch commit, not the newest version on NuGet or the newest tag.
   The boolean `approve-unverified-publication` defaults to **false**, which
   means validation only.

**Publication is blocked by default while live compatibility is unverified.**
Only a manual dispatch with `approve-unverified-publication=true` can reach
the publishing job, for any valid stable or prerelease version. That input
acknowledges the absence of successful live Jev validation;
it is not an attestation that live tests passed.
`Get-ReleaseMetadata.ps1` owns this policy; `Test-ReleasePolicy.Tests.ps1`
checks the opt-in requirement, event/ref constraints, latest resolution inputs,
and invalid versions on every validation run. Creating a GitHub release, approving repository
creation, or leaving the checkbox unchecked does not authorize a NuGet push.

NuGet treats suffix-free versions as stable-channel releases. A GitHub release
may be marked prerelease independently, but that does not change NuGet's
classification. Jev's description, package README, and release notes must
disclose deferred live compatibility regardless of version.

Inputs are validated and passed to shell scripts through environment variables,
not interpolated into executable shell text. The workflow resolves the checkout
to an immutable commit, then runs the Linux/Windows quality, sample, package,
Source Link, and isolated-consumer checks. The release override is applied
consistently during restore, build, pack, and consumer verification.

The public repository is confirmed as
[elbruno/ElBruno.AI.Decisions.Jev](https://github.com/elbruno/ElBruno.AI.Decisions), with
`main` as the default workflow branch. Manual dispatch requires the workflow
to exist on that branch.

Repository/project metadata can use that confirmed URL. The release workflow
still derives its overrides from the real `GITHUB_REPOSITORY` and resolves
an actual checkout commit. Repository creation alone does not establish a
published source revision or valid Source Link evidence.

The **`release` environment** gates an approved publication. Its reviewer
rule was removed at the maintainer's request because manual approval on every
release was not workable. The explicit workflow publication input remains
required. All jobs have
`contents: read`; only the publishing job additionally has `id-token: write`.
The job rechecks the downloaded, validated Linux artifacts and exchanges OIDC
through **`NuGet/login@v1`**, with the account name supplied by the
**`NUGET_USER` secret in the `release` environment**. An environment secret takes
precedence over a repository secret with the same name. Its value is the NuGet
username (`elbruno`), not an API key. No long-lived NuGet API key is needed.

### Existing trusted-publishing policy

The existing NuGet trusted-publishing policy was successfully used to publish
**`ElBruno.AI.Decisions.Jev` 0.6.0**. **Reuse it; do not create a duplicate.** The OIDC
exchange and first package/symbol push succeeded. `NUGET_USER` is now configured
in the `release` environment; the original publication used the same
secret name at repository scope. Before changing the publishing configuration,
verify:

- The policy's actual owner/repository match `GITHUB_REPOSITORY`.
- The allowed workflow filename matches **`publish.yml`**.
- Its optional environment restriction agrees with **`release`**.
- The configured `NUGET_USER` matches the existing policy's intended **NuGet account**.
- Its first-publication scope allows the exact package ID `ElBruno.AI.Decisions.Jev`.

If those existing fields differ, adapt the workflow or obtain approval for the
smallest required policy change before running an authorized release. Also verify
the environment's approval/protection settings in GitHub.

### Publishing and indexing evidence

Global publication concurrency prevents overlapping publication jobs, including
duplicate-version attempts. The workflow pushes the exact validated `.nupkg`;
`dotnet nuget push` also submits its adjacent `.snupkg` by default. Deliberately
do **not** add `--skip-duplicate`: an unexpected duplicate must fail, not appear
to be a successful new publication. The new Llama package is pushed first so
an unsupported first-publication scope fails before pushing the other packages.
Any later failure can still leave a partial publication; inspect each package
and the original run before deciding how to recover.

After push, the workflow calls `Test-Package.ps1 -UsePublicFeed` for up to twenty
exact-version public restores, 60 seconds apart, with a fresh isolated package/HTTP cache on
every attempt. A successful restore must also build and run the offline consumer
and match the validated assembly hash. Exhausted retries or consumer failures
fail the workflow; a push alone is not indexing success. The publishing job has
a 25-minute overall deadline, including network restore time.

If indexing verification fails after a successful push, investigate the NuGet
status and rerun **only** the public package check against downloaded validated
artifacts; do not blindly republish the immutable version. NuGet can accept an
upload and show its page before its install feed has indexed the package.

For a hosted recovery, manually dispatch `publish.yml` with the original
`version` and immutable `ref`, set `verify-published-run` to the original
publication run ID, and leave `approve-unverified-publication=false`.
This mode skips rebuild/publish jobs, downloads the original Linux artifacts,
checks their repository/commit against the requested source, and runs only
public restore/consumer verification. It has no OIDC permission or NuGet login.
Publication approval and recovery mode are mutually exclusive.

Alternatively, use downloaded original artifacts locally:

```powershell
.\scripts\Test-Package.ps1 -PackageDirectory $packages -Version $version `
    -UsePublicFeed -IndexAttempts 10 -IndexDelaySeconds 30
```

Package artifacts and test evidence are attached to the workflow run. With
read-only contents permission the workflow intentionally does not upload assets
to, edit, or create a GitHub release. The maintainer can attach the validated
packages and authored release notes to the release separately.

## First version and later compatibility baselines

For the first publication, there is no published public API baseline to compare.
`EnablePackageValidation` still runs SDK package validation during pack, but it
does **not** replace a review of the initial public API. Before authorization:

- Review the public surface/XML documentation and native/MEAI contracts.
- Verify the packaged README, MIT license, icon, dependencies, and version policy.
- On the real repository's release commit, require Source Link verification:
  the consumer checks the PDB identity, document mappings, expected repository,
  and immutable source revision matching the package manifest without downloading source.
- Separately verify that the mapped source is publicly accessible at that commit;
  mapping validation alone does not prove public repository visibility.
- Finish actual coverage gates. Before claiming production readiness, finish
  authorized live-contract validation; offline consumer success is not
  live-service compatibility evidence. Every Jev release must disclose unverified
  live compatibility rather than claim those tests passed.

After an approved version is published, configure
`PackageValidationBaselineVersion` to the last appropriate published version
for subsequent builds (or pass `-p:PackageValidationBaselineVersion=VERSION`
to a deliberate validation pack). Review API compatibility failures; do not
silence them with blanket suppressions. The repository metadata owner maintains
that baseline, not the standalone consumer.

This consumer is not a trimming or Native AOT certification. Those claims require
separate publish-and-run evidence.
