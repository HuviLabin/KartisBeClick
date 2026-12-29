using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IEvents
    {
        public Task<List<DTO.Events>> SelectAllAsync();
        public Task<List<DTO.Events>> GetTop10EventsAsync(DateTime date);
        Task<DTO.Events?> GetByIdAsync(int id);
        Task<List<DTO.SeatDto>?> GetSeatsByEventId(int eventId);
    }
}
