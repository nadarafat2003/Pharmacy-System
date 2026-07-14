using PharmacySystem.Application.DTOs.Auth;

namespace PharmacySystem.Application.Interfaces.IService;

public interface IAuthService
{
    Task<TokenResponse> RegisterAsync(
     RegisterRequest request,
     CancellationToken cancellationToken = default);

    Task<TokenResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}
