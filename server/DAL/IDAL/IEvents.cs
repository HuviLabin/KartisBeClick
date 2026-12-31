using DAL.Models;

namespace DAL.IDAL;

public record EventSummary(Event Event, decimal MinMultiplier, int Available, int Accessible);
public record SeatInfo(int Id, int RowNumber, int SeatNumber, int ZoneId, string ZoneName,
    string Color, bool IsAccessible, decimal Multiplier, bool IsAvailable);
public record SeatMap(decimal BasePrice, List<SeatInfo> Seats);

public interface IEvents
{
    Task<List<EventSummary>> GetEventAsync(DateTime now);
    Task<List<EventSummary>> GetTop10EventsAsync(DateTime date);
    Task<EventSummary?> GetEventById(int eventId);
    Task<SeatMap?> GetSeatsByEventId(int eventId);
}
