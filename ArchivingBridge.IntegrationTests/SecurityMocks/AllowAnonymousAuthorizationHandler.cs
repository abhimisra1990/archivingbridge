using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace ArchivingBridge.IntegrationTests.SecurityMocks
{
  public class AllowAnonymousAuthorizationHandler: AuthorizationHandler<DenyAnonymousAuthorizationRequirement>
  {
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, DenyAnonymousAuthorizationRequirement requirement)
    {
      if (context != null)
      {
        var pendingRequirementsCopy = context.PendingRequirements.ToList();
        foreach (var req in pendingRequirementsCopy)
        {
          context.Succeed(req);
        }
      }

      return Task.CompletedTask;
    }
  }
}
