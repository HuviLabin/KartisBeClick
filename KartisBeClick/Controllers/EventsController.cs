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

    }
}
