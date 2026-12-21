# Changelog

This changelog represents all the major (i.e. breaking) changes made to the OwaspHeaders.Core project since it's inception. Early in the repo's development, GitHub's "releases" where used to release builds of the code repo. However shortly after it's inception, builds and releases where moved to [AppVeyor](https://ci.appveyor.com/project/GaProgMan/owaspheaders-core). Because of this, the releases on the GitHub repo became stale.

## TL;DR

| Major Version Number | Changes                                                                                                                                                                                                                                                                                                                                                                                                                     |
|----------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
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