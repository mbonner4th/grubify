using GrubifyApi.Controllers;
using GrubifyApi.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GrubifyApi.Tests;

public class CartControllerTests
{
    [Fact]
    public void RepeatedCartAdditionsDoNotRetainLargeAnalyticsBuffers()
    {
        var controller = new CartController();
        var userId = $"memory-regression-{Guid.NewGuid():N}";
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var before = GC.GetTotalMemory(forceFullCollection: true);

        for (var i = 0; i < 80; i++)
        {
            var response = controller.AddItemToCart(userId, new AddCartItemRequest
            {
                FoodItemId = 1,
                Quantity = 1
            });
            var cart = Assert.IsType<Cart>(Assert.IsType<OkObjectResult>(response.Result).Value);
            Assert.Equal(userId, cart.UserId);
            Assert.Equal(i + 1, Assert.Single(cart.Items).Quantity);
        }

        var after = GC.GetTotalMemory(forceFullCollection: true);
        Assert.True(after - before < 100L * 1024 * 1024,
            $"Cart additions retained {after - before:N0} bytes; expected under 100 MiB.");
    }
}
