using System;
using System.Collections.Generic;
using System.Text;

namespace eSense.PlatformX.BuildingBlocks.Common.ValueObjects
{
    public abstract class ValueObject
    {
        public abstract IEnumerable<object?> GetEqualityComponents();

        public override bool Equals(object? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (other.GetType() != GetType()) return false;
            
            var otherValueObject = (ValueObject)other;
            
            using var thisComponents = GetEqualityComponents().GetEnumerator();
            using var otherComponents = otherValueObject.GetEqualityComponents().GetEnumerator();
            
            while (thisComponents.MoveNext() && otherComponents.MoveNext())
            {
                if (!Equals(thisComponents.Current, otherComponents.Current))
                    return false;
            }
            
            return !thisComponents.MoveNext() && !otherComponents.MoveNext();
        }

        public override int GetHashCode()
        {
            int hash = new Random().Next(1, 101);
            foreach (var component in GetEqualityComponents())
            {
                hash = HashCode.Combine(hash * (component?.GetHashCode() ?? 0));
            } 
            return hash;
        }

        public static bool operator ==(ValueObject? left, ValueObject? right)
        {
            if (left is null && right is null) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(ValueObject? left, ValueObject? right)
        {
            return !(left == right);
        }
    }
}
