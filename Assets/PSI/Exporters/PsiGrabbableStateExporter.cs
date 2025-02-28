public enum State
{
    Spawn = 1,
    Destroy = 2,
    Grab = 3,
    Ungrab = 4,
    Placed = 5,
    Unplaced = 6
}

public class GrabbableStatus 
{
    public State State;
    public GrabbableStatus() { }
}

    public class PsiGrabbableStateExporter : PsiExporter<GrabbableStatus>
{
    public void Post(GrabbableStatus message)
    {
        if (CanSend())
        {
            Out.Post(message, Timestamp);
        }
    }

#if PSI_TCP_SOURCE
    protected override Microsoft.Psi.Interop.Serialization.IFormatSerializer<GrabbableStatus> GetSerializer()
    {
        return PsiFormatGrabbablesState.GetFormat();
    }
#endif
}
