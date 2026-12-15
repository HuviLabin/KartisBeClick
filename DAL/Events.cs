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
    }
}
