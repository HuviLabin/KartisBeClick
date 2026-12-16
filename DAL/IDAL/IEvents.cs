using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IDAL
{
    public interface IEvents
    {
        public Task<List<Event>> GetEventAsync();
        public Task<List<Event>> GetTop10EventsAsync(DateTime date);
        Task<DAL.Models.Event?> GetEventById(int eventId);
        Task<List<DAL.Models.Seat>> GetSeatsByEventId(int eventId);
    }
}
