namespace Shared.Abstractions;

public abstract class ValueObject
{
    protected abstract IEnumerable<object> GetEqualityComponents();

    public override bool Equals(object? obj)
    {
        if (obj == null) return false;

        if (obj.GetType() != this.GetType()) return false;
        
        var valueObject = (ValueObject)obj;
        return valueObject.GetEqualityComponents().SequenceEqual(GetEqualityComponents());
    }

    public override int GetHashCode()
    {
        return GetEqualityComponents().Aggregate(0, (hash, component) => HashCode.Combine(hash, component.GetHashCode()));
    }

    public static bool operator ==(ValueObject? obj1, ValueObject? obj2)
    {
        if(obj1 is null && obj2 is null) return false;
        
        if(obj1 is null || obj2 is null) return false;
        
        return obj1.Equals(obj2);
    }

    public static bool operator !=(ValueObject? obj1, ValueObject? obj2)
    {
        return !(obj1 == obj2);
    }
}