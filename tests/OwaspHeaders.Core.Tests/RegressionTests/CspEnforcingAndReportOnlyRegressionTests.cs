using OwaspHeaders.Core.Helpers;

namespace OwaspHeaders.Core.Tests.RegressionTests;

/// <summary>
/// Regression tests for https://github.com/GaProgMan/OwaspHeaders.Core/security/advisories/GHSA-627x-g782-38qh
///
/// Configuring both an enforcing Content-Security-Policy and a report-only one used to emit only
/// the Content-Security-Policy-Report-Only header, silently dropping the enforcing
/// Content-Security-Policy header. The application believed it was enforcing a policy while the
/// browser only reported violations. Both headers must be emitted, whichever order the builder
/// methods are called in.
/// </summary>
public class CspEnforcingAndReportOnlyRegressionTests
{
    private const string ReportUri = "https://example.com/csp-report";

    private readonly RequestDelegate _onNext = _ => Task.CompletedTask;

    [Fact]
    public async Task EnforcingThenReportOnly_EmitsBothHeaders()
    {
        var config = SecureHeadersMiddlewareBuilder
            .CreateBuilder()
            .UseDefaultContentSecurityPolicy()
            .UseContentSecurityPolicyReportUriOnly(ReportUri)
            .Build();
        var context = new DefaultHttpContext();

        await new SecureHeadersMiddleware(_onNext, config).InvokeAsync(context);

        Assert.Equal("script-src 'self';object-src 'self';block-all-mixed-content;upgrade-insecure-requests;",
            context.Response.Headers[Constants.ContentSecurityPolicyHeaderName]);
        Assert.Equal($"block-all-mixed-content;upgrade-insecure-requests;report-uri {ReportUri};",
            context.Response.Headers[Constants.ContentSecurityPolicyReportOnlyHeaderName]);
    }

    [Fact]
    public async Task ReportOnlyThenEnforcing_EmitsBothHeaders()
    {
        var config = SecureHeadersMiddlewareBuilder
            .CreateBuilder()
            .UseContentSecurityPolicyReportUriOnly(ReportUri)
            .UseDefaultContentSecurityPolicy()
            .Build();
        var context = new DefaultHttpContext();

        await new SecureHeadersMiddleware(_onNext, config).InvokeAsync(context);

        Assert.Equal("script-src 'self';object-src 'self';block-all-mixed-content;upgrade-insecure-requests;",
            context.Response.Headers[Constants.ContentSecurityPolicyHeaderName]);
        Assert.Equal($"block-all-mixed-content;upgrade-insecure-requests;report-uri {ReportUri};",
            context.Response.Headers[Constants.ContentSecurityPolicyReportOnlyHeaderName]);
    }

    [Fact]
    public void EnforcingAndReportOnly_IsAValidConfiguration()
    {
        var config = SecureHeadersMiddlewareBuilder
            .CreateBuilder()
            .UseDefaultContentSecurityPolicy()
            .UseContentSecurityPolicyReportUriOnly(ReportUri)
            .Build();

        Assert.True(config.UseContentSecurityPolicy);
        Assert.True(config.UseContentSecurityPolicyReportOnly);
        Assert.Empty(config.Validate());
    }

    [Fact]
    public async Task SetCspUris_WithEnforcingAndReportOnly_AppliesToTheEnforcingHeader()
    {
        var config = SecureHeadersMiddlewareBuilder
            .CreateBuilder()
            .UseContentSecurityPolicy(blockAllMixedContent: false, upgradeInsecureRequests: false)
            .UseContentSecurityPolicyReportUriOnly(ReportUri, blockAllMixedContent: false,
                upgradeInsecureRequests: false)
            .SetCspUris([ContentSecurityPolicyHelpers.CreateSelfDirective()], CspUriType.DefaultUri)
            .Build();
        var context = new DefaultHttpContext();

        await new SecureHeadersMiddleware(_onNext, config).InvokeAsync(context);

        Assert.Equal("default-src 'self';",
            context.Response.Headers[Constants.ContentSecurityPolicyHeaderName]);
    }
}
