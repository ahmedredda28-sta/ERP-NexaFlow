using System.Text;
using AspNetCoreRateLimit;
using AutoMapper;
using Hangfire;
using Hangfire.Console;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NexaFlow.Core.Interfaces;
using NexaFlow.Infrastructure.Data;
using NexaFlow.Infrastructure.Mapping;
using NexaFlow.Infrastructure.Repositories;
using NexaFlow.Infrastructure.Services;
using NexaFlow.Infrastructure.Services.Automation;
using NexaFlow.Infrastructure.Jobs;
using NexaFlow.API.Authorization;
using NexaFlow.API.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;
using NexaFlow.Core.Validators.Auth;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.SignalR;
using NexaFlow.API.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHangfire(config =>
{
    config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
          .UseSimpleAssemblyNameTypeSerializer()
          .UseRecommendedSerializerSettings()
          .UseSqlServerStorage(
              builder.Configuration.GetConnectionString("DefaultConnection"),
              new SqlServerStorageOptions
              {
                  CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                  SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                  QueuePollInterval = TimeSpan.Zero
              });

    config.UseConsole();
});

builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = 5;
});

builder.Services.AddSignalR();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICurrentTenantService, CurrentTenantService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IWhatsAppService, WhatsAppService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ISlackService, SlackService>();
builder.Services.AddScoped<IGoogleSheetsService, GoogleSheetsService>();
builder.Services.AddScoped<IChatbotService, OllamaService>();
builder.Services.AddScoped<ChatContextBuilder>();
builder.Services.AddScoped<ITriggerHandler, StockLowTriggerHandler>();
builder.Services.AddScoped<ITriggerHandler, EmployeeAbsentTriggerHandler>();
builder.Services.AddScoped<ITriggerHandler, ScheduledTriggerHandler>();
builder.Services.AddScoped<IActionHandler, SendEmailActionHandler>();
builder.Services.AddScoped<IActionHandler, SendWhatsAppActionHandler>();
builder.Services.AddScoped<IActionHandler, SendSlackActionHandler>();
builder.Services.AddScoped<IActionHandler, CreateActivityActionHandler>();
builder.Services.AddScoped<IAutomationService, AutomationService>();
builder.Services.AddScoped<AutomationJob>();
builder.Services.AddHttpClient<IWhatsAppService, WhatsAppService>();
builder.Services.AddHttpClient<ISlackService, SlackService>();
builder.Services.AddHttpClient<IChatbotService, OllamaService>();

builder.Services.AddAutoMapper(typeof(AuthMappingProfile).Assembly);

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterTenantValidator>();

var jwtSettings = builder.Configuration.GetSection("Jwt");
var secret = jwtSettings.GetValue<string>("Secret") ?? throw new InvalidOperationException("JWT Secret is required.");
var key = Encoding.UTF8.GetBytes(secret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.GetValue<string>("Issuer"),
        ValidAudience = jwtSettings.GetValue<string>("Audience"),
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
app.UseIpRateLimiting();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseMiddleware<TenantMiddleware>();
app.UseAuthorization();
app.UseMiddleware<ExceptionMiddleware>();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});

app.MapHub<NotificationHub>("/hubs/notifications");
app.MapControllers();

var jobManager = app.Services.GetRequiredService<IRecurringJobManager>();
jobManager.AddOrUpdate<AutomationJob>(
    "automation-engine",
    job => job.RunForAllTenantsAsync(CancellationToken.None),
    "*/5 * * * *",
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.Utc
    });

app.Run();
