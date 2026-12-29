using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL.IDAL
{
    public interface IOrder
    {
        public Task<DAL.Models.Order?> SearchForAnOrder(string Email, string OrderNumber);

        Task<DAL.Models.Event?> GetEventById(int eventId);

        Task<List<DAL.Models.Seat>> GetSeatsByIds(List<int> seatIds);

        Task<bool> AreSeatsAvailable(int eventId, List<int> seatIds);

        Task<List<Models.Order>> GetAllAsync();
        Task<Models.Order?> GetByIdAsync(int id);
        Task<Models.Order?> CreateOrder(Models.Order order);
        Task<bool> SaveAsync();
        Task<bool> DeleteOrder(Models.Order order);
    }
}
