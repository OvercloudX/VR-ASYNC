using Microsoft.Psi.Interop.Serialization;
using System.IO;

public class PsiFormatScenarioStatus
{
    public static Format<ScenarioStatus> GetFormat()
    {
        return new Format<ScenarioStatus>(WriteScenarioStatus, ReadScenarioStatus);
    }

    public static void WriteScenarioStatus(ScenarioStatus scenarioStatus, BinaryWriter writer)
    {
        // here call writer.Write(**stuff**); for each attribut of scenarioStatus.
    }

    public static ScenarioStatus ReadScenarioStatus(BinaryReader reader)
    {
        // here call it's reader.Read*** (depend on the type) in the same order as the write
        return new ScenarioStatus();
    }
}
