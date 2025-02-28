
public class ScenarioStatus 
{
    // info about the state of the scenario :
    // object count
    // score
    // time
    //...
}

public class PsiScenarioStatusExporter : PsiExporter<ScenarioStatus>
{
    public void Post(ScenarioStatus message)
    {
        if (CanSend())
        {
            Out.Post(message, Timestamp);
        }
    }


#if PSI_TCP_SOURCE
    protected override Microsoft.Psi.Interop.Serialization.IFormatSerializer<ScenarioStatus> GetSerializer()
    {
        return PsiFormatScenarioStatus.GetFormat();
    }
#endif
}

