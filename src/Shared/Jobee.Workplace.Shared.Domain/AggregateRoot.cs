namespace Jobee.Workplace.Shared.Domain;

public abstract class AggregateRoot<T> : Entity<T> where T : IEquatable<T>
{
    private bool _versionIncremented = false;
    
    public int Version { get; private set; }

    protected override void EnqueueEvent(IDomainEvent domainEvent)
    {
        base.EnqueueEvent(domainEvent);
        if (_versionIncremented)
        {
            return;
        }
        
        Version++;
        _versionIncremented = true;
    }
}