using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace ArchivingBridge.IntegrationTests.SecurityMocks
{
  public class MockAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
  {
    public MockAuthenticationHandler(
           IOptionsMonitor<AuthenticationSchemeOptions> options,
           ILoggerFactory logger,
           UrlEncoder encoder,
           ISystemClock clock
       )
           : base(options, logger, encoder, clock)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
      var claims = new[] { new Claim("test", "claim") };
      var identity = new ClaimsIdentity(claims, "Test");
      var principal = new ClaimsPrincipal(identity);
      var ticket = new AuthenticationTicket(principal, "Test");

      return Task.FromResult(AuthenticateResult.Success(ticket));
    }
  }
}
