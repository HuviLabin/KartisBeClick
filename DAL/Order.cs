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
            return await db.Orders
                .Include(o => o.OrderSeats)
                .FirstOrDefaultAsync(o =>
                    o.Email == email &&
                    o.OrderNumber == orderNumber);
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
            await using var transaction = await db.Database.BeginTransactionAsync();
            try
            {
                // The required unique column needs a value until SQL Server generates the Id.
                order.OrderNumber = Guid.NewGuid().ToString("N")[..20];
                db.Orders.Add(order);
                await db.SaveChangesAsync();

                order.OrderNumber = $"TK-{100000L + order.Id}";
                await db.SaveChangesAsync();
                await transaction.CommitAsync();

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

        public async Task<DAL.Models.Order?> GetOrderForUpdate(string email,string orderNumber)
        {
            return await db.Orders
                .Include(o => o.OrderSeats)
                .FirstOrDefaultAsync(o =>
                    o.Email == email &&
                    o.OrderNumber == orderNumber);
        }

        public async Task<bool> AreSeatsAvailableForUpdate(int eventId,int orderId,List<int> seatIds)
        {
            bool isTaken = await db.OrderSeats
                .AnyAsync(os =>
                    os.EventId == eventId &&
                    os.OrderId != orderId &&
                    seatIds.Contains(os.SeatId));

            return !isTaken;
        }

        public async Task<bool> UpdateOrder(DAL.Models.Order order,List<DAL.Models.OrderSeat> seatsToRemove)
        {
            try
            {
                db.OrderSeats.RemoveRange(seatsToRemove);

                await db.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
            catch (DbUpdateException ex) when
                (ex.InnerException is SqlException sqlEx &&
                 (sqlEx.Number == 2601 || sqlEx.Number == 2627) &&
                 sqlEx.Message.Contains("UQ_OrderSeats_Event_Seat"))
            {
                return false;
            }
        }
        public async Task<bool> DeleteOrder(DAL.Models.Order order)
        {
            try
            {
                // מחיקת המושבים המשויכים להזמנה
                db.OrderSeats.RemoveRange(order.OrderSeats);

                // מחיקת ההזמנה
                db.Orders.Remove(order);

                // שמירת השינויים במסד הנתונים
                await db.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

    }
}
