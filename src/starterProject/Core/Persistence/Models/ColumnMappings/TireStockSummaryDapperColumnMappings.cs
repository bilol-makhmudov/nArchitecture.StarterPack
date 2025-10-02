namespace ArchForge.Core.Persistence.Models.ColumnMappings;
public static class TireStockSummaryDapperColumnMappings
{
    public static readonly Dictionary<string, ColumnMapping> Mappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Id", new ColumnMapping("Id","ts.TireStockId","Id", false, "bigint") },
        { "BrandId", new ColumnMapping("BrandId","tb.TireBrandId","BrandId", false, "int") },
        { "BrandName", new ColumnMapping("BrandName","tb.Name","BrandName", true, "string") },
        { "ModelId", new ColumnMapping("ModelId","tm.ModelId","ModelId", false, "int") },
        { "ModelName", new ColumnMapping("ModelName","tm.Name","ModelName", true, "string") },
        { "Ebat", new ColumnMapping("Ebat","t.Ebat","Ebat", true, "string") },
        { "CompanyId", new ColumnMapping("CompanyId","ts.CompanyId","CompanyId", false, "int") },
        { "CompanyName", new ColumnMapping("CompanyName","c.Name","CompanyName", true, "string") },
        { "TireStateId", new ColumnMapping("TireStateId","ts.TireStateId","TireStateId", false, "tinyint") },
        { "TireStateName", new ColumnMapping("TireStateName","st.Name","TireStateName", true, "string") },
        { "SerialNumber", new ColumnMapping("SerialNumber","ts.SerialNumber","SerialNumber", true, "string") },
        { "DOTCode", new ColumnMapping("DOTCode","ts.DOTCode","DOTCode", true, "string") },
        { "TotalKilometers", new ColumnMapping("TotalKilometers","ts.TotalKilometers","TotalKilometers", false, "int") },
        { "BranchId", new ColumnMapping("BranchId","ts.BranchId","BranchId", false, "tinyint") },
        { "BranchName", new ColumnMapping("BranchName","b.Name","BranchName", true, "string") },
        { "VehicleId", new ColumnMapping("VehicleId","ts.VehicleId","VehicleId", false, "bigint") },
        { "Plate", new ColumnMapping("Plate","v.Plate","Plate", true, "string") }
    };
    public static ColumnMapping GetValueOrDefault(string key) => Mappings.TryGetValue(key, out var v) ? v : new ColumnMapping("DefaultClientName", "DefaultDbColumnName");
}
