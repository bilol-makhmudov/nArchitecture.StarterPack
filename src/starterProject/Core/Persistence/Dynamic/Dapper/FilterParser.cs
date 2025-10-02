using ArchForge.Core.Application.Helpers;
using ArchForge.Core.Persistence.Models.ColumnMappings;
using Dapper;
using Newtonsoft.Json.Linq;

namespace ArchForge.Core.Persistence.Dynamic.Dapper;

public class FilterParser
{
    private readonly Dictionary<string, ColumnMapping> _columnMappings;
    private DynamicParameters _parameters = new DynamicParameters(); 
    private int _paramCounter;
    private readonly string? _baseDateColumnName;

    public FilterParser(Dictionary<string, ColumnMapping> columnMappings, string? baseDateColumnName = null)
    {
        _columnMappings = columnMappings ?? throw new ArgumentNullException(nameof(columnMappings));
        _baseDateColumnName = baseDateColumnName;
    }

    public (string, DynamicParameters) ParseFilter(JArray? filter)
    {
        _parameters = new DynamicParameters();
        _paramCounter = 0;

        if (filter == null || !filter.HasValues)
        {
            return (string.Empty, _parameters);
        }

        string sqlFilter = ParseFilterRecursive(filter);
        return (sqlFilter, _parameters);
    }

    private string ParseFilterRecursive(JToken filterPart)
    {
        if (!(filterPart is JArray jArray))
        {
            return string.Empty;
        }

        if (jArray.Count == 3 && jArray[1].Type == JTokenType.String && IsOperator(jArray[1].ToString()))
        {
            var clientFieldName = jArray[0].ToString();
            var op = jArray[1].ToString();
            var valueToken = jArray[2];

            if (!_columnMappings.TryGetValue(clientFieldName, out var columnMapping))
            {
                return string.Empty;
            }

            string sqlColumnName = columnMapping.DbColumnName;
            string sqlOp = op.ToLowerInvariant() switch
            {
                "=" => "=",
                ">=" => ">=",
                "<" => "<",
                ">" => ">",
                "<=" => "<=",
                "!=" => "!=",
                "<>" => "<>",
                "contains" => "LIKE",
                "startswith" => "LIKE",
                "endswith" => "LIKE",
                _ => throw new ArgumentException($"Unsupported operator: '{op}' in filter for column '{clientFieldName}'.")
            };

            var paramName = $"@p{_paramCounter++}";
            object? paramValue;
            string? sqlCondition;

            if (valueToken.Type == JTokenType.Array && valueToken is JArray dateJArray && dateJArray.Count == 3 &&
                dateJArray[0].Type == JTokenType.Integer && dateJArray[1].Type == JTokenType.Integer && dateJArray[2].Type == JTokenType.Integer)
            {
                try
                {
                    int year = dateJArray[0].ToObject<int>();
                    int month = dateJArray[1].ToObject<int>();
                    int day = dateJArray[2].ToObject<int>();

                    DateTime parsedDate = new DateTime(year, month, day);

                    if (op.Equals("=", StringComparison.OrdinalIgnoreCase))
                    {
                        var paramNameStart = $"@p{_paramCounter++}";
                        var paramNameEnd = $"@p{_paramCounter++}";
                        _parameters.Add(paramNameStart, parsedDate.Date);
                        _parameters.Add(paramNameEnd, parsedDate.AddDays(1).Date);
                        sqlCondition = $"(CAST({sqlColumnName} AS DATE) >= {paramNameStart} AND CAST({sqlColumnName} AS DATE) < {paramNameEnd})";
                    }
                    else
                    {
                        _parameters.Add(paramName, parsedDate.Date);
                        sqlCondition = $"CAST({sqlColumnName} AS DATE) {sqlOp} {paramName}";
                    }
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine($"Warning: Invalid date components in filter for '{clientFieldName}': {dateJArray}. Filter ignored.");
                    return string.Empty;
                }
            }
            else
            {
                paramValue = valueToken.ToObject<object>();

                // Handle boolean conversion (from 0/1 to true/false for database)
                if (columnMapping.DataType.Equals("boolean", StringComparison.OrdinalIgnoreCase))
                {
                    if (paramValue is long longValue)
                    {
                        paramValue = (longValue == 1);
                    }
                    else if (paramValue is int intValue)
                    {
                        paramValue = (intValue == 1);
                    }
                    else if (paramValue is string stringBoolean && (stringBoolean == "1" || stringBoolean == "0" || stringBoolean.Equals("true", StringComparison.OrdinalIgnoreCase) || stringBoolean.Equals("false", StringComparison.OrdinalIgnoreCase)))
                    {
                        paramValue = stringBoolean.Equals("1") || stringBoolean.Equals("true", StringComparison.OrdinalIgnoreCase);
                    }
                }

                string? stringValue = paramValue as string;
                bool isValueEmptyString = string.IsNullOrEmpty(stringValue);

                // DevExtreme's default behavior for empty string equality is to include NULLs
                if (op.Equals("=", StringComparison.OrdinalIgnoreCase) && isValueEmptyString && columnMapping.IncludeNullOnEmptyString)
                {
                    _parameters.Add(paramName, stringValue ?? string.Empty);
                    sqlCondition = $"({sqlColumnName} = {paramName} OR {sqlColumnName} IS NULL)";
                }
                else if (op.Equals("<>", StringComparison.OrdinalIgnoreCase) && isValueEmptyString && columnMapping.IncludeNullOnEmptyString)
                {
                    _parameters.Add(paramName, stringValue ?? string.Empty);
                    sqlCondition = $"({sqlColumnName} <> {paramName} AND {sqlColumnName} IS NOT NULL)";
                }
                else
                {
                    // Apply wildcard for LIKE operators
                    if (op.Equals("contains", StringComparison.OrdinalIgnoreCase))
                    {
                        paramValue = $"%{paramValue?.ToString() ?? ""}%";
                    }
                    else if (op.Equals("startswith", StringComparison.OrdinalIgnoreCase))
                    {
                        paramValue = $"{paramValue?.ToString() ?? ""}%";
                    }
                    else if (op.Equals("endswith", StringComparison.OrdinalIgnoreCase))
                    {
                        paramValue = $"%{paramValue?.ToString() ?? ""}";
                    }

                    _parameters.Add(paramName, paramValue);
                    sqlCondition = $"{sqlColumnName} {sqlOp} {paramName}";
                }
            }

            return sqlCondition;
        }
        else if (jArray.Count == 3 && jArray[0].Type == JTokenType.Array && jArray[2].Type == JTokenType.Array &&
                 jArray[1].Type == JTokenType.String && (jArray[1].ToString().Equals("and", StringComparison.OrdinalIgnoreCase) || jArray[1].ToString().Equals("or", StringComparison.OrdinalIgnoreCase)))
        {
            var logicalOperator = jArray[1].ToString().ToUpperInvariant();

            var leftPart = ParseFilterRecursive(jArray[0]);
            var rightPart = ParseFilterRecursive(jArray[2]);

            // Handle cases where one or both parts are empty (e.g., due to ignored mappings)
            if (string.IsNullOrEmpty(leftPart) && string.IsNullOrEmpty(rightPart)) return string.Empty;
            if (string.IsNullOrEmpty(leftPart)) return $"({rightPart})";
            if (string.IsNullOrEmpty(rightPart)) return $"({leftPart})";

            return $"({leftPart} {logicalOperator} {rightPart})";
        }
        else
        {
            var parts = new List<string>();
            string currentLogicalOperator = "AND"; // Default for implicit AND

            for (int i = 0; i < jArray.Count; i++)
            {
                var item = jArray[i];

                // If the item is a string that is a logical operator, update the current operator.
                // This handles cases like ["filter1", "or", "filter2", "and", "filter3"]
                if (item.Type == JTokenType.String && (item.ToString().Equals("and", StringComparison.OrdinalIgnoreCase) || item.ToString().Equals("or", StringComparison.OrdinalIgnoreCase)))
                {
                    // Ensure logical operators are not at the beginning or end, or consecutive
                    if (i == 0 || i == jArray.Count - 1 || (i > 0 && jArray[i - 1].Type == JTokenType.String && (jArray[i - 1].ToString().Equals("and", StringComparison.OrdinalIgnoreCase) || jArray[i - 1].ToString().Equals("or", StringComparison.OrdinalIgnoreCase))))
                    {
                        // Invalid filter structure, e.g., ["and", ...] or [..., "and", "or", ...]
                        Console.WriteLine($"Warning: Invalid filter structure with consecutive or misplaced logical operator at index {i}: '{item}'. Ignoring this part.");
                        continue;
                    }
                    currentLogicalOperator = item.ToString().ToUpperInvariant();
                }
                else if (item.Type == JTokenType.Array) // Expecting a nested filter array
                {
                    var subPart = ParseFilterRecursive(item);
                    if (!string.IsNullOrEmpty(subPart))
                    {
                        parts.Add($"({subPart})"); // Wrap sub-parts in parentheses for clarity and correctness
                    }
                }
                else
                {
                    // Unexpected token type in a filter array.
                    Console.WriteLine($"Warning: Unexpected token type in filter array at index {i}: '{item.Type}'. Value: '{item}'. Ignoring.");
                }
            }

            if (parts.Any())
            {
                // Join collected filter parts with the determined logical operator
                return string.Join($" {currentLogicalOperator} ", parts);
            }
        }

        return string.Empty; // If no valid filter parts were found in this JArray
    }

    private static bool IsOperator(string op)
    {
        return op.Equals("=", StringComparison.OrdinalIgnoreCase) ||
               op.Equals(">", StringComparison.OrdinalIgnoreCase) ||
               op.Equals("<", StringComparison.OrdinalIgnoreCase) ||
               op.Equals(">=", StringComparison.OrdinalIgnoreCase) ||
               op.Equals("<=", StringComparison.OrdinalIgnoreCase) ||
               op.Equals("!=", StringComparison.OrdinalIgnoreCase) ||
               op.Equals("<>", StringComparison.OrdinalIgnoreCase) ||
               op.Equals("contains", StringComparison.OrdinalIgnoreCase) ||
               op.Equals("startswith", StringComparison.OrdinalIgnoreCase) ||
               op.Equals("endswith", StringComparison.OrdinalIgnoreCase);
    }
}
