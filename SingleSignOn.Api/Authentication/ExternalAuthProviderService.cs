using SingleSignOn.Api.Authentication.Providers;

namespace SingleSignOn.Api.Authentication;

public class ExternalAuthProviderService
{
    private readonly IEnumerable<IExternalAuthProvider> _providers;

    public ExternalAuthProviderService(IEnumerable<IExternalAuthProvider> providers)
    {
        _providers = providers;
    }

    public IExternalAuthProvider? GetProvider(string providerName)
    {
        return _providers.FirstOrDefault(p => p.ProviderName.Equals(providerName, StringComparison.OrdinalIgnoreCase));
    }
}
