using CropMarket.Application.Features.Listings;
using CropMarket.Application.Features.Listings.Requests;
using CropMarket.Domain.Enums;
using CropMarket.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace CropMarket.Tests.Robustness;

// Listing.AvailableQuantity is decimal(10,2) in the database, like Order.Quantity (TC33).
// The same quantity rules must hold for the stock a farmer enters (FR-02, FR-10, NFR-02):
// at most two decimals, and whole numbers for pieces and boxes.
[Collection(DatabaseCollection.Name)]
public class ListingQuantityTests
{
    private readonly TestDatabase _db;
    private readonly ITestOutputHelper _output;

    public ListingQuantityTests(TestDatabase db, ITestOutputHelper output)
    {
        _db = db;
        _output = output;
    }

    [Theory]
    [InlineData("10.555", Unit.Kg)]
    [InlineData("2.5", Unit.Piece)]
    public async Task TC35_Create_listing_with_an_invalid_quantity_is_rejected(string quantityText, Unit unit)
    {
        var quantity = decimal.Parse(quantityText, System.Globalization.CultureInfo.InvariantCulture);
        await using var context = _db.CreateContext();
        var farmer = await TestData.AddUserAsync(context, Role.Farmer);

        var result = await new ListingService(context).CreateAsync(farmer.Id,
            new CreateListingRequest("Pepper", "vegetables", 15m, unit, quantity, "Manisa"));

        await using var check = _db.CreateContext();
        var saved = await check.Listings.Where(l => l.FarmerId == farmer.Id)
            .Select(l => l.AvailableQuantity).ToListAsync();
        _output.WriteLine($"quantity {quantityText} {unit}: success = {result.IsSuccess}, " +
                          $"error = {result.Error?.ToString() ?? "none"}, saved quantities = [{string.Join(", ", saved)}]");

        Assert.False(result.IsSuccess);
        Assert.Empty(saved);
    }

    [Fact]
    public async Task TC36_Edit_listing_with_more_than_two_decimals_keeps_the_old_stock()
    {
        await using var context = _db.CreateContext();
        var farmer = await TestData.AddUserAsync(context, Role.Farmer);
        var listing = await TestData.AddListingAsync(context, farmer.Id, 50, Unit.Kg);

        var result = await new ListingService(context).UpdateAsync(farmer.Id, listing.Id,
            new UpdateListingRequest("Tomato", "vegetables", 20m, Unit.Kg, 10.555m, "Manisa"));

        await using var check = _db.CreateContext();
        var stock = (await check.Listings.SingleAsync(l => l.Id == listing.Id)).AvailableQuantity;
        _output.WriteLine($"edit to 10.555 kg: success = {result.IsSuccess}, " +
                          $"error = {result.Error?.ToString() ?? "none"}, stock after = {stock}");

        Assert.False(result.IsSuccess);
        Assert.Equal(50m, stock);
    }
}
