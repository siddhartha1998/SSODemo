using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using SingleSignOn.Api.Models;
using System.Security.Claims;

namespace SingleSignOn.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly Authentication.ExternalAuthProviderService _providerService;

    public AccountController(
        SignInManager<ApplicationUser> signInManager, 
        UserManager<ApplicationUser> userManager,
        Authentication.ExternalAuthProviderService providerService)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _providerService = providerService;
    }

    [HttpGet("login/{provider}")]
    public IActionResult Login(string provider, string returnUrl = "/")
    {
        var authProvider = _providerService.GetProvider(provider);
        if (authProvider == null)
        {
            return BadRequest($"Provider '{provider}' is not supported.");
        }

        var redirectUrl = Url.Action("ExternalLoginCallback", "Account", new { returnUrl }) ?? throw new Exception("Redirect URL cannot be null");
        var properties = authProvider.ConfigureProperties(redirectUrl);
        return Challenge(properties, provider);
    }

    [HttpGet("callback")]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        if (remoteError != null)
        {
            return BadRequest($"Error from external provider: {remoteError}");
        }

        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info == null)
        {
            return RedirectToAction(nameof(Login));
        }

        var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
        if (result.Succeeded)
        {
            return Redirect(returnUrl ?? "/");
        }

        if (result.IsLockedOut)
        {
            return BadRequest("User locked out.");
        }

        // If the user does not have an account, create one.
        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        if (email == null)
        {
            return BadRequest("Email not provided by external provider.");
        }

        var user = new ApplicationUser { UserName = email, Email = email, FullName = info.Principal.FindFirstValue(ClaimTypes.Name) };
        var createResult = await _userManager.CreateAsync(user);
        if (createResult.Succeeded)
        {
            createResult = await _userManager.AddLoginAsync(user, info);
            if (createResult.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return Redirect(returnUrl ?? "/");
            }
        }

        return BadRequest("Failed to create user.");
    }

    [Authorize(AuthenticationSchemes = OpenIddict.Validation.AspNetCore.OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)]
    [HttpGet("user")]
    public async Task<IActionResult> GetCurrentUser()
    {
        // Try getting user from Identity's standard way, or from OpenIddict's sub claim
        var userId = User.FindFirstValue(OpenIddictConstants.Claims.Subject);
        var user = await _userManager.GetUserAsync(User) ?? 
                   (userId != null ? await _userManager.FindByIdAsync(userId) : null);

        if (user == null)
        {
            return Unauthorized();
        }

        return Ok(new
        {
            user.Email,
            user.UserName,
            user.FullName
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok();
    }
}
