using Microsoft.Psi.Interop.Serialization;
using System.IO;

public class PsiFormatGrabbablesState
{
    public static Format<GrabbableStatus> GetFormat()
    {
        return new Format<GrabbableStatus>(WriteGrabbableState, ReadGrabbablState);
    }

    public static void WriteGrabbableState(GrabbableStatus grabbableStatus, BinaryWriter writer)
    {
        // here call writer.Write(**stuff**); for each attribut of grabbableStatus.
    }

    public static GrabbableStatus ReadGrabbablState(BinaryReader reader)
    {
        // here call it's reader.Read*** (depend on the type) in the same order as the write
        return new GrabbableStatus();
    }
}
