namespace Shared.Abstractions;

public abstract class AuditableEntity
{
    public Guid CreatedBy      { get; private set; }
    public DateTime CreatedOn  { get; private set; }
    public Guid ModifiedBy     { get; private set; }
    public DateTime ModifiedOn { get; private set; }
    
    public void RecordCreated(Guid createdBy)
    {
        CreatedOn = DateTime.UtcNow;
        if(createdBy != Guid.Empty) CreatedBy = createdBy;
    }
    
    public void RecordModified(Guid modifiedBy)
    {
        ModifiedOn = DateTime.UtcNow;
        if(modifiedBy != Guid.Empty) ModifiedBy = modifiedBy;
    }
}