using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NexaFlow.Core.DTOs.Auth;
using NexaFlow.Core.Entities;
using NexaFlow.Core.Entities.Base;
using NexaFlow.Core.Interfaces;
using NexaFlow.Infrastructure.Data;

namespace NexaFlow.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AuthService(AppDbContext dbContext, IMapper mapper, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> RegisterTenantAsync(RegisterTenantDto dto)
        {
            await EnsureEmailIsUniqueAsync(dto.AdminEmail);

            var tenant = new Tenant
            {
                Name = dto.CompanyName.Trim(),
                Slug = GenerateSlug(dto.CompanyName),
                Plan = dto.Plan,
                IsActive = true
            };

            var user = new User
            {
                TenantId = tenant.Id,
                Email = dto.AdminEmail.Trim().ToLowerInvariant(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.AdminPassword),
                Role = UserRoles.TenantAdmin,
                FirstName = dto.AdminFirstName.Trim(),
                LastName = dto.AdminLastName.Trim(),
                RefreshToken = GenerateRefreshToken(),
                RefreshTokenExpiry = DateTime.UtcNow.AddDays(7),
                Tenant = tenant
            };

            await _dbContext.Tenants.AddAsync(tenant);
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();

            return GenerateAuthResponse(user, tenant);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .Include(x => x.Tenant)
                .FirstOrDefaultAsync(x => x.Email == dto.Email.Trim().ToLowerInvariant());

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Email or password is invalid.");
            }

            if (user.Tenant == null || !user.Tenant.IsActive)
            {
                throw new UnauthorizedAccessException("Tenant is not active.");
            }

            user.RefreshToken = GenerateRefreshToken();
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _dbContext.SaveChangesAsync();

            return GenerateAuthResponse(user, user.Tenant);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
        {
            var user = await _dbContext.Users
                .IgnoreQueryFilters()
                .Include(x => x.Tenant)
                .FirstOrDefaultAsync(x => x.RefreshToken == dto.RefreshToken);

            if (user == null || user.RefreshTokenExpiry == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Refresh token is invalid or expired.");
            }

            if (user.Tenant == null || !user.Tenant.IsActive)
            {
                throw new UnauthorizedAccessException("Tenant is not active.");
            }

            user.RefreshToken = GenerateRefreshToken();
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _dbContext.SaveChangesAsync();

            return GenerateAuthResponse(user, user.Tenant);
        }

        private async Task EnsureEmailIsUniqueAsync(string email)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            var exists = await _dbContext.Users.IgnoreQueryFilters().AnyAsync(x => x.Email == normalizedEmail);
            if (exists)
            {
                throw new InvalidOperationException("A user with this email already exists.");
            }
        }

        private AuthResponseDto GenerateAuthResponse(User user, Tenant tenant)
        {
            var expiration = DateTime.UtcNow.AddMinutes(GetJwtExpiryMinutes());
            var accessToken = GenerateJwtToken(user, tenant, expiration);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = user.RefreshToken ?? string.Empty,
                ExpiresAt = expiration,
                User = _mapper.Map<UserInfoDto>(user)
            };
        }

        private string GenerateJwtToken(User user, Tenant tenant, DateTime expiresAt)
        {
            var jwtSecret = _configuration.GetValue<string>("Jwt:Secret") ?? string.Empty;
            var issuer = _configuration.GetValue<string>("Jwt:Issuer");
            var audience = _configuration.GetValue<string>("Jwt:Audience");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("TenantId", tenant.Id.ToString()),
                new Claim("TenantName", tenant.Name)
            };

            var token = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAt,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private int GetJwtExpiryMinutes()
        {
            return _configuration.GetValue<int?>("Jwt:AccessTokenMinutes") ?? 15;
        }

        private string GenerateRefreshToken()
        {
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + Guid.NewGuid().ToString("N");
        }

        private static string GenerateSlug(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return Guid.NewGuid().ToString("N");
            }

            var slug = input.Trim().ToLowerInvariant();
            slug = string.Concat(slug.Where(c => char.IsLetterOrDigit(c) || c == ' ' || c == '-'));
            slug = slug.Replace(" ", "-");
            while (slug.Contains("--"))
            {
                slug = slug.Replace("--", "-");
            }

            return string.IsNullOrWhiteSpace(slug) ? Guid.NewGuid().ToString("N") : slug;
        }
    }
}
