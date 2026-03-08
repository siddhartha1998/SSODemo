using OpenIddict.Abstractions;
using SingleSignOn.Api.Data;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace SingleSignOn.Api.Workers;

public class ClientSeeder : IHostedService
{
    private readonly IServiceProvider _serviceProvider;

    public ClientSeeder(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.EnsureCreatedAsync();

        var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        var client = await manager.FindByClientIdAsync("angular-client");
        if (client is null)
        {
            await manager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "angular-client",
                ClientSecret = "angular-secret",
                DisplayName = "Angular Client Application",
                RedirectUris = { new Uri("http://localhost:4200/callback") },
                Permissions =
                {
                    Permissions.Endpoints.Authorization,
                    Permissions.Endpoints.Token,
                    Permissions.GrantTypes.AuthorizationCode,
                    Permissions.ResponseTypes.Code,
                    Permissions.Scopes.Email,
                    Permissions.Scopes.Profile,
                    Permissions.Scopes.Roles,
                    Permissions.Prefixes.Scope + Scopes.OpenId,
                    Permissions.Prefixes.Scope + "api",
                },
                Requirements =
                {
                    Requirements.Features.ProofKeyForCodeExchange
                }
            });
        }
        else
        {
            // Ensure existing client has the API scope permission
            var descriptor = new OpenIddictApplicationDescriptor();
            await manager.PopulateAsync(descriptor, client);
            
            if (!descriptor.Permissions.Contains(Permissions.Prefixes.Scope + "api"))
            {
                descriptor.Permissions.Add(Permissions.Prefixes.Scope + "api");
                await manager.UpdateAsync(client, descriptor);
            }
        }

        if (await manager.FindByClientIdAsync("resource_server") is null)
        {
            await manager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "resource_server",
                DisplayName = "Resource Server API",
                Permissions =
                {
                    Permissions.Endpoints.Introspection
                }
            });
        }

        var scopeManager = scope.ServiceProvider.GetRequiredService<IOpenIddictScopeManager>();
        if (await scopeManager.FindByNameAsync("api") is null)
        {
            await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
            {
                Name = "api",
                DisplayName = "Access to the Resource Server API",
                Resources =
                {
                    "resource_server"
                }
            });
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
