using PharmacySystem.Application.DTOs.Treasuries;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Application.Mappings;

internal static class TreasuryMappings
{
    public static TreasuryDto ToDto(Treasury treasury) =>
        new()
        {
            Id = treasury.Id,
            Name = treasury.Name,
            Code = treasury.Code,
            Balance = treasury.Balance,
            IsActive = treasury.IsActive,
            CreatedAt = treasury.CreatedAt,
            UpdatedAt = treasury.UpdatedAt
        };

    public static List<TreasuryDto> ToDtoList(IEnumerable<Treasury> treasuries) =>
        treasuries.Select(ToDto).ToList();

    public static Treasury ToEntity(TreasuryCreateDto request) =>
        new()
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            Balance = request.Balance,
        };

    public static void ToEntity(Treasury treasury, TreasuryUpdateDto request)
    {
        treasury.Name = request.Name.Trim();
        treasury.Code = request.Code.Trim();
        treasury.Balance = request.Balance;
        treasury.IsActive = request.IsActive;
    }
}