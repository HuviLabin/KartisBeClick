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

        Task<bool> IsOrderNumberExistsAsync(string number);

        Task<DAL.Models.Order?> CreateOrder(DAL.Models.Order order);
        Task<bool> AreSeatsAvailableForUpdate(int eventId,int orderId,List<int> seatIds);
        Task<bool> UpdateOrder(DAL.Models.Order order,List<DAL.Models.OrderSeat> seatsToRemove);
        Task<bool> DeleteOrder(DAL.Models.Order order);
    }
}



