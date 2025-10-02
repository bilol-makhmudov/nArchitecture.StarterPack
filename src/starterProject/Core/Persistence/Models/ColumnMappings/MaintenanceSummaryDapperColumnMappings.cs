namespace ArchForge.Core.Persistence.Models.ColumnMappings;
public static class MaintenanceSummaryDapperColumnMappings
{
    public static readonly Dictionary<string, ColumnMapping> Mappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "VehiclePlate", new ColumnMapping(clientColumnName:"VehiclePlate", dbColumnName:"v.Plate", queryCoulumnName:"VehiclePlate", includeNullOnEmptyString:true, dataType:"string") },
        { "TypeName",      new ColumnMapping(clientColumnName:"TypeName",      dbColumnName:"mt.Name", queryCoulumnName:"TypeName", includeNullOnEmptyString:true, dataType:"string") },
        { "EmployeeFullName", new ColumnMapping(clientColumnName:"EmployeeFullName", dbColumnName:"p.FirstName + ' ' + p.LastName", queryCoulumnName:"EmployeeFullName", includeNullOnEmptyString:true, dataType:"string") },
        { "CurrencyCode",  new ColumnMapping(clientColumnName:"CurrencyCode",  dbColumnName:"c.Code", queryCoulumnName:"CurrencyCode", includeNullOnEmptyString:true, dataType:"string") },
        { "StateName",     new ColumnMapping(clientColumnName:"StateName",     dbColumnName:"ms.Name", queryCoulumnName:"StateName", includeNullOnEmptyString:true, dataType:"string") },
        { "Description",   new ColumnMapping(clientColumnName:"Description",   dbColumnName:"mn.Description", queryCoulumnName:"Description", includeNullOnEmptyString:true, dataType:"string") },
        { "Notes",         new ColumnMapping(clientColumnName:"Notes",         dbColumnName:"mn.Notes", queryCoulumnName:"Notes", includeNullOnEmptyString:true, dataType:"string") },

        { "StartDate",     new ColumnMapping(clientColumnName:"StartDate",     dbColumnName:"mn.StartDate", queryCoulumnName:"StartDate", includeNullOnEmptyString:false, dataType:"date") },
        { "EndDate",       new ColumnMapping(clientColumnName:"EndDate",       dbColumnName:"mn.EndDate", queryCoulumnName:"EndDate", includeNullOnEmptyString:false, dataType:"date") },
        { "Cost",          new ColumnMapping(clientColumnName:"Cost",          dbColumnName:"mn.Cost", queryCoulumnName:"Cost", includeNullOnEmptyString:false, dataType:"decimal") },

        { "Id", new ColumnMapping(clientColumnName:"Id", dbColumnName:"mn.MaintenanceId", queryCoulumnName:"Id", includeNullOnEmptyString:false, dataType:"bigint") },
        { "VehicleId",     new ColumnMapping(clientColumnName:"VehicleId",     dbColumnName:"mn.VehicleId", queryCoulumnName:"VehicleId", includeNullOnEmptyString:false, dataType:"bigint") },
        { "TypeId",        new ColumnMapping(clientColumnName:"TypeId",        dbColumnName:"mn.TypeId", queryCoulumnName:"TypeId", includeNullOnEmptyString:false, dataType:"tinyint") },
        { "EmployeeId",    new ColumnMapping(clientColumnName:"EmployeeId",    dbColumnName:"mn.EmployeeId", queryCoulumnName:"EmployeeId", includeNullOnEmptyString:false, dataType:"bigint") },
        { "CurrencyId",    new ColumnMapping(clientColumnName:"CurrencyId",    dbColumnName:"mn.CurrencyId", queryCoulumnName:"CurrencyId", includeNullOnEmptyString:false, dataType:"tinyint") },
        { "StateId",       new ColumnMapping(clientColumnName:"StateId",       dbColumnName:"mn.StateId", queryCoulumnName:"StateId", includeNullOnEmptyString:false, dataType:"tinyint") },
    };
    public static ColumnMapping GetValueOrDefault(string key)
       => Mappings.TryGetValue(key, out var v) ? v : new ColumnMapping("DefaultClientName", "DefaultDbColumnName");
}
