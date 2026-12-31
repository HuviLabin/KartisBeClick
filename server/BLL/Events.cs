using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Events : IBLL.IEvents
    {
        DAL.IDAL.IEvents e;

        public Events(DAL.IDAL.IEvents e)
        {
            this.e = e;
        }
        public async Task<List<DTO.Events>> SelectAllAsync()
        {
            var events = await e.GetEventAsync(DateTime.Now);
            return events.Select(Converter.EventConverters.FromSummary).ToList();
        }

        public async Task<DTO.Events?> GetByIdAsync(int id)
        {
            var item = await e.GetEventById(id);
            return item == null ? null : Converter.EventConverters.FromSummary(item);
        }

        public async Task<List<DTO.Events>> GetTop10EventsAsync(DateTime date)
        {
            var events = await e.GetTop10EventsAsync(date);
            return events.Select(Converter.EventConverters.FromSummary).ToList();
        }

        public async Task<List<DTO.SeatDto>?> GetSeatsByEventId(int eventId)
        {
            var map = await e.GetSeatsByEventId(eventId);
            return map == null ? null : Converter.SeatConverters.ConvertToDtoList(map.Seats, map.BasePrice);
        }
    }
}
