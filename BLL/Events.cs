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
    }
}
