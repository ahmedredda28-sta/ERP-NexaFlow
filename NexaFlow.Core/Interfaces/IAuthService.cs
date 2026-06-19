using System.Threading.Tasks;
using NexaFlow.Core.DTOs.Auth;

namespace NexaFlow.Core.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterTenantAsync(RegisterTenantDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
    }
}
