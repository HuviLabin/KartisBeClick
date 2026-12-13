using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // Add this using directive

namespace DAL
{
    public class Top10Events:IDAL.ITop10Events
    {
        KartisBeClickContext db;
        public Top10Events(KartisBeClickContext db) {
            this.db = db;
        }

        public async Task<List<Event>> GetTop10EventsAsync(DateTime date)
        {
            return await db.Events.OrderByDescending(e => e.StartDateTime).Where(o=>o.IsActive==true ).Take(10).ToListAsync();
        }

    }
}
