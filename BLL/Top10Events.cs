using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.IDAL; 

namespace BLL
{
    public class Top10Events : IBLL.ITop10Events
    {
         DAL.IDAL.ITop10Events e;
        public Top10Events(DAL.IDAL.ITop10Events e)
        {
            this.e = e;
        }
        public async Task<List<DTO.Events>> GetTop10EventsAsync(DateTime date)
        {
            var e2 = await e.GetTop10EventsAsync(date);
            return Converter.EventConverters.convertToDtoList(e2);
        }

    }
}
