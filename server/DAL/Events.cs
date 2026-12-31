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

        private IQueryable<IDAL.EventSummary> Summaries(IQueryable<Event> events) =>
            events.AsNoTracking().Select(ev => new IDAL.EventSummary(
                ev,
                db.Zones.Min(z => (decimal?)z.PriceMultiplier) ?? 0,
                db.Seats.Count(s => !s.IsAccessible && !s.OrderSeats.Any(os => os.EventId == ev.Id)),
                db.Seats.Count(s => s.IsAccessible && !s.OrderSeats.Any(os => os.EventId == ev.Id))));

        public Task<List<IDAL.EventSummary>> GetEventAsync(DateTime now) =>
            Summaries(db.Events.Where(ev => ev.IsActive && ev.StartDateTime > now)
                .OrderBy(ev => ev.StartDateTime)).ToListAsync();

        public Task<List<IDAL.EventSummary>> GetTop10EventsAsync(DateTime date) =>
              Summaries(db.Events
              .Where(ev => ev.IsActive
                   && ev.StartDateTime > DateTime.Now
                   && ev.StartDateTime >= date)
              .OrderBy(ev => ev.StartDateTime)
              .Take(10)).ToListAsync();

        public Task<IDAL.EventSummary?> GetEventById(int eventId) =>
            Summaries(db.Events.Where(ev => ev.Id == eventId)).SingleOrDefaultAsync();

        public Task<IDAL.SeatMap?> GetSeatsByEventId(int eventId) =>
            db.Events.AsNoTracking().AsSingleQuery()
                .Where(ev => ev.Id == eventId)
                .Select(ev => new IDAL.SeatMap(ev.BasePrice, db.Seats
                    .OrderBy(s => s.RowNumber).ThenBy(s => s.SeatNumber)
                    .Select(s => new IDAL.SeatInfo(s.Id, s.RowNumber, s.SeatNumber,
                        s.ZoneId, s.Zone.Name, s.Zone.Color, s.IsAccessible, s.Zone.PriceMultiplier,
                        !s.OrderSeats.Any(os => os.EventId == ev.Id))).ToList()))
                .SingleOrDefaultAsync();
    }
}
