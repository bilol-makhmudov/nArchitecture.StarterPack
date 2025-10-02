namespace ArchForge.Core.Persistence.Models.ColumnMappings;
public static class VehicleSummaryDapperColumnMappings
{
    public static readonly Dictionary<string, ColumnMapping> Mappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Id", new ColumnMapping(
            clientColumnName:"Id",
            dbColumnName:"v.VehicleId",
            queryCoulumnName:"Id",
            includeNullOnEmptyString: false,
            dataType: "bigint")
        },
        { "Plate", new ColumnMapping(
            clientColumnName: "Plate",
            dbColumnName: "v.Plate",
            queryCoulumnName: "Plate",
            includeNullOnEmptyString: true,
            dataType: "string") 
        },
        { "VehicleGroupName", new ColumnMapping(
            clientColumnName: "VehicleGroupName",
            dbColumnName: "vg.Name",
            queryCoulumnName: "VehicleGroupName",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "VehicleTypeName", new ColumnMapping(
            clientColumnName: "VehicleTypeName",
            dbColumnName: "vt.Name",
            queryCoulumnName: "VehicleTypeName",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "VehicleBrandName", new ColumnMapping(
            clientColumnName: "VehicleBrandName",
            dbColumnName: "vb.Name",
            queryCoulumnName: "VehicleBrandName",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "ModelName", new ColumnMapping(
            clientColumnName: "ModelName",
            dbColumnName: "m.Name",
            queryCoulumnName: "ModelName",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "VehicleStateName", new ColumnMapping(
            clientColumnName: "VehicleStateName",
            dbColumnName: "vst.Name",
            queryCoulumnName: "VehicleStateName",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
    };
    public static ColumnMapping GetValueOrDefault(string key)
    {
        if (Mappings.TryGetValue(key, out var value))
        {
            return value;
        }
        else
        {
            return new ColumnMapping("DefaultClientName", "DefaultDbColumnName");
        }
    }
}
