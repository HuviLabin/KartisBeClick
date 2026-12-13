using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface ITop10Events
    {
        public Task<List<DTO.Events>> GetTop10EventsAsync(DateTime date);
    }
}
