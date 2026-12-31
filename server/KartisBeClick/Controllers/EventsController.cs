using Microsoft.AspNetCore.Mvc;

namespace KartisBeClick.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        IBLL.IEvents e;

        public EventsController(IBLL.IEvents e)
        {
            this.e = e;
        }

        [HttpGet]
        public async Task<List<DTO.Events>> GetAsync()
        {
            return await e.SelectAllAsync();
        }

        [HttpGet("top10")]
        public async Task<List<DTO.Events>> GetTop10Async(DateTime date)
        {
            return await e.GetTop10EventsAsync(date);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.Events>> GetById(int id)
        {
            var item = await e.GetByIdAsync(id);
            return item == null ? NotFound(new { message = "ההצגה לא נמצאה" }) : Ok(item);
        }

        [HttpGet("{id}/seats")]
        public async Task<ActionResult<List<DTO.SeatDto>>> GetSeatsByEventId(int id)
        {
            var seats = await e.GetSeatsByEventId(id);
            return seats == null ? NotFound(new { message = "ההצגה לא נמצאה" }) : Ok(seats);
        }
    }
}
