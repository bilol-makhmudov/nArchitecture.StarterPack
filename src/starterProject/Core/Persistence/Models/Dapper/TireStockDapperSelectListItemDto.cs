using ArchForge.Core.Application.Dtos;

namespace ArchForge.Core.Persistence.Models.Dapper;
public class TireStockDapperSelectListItemDto: IDto
{
    public string? StockName { get; set; }
    public int? StockCount { get; set; }


    public List<string> SerialNumbers { get; set; } = [];
}
