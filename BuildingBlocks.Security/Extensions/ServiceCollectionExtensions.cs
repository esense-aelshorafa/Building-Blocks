using System.Text;
using eSense.PlatformX.BuildingBlocks.Common.Entities;
using eSense.PlatformX.BuildingBlocks.Security.Authentication;
using eSense.PlatformX.BuildingBlocks.Security.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace eSense.PlatformX.BuildingBlocks.Security.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPlatformAuthentication(
        this IServiceCollection services,
        Action<JwtOptions> configureJwt,
        Action<OidcOptions>? configureOidc = null)
    {
        var jwtOptions = new JwtOptions();
        configureJwt(jwtOptions);

        services.Configure(configureJwt);
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        var authBuilder = services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptions.Secret)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = "roles",
                    NameClaimType = "name"
                };
            });

        if (configureOidc is not null)
        {
            var oidcOptions = new OidcOptions();
            configureOidc(oidcOptions);

            services.Configure(configureOidc);

            authBuilder.AddOpenIdConnect(options =>
            {
                options.Authority = oidcOptions.Authority;
                options.ClientId = oidcOptions.ClientId;
                options.ClientSecret = oidcOptions.ClientSecret;
                options.SaveTokens = true;

                foreach (var scope in oidcOptions.Scopes)
                    options.Scope.Add(scope);
            });
        }

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        return services;
    }

    public static IServiceCollection AddPlatformAuthorization(
        this IServiceCollection services,
        Action<AuthorizationOptions>? configure = null)
    {
        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            configure?.Invoke(options);
        });

        return services;
    }
}
