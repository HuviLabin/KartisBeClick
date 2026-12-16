using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Events : IBLL.IEvents
    {
        DAL.IDAL.IEvents e;

        public Events(DAL.IDAL.IEvents e)
        {
            this.e = e;
        }
        public async Task<List<DTO.Events>> SelectAllAsync()
        {
            var e1 = await e.GetEventAsync();
            
            return Converter.EventConverters.convertToDtoList(e1);
        }

        public async Task<List<DTO.Events>> GetTop10EventsAsync(DateTime date)
        {
            var events = await e.GetTop10EventsAsync(date);
            return Converter.EventConverters.convertToDtoList(events);
        }

        public async Task<List<DTO.SeatDto>?> GetSeatsByEventId(int eventId)
        {
            // שליפת האירוע
            var currentEvent = await e.GetEventById(eventId);

            // בדיקה שהאירוע קיים ופעיל
            if (currentEvent == null || !currentEvent.IsActive)
            {
                return null;
            }

            // בדיקה שהאירוע עדיין לא התחיל
            if (currentEvent.StartDateTime <= DateTime.Now)
            {
                return null;
            }

            // שליפת המושבים
            var seats = await e.GetSeatsByEventId(eventId);

            // המרה ל-DTO וחישוב המחירים
            return Converter.SeatConverters.ConvertToDtoList(
                seats, currentEvent.BasePrice);
        }
    }
}
