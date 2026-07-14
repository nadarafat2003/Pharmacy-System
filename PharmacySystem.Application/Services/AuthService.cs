using PharmacySystem.Application.DTOs.Auth;
using PharmacySystem.Application.Exceptions;
using PharmacySystem.Application.Interfaces.IService;
using PharmacySystem.Application.Interfaces.Repositories;
using PharmacySystem.Application.Interfaces.Security;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<TokenResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        string normalizedEmail = request.Email.Trim();

        string normalizedUserName = request.UserName.Trim();

        User? userByEmail =
            await _userRepository.GetByEmailAsync(
                normalizedEmail,
                cancellationToken);

        if (userByEmail is not null)
        {
            throw new ConflictException(
                "A user with this email already exists.");
        }

        User? userByUserName =
            await _userRepository.GetByUserNameAsync(
                normalizedUserName,
                cancellationToken);

        if (userByUserName is not null)
        {
            throw new ConflictException(
                "A user with this username already exists.");
        }

        User user = new()
        {
            FullName = request.FullName.Trim(),
            UserName = normalizedUserName,
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(
                request.Password)
        };

        await _userRepository.AddAsync(
            user,
            cancellationToken);

        return _tokenService.GenerateToken(user);
    }

    public async Task<TokenResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        string normalizedEmail =
            request.Email.Trim();

        User? user =
            await _userRepository.GetByEmailAsync(
                normalizedEmail,
                cancellationToken);

        if (user is null ||
            !_passwordHasher.Verify(
                request.Password,
                user.PasswordHash))
        {
            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        return _tokenService.GenerateToken(user);
    }
}