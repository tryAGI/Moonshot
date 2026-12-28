
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesRequestBaseTextFormatType
    {
        /// <summary>
        ///
        /// </summary>
        JsonSchema,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesRequestBaseTextFormatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesRequestBaseTextFormatType value)
        {
            return value switch
            {
                ResponsesRequestBaseTextFormatType.JsonSchema => "json_schema",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesRequestBaseTextFormatType? ToEnum(string value)
        {
            return value switch
            {
                "json_schema" => ResponsesRequestBaseTextFormatType.JsonSchema,
                _ => null,
            };
        }
    }
}