using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;

public class DailyReservationCountDapperDto : IDto
{
    public DateOnly ReservationDate { get; set; }
    public int ReservationCount { get; set; }
}
