using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.API.Middleware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var tenantService = context.RequestServices.GetService<ICurrentTenantService>();

            if (tenantService is not null && context.User.Identity?.IsAuthenticated == true)
            {
                var tenantIdClaim = context.User.FindFirst("TenantId")?.Value;
                var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var roleClaim = context.User.FindFirst(ClaimTypes.Role)?.Value;
                var tenantNameClaim = context.User.FindFirst("TenantName")?.Value;

                if (Guid.TryParse(tenantIdClaim, out var tenantId) && Guid.TryParse(userIdClaim, out var userId))
                {
                    tenantService.SetTenant(tenantId, userId, roleClaim ?? string.Empty, tenantNameClaim);
                }
            }

            await _next(context);
        }
    }
}
