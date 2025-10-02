using Newtonsoft.Json.Linq;
using System.Reflection;

namespace ArchForge.Core.Persistence.Helper;
public static class ObjectExtensions
{
    public static object? GetPropertyValue(this IDictionary<string, object> dict, string propertyName)
    {
        if (dict.TryGetValue(propertyName, out object? value))
        {
            return value;
        }
        return null;
    }

    public static T GetValueOrDefault<T>(this IDictionary<string, object> dict, string key, T defaultValue = default!)
    {
        if (dict.TryGetValue(key, out object? value))
        {
            if (value == null || value == DBNull.Value) return defaultValue;
            try
            {
                if (value is JValue jValue)
                {
                    return jValue.ToObject<T>() ?? defaultValue;
                }
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return defaultValue;
            }
        }
        return defaultValue;
    }
}
