using Dapper;
using System.Data;

namespace ArchForge.Core.Persistence.Helper;
public class DateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
{
    // Veritabanindan deger okunurken Dapper bu metodu kullanir.
    // SQL Server DATE tipi Dapper tarafindan genellikle System.DateTime olarak okunur.
    public override DateOnly Parse(object value)
    {
        if (value == null || value == DBNull.Value)
        {
            return default;
        }

        if (value is DateTime dateTimeValue)
        {
            return DateOnly.FromDateTime(dateTimeValue);
        }

        throw new InvalidCastException($"Unable to cast object of type '{value.GetType()}' to 'System.DateOnly'. Expected 'System.DateTime'.");
    }

    public override void SetValue(IDbDataParameter parameter, DateOnly value)
    {
        // DateOnly'yi veritabani parametresi olarak DateTime'a çeviriyoruz
        parameter.Value = value.ToDateTime(TimeOnly.MinValue);
        // SQL Server tarafinda Date tipine eslesmesi için DbType'i Date olarak ayarlayabiliriz
        parameter.DbType = DbType.Date;
    }
}
