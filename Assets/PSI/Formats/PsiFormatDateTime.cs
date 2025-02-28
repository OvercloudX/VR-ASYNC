using Microsoft.Psi.Interop.Serialization;
using System.IO;

public class PsiFormatDateTime
{
    public static Format<System.DateTime> GetFormat()
    {
        return new Format<System.DateTime>(WriteDateTime, ReadDateTime);
    }

    public static void WriteDateTime(System.DateTime dateTime, BinaryWriter writer)
    {
        writer.Write(dateTime.ToBinary());
    }

    public static System.DateTime ReadDateTime(BinaryReader reader)
    {
        return System.DateTime.FromBinary(reader.ReadInt64());
    }
}