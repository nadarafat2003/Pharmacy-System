using FluentValidation;

namespace PharmacySystem.Application.Validators.Rules
{
    internal static class TreasuryValidationRules
    {
        public static IRuleBuilderOptions<T, string> ValidTreasuryName<T>(
            this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .NotEmpty()
                .WithMessage("Treasury name is required.")
                .MaximumLength(100)
                .WithMessage("Treasury name must not exceed 100 characters.");
        }

        public static IRuleBuilderOptions<T, string> ValidTreasuryCode<T>(
            this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .NotEmpty()
                .WithMessage("Treasury code is required.")
                .MaximumLength(20)
                .WithMessage("Treasury code must not exceed 20 characters.");
        }

        public static IRuleBuilderOptions<T, decimal> ValidTreasuryBalance<T>(
         this IRuleBuilder<T, decimal> ruleBuilder)
        {
            return ruleBuilder
                .GreaterThanOrEqualTo(0)
                .WithMessage(
                    "Treasury balance cannot be negative.");
        }
    }
}