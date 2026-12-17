using Moq;
using Xunit;

namespace ShopSystem.Tests;

public class AdditionalTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(5000, 0)]
    [InlineData(5001, 50010)]
    [InlineData(5100, 51000)]
    [InlineData(10000, 100000)]
    [InlineData(10001, 150015)]
    [InlineData(10100, 151500)]
    public void CalculateDiscount_Boundaries(int amount, int expectedCents)
    {
        var calculator = new DiscountCalculator();
        Assert.Equal(expectedCents / 100m, calculator.CalculateDiscount(amount));
    }

    [Theory]
    [InlineData(1, 2, true)]
    [InlineData(1, 5, true)]
    [InlineData(1, 6, false)]
    [InlineData(2, 1, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, -1, false)]
    public void CheckStock_UsesAvailableQuantity(int id, int quantity, bool expected)
    {
        var inventory = new InventoryService(new Dictionary<int, int> { [1] = 5 });
        Assert.Equal(expected, inventory.CheckStock(id, quantity));
    }

    [Fact]
    public void ProcessOrder_UsesDiscountInterface()
    {
        var inventory = new Mock<IInventoryService>(MockBehavior.Strict);
        var discount = new Mock<IDiscountCalculator>(MockBehavior.Strict);
        inventory.Setup(x => x.CheckStock(1, 3)).Returns(true);
        discount.Setup(x => x.CalculateDiscount(300m)).Returns(25m);
        var processor = new OrderProcessor(inventory.Object, discount.Object);

        Assert.Equal(275m, processor.ProcessOrder(1, 3, 100m));
        inventory.Verify(x => x.CheckStock(1, 3), Times.Once());
        discount.Verify(x => x.CalculateDiscount(300m), Times.Once());
    }

    [Fact]
    public void ProcessOrder_NegativeQuantity_DoesNotCallDependencies()
    {
        var inventory = new Mock<IInventoryService>(MockBehavior.Strict);
        var discount = new Mock<IDiscountCalculator>(MockBehavior.Strict);
        var processor = new OrderProcessor(inventory.Object, discount.Object);

        Assert.Throws<ArgumentException>(() => processor.ProcessOrder(1, -1, 100m));
        inventory.VerifyNoOtherCalls();
        discount.VerifyNoOtherCalls();
    }
}
