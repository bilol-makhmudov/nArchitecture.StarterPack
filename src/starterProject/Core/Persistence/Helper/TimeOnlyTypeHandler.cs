using Dapper;
using System.Data;
using System.Data.SqlTypes;

namespace ArchForge.Core.Persistence.Helper;

public class TimeOnlyTypeHandler : SqlMapper.TypeHandler<TimeOnly>
{
    public override void SetValue(IDbDataParameter parameter, TimeOnly value)
    {
        parameter.Value = new SqlDateTime(1900, 1, 1, value.Hour, value.Minute, value.Second, 0);
        parameter.DbType = DbType.Time;
    }

    public override TimeOnly Parse(object value)
    {
        return TimeOnly.FromTimeSpan((TimeSpan)value);
    }
}
