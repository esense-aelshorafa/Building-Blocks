namespace eSense.PlatformX.BuildingBlocks.Common.Guards;

/// <summary>
/// Provides static guard clauses for validating inputs at construction and method boundaries.
/// </summary>
public static class Guard
{
    public static class Against
    {
        /// <summary>Throws <see cref="ArgumentNullException"/> if <paramref name="value"/> is null.</summary>
        public static T Null<T>(T? value, string paramName) where T : class
        {
            if (value is null)
                throw new ArgumentNullException(paramName);

            return value;
        }

        /// <summary>Throws <see cref="ArgumentNullException"/> if <paramref name="value"/> is null (value type overload).</summary>
        public static T Null<T>(T? value, string paramName) where T : struct
        {
            if (!value.HasValue)
                throw new ArgumentNullException(paramName);

            return value.Value;
        }

        /// <summary>Throws <see cref="ArgumentException"/> if <paramref name="value"/> is null or empty.</summary>
        public static string NullOrEmpty(string? value, string paramName)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Value cannot be null or empty.", paramName);

            return value;
        }

        /// <summary>Throws <see cref="ArgumentException"/> if <paramref name="value"/> is null, empty, or whitespace.</summary>
        public static string NullOrWhiteSpace(string? value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value cannot be null or whitespace.", paramName);

            return value;
        }

        /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is outside [<paramref name="min"/>, <paramref name="max"/>].</summary>
        public static int OutOfRange(int value, int min, int max, string paramName)
        {
            if (value < min || value > max)
                throw new ArgumentOutOfRangeException(paramName, value, $"Value must be between {min} and {max}.");

            return value;
        }

        /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero or negative.</summary>
        public static int NegativeOrZero(int value, string paramName)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(paramName, value, "Value must be greater than zero.");

            return value;
        }

        /// <summary>Throws <see cref="ArgumentException"/> if <paramref name="value"/> is <see cref="Guid.Empty"/>.</summary>
        public static Guid EmptyGuid(Guid value, string paramName)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("Value cannot be an empty GUID.", paramName);

            return value;
        }
    }
}
