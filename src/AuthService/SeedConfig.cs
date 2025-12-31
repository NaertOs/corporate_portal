using Duende.IdentityServer.Models;
using Duende.IdentityServer.EntityFramework.Mappers;

namespace AuthService;

public static class SeedConfig
{
    public static void EnsureSeedData(Duende.IdentityServer.EntityFramework.DbContexts.ConfigurationDbContext context)
    {
        if (!context.Clients.Any())
        {
            context.Clients.Add(new Client
            {
                ClientId = "portal-frontend",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = false,
                RedirectUris = { "http://localhost:3000/signin-oidc" },
                PostLogoutRedirectUris = { "http://localhost:3000/" },
                AllowedCorsOrigins = { "http://localhost:3000" },
                AllowedScopes = { "openid", "profile", "testing-api" },
                AllowAccessTokensViaBrowser = true
            }.ToEntity());
        }

        if (!context.IdentityResources.Any())
        {
            context.IdentityResources.Add(new IdentityResources.OpenId().ToEntity());
            context.IdentityResources.Add(new IdentityResources.Profile().ToEntity());
        }

        if (!context.ApiScopes.Any())
        {
            context.ApiScopes.Add(new ApiScope("testing-api", "Testing Service API").ToEntity());
        }

        context.SaveChanges();
    }
}