namespace Detailly.API.Configuration;

/// <summary>
/// Loads the repo-root <c>.env</c> for local runs (<c>dotnet run</c> / Visual Studio) and maps its plain
/// names onto the <c>Section__Key</c> names .NET configuration binds, so every secret is written once.
///
/// <para>Inside Docker there is no <c>.env</c> in the image — compose injects the <c>Section__Key</c>
/// names directly — so loading is a no-op and existing variables are never overwritten (NoClobber).</para>
///
/// <para>Only values that are identical in both environments are aliased. The connection string differs
/// by host (<c>detailly-sqlserver</c> vs <c>localhost</c>) and is deliberately absent: locally it comes
/// from the explicit <c>ConnectionStrings__Main</c> line at the bottom of .env.</para>
/// </summary>
public static class DotEnvConfiguration
{
    /// <summary>
    /// Plain <c>.env</c> name → configuration key. Keep in step with the <c>environment:</c> block of
    /// detailly-api in docker-compose.yml, which expresses the same mapping for the container.
    /// </summary>
    private static readonly (string PlainName, string ConfigurationKey)[] Aliases =
    [
        ("JWT_KEY", "Jwt__Key"),
        ("JWT_ISSUER", "Jwt__Issuer"),
        ("JWT_AUDIENCE", "Jwt__Audience"),
        ("JWT_ACCESS_TOKEN_MINUTES", "Jwt__AccessTokenMinutes"),
        ("JWT_REFRESH_TOKEN_DAYS", "Jwt__RefreshTokenDays"),

        ("STRIPE_SECRET_KEY", "Stripe__SecretKey"),
        ("STRIPE_WEBHOOK_SECRET", "Stripe__WebhookSecret"),

        ("GOOGLE_CLIENT_ID", "Authentication__Google__ClientId"),
        ("GOOGLE_CLIENT_SECRET", "Authentication__Google__ClientSecret"),

        ("ORS_API_KEY", "OpenRouteService__ApiKey"),

        ("CLOUDINARY_CLOUD_NAME", "Cloudinary__CloudName"),
        ("CLOUDINARY_API_KEY", "Cloudinary__ApiKey"),
        ("CLOUDINARY_API_SECRET", "Cloudinary__ApiSecret"),

        ("SENTRY_DSN_API", "Sentry__Dsn"),
    ];

    /// <summary>
    /// Must run before <c>WebApplication.CreateBuilder</c>: the environment-variable configuration
    /// provider snapshots the process environment when the builder is constructed.
    /// </summary>
    public static void Load()
    {
        // Walk up from the working directory (Detailly.API, or a test bin folder) to the repo root.
        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir is not null; dir = dir.Parent)
        {
            var envPath = Path.Combine(dir.FullName, ".env");
            if (File.Exists(envPath))
            {
                DotNetEnv.Env.NoClobber().Load(envPath);
                break;
            }
        }

        // An already-set configuration key always wins, so compose values and explicit
        // Section__Key overrides in .env are never replaced by the plain alias.
        foreach (var (plainName, configurationKey) in Aliases)
        {
            if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(configurationKey)))
                continue;

            var value = Environment.GetEnvironmentVariable(plainName);
            if (!string.IsNullOrWhiteSpace(value))
                Environment.SetEnvironmentVariable(configurationKey, value);
        }
    }
}
