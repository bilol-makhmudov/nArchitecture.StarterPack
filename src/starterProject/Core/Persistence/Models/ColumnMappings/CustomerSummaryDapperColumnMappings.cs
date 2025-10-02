namespace ArchForge.Core.Persistence.Models.ColumnMappings;
public static class CustomerSummaryDapperColumnMappings
{
    public static readonly Dictionary<string, ColumnMapping> Mappings = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Id", new ColumnMapping(clientColumnName : "Id", dbColumnName : "p.PersonId", queryCoulumnName : "Id", includeNullOnEmptyString : false, dataType : "bigint") },
        { "FullName", new ColumnMapping(clientColumnName : "FullName", dbColumnName : "CONCAT(p.FirstName, ' ', p.LastName)", queryCoulumnName : "FullName", includeNullOnEmptyString : false, dataType : "string") },
        { "Email", new ColumnMapping(clientColumnName : "Email", dbColumnName : "p.Email", queryCoulumnName : "Email", includeNullOnEmptyString : true, dataType : "string") },
        { "GsmNumber", new ColumnMapping(clientColumnName : "GsmNumber", dbColumnName : "p.GsmNumber", queryCoulumnName : "GsmNumber", includeNullOnEmptyString : true, dataType : "string") },
        { "CustomerStateName", new ColumnMapping( clientColumnName: "CustomerStateName", dbColumnName: "cs.Name", queryCoulumnName: "CustomerStateName", includeNullOnEmptyString: true, dataType: "string") },
        { "PrimaryContact", new ColumnMapping(clientColumnName: "PrimaryContact", dbColumnName: "(SELECT TOP (1) COALESCE(CONCAT(cc.FirstName, ' ', cc.LastName, ' (', cc.GsmNumber, ')'), cc.GsmNumber) FROM Person.CustomerContacts cc WHERE cc.PersonId = c.PersonId AND cc.IsPrimary = 1 AND cc.IsDeleted = 0)", queryCoulumnName: "PrimaryContact", includeNullOnEmptyString: true, dataType: "string") },

        { "PrimaryRepresentative", new ColumnMapping(
            clientColumnName: "PrimaryRepresentative",
            dbColumnName: "(SELECT TOP 1 CONCAT(repPerson.FirstName, ' ', repPerson.LastName, ' (', repPerson.GsmNumber, ')') " +
            "FROM Person.CustomerRepresentatives cr " +
            "INNER JOIN Person.Persons repPerson ON cr.EmployeeId = repPerson.PersonId " +
            "WHERE cr.CustomerId = c.PersonId AND cr.IsPrimary = 1 AND cr.IsDeleted = 0)",
            queryCoulumnName: "PrimaryRepresentative",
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
