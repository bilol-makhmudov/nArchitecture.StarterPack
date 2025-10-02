namespace ArchForge.Core.Persistence.Models.ColumnMappings;
public class ColumnMapping
{
    public string ClientColumnName { get; set; }
    public string DbColumnName { get; set; }
    public string QueryCoulumnName { get; set; }
    public bool IncludeNullOnEmptyString { get; set; }
    public string DataType { get; set; }

    public ColumnMapping(string clientColumnName, string dbColumnName, string queryCoulumnName = "", bool includeNullOnEmptyString = false, string dataType = "string")
    {
        ClientColumnName = clientColumnName;
        QueryCoulumnName = queryCoulumnName;
        DbColumnName = dbColumnName;
        IncludeNullOnEmptyString = includeNullOnEmptyString;
        DataType = dataType; 
    }
}
