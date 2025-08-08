using BoilerPlate.Domain.Entity;
using BoilerPlate.Domain.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BoilerPlate.Adapters.Inbound.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class OrderController(IOrderService orderService, IObserver observer) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] Order order)
        {
            return await observer.HandleAsync(async () =>
            {
                await orderService.CreateOrderAsync(order);
                return Ok(new { message = "Order created successfully." });
            });
        }

    }
}
