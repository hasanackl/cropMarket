using CropMarket.Domain.Enums;

namespace CropMarket.Application.Common.Rules;

// Quantity rules shared by orders (NFR-02) and listings (FR-02, FR-10), so they live in one place.
public static class QuantityRules
{
    // Returns an error message, or null when the quantity is valid
    public static string? Check(Unit unit, decimal quantity)
    {
        if (quantity <= 0)
        {
            return "Quantity must be greater than zero.";
        }

        // The database keeps quantities as decimal(10,2). More decimals would be rounded on save,
        // e.g. 0.001 kg became an order of 0.00 kg (found by TC33 in Week 6), so they are rejected here.
        if (decimal.Round(quantity, 2) != quantity)
        {
            return "Quantity can have at most two decimal places.";
        }

        // Pieces and boxes cannot be split; only kilograms may have decimals
        if (unit != Unit.Kg && quantity != decimal.Floor(quantity))
        {
            return $"Quantity must be a whole number for unit {unit}.";
        }

        return null;
    }
}
