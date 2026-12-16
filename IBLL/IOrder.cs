using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IOrder
    {
        public Task<DTO.Orders?> SearchForAnOrder(string Email, string OrderNumber);

        Task<DTO.OrderResultDto> CreateOrder(DTO.CreateOrderDto orderDto);
        Task<DTO.OrderResultDto> UpdateOrder(DTO.UpdateOrderDto orderDto);
        Task<DTO.OrderResultDto?> DeleteOrder(string email,string orderNumber);

    }
}
