using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Converter
{
    public class OrderConverters
    {
        public static DTO.Orders ConvertToDTO(DAL.Models.Order order)
        {
            DTO.Orders o = new DTO.Orders();
            o.CreatedAt = order.CreatedAt;
            o.Email = order.Email;
            o.EventId = order.EventId;
            o.FullName = order.FullName;
            o.Id = order.Id;
            o.TotalPrice = order.TotalPrice;
            o.NeedsAccessibility = order.NeedsAccessibility;
            o.OrderNumber = order.OrderNumber;
            o.Phone = order.Phone;
            o.TermsAccepted = order.TermsAccepted;
            o.SeatIds = order.OrderSeats.Select(os => os.SeatId).ToList();
            return o;
        }

        public static DAL.Models.Order ConvertToModel(DTO.CreateOrderDto orderDto)
        {
            DAL.Models.Order order = new DAL.Models.Order();

            order.EventId = orderDto.EventId;
            order.FullName = orderDto.FullName.Trim();
            order.Email = orderDto.Email.Trim();
            order.Phone = orderDto.Phone.Trim();
            order.NeedsAccessibility = orderDto.NeedsAccessibility;
            order.TermsAccepted = orderDto.TermsAccepted;

            return order;
        }
        public static void UpdateModel(DAL.Models.Order order,DTO.UpdateOrderDto orderDto)
        {
            order.FullName = orderDto.FullName.Trim();
            order.Email = orderDto.Email.Trim();
            order.Phone = orderDto.Phone.Trim();
            order.NeedsAccessibility = orderDto.NeedsAccessibility;
        }

    }
}
