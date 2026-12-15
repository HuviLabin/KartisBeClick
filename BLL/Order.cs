using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Order: IBLL.IOrder
    {
        DAL.IDAL.IOrder o;

        public Order(DAL.IDAL.IOrder order)
        {
            o = order;
        }

        public async Task<DTO.Orders?> SearchForAnOrder(string Email, string OrderNumber)
        {
            var order = await o.SearchForAnOrder(Email, OrderNumber);
            return order is null ? null : Converter.OrderConverters.ConvertToDTO(order);
        }

        public async Task<DTO.OrderResultDto> CreateOrder(DTO.CreateOrderDto orderDto)
        {
            // בדיקת אישור התקנון
            if (!orderDto.TermsAccepted)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "יש לאשר את התקנון"
                };
            }

            // בדיקה שנבחרו מושבים
            if (orderDto.SeatIds == null ||
                orderDto.SeatIds.Count == 0)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "יש לבחור לפחות מושב אחד"
                };
            }

            // בדיקה שאין מושבים כפולים
            if (orderDto.SeatIds.Distinct().Count() !=
                orderDto.SeatIds.Count)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "לא ניתן לבחור את אותו מושב פעמיים"
                };
            }

            // שליפת האירוע
            var currentEvent = await o.GetEventById(orderDto.EventId);

            // בדיקה שהאירוע קיים ופעיל
            if (currentEvent == null || !currentEvent.IsActive)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "האירוע אינו קיים או אינו פעיל"
                };
            }

            // בדיקה שהאירוע עדיין לא התחיל
            if (currentEvent.StartDateTime <= DateTime.Now)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "לא ניתן להזמין כרטיסים לאירוע שכבר התחיל"
                };
            }

            // שליפת המושבים
            var seats = await o.GetSeatsByIds(orderDto.SeatIds);

            // בדיקה שכל המושבים קיימים
            if (seats.Count != orderDto.SeatIds.Count)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "אחד או יותר מהמושבים אינם קיימים"
                };
            }

            // בדיקת זמינות המושבים
            bool available = await o.AreSeatsAvailable(
                orderDto.EventId, orderDto.SeatIds);

            if (!available)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    IsConflict = true,
                    Message = "אחד או יותר מהמושבים כבר תפוסים"
                };
            }

            // יצירת אובייקט ההזמנה
            DAL.Models.Order newOrder = Converter.OrderConverters.ConvertToModel(orderDto);

            // יצירת מספר הזמנה
            newOrder.OrderNumber = Guid.NewGuid()
                .ToString("N")
                .Substring(0, 20)
                .ToUpperInvariant();

            decimal totalPrice = 0;

            // יצירת הכרטיסים וחישוב המחיר
            foreach (var seat in seats)
            {
                decimal seatPrice = Math.Round(
                    currentEvent.BasePrice * seat.Zone.PriceMultiplier,
                    2,
                    MidpointRounding.AwayFromZero);

                DAL.Models.OrderSeat orderSeat =
                    new DAL.Models.OrderSeat();

                orderSeat.EventId = orderDto.EventId;
                orderSeat.SeatId = seat.Id;
                orderSeat.Price = seatPrice;

                newOrder.OrderSeats.Add(orderSeat);

                totalPrice += seatPrice;
            }

            // שמירת המחיר הכולל
            newOrder.TotalPrice = totalPrice;

            // שמירה במסד הנתונים
            var savedOrder = await o.CreateOrder(newOrder);

            if (savedOrder == null)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    IsConflict = true,
                    Message = "המושב הוזמן על ידי משתמש אחר"
                };
            }

            // החזרת ההזמנה שנשמרה
            return new DTO.OrderResultDto
            {
                Success = true,
                Message = "ההזמנה בוצעה בהצלחה",
                Order = Converter.OrderConverters.ConvertToDTO(savedOrder)
            };


        }
    }
}
