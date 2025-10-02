using ArchForge.Core.Application.Dtos;
using Newtonsoft.Json;

namespace ArchForge.Core.Application.Responses;
public class DevExtremeGroupResult : IDto
{
    [JsonProperty("key")]
    public object? Key { get; set; } // Grup degeri (örn: 2018, 7, 6)

    [JsonProperty("count")]
    public long? Count { get; set; } // Bu gruptaki toplam öge sayisi

    [JsonProperty("items")]
    public List<object> Items { get; set; } = []; // Alt gruplar veya detay ögeleri (sadece genisletildiginde)

    [JsonProperty("dataField")]
    public string? DataField { get; set; } // Hangi alana göre gruplandigi (OrderDate, gsmNumber vb.)

    [JsonProperty("isExpanded")]
    public bool? IsExpanded { get; set; }
}

public class RawGroupedDataRow
{
    public string? GroupLevel0_ { get; set; } 
    public int? GroupLevel0_Year { get; set; } // Yil
    public int? GroupLevel1_Month { get; set; } // Ay
    public int? GroupLevel2_Day { get; set; } // Gün
    public long? Count { get; set; } // Bu alt gruptaki kayit sayisi
}
