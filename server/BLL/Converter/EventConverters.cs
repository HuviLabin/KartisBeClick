using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Converter
{
    public class EventConverters
    {
        public static DTO.Events FromSummary(DAL.IDAL.EventSummary item)
        {
            var dto = ToDtoEvent(item.Event);
            dto.MinPrice = Math.Round(dto.BasePrice * item.MinMultiplier, 2, MidpointRounding.AwayFromZero);
            dto.AvailableSeats = item.Available;
            dto.AvailableAccessibleSeats = item.Accessible;
            return dto;
        }

        public static DTO.Events ToDtoEvent(DAL.Models.Event e)
        {
            DTO.Events dtoEvent = new DTO.Events();

            dtoEvent.Id = e.Id;
            dtoEvent.Title = e.Title;
            dtoEvent.Description = e.Description;
            dtoEvent.StartDateTime = e.StartDateTime;
            dtoEvent.BasePrice = e.BasePrice;
            dtoEvent.ImageUrl = e.ImageUrl;
            dtoEvent.IsActive = e.IsActive;

            return dtoEvent;
        }
        public static List<DTO.Events> convertToDtoList(List<DAL.Models.Event> events)
        {
            List<DTO.Events> dtoEvents = new List<DTO.Events>();
            foreach (var e in events)
            {
                dtoEvents.Add(ToDtoEvent(e));
            }
            return dtoEvents;
        }


    }
}
