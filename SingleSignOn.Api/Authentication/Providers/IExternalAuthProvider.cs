using Microsoft.AspNetCore.Authentication;

namespace SingleSignOn.Api.Authentication.Providers;

public interface IExternalAuthProvider
{
    string ProviderName { get; }
    AuthenticationProperties ConfigureProperties(string redirectUrl);
}
