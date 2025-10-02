using ArchForge.Core.Persistence.Enums;

namespace ArchForge.Core.Persistence.Helper;
public static  class EnumCustomerTypeExtensions
{
    public static EnumCustomerType CombineToEnumCustomerType(this IEnumerable<byte>? values)
    {
        EnumCustomerType type = 0;
        if (values != null)
        {
            foreach (var val in values)
                type |= (EnumCustomerType)val;
        }
        return type;
    }

    public static List<byte> SplitToByteList(this EnumCustomerType type)
    {
        var result = new List<byte>();
        foreach (EnumCustomerType value in Enum.GetValues(typeof(EnumCustomerType)))
        {
            if (value != 0 && type.HasFlag(value))
                result.Add((byte)value);
        }
        return result;
    }

    public static List<byte> SplitToByteList(this byte type)
    {
        return SplitToByteList((EnumCustomerType)type);
    }
}
