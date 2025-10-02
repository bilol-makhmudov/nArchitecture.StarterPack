namespace ArchForge.Core.Application.Helpers;
public static class GuidHelper
{
    public static Guid IntToGuid(int value)
    {
        byte[] bytes = new byte[16];
        BitConverter.GetBytes(value).CopyTo(bytes, 0);
        return new Guid(bytes);
    }

    public static int GuidToInt(Guid value)
    {
        byte[] bytes = value.ToByteArray();
        int convertedValue = BitConverter.ToInt32(bytes, 0);
        return convertedValue;
    }
}
