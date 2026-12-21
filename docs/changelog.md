---
title: Changelog
layout: page
nav_order: 7
---


This changelog represents all the major (i.e. breaking) changes made to the OwaspHeaders.Core project since it's inception. Early in the repo's development, GitHub's "releases" where used to release builds of the code repo. However shortly after it's inception, builds and releases where moved to [AppVeyor](https://ci.appveyor.com/project/GaProgMan/owaspheaders-core). Because of this, the releases on the GitHub repo became stale.

## TL;DR

| Major Version Number | Changes                                                                                                                                                                                                                                                                                                                                                                                                                     |
|----------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| 11                    | Dropped support for .NET 8 and .NET 9 (both reaching end-of-support in November 2026) and added support for .NET 11. <br /> Removed the Expect-CT header surface entirely (the `ExpectCt` model, `UseExpectCt` flag, builder extension, header constant, and tests are all gone) following its full deprecation by OWASP and the `[Obsolete]` marker shipped in version 10.3. <br /> Restricted the setters on `SecureHeadersMiddlewareConfiguration` to `internal`, so that `UseX` flags and their matching configuration objects can no longer be assigned directly from outside the assembly. The `SecureHeadersBuilder` methods are now the only supported way to populate a configuration, closing the bypass that issue #220 surfaced as an unhandled `NullReferenceException` in version 10 and earlier. <br /> Added a configure-delegate API — `app.UseSecureHeadersMiddleware(opt => ...)` — and deprecated the build-then-pass path (`SecureHeadersMiddlewareBuilder.CreateBuilder`, `Build`, `BuildDefaultConfiguration`, and the `UseSecureHeadersMiddleware(config, urlIgnoreList)` overload), which will be removed in version 12 (issue #59). <br /> Configuration is now validated while the request pipeline is built, so an invalid configuration stops the application from starting rather than throwing on the first request. <br /> Fixed three defects in report-only Content-Security-Policy mode: `SetCspUris` and `SetCspSandBox` now apply to the report-only policy, and the report-only methods no longer mishandle X-Content-Security-Policy (issue #240). <br /> The guard clauses, `ArgumentExceptionHelper`, `StringBuilderExtensions` and `HttpContextExtensions` are now `internal` — all six were public by accident rather than by design, and are library plumbing rather than features (issue #233). <br /> Enabled nullable reference types across the whole library and annotated the entire public API, so consumers building with nullable enabled now get accurate null-safety warnings from every method and property; code which passed null into a parameter the library never accepted will start warning, and the fix is to stop passing null, since the runtime guard was already throwing for it (issue #233). <br /> Building a project which references the package now installs an agent skill for coding agents into the repository's `.agents/skills/` and `.claude/skills/` folders. It is skipped on CI and can be turned off with `<OwaspHeadersCoreAgentSkill>false</OwaspHeadersCoreAgentSkill>` (issue #236). <br /> `SetUrlsToIgnore` now rejects a null, empty or whitespace entry with an `ArgumentException`, so a bad entry stops the application from starting, and it copies the list it is given (issue #239). <br /> Version 11.0.1 sends the enforcing Content-Security-Policy header when a report-only policy is also configured; earlier versions silently dropped it ([GHSA-627x-g782-38qh](https://github.com/GaProgMan/OwaspHeaders.Core/security/advisories/GHSA-627x-g782-38qh)). |
| 10                    | No breaking API changes; see the notes for each minor version below for behaviour changes. Library now supports ASP .NET Core (by updating the TFM to include `net10.0`) <br /> Added support for the EXPERIMENTAL Report-Endpoints header. This is listed nas EXPERIMENTAL (as of January 7th, 2025) on the [relevant MDN docs page](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Reporting-Endpoints), it is also not listed as a recommended header. As such, it is not added when the default builder is used <br /> Fixed model properties in OwaspHeaders.Core.Models namespace that were incorrectly set to private - they are now public for serialization and external consumption <br /> Marked the `UseExpectCt` builder extension as `[Obsolete]` to reflect OWASP's deprecation of the Expect-CT header (issue #198) <br /> Replaced the unhandled `NullReferenceException` raised when a `UseX` flag is enabled without its matching configuration object with a diagnostic `ArgumentException` listing every mismatch (issue #220) <br /> Cache-Control directives can now be combined, and the default value now includes `no-cache` so that it satisfies ASP.NET Core antiforgery (issue #261) <br /> A `null` entry in the list of URLs to ignore no longer throws a `NullReferenceException` on every request (issue #239) <br /> The enforcing Content-Security-Policy header is no longer dropped when a report-only policy is also configured, backported from 11.0.1 in 10.5.2 ([GHSA-627x-g782-38qh](https://github.com/GaProgMan/OwaspHeaders.Core/security/advisories/GHSA-627x-g782-38qh)) |
| 9                    | Removed support for both .NET 6 and .NET 7 as these are no longer supported by Microsoft. It also adds support for .NET 9. <br /> A number of small optimisation have been made to the middleware's `Invoke` method <br /> Added support for both Cross-Origin-Opener-Policy (CORP) and Cross-Origin-Embedder-Policy (COEP) headers <br /> Added support for Clear-Site-Data header with path-specific configuration for logout scenarios <br/> Increased documentation coverage for Content-Security-Policy directive generation |
| 8                    | Removed support for ASP .NET Core on .NET Framework workflows; example and test projects now have OwaspHeaders.Core prefix, re-architected some of the test classes                                                                                                                                                                                                                                                         |
| 7                    | Added Cross-Origin-Resource-Policy header to list of defaults; simplified the use of the middleware in Composite Root/Program.cs                                                                                                                                                                                                                                                                                            |
| 6                    | Removes Expect-CT Header from the list of default headers                                                                                                                                                                                                                                                                                                                                                                   |
| 5                    | XSS Protection is now hard-coded to return "0" if enabled                                                                                                                                                                                                                                                                                                                                                                   |
| 4                    | Uses builder pattern to create instances of `SecureHeadersMiddlewareConfiguration` class <br /> uses .NET Standard 2.0 <br /> Removed XSS Protection header from defaults                                                                                                                                                                                                                                                   |
| 3                    | Uses builder pattern to create instances of `SecureHeadersMiddlewareConfiguration` class <br /> also uses .NET Standard 2.0                                                                                                                                                                                                                                                                                                 |
| 2                    | Uses `secureHeaderSettings.json` and default config loader to create instances of `SecureHeadersMiddlewareConfiguration` class <br /> also uses .NET Core 2.0                                                                                                                                                                                                                                                               |
| 1                    | Uses `secureHeaderSettings.json` and default config loader to create instances of `SecureHeadersMiddlewareConfiguration` class <br /> also uses .NET Standard 1.4                                                                                                                                                                                                                                                           |

### Version 11

Version 11 brings six breaking changes together: the supported runtimes shift to .NET 10 and .NET 11, the long-deprecated Expect-CT header is removed entirely, direct assignment to `SecureHeadersMiddlewareConfiguration` is no longer possible, configuration moves to a delegate passed to `UseSecureHeadersMiddleware`, the guard clauses and extension helpers which were public by accident become internal, and the configuration models drop their protected parameterless constructors as part of being nullable-annotated. Configuration validation also moves from the first request to application startup, and three long-standing defects in report-only Content-Security-Policy mode are fixed. Separately, building a project which references the package now writes an agent skill into its repository: not a breaking change, but the one most likely to surprise. Each is detailed below.

#### Supported runtimes

The library now targets `net10.0` and `net11.0` only. Support for .NET 8 and .NET 9 has been dropped — both reach end-of-support from Microsoft in November 2026 and are no longer worth carrying through the test matrix or the NuGet package. Consumers still running on .NET 8 or .NET 9 can stay on the 10.x release line as a stop-gap while they move to .NET 10 or .NET 11, but 10.x is not supported on either runtime once Microsoft ends support for them on 10 November 2026. See the [security policy](https://github.com/GaProgMan/OwaspHeaders.Core/blob/main/SECURITY.md#supported-versions).

#### Expect-CT removal

The Expect-CT header has been removed from the library in its entirety:

- The `ExpectCt` model class is gone.
- The `UseExpectCt` flag and the matching `ExpectCt` property on `SecureHeadersMiddlewareConfiguration` are gone.
- The `UseExpectCt` builder extension is gone.
- The `ExpectCtHeaderName` constant and the matching middleware branch are gone.
- The Expect-CT test fixtures are gone.

This finishes the work that started in version 6 (when Expect-CT was dropped from `BuildDefaultConfiguration`) and continued in version 10.3 (when the remaining opt-in surface was marked `[Obsolete]`). OWASP have fully deprecated the header — see the [OWASP Secure Headers Project page on Expect-CT](https://owasp.org/www-project-secure-headers/#expect-ct) — and the browser support story collapsed long before that.

Any code still calling `.UseExpectCt(...)` or assigning to `config.UseExpectCt`/`config.ExpectCt` will fail to compile against version 11. Delete the call; no replacement is needed.

#### Configuration setter lockdown ([issue #220](https://github.com/GaProgMan/OwaspHeaders.Core/issues/220))

In version 10 and earlier, a caller could write `config.UseCacheControl = true` without populating `config.CacheControl`, which surfaced as an unhandled `NullReferenceException` on the first request. Version 10.4 replaced the crash with a diagnostic `ArgumentException` raised at runtime. Version 11 prevents the bypass from compiling at all.

**Changes:**

- Every writable property on `SecureHeadersMiddlewareConfiguration` is now declared as `{ get; internal set; }`. This covers all `UseX` flags, every matching configuration object (`HstsConfiguration`, `CacheControl`, `ReferrerPolicy`, and so on), `UrlsToIgnore`, and `LoggingConfiguration`. Getters remain public so the middleware and consuming applications can still read the configured state.
- The `OwaspHeaders.Core` assembly now exposes its `internal` members to `OwaspHeaders.Core.Tests` via `InternalsVisibleTo`, allowing the existing regression suite (including the reflection-based coverage check for `Validate()`) to continue exercising the misconfiguration paths.
- The runtime `Validate()` method introduced in 10.4 is retained. It now functions as a defensive safety net against reflection-based bypass or future internal misuse rather than as the primary defence.

**Migration:**

Code that assigned flags or configuration objects directly will no longer compile:

```csharp
// version 10 and earlier — compiles, but throws on first request from 10.4 onward
var config = SecureHeadersMiddlewareBuilder.CreateBuilder().Build();
config.UseCacheControl = true;
```

Replace direct assignment with the matching builder method:

```csharp
// version 11 — the supported path
app.UseSecureHeadersMiddleware(opt => opt.UseCacheControl());
```

The same applies to every other `UseX` flag and its configuration object. See the configure-delegate entry below, which is the other half of this change.

**Impact:**

- Breaking change: any external code that assigned to a property on `SecureHeadersMiddlewareConfiguration` will fail to compile with `CS0272` ("the property or indexer cannot be assigned to — it is read-only"). The compiler error names the property, pointing callers at the matching builder method.
- No runtime behaviour change for code that already used the builder. The `Validate()` safety net now runs as the request pipeline is built rather than on the first request, but should never report issues for builder-built configurations.

#### Configure the middleware with a delegate ([issue #59](https://github.com/GaProgMan/OwaspHeaders.Core/issues/59))

Configuring the middleware no longer means building a configuration object and passing it in. `UseSecureHeadersMiddleware` now takes a delegate which configures a `SecureHeadersBuilder`:

```csharp
app.UseSecureHeadersMiddleware(opt =>
{
    opt.UseRecommendedDefaults();
    opt.SetUrlsToIgnore(["/health"]);
});
```

`app.UseSecureHeadersMiddleware()` with no arguments still applies the OWASP recommended set, and still does not emit a deprecation warning.

**Changes:**

- `SecureHeadersBuilder` is a new type: a real builder with instance methods over a wrapped configuration, whose `Build()` returns that configuration. Previously the builder *was* the configuration — every `UseX(...)` was an extension method on `SecureHeadersMiddlewareConfiguration`, and `Build()` returned its own argument unchanged, which meant every builder method appeared in IntelliSense on any configuration object in scope.
- `UseRecommendedDefaults()` applies the OWASP recommended header set from inside the delegate. It holds the body that `BuildDefaultConfiguration` used to.
- `SetCspUris` and `SetCspSandBox` are available on the builder, so a Content-Security-Policy can be configured entirely within the delegate.
- The following are marked `[Obsolete]` and **will be removed in version 12**: `SecureHeadersMiddlewareBuilder.CreateBuilder`, `SecureHeadersMiddlewareBuilder.Build`, `SecureHeadersMiddlewareExtensions.BuildDefaultConfiguration`, and the `UseSecureHeadersMiddleware(SecureHeadersMiddlewareConfiguration, List<string>)` overload. `UseContentSecurityPolicyReportOnly`, already `[Obsolete]` as the old name of `UseContentSecurityPolicyReportUriOnly`, now says in its warning that it is removed in version 12 as well. `BoolValueGuardClauses` was briefly deprecated alongside them; it is now internal instead, along with the other guard clauses — see the guard clause entry below.
- The individual `UseX`/`SetX`/`WithX`/`AddX` extension methods on `SecureHeadersMiddlewareConfiguration` are deliberately **not** marked `[Obsolete]`, even though they are removed at the same time. Marking them would emit a warning per call, so a twelve-call chain would produce fourteen warnings where two — one at `CreateBuilder`, one at the `app.Use...` call — already identify the problem and the fix. Every one of them is now a one-line forwarder onto `SecureHeadersBuilder`, so there is a single implementation of each header's logic during the deprecation window.

**Migration:**

```csharp
// version 10 and earlier, and still supported in version 11 with a CS0618 warning
var config = SecureHeadersMiddlewareBuilder
    .CreateBuilder()
    .UseHsts()
    .SetUrlsToIgnore(["/health"])
    .Build();

app.UseSecureHeadersMiddleware(config);
```

```csharp
// version 11
app.UseSecureHeadersMiddleware(opt =>
{
    opt.UseHsts();
    opt.SetUrlsToIgnore(["/health"]);
});
```

Where a configuration object is genuinely needed, construct `SecureHeadersBuilder` directly — `new SecureHeadersBuilder().UseHsts().Build()` — which is not deprecated.

**Impact:**

- The deprecation warnings are deliberate, and nothing is done to suppress them on a consumer's behalf. `CS0618` is raised in the consuming project's compilation, and the only mechanism which could reach it — injecting `NoWarn` through a `buildTransitive` targets file — would disable obsoletion warnings across that entire project rather than only for this package. Consumers who build with `TreatWarningsAsErrors` and want the warning silenced until they migrate should add `CS0618` to `NoWarn` in their own project.
- `app.UseSecureHeadersMiddleware(null)` no longer compiles: the literal is ambiguous between the deprecated configuration overload and the new delegate overload (`CS0121`). Either drop the argument or supply a delegate. A *typed* variable holding a possibly-null configuration is unaffected.
- The deprecated overload silently discarded its `urlIgnoreList` argument whenever a configuration was also supplied. `opt.SetUrlsToIgnore(...)` always applies, so code which passed both and relied — knowingly or otherwise — on the list being dropped will change behaviour.
- The signature of the deprecated overload is unchanged, so already-compiled assemblies continue to bind against it.

#### Configuration is validated at startup ([issue #59](https://github.com/GaProgMan/OwaspHeaders.Core/issues/59))

An invalid configuration now stops the application from starting, rather than throwing on the first request to reach the middleware.

**Changes:**

- Validation runs in `UseSecureHeadersMiddleware` and again in the `SecureHeadersMiddleware` constructor. ASP.NET Core constructs middleware while building the request pipeline, so both happen before the server accepts a connection.
- The rule that Cross-Origin-Embedder-Policy requires Cross-Origin-Resource-Policy has moved into `SecureHeadersMiddlewareConfiguration.Validate()`. It previously lived inside header generation, which meant it only surfaced on the first request that was not ignored.
- `SecureHeadersMiddlewareConfiguration.ValidateOrThrow()` and `SecureHeadersBuilder.BuildAndValidate(Action<SecureHeadersBuilder>)` are new. `BuildAndValidate` takes the same delegate as `UseSecureHeadersMiddleware`, so a configuration hoisted into a named method can be asserted on from a test without starting a host:

```csharp
static void ConfigureSecureHeaders(SecureHeadersBuilder opt) => opt.UseRecommendedDefaults();

// in Program.cs
app.UseSecureHeadersMiddleware(ConfigureSecureHeaders);

// in a test
SecureHeadersBuilder.BuildAndValidate(ConfigureSecureHeaders);
```

- Headers are now generated in the middleware constructor rather than lazily on the first request. This also removes a data race on the header cache under concurrent first requests.
- A configuration which enables no headers at all is still valid, but now logs a warning (event ID 2003) at startup.
- `BoolValueGuardClauses` no longer has a caller inside the library — enforcing the Cross-Origin-Embedder-Policy pairing rule was its only use, in `src/` and across the whole history of the type. It is now `internal`, along with the other guard clauses, and can be deleted outright in version 12. If you were calling it directly, supply your own guard clause or use `ArgumentOutOfRangeException.ThrowIfNotEqual`. See the guard clause entry below.

**Impact:**

- The exception type is unchanged (`ArgumentException`), but the *timing* is not. Code which caught it around the first request will no longer see it there; it surfaces from `app.Build()`/`Run()` instead.
- The `MiddlewareInitialized` (1001) and `HeadersGenerated` (1004) log entries are now emitted during startup rather than on the first request. Applications asserting on log ordering in their own integration tests may need updating.
- The wording of the validation failure message has changed, because it now covers cross-header rules as well as missing configuration objects. The individual issue descriptions still name the offending flag.

#### Report-only Content-Security-Policy fixes ([issue #240](https://github.com/GaProgMan/OwaspHeaders.Core/issues/240))

Report-only Content-Security-Policy mode has had three defects since it was added in 2019, and all three are still present in 10.4.1. Version 11 fixes them.

**Changes:**

- `UseContentSecurityPolicyReportUriOnly`, and its obsolete alias `UseContentSecurityPolicyReportOnly`, no longer change the X-Content-Security-Policy flag. Passing `useXContentSecurityPolicy: true` used to enable X-Content-Security-Policy with no enforcing policy behind it, which threw a `NullReferenceException` on the first request in version 10. It now throws an `ArgumentException` immediately, naming the parameter and pointing at `UseContentSecurityPolicy(useXContentSecurityPolicy: true)`. X-Content-Security-Policy is an enforcing header with no report-only form, so enabling it from a report-only method has no correct meaning. The parameter remains so that the methods' signatures are unchanged, and will be removed in version 12.
- Leaving that parameter at its default of `false` used to switch off an X-Content-Security-Policy enabled by an earlier call to `UseContentSecurityPolicy(useXContentSecurityPolicy: true)`. It no longer does.
- `SetCspUris` and `SetCspSandBox` now apply to every Content-Security-Policy that has been set up: the enforcing policy, the report-only policy, or both. They used to write only to the enforcing policy, so in report-only mode they were silently ignored and the `Content-Security-Policy-Report-Only` header carried no directives. Where both policies exist, each receives its own copy of the values.
- `UseDefaultContentSecurityPolicy`, and therefore `UseRecommendedDefaults`, adds its `script-src` and `object-src` directives to the enforcing policy only, never to a report-only policy.

**Impact:**

- Behaviour change: calling a report-only method with `useXContentSecurityPolicy: true` now throws while the request pipeline is built. That includes the one combination which previously passed validation: `UseContentSecurityPolicy()` followed by a report-only method with `useXContentSecurityPolicy: true`. To keep emitting X-Content-Security-Policy, pass `useXContentSecurityPolicy: true` to `UseContentSecurityPolicy` instead; the report-only call no longer switches it off.
- Behaviour change: report-only headers now include the directives configured through `SetCspUris` and `SetCspSandBox`, so browsers will start sending violation reports to the configured `report-uri`. A report-only policy never blocks content.
- As before, `SetCspUris` and `SetCspSandBox` only affect policies that already exist, so call them after the method that sets up the policy they are meant for.

#### Guard clauses and extension helpers are now internal ([issue #233](https://github.com/GaProgMan/OwaspHeaders.Core/issues/233))

Six types which were public by accident rather than by design are now `internal`. They are library plumbing: none of them is a feature, and all of them are called only from inside `OwaspHeaders.Core`.

**Changes:**

- `OwaspHeaders.Core.Guards.ObjectGuardClauses`, `OwaspHeaders.Core.Guards.HeaderValueGuardClauses` and `OwaspHeaders.Core.Guards.BoolValueGuardClauses` are internal, so `OwaspHeaders.Core.Guards` contains no public types at all.
- `OwaspHeaders.Core.Helpers.ArgumentExceptionHelper` is internal. `OwaspHeaders.Core.Helpers` remains a public namespace, because `ContentSecurityPolicyHelpers` is a genuine part of the API.
- `OwaspHeaders.Core.Extensions.StringBuilderExtensions` and `OwaspHeaders.Core.Extensions.HttpContextExtensions` are internal. Both lived in the namespace consumers import to reach `SecureHeadersBuilder` and `UseSecureHeadersMiddleware`, so `TrimEnd`, `RemoveTrailingCharacter` and `BuildValuesForDirective` appeared on every `StringBuilder` in a consuming project, and `TryAddHeader` and `TryRemoveHeader` on every `HttpContext`.
- `HeaderValueGuardClauses.StringCannotBeNullOrWhitsSpace` is renamed to `StringCannotBeNullOrWhiteSpace`, correcting a long-standing typo. Renaming it is only possible because the type is no longer public.
- The same types are now nullable-annotated, which is what made this the right moment to move them. The guard clauses take `[NotNull] object?` and `[NotNull] string?`, so the compiler knows the argument is not null once a guard returns; the `ArgumentExceptionHelper` throw helpers are `[DoesNotReturn]`, without which those annotations do not compile; `TrimEnd` and `RemoveTrailingCharacter` are `[return: NotNullIfNotNull]`, keeping their null-in, null-out behaviour; and the optional `ILogger` parameters are `ILogger?`.

**Impact:**

- Breaking change. Code calling any of these types fails to compile with `CS0122` ("inaccessible due to its protection level"). An assembly compiled against version 10 which calls one fails at runtime with a `MethodAccessException`.
- A leftover `using OwaspHeaders.Core.Guards;` no longer compiles, even where nothing in the file calls a guard.
- A public GitHub code search found no callers of any of these types outside this repository before the change was made.
- If you were using them as general-purpose guards, the BCL equivalents are `ArgumentNullException.ThrowIfNull` and `ArgumentException.ThrowIfNullOrWhiteSpace`. Neither is a drop-in replacement: `ThrowIfNullOrWhiteSpace` throws `ArgumentNullException` for null where these threw `ArgumentException` with the message `No value for {parameterName} was supplied`, and `ThrowIfNull` takes no custom message. The behaviour of the library's own methods is unchanged, so the exceptions thrown by `AddClearSiteDataPath`, `UseSecureHeadersMiddleware` and the rest are exactly as before.

#### Model constructors, required members and validation ([issue #233](https://github.com/GaProgMan/OwaspHeaders.Core/issues/233))

The configuration models are now nullable-annotated, which meant deciding what each of them actually promises. Three of those decisions are breaking changes.

**Changes:**

- **The nine protected parameterless constructors are gone**, from `HstsConfiguration`, `XFrameOptionsConfiguration`, `ContentSecurityPolicyConfiguration`, `ContentSecurityPolicySandBox`, `ReferrerPolicy`, `CacheControl`, `PermittedCrossDomainPolicyConfiguration`, `ReportingEndpointsPolicy` and `ClearSiteDataConfiguration`. They were introduced in 2018 to stop instances being created without their members being set, but the public constructors added at the same time are what actually achieve that: C# only generates a parameterless constructor for a class which declares none. The protected ones reopened that route for subclasses, and for `ContentSecurityPolicyConfiguration` and `ContentSecurityPolicySandBox` the instance they produced threw a `NullReferenceException` from `BuildHeaderValue()`, because its collections were never initialised.
- **`ContentSecurityPolicyElement.DirectiveOrUri` is `required`**, and its initialiser rejects null, empty and whitespace values with an `ArgumentException`. An element with no value renders as `''` for a directive or as an empty token for a URI, so it quietly produced a malformed header. `CommandType` is deliberately left optional, defaulting to `CspCommandType.Directive`, because consumers do rely on that default.
- **`ReportingEndpointsPolicy` validates its endpoints**, in the same way `ClearSiteDataPathConfiguration` already validated its paths: a null dictionary or a null `Uri` throws `ArgumentNullException`, and an endpoint name which is null, empty or whitespace throws `ArgumentException`. It also takes its own copy of the dictionary, so changing the caller's copy afterwards cannot get round that validation. Previously a null dictionary passed validation and then threw an unhandled `NullReferenceException` while the middleware was being constructed, which is the class of failure #220 set out to remove.
- **Genuinely optional values are now `T?`**: the Content-Security-Policy `pluginTypes`, `referrer`, `reportUri` and `reportTo`, the `Sandbox` which the public constructor never sets, `XFrameOptionsConfiguration.AllowFromDomain`, which is only meaningful for `allow-from`, and the Clear-Site-Data default configuration. `ClearSiteDataPathConfiguration.GetConfigurationForPath` takes a `string?` and returns a `ClearSiteDataConfiguration?`, which is what it always did in practice.

**Impact:**

- Breaking change: a subclass of one of those nine models which called `base()` fails to compile with `CS7036`, or fails at runtime with `MissingMethodException` if it was compiled against version 10. No such code was found in a public GitHub code search.
- Breaking change: an object initialiser for `ContentSecurityPolicyElement` which omits `DirectiveOrUri` no longer compiles (`CS9035`). Every initialiser in this repository and every one found in public code already sets it. Note that System.Text.Json enforces `required` when deserialising, and that a type with required members cannot satisfy a generic `new()` constraint.
- Behaviour change: `DirectiveOrUri = ""` and `ReportingEndpointsPolicy` with bad input now throw where they used to emit a malformed header or crash later. Because configuration is built while the request pipeline is built, that happens at startup.

#### URLs to ignore are validated ([issue #239](https://github.com/GaProgMan/OwaspHeaders.Core/issues/239))

Version 10.5.1 stopped a `null` entry in the list of URLs to ignore from throwing a `NullReferenceException` on every request, by skipping it. Version 11 goes further and rejects such an entry when the list is configured, in line with the rule that a configuration problem stops the application from starting.

**Changes:**

- `SecureHeadersBuilder.SetUrlsToIgnore` throws an `ArgumentException`, whose `ParamName` is `urlsToIgnore`, when any entry is null, empty or whitespace. An empty or whitespace entry could never match a request path, so it was always a mistake. Passing a null list is still a no-op, and leaves any existing list alone.
- `SetUrlsToIgnore` stores its own copy of the list, as `ReportingEndpointsPolicy` and `ClearSiteDataPathConfiguration` do, so changing the caller's list afterwards cannot get round that validation.
- The deprecated `SecureHeadersMiddlewareBuilder.SetUrlsToIgnore` and the `urlIgnoreList` parameter of `UseSecureHeadersMiddleware` both go through `SecureHeadersBuilder.SetUrlsToIgnore`, so they validate in the same way.
- The null-safe comparison from 10.5.1 stays in the middleware, as a backstop for a null which reaches the list without going through `SetUrlsToIgnore`.

**Impact:**

- Behaviour change: a configuration with a null, empty or whitespace URL to ignore now stops the application from starting. In 10.5.1 a null entry was skipped, and an empty or whitespace entry never matched anything; in versions earlier than 10.5.1, a null entry threw on every request.
- Behaviour change: changing a list after passing it to `SetUrlsToIgnore` no longer changes which URLs the middleware ignores.

#### The configuration object is nullable-annotated ([issue #233](https://github.com/GaProgMan/OwaspHeaders.Core/issues/233))

`SecureHeadersMiddlewareConfiguration` holds a `UseX` flag and a matching configuration object for each header, and the configuration object is null until that header is configured. Those thirteen properties are now declared as `T?`, which says so.

On its own that would force a null check on every read, including reads which have just checked the flag. So each flag carries `[MemberNotNullWhen(true, ...)]` naming its configuration object, and checking the flag is enough for the compiler:

```csharp
if (config.UseHsts)
{
    // config.HstsConfiguration is known to be non-null here
    var value = config.HstsConfiguration.BuildHeaderValue();
}
```

`Assert.True(config.UseHsts)` narrows in the same way, because xUnit annotates its condition, so tests reading a configuration after asserting its flag need no changes.

**Changes:**

- The thirteen per-header configuration properties are `T?`. `UrlsToIgnore` and `LoggingConfiguration` are unchanged: both are initialised and neither can be null.
- Each of the fourteen flags which has a backing configuration object carries `[MemberNotNullWhen]`. `UseXContentTypeOptions` does not, because X-Content-Type-Options emits a constant value and has no configuration object. `UseContentSecurityPolicy` and `UseXContentSecurityPolicy` both name `ContentSecurityPolicyConfiguration`, which is the pairing the report-only fixes in this release made honest.
- `Validate()` is unchanged in behaviour and remains the runtime backstop for a pairing broken from inside the assembly, which is the only way it can now be broken: the setters have been internal since #220.

**Impact:**

- Consumers who read a configuration property **without** checking its flag will see new `CS8602` warnings, which are errors for anyone building with `TreatWarningsAsErrors`. Checking the matching flag first resolves it, and is what the library has always required in practice — the property really was null before the header was configured.
- No runtime behaviour changes.

#### Nullable reference types are enabled library-wide ([issue #233](https://github.com/GaProgMan/OwaspHeaders.Core/issues/233))

The entries above describe the individual contract decisions which came out of annotating the library. This entry records the end state: `Nullable` is enabled for every project in the repository, no file opts out of it, and the whole public API is annotated. `RS0041` — the Public API analyzer rule which reports public members whose types carry no nullability annotations — is enabled, so an unannotated addition to the public surface now fails the build.

**Changes:**

- The builder's optional parameters are `T?` wherever the library genuinely accepts null: `domain` on `UseXFrameOptions`, `pluginTypes`, `referrer`, `reportUri` and `reportTo` on the Content-Security-Policy methods, `urlsToIgnore` on `SetUrlsToIgnore`, and `defaultConfiguration` on `UseClearSiteDataForPaths`. The deprecated `SecureHeadersMiddlewareBuilder` and `ContentSecurityPolicyExtensions` forwarders carry the same annotations, so both configuration surfaces agree.
- `reportUri` on `UseContentSecurityPolicyReportUriOnly` and its obsolete alias stays non-nullable. A report-only policy with no report URI is rejected when its header is built, so the parameter is genuinely required.
- The middleware's optional logger is `ILogger<SecureHeadersMiddleware>?`, matching the parameter it is assigned from.
- Annotations do not replace the runtime guards. Every `ObjectCannotBeNull` and `StringCannotBeNullOrWhiteSpace` check still runs, because a consumer compiling without nullable enabled, or ignoring the warnings, can still pass null.

**Impact:**

- Consumers building with nullable enabled now get accurate warnings from every method and property, rather than the silence which an unannotated (oblivious) API produces. This is the point of the change, but it does mean that code which passes null into a parameter the library never accepted will start warning — and will be an error for anyone building with `TreatWarningsAsErrors`. In every case the fix is to stop passing null: the runtime guard was already throwing an `ArgumentException` or `ArgumentNullException` for it.
- Reading a per-header configuration object without first checking its `UseX` flag produces `CS8602`, as described in the entry above.
- No runtime behaviour changes.

#### An agent skill is installed on build ([issue #236](https://github.com/GaProgMan/OwaspHeaders.Core/issues/236))

The package now ships an [agent skill](https://agentskills.io/): version 11 guidance for coding agents such as Claude Code, GitHub Copilot and Codex, which building a project that references the package installs into the repository. It exists because version 11 breaks exactly the code an agent trained on older versions will write, and because the most damaging mistakes an agent can make with this package, such as hand-writing a security header or adding `'unsafe-inline'` to a Content-Security-Policy, compile cleanly.

This is a behaviour change rather than a breaking one: nothing stops compiling. The full detail, including the answer to "why is a security package writing files into my repository?", is on the [Agent Skill](https://gaprogman.github.io/OwaspHeaders.Core/agent-skills) documentation page.

**Changes:**

- The package contains `skills/owaspheaders-core/SKILL.md`, a `.gitignore` alongside it, and `build/OwaspHeaders.Core.targets`.
- When a project with a direct `PackageReference` to the package builds, the targets copy both files into `.agents/skills/owaspheaders-core/` and `.claude/skills/owaspheaders-core/` at the root of its git repository. Declaring `OwaspHeadersCoreAgentSkillDestination` items, each a skills folder relative to the repository root, replaces those two locations.
- The shipped `.gitignore` contains `*`, which hides both folders from git, itself included.
- Nothing is written on CI (`ContinuousIntegrationBuild=true`, `CI=true` or `CI=1`, `GITHUB_ACTIONS`, `TF_BUILD` or `GITLAB_CI`), in IDE design-time builds, outside a git repository, when the repository root is the home folder, or in projects which reference the package only transitively.
- In a project with several target frameworks, only the build for the first framework listed installs the skill.

**Impact:**

- Two folders appear in your repository on the first build after upgrading. `git status` does not show them.
- To turn it off, set `<OwaspHeadersCoreAgentSkill>false</OwaspHeadersCoreAgentSkill>`, or `<EnableEmbeddedAgentSkills>false</EnableEmbeddedAgentSkills>` to turn off every package which honours that shared name. Opting out does not remove a skill which is already installed; delete the two `owaspheaders-core` folders yourself.
- Local edits to the installed files are overwritten on the next build.
- Building only a later target framework (for example `dotnet run -f net11.0` where `net10.0` is listed first) does not install the skill.
- If the files cannot be written, for example in a read-only source tree on a CI system which is not detected, the build fails with `MSB3021`. The fix is to opt out.
- The build prints nothing about the skill at normal verbosity; `dotnet build -v:d` shows whether the `_OwaspHeadersCoreInstallAgentSkill` target ran.
- On macOS and Linux the installed files are executable (`-rwxr--r--`). NuGet gives every file it extracts that mode, whatever the package, and the copy keeps it.

#### Test tooling: xUnit v3 on the Microsoft Testing Platform ([issue #226](https://github.com/GaProgMan/OwaspHeaders.Core/issues/226), [issue #234](https://github.com/GaProgMan/OwaspHeaders.Core/issues/234))

No consumer-facing change — this affects contributors and CI only.

The test suite moved from xUnit v2 to xUnit v3 and, with it, from VSTest to the [Microsoft Testing Platform](https://learn.microsoft.com/en-us/dotnet/core/testing/microsoft-testing-platform-intro) (MTP), which is the runner xUnit v3 is built around and the one Microsoft is investing in.

**Changes:**

- `xunit.v3` is now referenced at 4.0.0, the first stable release built on MTP v2.
- `Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio` and `coverlet.collector` have been removed. `Microsoft.Testing.Extensions.CodeCoverage` and `Microsoft.Testing.Extensions.TrxReport` replace them, so coverage and TRX reporting now come from MTP rather than from VSTest collectors and loggers.
- A `global.json` has been added at the repository root selecting the MTP runner for `dotnet test`. It deliberately does not pin an SDK version — the CI workflows install the SDKs they need explicitly.
- The three CI workflows now invoke the suite as `dotnet test --solution OwaspHeaders.Core.sln`, and the coverage summary reads `coverage/merged/*.cobertura.xml` rather than VSTest's `coverage/<guid>/coverage.cobertura.xml`.

**Impact:**

- `--filter "Category!=Performance"` has been replaced by xUnit's `--filter-not-trait "Category=Performance"`. The old spelling was silently ignored under VSTest, so the timing-sensitive performance test ran on every CI build regardless (issue #234). CI test counts therefore drop from 165 to 164 per target framework; that is the filter starting to work, not tests going missing.
- Contributors need an IDE with MTP support to run tests from the Test Explorer: JetBrains Rider 2024.3 or later, or Visual Studio 2022 17.14 or later (where the MTP Test Explorer experience is enabled by default). Running tests from the command line — `dotnet test`, or `dotnet run --project tests/OwaspHeaders.Core.Tests` — works regardless of IDE.

#### Version 11.0.1 ([GHSA-627x-g782-38qh](https://github.com/GaProgMan/OwaspHeaders.Core/security/advisories/GHSA-627x-g782-38qh))

This version fixes a security defect, present since report-only mode was added in 2019, where configuring both an enforcing Content-Security-Policy and a report-only one sent only the `Content-Security-Policy-Report-Only` header. The enforcing `Content-Security-Policy` header was silently dropped, with no validation issue and no warning, so an application could believe it was enforcing a policy while browsers only reported violations of it.

Thanks to Nuryudi BREAKDOWN ([bakayaroww](https://github.com/bakayaroww)) for reporting this privately.

**Changes:**

- The middleware now sends `Content-Security-Policy` whenever an enforcing policy is configured, and `Content-Security-Policy-Report-Only` whenever a report-only policy is configured. When both are configured, both headers are sent, whichever order the builder methods are called in.
- Added regression tests covering both call orders, validation of the combined configuration, and `SetCspUris` applying to both headers.

**Impact:**

- Behaviour change: applications which configure both an enforcing and a report-only policy now send the enforcing header, so browsers start blocking whatever it disallows. That is what the configuration always asked for, but the enforcing policy has never been in effect for these applications, so test it before deploying the upgrade.
- Applications which configure only one of the two policies are unaffected.
- Every earlier version is affected. Applications which cannot yet move to version 11 can upgrade to 10.5.2 instead, which backports this fix.

### Version 10

As of November 12th, 2025, no API changes have been added. This is a major version bump to maintain parity with the latest version of ASP .NET Core available. This version of the library still supports the following versions of ASP .NET Core:

- 8
- 9
- 10

As these are still in support by Microsoft.

#### Version 10.1.x

This version adds support for the experimental Reporting-Endpoints HTTP header, addressing issue #170. The Reporting-Endpoints header allows website administrators to specify endpoints where browsers can send violation reports from security policies like Content Security Policy (CSP). This header is marked as EXPERIMENTAL on MDN and is not included when using the default builder configuration.

**New Features:**

- New `ReportingEndpointsPolicy` model for configuring endpoint name-to-URI mappings
- `UseReportingEndpointsPolicy` builder method for middleware configuration
- Support for the modern `report-to` directive in Content Security Policy
- `RemoveTrailingCharacter` extension method for StringBuilder utility operations
- Comprehensive test coverage maintaining 65%+ code coverage requirement
- Full documentation and code examples for implementation

**Example Usage:**

```csharp
var reportingEndpoints = new Dictionary<string, Uri> {
    { "standard", new Uri("https://localhost:5000/reporting-endpoint") }
};
var config = SecureHeadersMiddlewareBuilder.CreateBuilder()
    .UseReportingEndpointsPolicy(reportingEndpoints)
    .Build();
app.UseSecureHeadersMiddleware(config);
```

Note: The legacy `report-uri` directive continues to be supported but is marked as obsolete in favor of the modern `report-to` directive.

#### Version 10.2.x

This version corrects an issue where properties in model classes within the `OwaspHeaders.Core.Models` namespace were incorrectly marked as `private` following ReSharper recommendations in an earlier build. These properties need to be `public` for proper serialization support and external consumption of the library.

**Changes:**

- Corrected accessibility of properties in the following model classes:
  - `CacheControl` - 5 properties (Private, MaxAge, NoCache, MustRevalidate, NoStore)
  - `ContentSecurityPolicySandBox` - 1 property (SandboxTypes)
  - `HstsConfiguration` - 2 properties (IncludeSubDomains, MaxAge)
  - `CrossOriginOpenerPolicy` - 1 property (OptionValue)
  - `CrossOriginResourcePolicy` - 1 property (OptionValue)
  - `CrossOriginEmbedderPolicy` - 1 property (OptionValue)
  - `XFrameOptionsConfiguration` - 1 property (OptionValue)
  - `ExpectCt` - 3 properties (Enforce, MaxAge, ReportUri)
  - `ContentSecurityPolicyConfiguration` - 4 properties (PluginTypes, BlockAllMixedContent, UpgradeInsecureRequests, Referrer)
- Added `.editorconfig` rules to suppress ReSharper "Member can be private" warnings for the Models namespace globally
- This ensures forward compatibility - any new model classes added to `src/Models/` will automatically have this warning suppressed

**Impact:**

- All affected properties are now properly accessible for serialization scenarios
- No breaking changes to existing functionality
- Improved maintainability with centralized ReSharper configuration

#### Version 10.3.x

This version marks the Expect-CT opt-in as `[Obsolete]`, addressing issue #198. The Expect-CT header has been deprecated by OWASP (see the [OWASP Secure Headers Project page on Expect-CT](https://owasp.org/www-project-secure-headers/#expect-ct)). It was already absent from `BuildDefaultConfiguration` as of Version 6; the opt-in surface is retained so existing usages continue to compile, but it is no longer recommended and will be removed in a future major version.

**Changes:**

- Added `[Obsolete]` attribute to `SecureHeadersMiddlewareBuilder.UseExpectCt` with a message pointing callers at the OWASP deprecation notice.
- Added `[Obsolete]` to the *setters* of `SecureHeadersMiddlewareConfiguration.UseExpectCt` and `SecureHeadersMiddlewareConfiguration.ExpectCt` so that callers who bypass the builder extension and assign these properties directly (for example from `Program.cs`) also see the deprecation warning. The getters remain non-obsolete so that the middleware can read the flag and configuration at request time without producing warnings.
- Added a test asserting that `BuildDefaultConfiguration()` leaves `UseExpectCt = false` and `ExpectCt = null`, guarding against future regressions that would re-add Expect-CT to the default header chain.
- Added a reflection-based test asserting that `UseExpectCt` carries the `[Obsolete]` attribute, so the deprecation marker cannot be removed silently.

**Impact:**

- Callers of `UseExpectCt`, or of `config.UseExpectCt = ...` / `config.ExpectCt = ...`, will see a compiler warning (`CS0618`) prompting them to remove or suppress the opt-in.
- No runtime behaviour change: Expect-CT remains opt-in and absent from the default header chain.

#### Version 10.4.x

This version addresses [issue #220](https://github.com/GaProgMan/OwaspHeaders.Core/issues/220), where setting a `UseX` flag on `SecureHeadersMiddlewareConfiguration` directly (i.e. bypassing the matching builder extension on `SecureHeadersMiddlewareBuilder`) would surface as an unhandled `NullReferenceException` on the first request handled by the middleware. The middleware now validates the configuration on first invoke and raises a diagnostic exception listing every mismatch, so the misconfiguration is named explicitly rather than reaching the consuming application as a generic null reference.

**Changes:**

- Added `SecureHeadersMiddlewareConfiguration.Validate()` which returns one descriptive issue string per `UseX` flag that is `true` without its matching configuration object populated. An empty list indicates a consistent configuration.
- `SecureHeadersMiddleware.InvokeAsync` now calls the validator on its first invocation. If any issues are reported, the consolidated message is logged at `LogLevel.Error` against event ID `3001` (`ConfigurationError`) and an `ArgumentException` is thrown.
- Added regression tests covering the scenario from issue #220, the multi-mismatch case (every offending flag is named in a single message), and the valid-configuration baseline.
- Added a logging test asserting that the consolidated configuration error fires the expected event ID and contains every offending flag name.

**Impact:**

- Behaviour change: an enabled `UseX` flag with a null configuration object now raises `ArgumentException` (with a message naming the offending flag and pointing at the builder) rather than `NullReferenceException`. The failure mode moves from a generic crash inside the framework to a diagnostic exception identifying the misconfiguration.
- Valid configurations built via `SecureHeadersMiddlewareBuilder` are unaffected; the validator runs once per middleware instance and short-circuits on subsequent requests.
- A future major version will additionally restrict the `UseX` flag and configuration-object setters so this misuse is prevented at compile time.

#### Version 10.5.x

This version addresses [issue #261](https://github.com/GaProgMan/OwaspHeaders.Core/issues/261), where the options passed to `UseCacheControl` could not be combined. `CacheControl.BuildHeaderValue()` returned as soon as it found the first option that was set (`noCache`, then `private`, then `mustRevalidate`), silently discarding the rest. For example, `UseCacheControl(noCache: true)` produced `no-cache` and dropped `no-store`, even though `noStore` defaults to `true`.

The default value (`max-age=0,no-store`) also lacked `no-cache`. ASP.NET Core's antiforgery system requires both `no-cache` and `no-store` on any response that includes an antiforgery token, so every Razor page or MVC view containing a `<form method="post">` had its Cache-Control header overridden, and a `ResponseCacheHeadersOverridenToNoCache` warning logged, on every request.

**Changes:**

- `CacheControl.BuildHeaderValue()` now includes every directive whose option is set, in the order `private`, `no-cache`, `no-store`, `max-age=<value>`, `must-revalidate`, separated by `, `.
- The default value of the `noCache` parameter on both `SecureHeadersMiddlewareBuilder.UseCacheControl` and the `CacheControl` constructor has changed from `false` to `true`. The default Cache-Control value is now `no-cache, no-store, max-age=0`.
- Removed the trailing comma which was produced by `UseCacheControl(noStore: false)`.
- A negative `maxAge` is now sent as `max-age=0`, as a negative value is not a valid `max-age` (previously, `max-age=-1` would be sent).
- Completed the XML documentation for `UseCacheControl`, and removed an `<exception>` entry which did not apply to it.
- Added regression tests covering combinations of options, and an end-to-end test asserting that the default configuration is neither overridden by, nor causes a warning from, ASP.NET Core antiforgery.

**Impact:**

- Behaviour change: the default Cache-Control value changes from `max-age=0,no-store` to `no-cache, no-store, max-age=0`. As `no-store` was already present, this does not change what browsers and proxies cache.
- Behaviour change: calls which set `private`, `mustRevalidate` or `noCache` now also include `no-store` and `max-age` (and `no-cache`, which is on by default). For example, `UseCacheControl(@private: true)` previously produced `private`, and now produces `private, no-cache, no-store, max-age=0`. If you relied on the previous behaviour to allow responses to be cached, pass `noCache: false, noStore: false` explicitly.
- Behaviour change: configurations which allowed caching with `UseCacheControl(maxAge: N, noStore: false)` now also include `no-cache` (on by default), producing `no-cache, max-age=N`. This requires caches to revalidate the response before every reuse, which effectively disables the `max-age`. To keep the previous behaviour, pass `noCache: false` as well, e.g. `UseCacheControl(maxAge: 3600, noCache: false, noStore: false)` produces `max-age=3600`.
- Applications using `app.UseSecureHeadersMiddleware()` (i.e. the default configuration) receive the new default value by upgrading the package, as the default configuration is built inside the library.
- Applications which call `UseCacheControl(...)` or `new CacheControl(...)` themselves receive the new `noCache` default only once they are recompiled against this version, as C# optional parameter defaults are compiled into the calling code. Until then, `UseCacheControl()` continues to produce `no-store, max-age=0`, which ASP.NET Core antiforgery will still override and warn about.
- `CacheControl` instances deserialised from JSON which omits `NoCache` now have `NoCache` set to `true`, as System.Text.Json uses the constructor's parameter defaults for missing values.

Version 10.5.1 addresses [issue #239](https://github.com/GaProgMan/OwaspHeaders.Core/issues/239), where a `null` entry in the list of URLs to ignore made the middleware throw a `NullReferenceException` on every request which did not match an earlier entry in the list. The middleware compared each entry by calling `Equals` on it, and nothing stopped a null entry from reaching the list: `SetUrlsToIgnore` and the `urlIgnoreList` parameter of `UseSecureHeadersMiddleware` both store the list as given, and `SecureHeadersMiddlewareConfiguration.UrlsToIgnore` can also be assigned directly.

**Changes:**

- The comparison in the middleware now uses `string.Equals(url, path, StringComparison.InvariantCulture)`, so a null entry never matches a request rather than throwing.
- Added regression tests covering a null entry supplied through `SetUrlsToIgnore`, through the `urlIgnoreList` parameter, and by assigning `UrlsToIgnore` directly, and asserting that a null entry does not stop a later entry from matching.

**Impact:**

- Bug fix: a null entry in the list of URLs to ignore is now skipped. Requests which match another entry are still ignored, and every other request receives the configured headers.
- No other behaviour changes. A null entry is not rejected when the list is configured; rejecting it is a change in behaviour, so it is left for a major version.

Version 10.5.2 addresses [GHSA-627x-g782-38qh](https://github.com/GaProgMan/OwaspHeaders.Core/security/advisories/GHSA-627x-g782-38qh) ([issue #284](https://github.com/GaProgMan/OwaspHeaders.Core/issues/284)), a security defect present since report-only mode was added in 2019, where configuring both an enforcing Content-Security-Policy and a report-only one sent only the `Content-Security-Policy-Report-Only` header. The enforcing `Content-Security-Policy` header was silently dropped, with no validation issue and no warning, so an application could believe it was enforcing a policy while browsers only reported violations of it. This is a backport of the fix released in 11.0.1, for applications which cannot yet move to version 11.

Thanks to Nuryudi BREAKDOWN ([bakayaroww](https://github.com/bakayaroww)) for reporting this privately.

**Changes:**

- The middleware now sends `Content-Security-Policy` whenever an enforcing policy is configured, and `Content-Security-Policy-Report-Only` whenever a report-only policy is configured. When both are configured, both headers are sent, whichever order the builder methods are called in.
- Added regression tests covering both call orders, validation of the combined configuration, and `SetCspUris` applying to the enforcing header when both policies are configured.

**Impact:**

- Behaviour change: applications which configure both an enforcing and a report-only policy now send the enforcing header, so browsers start blocking whatever it disallows. That is what the configuration always asked for, but the enforcing policy has never been in effect for these applications, so test it before deploying the upgrade.
- Applications which configure only one of the two policies are unaffected.
- No other behaviour changes. In particular, `SetCspUris` and `SetCspSandBox` still apply only to the enforcing policy on 10.x; making them apply to the report-only policy too ([issue #240](https://github.com/GaProgMan/OwaspHeaders.Core/issues/240)) is a version 11 change and is not backported.

### Version 9

This version dropped support for .NET 6 and .NET 7, as they are no longer supported by Microsoft. It also added support for .NET 9.

All projects in the [GitHub repo](https://github.com/GaProgMan/OwaspHeaders.Core) now build and run with either .NET 8 or .NET 9, whichever is present (deferring to the highest version number if both are present). As of November 19th, 2024 there are no new features in Version 9, so if you still need to use the NuGet package with .NET 6 or 7 please use Version 8 of the package.

#### Version 9.9.x

This version adds support for the Clear-Site-Data HTTP header, addressing issue #32 and implementing the OWASP Secure Headers Project recommendation. The Clear-Site-Data header instructs browsers to clear client-side data (cache, cookies, storage) for specific paths, which is particularly important for logout endpoints to ensure complete session termination and prevent session hijacking.

**New Features:**

- Clear-Site-Data header support with path-specific configuration
- OWASP recommended default values (`"cache","cookies","storage"`)
- Support for all standard directives: "cache", "cookies", "storage", "executionContexts", and wildcard "*"
- Enum-based type safety with `ClearSiteDataOptions`
- Path-specific customization of which data types to clear
- Integration with existing middleware builder pattern
- Comprehensive documentation and examples for logout scenarios
- Full backward compatibility with existing configurations

See the [Clear-Site-Data documentation](https://gaprogman.github.io/OwaspHeaders.Core/configuration/Clear-Site-Data/) for detailed configuration options and examples.

#### Version 9.8.x

This version introduces comprehensive logging support via the `ILogger<SecureHeadersMiddleware>` interface, following Andrew Lock's high-performance logging best practices. The logging functionality provides visibility into middleware operations, helping developers troubleshoot configuration issues and monitor security header application.

**New Features:**

- Information-level logs for successful operations (middleware initialisation, headers added)
- Warning logs for configuration issues and header operation failures  
- Error logs for validation failures and middleware exceptions
- Debug logs for detailed header addition information
- Configurable Event IDs (1000-3999 range) to avoid conflicts with application logging
- High-performance logging with log level checking to minimise performance impact
- 100% backward compatibility - existing applications continue to work without changes

The logging is automatically enabled when an `ILogger<SecureHeadersMiddleware>` is available in dependency injection. Developers can customise Event IDs using `WithLoggingEventIdBase()` or `WithLoggingEventIds()` methods to avoid conflicts with existing application Event ID schemes.

See the [Logging documentation](https://gaprogman.github.io/OwaspHeaders.Core/logging) for detailed configuration options and examples.

#### Version 9.7.x

This version saw the addition of both the [Cross-Origin-Opener-Policy](https://gaprogman.github.io/OwaspHeaders.Core/configuration/Cross-Origin-Opener-Policy/) (COEP) and [Cross-Origin-Embedder-Policy](https://gaprogman.github.io/OwaspHeaders.Core/configuration/Cross-Origin-Embedder-Policy/) (COEP) headers; bringing the total number of supported headers to 83% complete (or 10 of the 12 recommended headers and values).

#### Version 9.6.x

This version saw the addition of a number of _very_ small changes to the middleware's `Invoke` method which aimed to increase efficiency, reduce working memory usage, and increase execution speed. 

#### Version 9.5.x

This version saw the addition of attestation generation on both a per PR-build and Release basis. See the [Attestations](https://gaprogman.github.io/OwaspHeaders.Core/attestations) page of the documentation to read about how you can verify the attestations per build or release.

#### Version 9.2.x

A number of small optimisations for generating HTTP header values have been made. There are also new Guard clauses in place to protect from a number of null or null/whitespace issues. All using statements have been cleaned up, with a large number placed in relevant global usings files.

**BREAKING CHANGE**: Removal of the X-Powered-By header has been completely removed in this version. The reason for this is that the X-Powered-By header is included by the reverse proxy, which ASP .NET Core has no control over. See the section in the Readme labelled "Server Header: A Warning" for details on how to remove this header.

#### Version 9.1.x

The `max-age` value for the Strict-Transport-Security (HSTS) header was updated to the OWASP recommended value of 31536000 (365 days).

### Version 8

This version dropped support for support for ASP .NET Core on .NET Framework workflows. This means that, from version 8 onwards, this package will no longer work with .NET Framework workloads. This decision was made as Microsoft have dropped support for ASP .NET Core on .NET Framework workloads. This can be seen in the ASP .NET Core support documentation [here](https://dotnet.microsoft.com/en-us/platform/support/policy/aspnet#dotnet-core)

> To help facilitate migrating applications to ASP.NET Core on .NET Core, the specified ASP.NET Core 2.1 packages (latest patched version only) will be supported on the .NET Framework and follow the support cycle for those .NET Framework versions. ASP.NET Core 2.1 is defined as "Tools" in the Microsoft Support Lifecycle Policy
> Source: https://dotnet.microsoft.com/en-us/platform/support/policy/aspnet#dotnet-core, obtained Oct 19th, 2024.

The Example and Tests csproj files (and directories) have been renamed to make the standard `OwaspHeaders.Core.{x}` where `{x}` is either `Example` (for the ASP .NET Core application which provides an example implementation) or `Tests` for the unit tests project.

#### Community Contributions

[swharden](https://github.com/swharden) created [PR #96](https://github.com/GaProgMan/OwaspHeaders.Core/pull/96) which greatly simplified and improved the NuGet package metadata and created a wonderful logo for the project.

---

### Version 7.5

This version makes it simpler to get started with the NuGet package by simplifying the use of it in Program.cs/Composite Root. This, effectively, changes the composite root from:

```csharp
app.UseSecureHeadersMiddleware(
    SecureHeadersMiddlewareExtensions
        .BuildDefaultConfiguration()
    );
```

to:

```csharp
app.UseSecureHeadersMiddleware();
```

---

### Version 7

This version adds the Cross-Origin-Resource-Policy header with the OWASP recommended value "same-origin" to the list of default headers in the `BuildDefaultConfiguration()` extension method. This was requested via [issue #76](https://github.com/GaProgMan/OwaspHeaders.Core/issues/76).

---

### Version 6

This version removes Expect-CT Header from the list of default headers in the `BuildDefaultConfiguration()` extension method. This is related to [issue #72](https://github.com/GaProgMan/OwaspHeaders.Core/issues/72).

All code which generates the header and it's value are still present, but it is removed from the defaults. Please see the above referenced issue for details.

---

### Version 5

This version of the repo ensure that the XSS Protection header (which was removed from the list of defaults in Version 4) is simplified down to the only recommended value (i.e. "0"), so that if a consumer enables XSS Protection they will only get the one possible value.

This is related to [guidance by MDN](https://developer.mozilla.org/en-US/docs/Web/HTTP/Headers/X-XSS-Protection) and by OWASP:

> Warning: The X-XSS-Protection header has been deprecated by modern browsers and its use can introduce additional security issues on the client side. As such, it is recommended to set the header as X-XSS-Protection: 0 in order to disable the XSS Auditor, and not allow it to take the default behavior of the browser handling the response. Please use Content-Security-Policy instead.

---

### Version 4

This version of the repo removed the XSS Protection Header from the list of default headers in the `BuildDefaultConfiguration()` extension method. This is related to [issue #44](https://github.com/GaProgMan/OwaspHeaders.Core/issues/44).

#### Version 4.0.1 Specific Changes

It was noticed that the `server:` header was not removed (this is defaulted to `server: kestrel` when running locally). Removal of this header was added when the `RemovePoweredByHeader` option (in the `SecureHeadersMiddlewareBuilder`) was chosen.

#### Version 4.2.0 Specific Changes

It was [requested](https://github.com/GaProgMan/OwaspHeaders.Core/issues/60) that a `Content-Security-Policy-Report-Only` header could be added. This header was added in version 4.0.2 of the library.

#### Version 4.4.0 Specific Changes

The beginnings of the Cache-Control header were added via a [PR](https://github.com/GaProgMan/OwaspHeaders.Core/pull/63). This PR was sent in via GitHub user [mkokabi](https://github.com/mkokabi).

#### Version 4.5.0 Specific Changes

It was pointed out that the Cache-Control header PR was incomplete, and caused production systems to begin caching responses which should not have been cached. This version brings in a configuration for the Cache-Control header which allows the user to add the following directives:

- `no-cache`
- `no-store`
- `must-revalidate`

These directives are added when building the configuration:

```c#
return SecureHeadersMiddlewareBuilder
    .CreateBuilder()
    .UseHsts()
    .UseXFrameOptions()
    .UseContentTypeOptions()
    .UseContentDefaultSecurityPolicy()
    .UsePermittedCrossDomainPolicies()
    .UseReferrerPolicy()
    .UseCacheControl() // <- this line
    .UseExpectCt(string.Empty, enforce: true)
    .RemovePoweredByHeader()
    .Build();
```

The above directives are added via `bool`s. For example, in order to add the `no-cache` header, you need to alter the call to `UseCacheControl()` to look like `UseCacheControl(noCache: true)`.

### Version 3

This version of the repo removed the dependency on .NET Core 2.0, and replaced it with a dependency on .NET Standard 2.0 (via the `netstandard2.0` Target Framework Moniker), and the version of the [Microsoft.AspNetCore.Http.Abstractions](https://www.nuget.org/packages/Microsoft.AspNetCore.Http.Abstractions/) was upped to version 2.1.1

This version of the repo was also changed to use the [Builder Pattern](https://en.wikipedia.org/wiki/Builder_pattern) for creating an instance of the `SecureHeadersMiddlewareConfiguration` class. This decision was taken because the configuration should be a build-time decision, rather than a runtime one. As such, a default builder was created for the `SecureHeadersMiddlewareConfiguration` class, which could be generated by calling the following:

``` csharp
app.UseSecureHeadersMiddleware(SecureHeadersMiddlewareExtensions.BuildDefaultConfiguration());
```

within the Startup class. This would call the following method:

``` csharp
public static SecureHeadersMiddlewareConfiguration BuildDefaultConfiguration()
{
    return SecureHeadersMiddlewareBuilder
        .CreateBuilder()
        .UseHsts()
        .UseXFrameOptions()
        .UseXSSProtection()
        .UseContentTypeOptions()
        .UseContentDefaultSecurityPolicy()
        .UsePermittedCrossDomainPolicies()
        .UseReferrerPolicy()
        .Build();
}
```

#### Version 3.0.0.0-2 Specific Changes

The `CspCommandType` enum was added, and consumed when creating Content Security Policy directives. This greatly simplifies the creation of Content Security policy directives, as the previous versions of the library used hard coded rules to decide whether a CSP rule was a directive (e.g. 'self') or a URL.

Also included where various changes in the placement of semi-colon characters (i.e. ';') within the hard coded string values for certain headers. These are replaced with a single semi-colon which is appended to the header at the very end of rendering it's value.

#### Version 3.0.0.3 Specific Changes

This version fixed casing based typos to the `XFrameOptions` enum. It also fixed case based typos in the rendered values for the X-Frame-Options header value (i.e. `sameorigin` was replaced with `SOMEORIGIN`)

#### Version 3.1.0.0 Specific Changes

Added support for removing the `X-Powered-By` header value. This required the creation of an extension method called `TryRemoveHeader`, which would return true/false based on whether the header was present and could be removed. This was also added to the default configuration by adding a call to `RemovePoweredByHeader()` to the default config builder.

#### Version 3.1.0.1 Specific Changes

This version fixed a typo-based issue which was created during the 3.0.0.3 changes: namely `XFrameOptions.Sameorigin` was rendering as `SOMEORIGIN`. This was changed to `SAMEORIGIN` in this version.

#### Version 3.1.1 Specific Changes

An SVG logo was added to the project, ready to be consumed in the NuSpec file.

#### Version 3.2.0 Specific Changes

Support for the `Expect-CT` header was added - as per [this issue](https://github.com/GaProgMan/OwaspHeaders.Core/issues/19). The addition of this header was exposed via an extension method called `UseExpectCt()` which can be called when building the configuration object.

#### Version 3.2.2 Specific Changes

Removed the explicit dependency on the Microsoft.AspNetcore.All metapackage - as per [this issue](https://github.com/GaProgMan/OwaspHeaders.Core/issues/28). This change required taking a direct dependency on the Microsoft.AspNetCore.Http.Abstractions package (which is what the metapackage was supplying).

---

### Version 2

This version of the repo continued to use the `secureHeaderSettings.json`, which was consumed in the Startup class. However, this version of the repo has an explicit dependency on .NET Core 2.0 (it uses the `netcoreapp2.0` Target Framework Moniker), and [Microsoft.AspNetCore.Http.Abstractions version 2.0.0](https://www.nuget.org/packages/Microsoft.AspNetCore.Http.Abstractions/2.0.0).

### Version 1

The initial version of the repo relied on the presence of .NET Standard 1.0 and [Microsoft.AspNetCore.Http.Abstractions version 1.1.1](https://www.nuget.org/packages/Microsoft.AspNetCore.Http.Abstractions/1.1.1).

The initial version of the repo used a file called `secureHeaderSettings.json` which took the following format:

``` json
{
    "SecureHeadersMiddlewareConfiguration": {
        "UseHsts": "true",
        "HstsConfiguration": {
            "MaxAge": 42,
            "IncludeSubDomains": "true"
        },
        "UseHpkp": "true",
        "HPKPConfiguration" :{
            "PinSha256" : [
                "e927fad33f9eb96126896413502a1034be0ca379dec377fb891feb9ebc720e47"
                ],
            "MaxAge": 3,
            "IncludeSubDomains": "true",
            "ReportUri": "https://github.com/GaProgMan/OwaspHeaders.Core"
        },
        "UseXFrameOptions": "true",
        "XFrameOptionsConfiguration": {
            "OptionValue": "allowfrom",
            "AllowFromDomain": "com.gaprogman.dotnetcore"
        },
        "UseXssProtection": "true",
        "XssConfiguration": {
            "XssSetting": "oneReport",
            "ReportUri": "https://github.com/GaProgMan/OwaspHeaders.Core"
        },
        "UseXContentTypeOptions": "true",
        "UseContentSecurityPolicy": "true",
        "ContentSecurityPolicyConfiguration": {
            "BlockAllMixedContent": "true",
            "UpgradeInsecureRequests": "true"
        }
    }
}
```

This was read and used to construct an instance of the `SecureHeadersMiddlewareConfiguration` class (which represented the values used to render the secure headers) at runtime.

The json file containing the configuration was loaded in the Startup class in the following manner:

``` csharp
public Startup(IHostingEnvironment env)
{
    var builder = new ConfigurationBuilder()
    .SetBasePath(env.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
    .AddJsonFile("secureHeaderSettings.json", optional:true, reloadOnChange: true)
    .AddEnvironmentVariables();
    Configuration = builder.Build();
}
```

As the code used the default configuration builder, changing the contents of the `secureHeaderSettings.json` would force the consuming application to reboot. This would mean that requests which were being dealt with _could_ be destroyed, and responses never generated for them.