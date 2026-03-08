using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using SingleSignOn.Api.Models;

namespace SingleSignOn.Api.Authentication.Providers;

public class AppleAuthProvider : IExternalAuthProvider
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AppleAuthProvider(SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    public string ProviderName => "Apple";

    public AuthenticationProperties ConfigureProperties(string redirectUrl)
    {
        return _signInManager.ConfigureExternalAuthenticationProperties(ProviderName, redirectUrl);
    }
}
