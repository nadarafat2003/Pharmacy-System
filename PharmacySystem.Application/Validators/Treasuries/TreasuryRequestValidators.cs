using FluentValidation;
using PharmacySystem.Application.DTOs.Treasuries;
using PharmacySystem.Application.Validators.Rules;

namespace PharmacySystem.Application.Validators.Treasuries
{
    public sealed class CreateTreasuryRequestValidator
        : AbstractValidator<TreasuryCreateDto>
    {
        public CreateTreasuryRequestValidator()
        {
            RuleFor(x => x.Name).ValidTreasuryName();
            RuleFor(x => x.Code).ValidTreasuryCode();
            RuleFor(x => x.Balance).ValidTreasuryBalance();
        }
    }

    public sealed class UpdateTreasuryRequestValidator
        : AbstractValidator<TreasuryUpdateDto>
    {
        public UpdateTreasuryRequestValidator()
        {
            RuleFor(x => x.Name).ValidTreasuryName();
            RuleFor(x => x.Code).ValidTreasuryCode();
            RuleFor(x => x.Balance).ValidTreasuryBalance();
        }
    }
}