using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using SingleSignOn.Api.Models;

namespace SingleSignOn.Api.Authentication.Providers;

public class GitHubAuthProvider : IExternalAuthProvider
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public GitHubAuthProvider(SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    public string ProviderName => "GitHub";

    public AuthenticationProperties ConfigureProperties(string redirectUrl)
    {
        return _signInManager.ConfigureExternalAuthenticationProperties(ProviderName, redirectUrl);
    }
}
