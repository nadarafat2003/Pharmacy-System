using FluentValidation;
using PharmacySystem.Application.DTOs.Auth;
using PharmacySystem.Application.Validators.Rules;

namespace PharmacySystem.Application.Validators.Auth;

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(request => request.Email).ValidEmail();
        RuleFor(request => request.UserName).ValidUserName();
        RuleFor(request => request.Password).ValidPassword();
        RuleFor(request => request.FullName).ValidFullName();
    }
}

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Email).ValidEmail();
        RuleFor(request => request.Password).ValidPassword();
    }
}
