using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using NexaFlow.API.Middleware;
using NexaFlow.Core.Interfaces;
using NexaFlow.Infrastructure.Services;

namespace NexaFlow.Tests;

public class TenantMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_SetsTenantFromAuthenticatedUser()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddScoped<ICurrentTenantService, CurrentTenantService>();

        using var serviceProvider = services.BuildServiceProvider();
        var context = new DefaultHttpContext
        {
            RequestServices = serviceProvider
        };

        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        context.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("TenantId", tenantId.ToString()),
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim("TenantName", "TestTenant")
        }, "TestAuth"));

        var nextCalled = false;
        RequestDelegate next = _ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        };

        var middleware = new TenantMiddleware(next);

        await middleware.InvokeAsync(context);

        var tenantService = context.RequestServices.GetRequiredService<ICurrentTenantService>();
        tenantService.TenantId.Should().Be(tenantId);
        tenantService.UserId.Should().Be(userId);
        tenantService.Role.Should().Be("Admin");
        tenantService.TenantName.Should().Be("TestTenant");
        nextCalled.Should().BeTrue();
    }
}
