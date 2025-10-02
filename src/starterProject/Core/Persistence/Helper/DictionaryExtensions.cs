namespace ArchForge.Core.Persistence.Helper;
public static class DictionaryExtensions
{
    public static T GetValueOrDefault<T>(this IDictionary<string, object> dict, string key)
    {
        if (dict.TryGetValue(key, out var value) && value != null)
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        return default!;
    }
}
