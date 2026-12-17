using System.Diagnostics;
using ShopSystem;

var inventory = new InventoryService(new Dictionary<int, int> { [1] = 100 });
var processor = new OrderProcessor(inventory, new DiscountCalculator());
const int iterations = 1_000_000;

for (int i = 0; i < 10_000; i++)
    processor.ProcessOrder(1, 10, 1500m);

for (int run = 1; run <= 3; run++)
{
    decimal checksum = 0m;
    var timer = Stopwatch.StartNew();
    for (int i = 0; i < iterations; i++)
        checksum += processor.ProcessOrder(1, 10, 1500m);
    timer.Stop();
    if (checksum != 12750m * iterations)
        throw new InvalidOperationException("Unexpected order total.");
    Console.WriteLine($"Run {run}: {iterations:N0} orders, " +
        $"{timer.Elapsed.TotalMilliseconds:F2} ms, " +
        $"{timer.Elapsed.TotalMilliseconds * 1000 / iterations:F3} us/order");
}
