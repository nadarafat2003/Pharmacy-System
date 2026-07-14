using PharmacySystem.Application.DTOs.Auth;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Application.Interfaces.IService;

public interface ITokenService
{
    TokenResponse GenerateToken(User user);
}