using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public sealed class DuplicateOrderNumberException : Exception
    {
        public DuplicateOrderNumberException(Exception inner)
            : base("Order number already exists.", inner) { }
    }

    public class Order: IDAL.IOrder
    {
        private KartisBeClickContext db;

        public Order(KartisBeClickContext db)
        {
            this.db = db;
        }

        public async Task<DAL.Models.Order?> SearchForAnOrder(string email, string orderNumber)
        {
            var orderEntity = await db.Orders
                .Where(o => o.OrderNumber == orderNumber && o.Email == email)
                .FirstOrDefaultAsync();

            return orderEntity;
        }

        public async Task<DAL.Models.Event?> GetEventById(int eventId)
        {
            return await db.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == eventId);
        }

        public async Task<List<DAL.Models.Seat>> GetSeatsByIds(
    List<int> seatIds)
        {
            return await db.Seats
                .AsNoTracking()
                .Include(s => s.Zone)
                .Where(s => seatIds.Contains(s.Id))
                .ToListAsync();
        }

        public async Task<bool> AreSeatsAvailable(
    int eventId, List<int> seatIds)
        {
            bool isTaken = await db.OrderSeats
                .AnyAsync(os => os.EventId == eventId &&
                                seatIds.Contains(os.SeatId));

            return !isTaken;
        }

        public Task<bool> IsOrderNumberExistsAsync(string number)
        {
            return db.Orders.AnyAsync(order => order.OrderNumber == number);
        }

        public async Task<DAL.Models.Order?> CreateOrder(DAL.Models.Order order)
        {
            try
            {
                if (db.Entry(order).State == EntityState.Detached)
                    db.Orders.Add(order);

                await db.SaveChangesAsync();

                return order;
            }
            catch (DbUpdateException ex) when
                (ex.InnerException is SqlException sql &&
                 sql.Number is 2601 or 2627 &&
                 sql.Message.Contains("UQ_Orders_OrderNumber"))
            {
                throw new DuplicateOrderNumberException(ex);
            }
            catch (DbUpdateException ex) when
                (ex.InnerException is SqlException sqlEx &&
                 (sqlEx.Number == 2601 || sqlEx.Number == 2627) &&
                 sqlEx.Message.Contains("UQ_OrderSeats_Event_Seat"))
            {
                return null;
            }
        }
    }
}
