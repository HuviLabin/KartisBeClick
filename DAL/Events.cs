using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Events : IDAL.IEvents
    {
        KartisBeClickContext db;
        public Events(KartisBeClickContext db) {
            this.db = db;
        }

        public async Task<List<Event>> GetEventAsync()
        {
            return await db.Events.ToListAsync();
        }

        public async Task<List<Event>> GetTop10EventsAsync(DateTime date)
        {
            return await db.Events
                .Where(ev => ev.IsActive)
                .OrderByDescending(ev => ev.StartDateTime)
                .Take(10)
                .ToListAsync();
        }

        public async Task<DAL.Models.Event?> GetEventById(int eventId)
        {
            return await db.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == eventId);
        }
        public async Task<List<DAL.Models.Seat>> GetSeatsByEventId(
    int eventId)
        {
            return await db.Seats
                .AsNoTracking()
                .Include(s => s.Zone)
                .Include(s => s.OrderSeats
                    .Where(os => os.EventId == eventId))
                .OrderBy(s => s.RowNumber)
                .ThenBy(s => s.SeatNumber)
                .ToListAsync();
        }
    }
}
