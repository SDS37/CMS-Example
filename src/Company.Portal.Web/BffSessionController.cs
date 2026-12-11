using System.Security.Claims;
using Company.Portal.Invoices;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Company.Portal.Web;

[ApiController]
[Route("bff")]
public sealed class BffSessionController(IHostEnvironment environment) : ControllerBase
{
    public const string UserHeader = "X-User-Sub";

    [HttpGet("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromHeader(Name = UserHeader)] string? subject)
    {
        if (!environment.IsDevelopment())
        {
            AuthenticationProperties properties = new()
            {
                RedirectUri = LocalReturnPath.Home
            };

            return Challenge(properties, OpenIdConnectDefaults.AuthenticationScheme);
        }

        string signedInSubject = string.IsNullOrWhiteSpace(subject)
            ? DemoInvoiceCatalog.DefaultSubject
            : subject;

        var identity = new ClaimsIdentity(
            [new Claim("sub", signedInSubject), new Claim(ClaimTypes.NameIdentifier, signedInSubject)],
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return Redirect(LocalReturnPath.Home);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }
}
