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

        public async Task<DTO.Orders?> SearchForAnOrder(
    string Email, string OrderNumber)
        {
            // שליפת ההזמנה והמושבים מה-DAL
            var order = await o.SearchForAnOrder(
                Email, OrderNumber);

            // בדיקה שההזמנה קיימת
            if (order == null)
            {
                return null;
            }

            // המרת ההזמנה ל-DTO
            DTO.Orders orderDto =
                Converter.OrderConverters.ConvertToDTO(order);

            // Lazy Loading - טעינת האירוע בעת הגישה אליו
            orderDto.EventTitle = order.Event.Title;

            return orderDto;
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
                    IsConflict = true,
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
                Order = Converter.OrderConverters.ConvertToDTO(savedOrder)
            };


        }

        public async Task<DTO.OrderResultDto> UpdateOrder(
    DTO.UpdateOrderDto orderDto)
        {
            // שליפת ההזמנה הקיימת
            var existingOrder = await o.SearchForAnOrder(
                orderDto.OriginalEmail.Trim(),
                orderDto.OrderNumber.Trim());

            // בדיקה שההזמנה קיימת
            if (existingOrder == null)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "לא נמצאה הזמנה עם הפרטים שהוזנו"
                };
            }

            // שליפת האירוע של ההזמנה
            var currentEvent = await o.GetEventById(
                existingOrder.EventId);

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
                    Message = "לא ניתן לערוך הזמנה לאירוע שכבר התחיל"
                };
            }

            // בדיקה שנבחר לפחות מושב אחד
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

            // שליפת המושבים שנבחרו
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
            bool available = await o.AreSeatsAvailableForUpdate(
                existingOrder.EventId,
                existingOrder.Id,
                orderDto.SeatIds);

            if (!available)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    IsConflict = true,
                    Message = "אחד או יותר מהמושבים כבר תפוסים"
                };
            }

            // עדכון פרטי המזמין
            Converter.OrderConverters.UpdateModel(
                existingOrder, orderDto);

            // מציאת המושבים שהמשתמש הסיר
            var seatsToRemove = existingOrder.OrderSeats
                .Where(os => !orderDto.SeatIds.Contains(os.SeatId))
                .ToList();

            // הסרת המושבים מההזמנה
            foreach (var seat in seatsToRemove)
            {
                existingOrder.OrderSeats.Remove(seat);
            }

            // הוספת המושבים החדשים
            foreach (var seat in seats)
            {
                bool alreadyExists = existingOrder.OrderSeats
                    .Any(os => os.SeatId == seat.Id);

                if (!alreadyExists)
                {
                    decimal seatPrice = Math.Round(
                        currentEvent.BasePrice *
                        seat.Zone.PriceMultiplier,
                        2,
                        MidpointRounding.AwayFromZero);

                    DAL.Models.OrderSeat newSeat =
                        new DAL.Models.OrderSeat();

                    newSeat.OrderId = existingOrder.Id;
                    newSeat.EventId = existingOrder.EventId;
                    newSeat.SeatId = seat.Id;
                    newSeat.Price = seatPrice;

                    existingOrder.OrderSeats.Add(newSeat);
                }
            }

            // חישוב המחיר הכולל המעודכן
            existingOrder.TotalPrice = existingOrder.OrderSeats
                .Sum(os => os.Price);

            // שמירת השינויים במסד הנתונים
            bool updated = await o.UpdateOrder(
                existingOrder, seatsToRemove);

            if (!updated)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    IsConflict = true,
                    Message = "חל שינוי בהזמנה או בזמינות המושבים. יש לנסות שוב"
                };
            }

            // החזרת ההזמנה המעודכנת
            return new DTO.OrderResultDto
            {
                Success = true,
                Message = "ההזמנה עודכנה בהצלחה",
                Order = Converter.OrderConverters.ConvertToDTO(
                    existingOrder)
            };
        }
        public async Task<DTO.OrderResultDto?> DeleteOrder(
    string email,
    string orderNumber)
        {
            // שליפת ההזמנה הקיימת
            var existingOrder = await o.SearchForAnOrder(
                email.Trim(),
                orderNumber.Trim());

            // בדיקה שההזמנה קיימת
            if (existingOrder == null)
            {
                return null;
            }

            // שליפת האירוע
            var currentEvent = await o.GetEventById(
                existingOrder.EventId);

            // בדיקה שהאירוע קיים
            if (currentEvent == null)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "האירוע אינו קיים"
                };
            }

            // בדיקה שהאירוע עדיין לא התחיל
            if (currentEvent.StartDateTime <= DateTime.Now)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    Message = "לא ניתן למחוק הזמנה לאירוע שכבר התחיל"
                };
            }

            // מחיקת ההזמנה
            bool deleted = await o.DeleteOrder(existingOrder);

            // בדיקה שהמחיקה הצליחה
            if (!deleted)
            {
                return new DTO.OrderResultDto
                {
                    Success = false,
                    IsConflict = true,
                    Message = "ההזמנה השתנתה או כבר נמחקה"
                };
            }

            // החזרת תשובה למשתמש
            return new DTO.OrderResultDto
            {
                Success = true,
                Message = "ההזמנה נמחקה בהצלחה"
            };
        }
    }
}
