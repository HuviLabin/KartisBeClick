namespace DTO;

public record OrderSeatDto(int SeatId, int RowNumber, int SeatNumber,
    string ZoneName, bool IsAccessible, decimal Price);
