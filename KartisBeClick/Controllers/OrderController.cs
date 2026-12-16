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


        [HttpDelete("api/Order/delete/{orderNumber}")]
        public async Task<ActionResult<DTO.OrderResultDto>> DeleteOrder(
    [FromRoute] string orderNumber,
    [FromHeader(Name = "X-Order-Email")] string email,
    [FromServices] IWebHostEnvironment environment)
        {
            // הגבלת הפעולה לסביבת פיתוח מקומית
            if (!environment.IsDevelopment() ||
                HttpContext.Connection.RemoteIpAddress is not { } ip ||
                !System.Net.IPAddress.IsLoopback(ip))
            {
                return NotFound();
            }

            // בדיקת תקינות הנתונים
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(orderNumber))
            {
                return BadRequest("יש להזין מייל ומספר הזמנה");
            }

            // פנייה לשכבה העסקית
            var result = await o.DeleteOrder(email, orderNumber);

            // ההזמנה לא נמצאה
            if (result == null)
            {
                return NotFound("לא נמצאה הזמנה עם הפרטים שהוזנו");
            }

            // התנגשות בזמן המחיקה
            if (result.IsConflict)
            {
                return Conflict(result);
            }

            // המחיקה נכשלה
            if (!result.Success)
            {
                return BadRequest(result);
            }

            // המחיקה הצליחה
            return Ok(result);
        }
    }
}
