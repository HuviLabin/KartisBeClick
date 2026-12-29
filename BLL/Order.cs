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

        public async Task<List<DTO.Orders>> GetAllAsync() =>
            (await o.GetAllAsync()).Select(Converter.OrderConverters.ConvertToDTO).ToList();

        public async Task<DTO.Orders?> GetByIdAsync(int id)
        {
            var order = await o.GetByIdAsync(id);
            return order == null ? null : Converter.OrderConverters.ConvertToDTO(order);
        }

        private async Task<DAL.Models.Order?> FindOwnedAsync(string email, string number)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(number))
                return null;

            var order = await o.SearchForAnOrder(email.Trim(), number.Trim());
            if (order == null || order.OrderNumber != number.Trim() ||
                !string.Equals(order.Email, email.Trim(), StringComparison.OrdinalIgnoreCase))
                return null;
            return order;
        }

        public async Task<DTO.Orders?> SearchForAnOrder(string email, string orderNumber)
        {
            var order = await FindOwnedAsync(email, orderNumber);
            return order == null ? null : Converter.OrderConverters.ConvertToDTO(order);
        }

        private static DTO.OrderResultDto Missing(string message = "הזמנה לא נמצאה") =>
            new() { IsNotFound = true, Message = message };

        private static DTO.OrderResultDto Invalid(string message) => new() { Message = message };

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
            if (currentEvent == null)
                return Missing("ההצגה לא נמצאה");

            if (!currentEvent.IsActive)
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
                    IsNotFound = true, Message = "אחד או יותר מהמושבים אינם קיימים"
                };
            }

            // בדיקת זמינות המושבים
            if (!orderDto.NeedsAccessibility && seats.Any(s => s.IsAccessible))
                return Invalid("לבחירת מושב נגיש יש לסמן צורך בנגישות");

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
            DAL.Models.Order? savedOrder;
            try
            {
                savedOrder = await o.CreateOrder(newOrder);
            }
            catch (DAL.DuplicateOrderNumberException)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "מספר ההזמנה כבר קיים. יש לנסות שוב."
                };
            }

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
                Order = await GetByIdAsync(savedOrder.Id)
            };


        }

        public async Task<DTO.OrderResultDto> UpdateOrder(string orderNumber, DTO.UpdateOrderDto orderDto)
        {
            var order = await FindOwnedAsync(orderDto.Email, orderNumber);
            if (order == null)
                return Missing();
            if (order.Event.StartDateTime <= DateTime.Now)
                return Invalid("לא ניתן לערוך הזמנה לאחר תחילת ההצגה");
            if (!orderDto.NeedsAccessibility && order.OrderSeats.Any(s => s.Seat.IsAccessible))
                return Invalid("לא ניתן לבטל את בקשת הנגישות כשיש מושב נגיש בהזמנה");

            Converter.OrderConverters.UpdateModel(order, orderDto);
            return await SaveAsync(order);
        }

        public async Task<DTO.OrderResultDto> DeleteOrder(string email, string orderNumber, int? seatId = null)
        {
            var order = await FindOwnedAsync(email, orderNumber);
            if (order == null)
                return Missing();
            if (order.Event.StartDateTime < DateTime.Now.AddHours(24))
                return Invalid("ניתן לבטל רק כשנותרו לפחות 24 שעות להצגה");

            if (seatId.HasValue)
            {
                var seat = order.OrderSeats.SingleOrDefault(s => s.SeatId == seatId);
                if (seat == null)
                    return Missing("המושב לא נמצא בהזמנה");
                if (order.OrderSeats.Count > 1)
                {
                    order.OrderSeats.Remove(seat);
                    order.TotalPrice = order.OrderSeats.Sum(s => s.Price);
                    return await SaveAsync(order);
                }
            }

            if (!await o.DeleteOrder(order))
                return Invalid("ההזמנה השתנתה, יש לנסות שוב");
            return new DTO.OrderResultDto { Success = true };
        }

        private async Task<DTO.OrderResultDto> SaveAsync(DAL.Models.Order order)
        {
            if (!await o.SaveAsync())
                return Invalid("ההזמנה השתנתה, יש לנסות שוב");
            return new DTO.OrderResultDto
            {
                Success = true,
                Order = Converter.OrderConverters.ConvertToDTO(order)
            };
        }
    }
}
