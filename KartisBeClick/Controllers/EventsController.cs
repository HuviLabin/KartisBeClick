using Microsoft.AspNetCore.Mvc;

namespace KartisBeClick.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : Controller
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

    }
}
