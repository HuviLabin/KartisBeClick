using Microsoft.AspNetCore.Mvc;

namespace KartisBeClick.Controllers
{
    public class OrderController : Controller
    {
        IBLL.IOrder o;

        public OrderController(IBLL.IOrder o)
        {
            this.o = o;
        }

        [HttpGet("search")]
        public async Task<ActionResult<DTO.Orders>> SearchForAnOrder(string Email, string OrderNumber)
        {
            var order = await o.SearchForAnOrder(Email, OrderNumber);
            return order is null ? NotFound() : Ok(order);
        }

        [HttpPost("api/Order/create")]
        public async Task<ActionResult<DTO.OrderResultDto>> CreateOrder(
    [FromBody] DTO.CreateOrderDto orderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (orderDto == null)
            {
                return BadRequest("יש לשלוח פרטי הזמנה");
            }

            var result = await o.CreateOrder(orderDto);

            if (result.IsConflict)
            {
                return Conflict(result);
            }

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return StatusCode(StatusCodes.Status201Created, result);
        }
        [HttpPut("api/Order/update")]
        public async Task<ActionResult<DTO.OrderResultDto>> UpdateOrder(
    [FromBody] DTO.UpdateOrderDto orderDto,
    [FromServices] IWebHostEnvironment environment)
        {
            if (!environment.IsDevelopment() ||
                HttpContext.Connection.RemoteIpAddress is not { } ip ||
                !System.Net.IPAddress.IsLoopback(ip))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (orderDto == null)
            {
                return BadRequest("יש לשלוח פרטי הזמנה");
            }

            var result = await o.UpdateOrder(orderDto);

            if (result.IsConflict)
            {
                return Conflict(result);
            }

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
