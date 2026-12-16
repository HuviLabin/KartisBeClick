using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Converter
{
    public class SeatConverters
    {
        public static DTO.SeatDto ConvertToDTO(
            DAL.Models.Seat seat,
            decimal basePrice)
        {
            DTO.SeatDto s = new DTO.SeatDto();

            s.Id = seat.Id;
            s.RowNumber = seat.RowNumber;
            s.SeatNumber = seat.SeatNumber;
            s.ZoneId = seat.ZoneId;
            s.ZoneName = seat.Zone.Name;
            s.Color = seat.Zone.Color;
            s.IsAccessible = seat.IsAccessible;

            s.Price = Math.Round(
                basePrice * seat.Zone.PriceMultiplier,
                2,
                MidpointRounding.AwayFromZero);

            s.IsAvailable = !seat.OrderSeats.Any();

            return s;
        }

        public static List<DTO.SeatDto> ConvertToDtoList(
            List<DAL.Models.Seat> seats,
            decimal basePrice)
        {
            List<DTO.SeatDto> result = new List<DTO.SeatDto>();

            foreach (var seat in seats)
            {
                result.Add(ConvertToDTO(seat, basePrice));
            }

            return result;
        }
    }
}
