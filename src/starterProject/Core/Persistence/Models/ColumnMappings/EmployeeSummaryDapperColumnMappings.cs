namespace ArchForge.Core.Persistence.Models.ColumnMappings;
public static class EmployeeSummaryDapperColumnMappings
{
    public static readonly Dictionary<string, ColumnMapping> Mappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Id", new ColumnMapping(
            clientColumnName:"Id",
            dbColumnName: "e.PersonId",
            queryCoulumnName:"Id",
            dataType: "bigint",
            includeNullOnEmptyString: false)
        },
        { "FullName", new ColumnMapping(
            clientColumnName:"FullName",
            dbColumnName: "CONCAT(p.FirstName, ' ', p.LastName)",
            queryCoulumnName:"FullName",
            dataType: "string",
            includeNullOnEmptyString: false)
        },
        { "Email", new ColumnMapping(
            clientColumnName:"Email",
            dbColumnName:  "p.Email",
            queryCoulumnName:"Email",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "GsmNumber", new ColumnMapping(
            clientColumnName:"GsmNumber",
            dbColumnName:  "p.GsmNumber",
            queryCoulumnName:"GsmNumber",
            includeNullOnEmptyString: true,
            dataType: "string")
        },
        { "OtherPhoneNumber", new ColumnMapping(
            clientColumnName:"OtherPhoneNumber",
            dbColumnName:  "e.OtherPhoneNumber",
            queryCoulumnName:"OtherPhoneNumber",
            includeNullOnEmptyString: true, 
            dataType: "string") 
        },
        { "EmployeeTypeName", new ColumnMapping(
            clientColumnName:"EmployeeTypeName",
            dbColumnName:  "et.Name",
            queryCoulumnName:"EmployeeTypeName",
            includeNullOnEmptyString: true,
            dataType: "string") 
        },
        { "BirthDate", new ColumnMapping(
            clientColumnName:"BirthDate",
            dbColumnName:"e.BirthDate",
            queryCoulumnName: "BirthDate",
            includeNullOnEmptyString: true, 
            dataType: "date") 
        },
        { "CanLimousineDrive", new ColumnMapping(
            clientColumnName:"CanLimousineDrive",
            dbColumnName:  "e.CanLimousineDrive",
            queryCoulumnName: "CanLimousineDrive",
            dataType: "bit",
            includeNullOnEmptyString: false) 
        },
        { "IsActive", new ColumnMapping(
            clientColumnName:"IsActive",
            dbColumnName:  "p.IsActive",
            queryCoulumnName: "IsActive",
            dataType: "bit",
            includeNullOnEmptyString: false) 
        },
        { "IsDeleted", new ColumnMapping(
            clientColumnName:"IsDeleted",
            dbColumnName:  "p.IsDeleted",
            queryCoulumnName: "IsDeleted",
            dataType: "bit",
            includeNullOnEmptyString: false)
        },
        { "employeeLanguages", new ColumnMapping(clientColumnName: "EmployeeLanguages", dbColumnName: "(SELECT STRING_AGG(l.Name, ', ') FROM Person.EmployeeLanguages el_sub INNER JOIN Configurations.Languages l ON el_sub.LanguageId = l.LanguageId WHERE el_sub.PersonId = e.PersonId AND el_sub.IsDeleted = 0)", queryCoulumnName: "EmployeeLanguages", includeNullOnEmptyString: true, dataType: "string") },

        { "employeeDrivingLicences", new ColumnMapping(clientColumnName: "EmployeeDrivingLicences", dbColumnName: "(SELECT STRING_AGG(dlt.Code, ', ') FROM Person.EmployeeDrivingLicences edl_sub INNER JOIN Lookups.DrivingLicences dlt ON edl_sub.DrivingLicenceId = dlt.DrivingLicenceId WHERE edl_sub.PersonId = e.PersonId AND edl_sub.IsDeleted = 0)", queryCoulumnName: "EmployeeDrivingLicences", includeNullOnEmptyString: true, dataType: "string") },

        { "employeeServices", new ColumnMapping(clientColumnName: "EmployeeServices", dbColumnName: "(SELECT STRING_AGG(s.Name, ', ') FROM Person.EmployeeServices es_sub INNER JOIN Business.Services s ON es_sub.ServiceId = s.ServiceId WHERE es_sub.PersonId = e.PersonId AND es_sub.IsDeleted = 0)", queryCoulumnName: "EmployeeServices", includeNullOnEmptyString: true, dataType: "string") },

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
