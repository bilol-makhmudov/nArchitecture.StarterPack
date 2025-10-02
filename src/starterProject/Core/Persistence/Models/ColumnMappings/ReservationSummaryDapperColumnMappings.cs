namespace ArchForge.Core.Persistence.Models.ColumnMappings;

public static class ReservationSummaryDapperColumnMappings
{
    public static readonly Dictionary<string, ColumnMapping> Mappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Id", new ColumnMapping(
            clientColumnName: "Id",
            dbColumnName: "r.ReservationId",
            queryCoulumnName: "Id",
            includeNullOnEmptyString: false,
            dataType: "long")
        },
        { "StartDate", new ColumnMapping(
            clientColumnName: "StartDate",
            dbColumnName: "r.StartDate",
            queryCoulumnName: "StartDate",
            includeNullOnEmptyString: false,
            dataType: "date")
        },
        { "EndDate", new ColumnMapping(
            clientColumnName: "EndDate",
            dbColumnName: "r.EndDate",
            queryCoulumnName: "EndDate",
            includeNullOnEmptyString: false,
            dataType: "date")
        },
        { "StartDateTime", new ColumnMapping(
            clientColumnName: "StartDateTime",
            dbColumnName: "CAST(r.StartDate AS DATETIME) + CAST(r.StartTime AS DATETIME)",
            queryCoulumnName: "StartDateTime",
            includeNullOnEmptyString: false,
            dataType: "datetime")
        },
        { "EndDateTime", new ColumnMapping(
            clientColumnName: "EndDateTime",
            dbColumnName: "CAST(r.EndDate AS DATETIME) + CAST(r.EndTime AS DATETIME)",
            queryCoulumnName: "EndDateTime",
            includeNullOnEmptyString: false,
            dataType: "datetime")
        },
        { "CustomerCompanyName", new ColumnMapping(
            clientColumnName: "CustomerCompanyName",
            dbColumnName:
                "CASE " +
                "  WHEN c.Name IS NOT NULL AND (p.FirstName IS NOT NULL OR p.LastName IS NOT NULL) " +
                "    THEN CONCAT(p.FirstName, ' ', p.LastName, ' (', c.Name, ')') " +
                "  WHEN p.FirstName IS NOT NULL OR p.LastName IS NOT NULL " +
                "    THEN CONCAT(p.FirstName, ' ', p.LastName) " +
                "  ELSE c.Name " +
                "END",
            queryCoulumnName: "CustomerCompanyName",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "StartAddress", new ColumnMapping(
            clientColumnName: "StartAddress",
            dbColumnName: "r.StartAddress",
            queryCoulumnName: "StartAddress",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "EndAddress", new ColumnMapping(
            clientColumnName: "EndAddress",
            dbColumnName: "r.EndAddress",
            queryCoulumnName: "EndAddress",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "ReservationStateName", new ColumnMapping(
            clientColumnName: "ReservationStateName",
            dbColumnName: "rs.Name",
            queryCoulumnName: "ReservationStateName",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "CreatedUserFullName", new ColumnMapping(
            clientColumnName: "CreatedUserFullName",
            dbColumnName: "CONCAT(cu.FirstName, ' ', cu.LastName)",
            queryCoulumnName: "CreatedUserFullName",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
         { "ReservationServices", new ColumnMapping(clientColumnName: "ReservationServices", dbColumnName: "(SELECT STRING_AGG(l.Name, ', ')  FROM Business.ReservationDetails el_sub INNER JOIN Business.Services l ON el_sub.ServiceId = l.ServiceId WHERE el_sub.ReservationId = r.ReservationId AND el_sub.IsDeleted = 0)", queryCoulumnName: "ReservationServices", includeNullOnEmptyString: true, dataType: "string") },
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
