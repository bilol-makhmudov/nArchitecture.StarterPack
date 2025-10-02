using ArchForge.Core.Application.Requests;
using Dapper;
using CustomColumnMapping = ArchForge.Core.Persistence.Models.ColumnMappings.ColumnMapping;

namespace ArchForge.Core.Persistence.Dynamic.Dapper;

public static class DapperHelper
{
    public static string BuildOrderByClause(List<SortDescriptor> sort, Dictionary<string, CustomColumnMapping> columnMappings, string v)
    {
        if (sort == null || !sort.Any())
            return string.Empty;

        var orderByParts = new List<string>();
        foreach (var s in sort)
        {
            if (columnMappings.TryGetValue(s.Selector!, out var mapping) && !string.IsNullOrEmpty(mapping.QueryCoulumnName))
            {
                orderByParts.Add($"{mapping.QueryCoulumnName} {(s.Desc ? "DESC" : "ASC")}");
            }
            else
            {
                orderByParts.Add($"{s.Selector} {(s.Desc ? "DESC" : "ASC")}");
            }
        }

        if (!orderByParts.Any())
        {
            return string.Empty; // Hi� ge�erli siralama kismi olusturulamazsa bos d�ner
        }

        return $"ORDER BY {string.Join(", ", orderByParts)}";
    }
   
}
