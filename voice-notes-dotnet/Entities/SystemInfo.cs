namespace voice_notes_dotnet.Entities;

public abstract class SystemInfo
{
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    public void MarkCreated(string actor, DateTimeOffset now)
    {
        CreatedAt = now;
        CreatedBy = actor;
        UpdatedAt = now;
        UpdatedBy = actor;
        IsDeleted = false;
        DeletedBy = null;
        DeletedAt = null;
    }

    public void MarkUpdated(string actor, DateTimeOffset now)
    {
        UpdatedAt = now;
        UpdatedBy = actor;
    }

    public void MarkDeleted(string actor, DateTimeOffset now)
    {
        IsDeleted = true;
        DeletedBy = actor;
        DeletedAt = now;
        MarkUpdated(actor, now);
    }
}
