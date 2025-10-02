namespace ArchForge.Core.Persistence.Models.ColumnMappings;
public static class DamageSummaryDapperColumnMappings
{
    public static readonly Dictionary<string, ColumnMapping> Mappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Id", new ColumnMapping(clientColumnName:"Id", dbColumnName:"d.DamageId", queryCoulumnName:"Id", includeNullOnEmptyString:false, dataType:"bigint") },
        { "VehicleId", new ColumnMapping(clientColumnName:"VehicleId", dbColumnName:"d.VehicleId", queryCoulumnName:"VehicleId", includeNullOnEmptyString:false, dataType:"bigint") },
        { "VehiclePlate", new ColumnMapping(clientColumnName:"VehiclePlate", dbColumnName:"v.Plate", queryCoulumnName:"VehiclePlate", includeNullOnEmptyString:true, dataType:"string") },

        { "ReservationId", new ColumnMapping(clientColumnName:"ReservationId", dbColumnName:"d.ReservationId", queryCoulumnName:"ReservationId", includeNullOnEmptyString:false, dataType:"int") },

        { "DamageTypeId", new ColumnMapping(clientColumnName:"DamageTypeId", dbColumnName:"d.DamageTypeId", queryCoulumnName:"DamageTypeId", includeNullOnEmptyString:false, dataType:"int") },
        { "DamageTypeName", new ColumnMapping(clientColumnName:"DamageTypeName", dbColumnName:"dt.Name", queryCoulumnName:"DamageTypeName", includeNullOnEmptyString:true, dataType:"string") },

        { "SeverityId", new ColumnMapping(clientColumnName:"SeverityId", dbColumnName:"d.SeverityId", queryCoulumnName:"SeverityId", includeNullOnEmptyString:false, dataType:"int") },
        { "SeverityName", new ColumnMapping(clientColumnName:"SeverityName", dbColumnName:"ds.Name", queryCoulumnName:"SeverityName", includeNullOnEmptyString:true, dataType:"string") },

        { "DamageDate", new ColumnMapping(clientColumnName:"DamageDate", dbColumnName:"d.DamageDate", queryCoulumnName:"DamageDate", includeNullOnEmptyString:false, dataType:"date") },
        { "Location", new ColumnMapping(clientColumnName:"Location", dbColumnName:"d.Location", queryCoulumnName:"Location", includeNullOnEmptyString:true, dataType:"string") },
        { "Description", new ColumnMapping(clientColumnName:"Description", dbColumnName:"d.Description", queryCoulumnName:"Description", includeNullOnEmptyString:true, dataType:"string") },

        { "EstimatedRepairCost", new ColumnMapping(clientColumnName:"EstimatedRepairCost", dbColumnName:"d.EstimatedRepairCost", queryCoulumnName:"EstimatedRepairCost", includeNullOnEmptyString:false, dataType:"decimal") },
        { "ActualRepairCost", new ColumnMapping(clientColumnName:"ActualRepairCost", dbColumnName:"d.ActualRepairCost", queryCoulumnName:"ActualRepairCost", includeNullOnEmptyString:false, dataType:"decimal") },

        { "CurrencyId", new ColumnMapping(clientColumnName:"CurrencyId", dbColumnName:"d.CurrencyId", queryCoulumnName:"CurrencyId", includeNullOnEmptyString:false, dataType:"int") },
        { "CurrencyName", new ColumnMapping(clientColumnName:"CurrencyName", dbColumnName:"c.Name", queryCoulumnName:"CurrencyName", includeNullOnEmptyString:true, dataType:"string") },

        { "DamageStateId", new ColumnMapping(clientColumnName:"DamageStateId", dbColumnName:"d.DamageStateId", queryCoulumnName:"DamageStateId", includeNullOnEmptyString:false, dataType:"int") },
        { "StateName", new ColumnMapping(clientColumnName:"StateName", dbColumnName:"dss.Name", queryCoulumnName:"StateName", includeNullOnEmptyString:true, dataType:"string") },

        { "IsDeleted", new ColumnMapping(clientColumnName:"IsDeleted", dbColumnName:"d.IsDeleted", queryCoulumnName:"IsDeleted", includeNullOnEmptyString:false, dataType:"bit") },
    };

    public static ColumnMapping GetValueOrDefault(string key)
        => Mappings.TryGetValue(key, out var v) ? v : new ColumnMapping("DefaultClientName", "DefaultDbColumnName");
}
