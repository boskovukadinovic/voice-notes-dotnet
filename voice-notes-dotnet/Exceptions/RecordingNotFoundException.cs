namespace voice_notes_dotnet.Exceptions;

public class RecordingNotFoundException : Exception
{
    public RecordingNotFoundException(long id)
        : base($"Recording not found: {id}")
    {
    }
}
