
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Cache type, fixed as ephemeral
    /// </summary>
    public enum MessagesRequestBaseCacheControlType
    {
        /// <summary>
        ///
        /// </summary>
        Ephemeral,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MessagesRequestBaseCacheControlTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MessagesRequestBaseCacheControlType value)
        {
            return value switch
            {
                MessagesRequestBaseCacheControlType.Ephemeral => "ephemeral",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MessagesRequestBaseCacheControlType? ToEnum(string value)
        {
            return value switch
            {
                "ephemeral" => MessagesRequestBaseCacheControlType.Ephemeral,
                _ => null,
            };
        }
    }
}