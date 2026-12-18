using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using WebProjesi.Models;

namespace WebProjesi.Security
{
    public class McpBearerAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "McpBearer";
        private readonly UserManager<Kullanici> _userManager;

        public McpBearerAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            UserManager<Kullanici> userManager)
            : base(options, logger, encoder)
        {
            _userManager = userManager;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("Authorization", out var headerValues))
            {
                return AuthenticateResult.NoResult();
            }

            string authHeader = headerValues.ToString();
            if (!authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return AuthenticateResult.NoResult();
            }

            string token = authHeader["Bearer ".Length..].Trim();
            if (string.IsNullOrWhiteSpace(token))
            {
                return AuthenticateResult.Fail("Boş erişim anahtarı.");
            }

            var kullanici = await _userManager.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.McpApiKey == token);

            if (kullanici == null)
            {
                return AuthenticateResult.Fail("Geçersiz MCP erişim anahtarı.");
            }

            var roller = await _userManager.GetRolesAsync(kullanici);
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, kullanici.Id),
                new(ClaimTypes.Name, kullanici.UserName ?? kullanici.Email ?? kullanici.Id),
                new(ClaimTypes.Email, kullanici.Email ?? string.Empty)
            };

            foreach (var rol in roller)
            {
                claims.Add(new Claim(ClaimTypes.Role, rol));
            }

            var identity = new ClaimsIdentity(claims, SchemeName);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, SchemeName);

            return AuthenticateResult.Success(ticket);
        }

        protected override Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.StatusCode = StatusCodes.Status401Unauthorized;
            Response.Headers.WWWAuthenticate = "Bearer realm=\"VeterinerMcp\"";
            return Task.CompletedTask;
        }
    }
}