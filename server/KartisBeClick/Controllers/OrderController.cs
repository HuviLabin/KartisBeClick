using DTO;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace KartisBeClick.Controllers;

[ApiController]
[Route("api/orders")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class OrderController : ControllerBase
{
    private readonly IBLL.IOrder orders;
    private readonly IWebHostEnvironment environment;

    public OrderController(IBLL.IOrder orders, IWebHostEnvironment environment)
    {
        this.orders = orders;
        this.environment = environment;
    }

    private bool LocalDevelopment() => environment.IsDevelopment() &&
        HttpContext.Connection.RemoteIpAddress is { } ip && IPAddress.IsLoopback(ip);

    [HttpGet]
    public async Task<ActionResult<List<Orders>>> GetAll()
    {
        if (!LocalDevelopment()) return NotFound();
        return Ok(await orders.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Orders>> Get(int id)
    {
        if (!LocalDevelopment()) return NotFound();
        var order = await orders.GetByIdAsync(id);
        return order == null ? NotFound(new { message = "הזמנה לא נמצאה" }) : Ok(order);
    }

    [HttpPost("find")]
    public async Task<ActionResult<Orders>> Find(FindOrder request)
    {
        var order = await orders.SearchForAnOrder(request.Email, request.OrderNumber);
        return order == null ? NotFound(new { message = "הזמנה לא נמצאה" }) : Ok(order);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Orders), 201)]
    public async Task<ActionResult<Orders>> Create(CreateOrderDto request)
    {
        var result = await orders.CreateOrder(request);
        if (!result.Success) return Error(result);
        return StatusCode(201, result.Order);
    }

    [HttpPut("{orderNumber}")]
    public async Task<ActionResult<Orders>> Update(string orderNumber, UpdateOrderDto request)
    {
        var result = await orders.UpdateOrder(orderNumber, request);
        return result.Success ? Ok(result.Order) : Error(result);
    }

    [HttpDelete("{orderNumber}/seats/{seatId:int}")]
    public async Task<ActionResult<RemoveSeatResult>> RemoveSeat(string orderNumber, int seatId,
        [FromHeader(Name = "X-Order-Email"), Required] string email)
    {
        var result = await orders.DeleteOrder(email, orderNumber, seatId);
        if (!result.Success) return Error(result);
        return Ok(new RemoveSeatResult(result.Order == null, result.Order));
    }

    [HttpDelete("{orderNumber}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(string orderNumber,
        [FromHeader(Name = "X-Order-Email"), Required] string email)
    {
        var result = await orders.DeleteOrder(email, orderNumber);
        return result.Success ? NoContent() : Error(result);
    }

    private ActionResult Error(OrderResultDto result)
    {
        var error = new { message = result.Message };
        if (result.IsNotFound) return NotFound(error);
        if (result.IsConflict) return Conflict(error);
        return BadRequest(error);
    }
}
