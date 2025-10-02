using Dapper;
using ExpressionExtensionSQL;
using System.Linq.Expressions;

namespace ArchForge.Core.Persistence.Helper;
public static class DapperExpressionHelper
{
    public static KeyValuePair<string, DynamicParameters> GetWhere<TReturn>(Expression<Func<TReturn, bool>> expression, string sql)
    {
        var whereSql = expression?.ToSql() ?? WherePart.Empty;
        var parameter = new DynamicParameters();

        foreach (var param in whereSql.Parameters)
        {
            parameter.Add(param.Key, param.Value, param.Type);
        }
        sql = sql.Replace("{where}", whereSql.HasSql & parameter.ParameterNames.Any() ? $" WHERE {whereSql.Sql}" : string.Empty);

        return new KeyValuePair<string, DynamicParameters>(sql, parameter);
    }
}
