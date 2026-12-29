using DTO;

namespace IBLL;

public interface IOrder
{
    Task<List<Orders>> GetAllAsync();
    Task<Orders?> GetByIdAsync(int id);
    Task<Orders?> SearchForAnOrder(string email, string orderNumber);
    Task<OrderResultDto> CreateOrder(CreateOrderDto orderDto);
    Task<OrderResultDto> UpdateOrder(string orderNumber, UpdateOrderDto orderDto);
    Task<OrderResultDto> DeleteOrder(string email, string orderNumber, int? seatId = null);
}
