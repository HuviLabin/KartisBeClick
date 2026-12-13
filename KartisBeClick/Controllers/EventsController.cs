using Microsoft.AspNetCore.Mvc;

namespace KartisBeClick.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : Controller
    {
        IBLL.IEvents e;
        IBLL.ITop10Events t10e;
        public EventsController(IBLL.IEvents e, IBLL.ITop10Events t10e)
        {
            this.e = e;
            this.t10e = t10e;
        }

        [HttpGet]
        public async Task<List<DTO.Events>> GetAsync()
        {
            return await e.SelectAllAsync();
        }

        [HttpGet("top10")]
        public async Task<List<DTO.Events>> GetTop10Async(DateTime date)
        {
            return await t10e.GetTop10EventsAsync(date);
        }

    }
}
