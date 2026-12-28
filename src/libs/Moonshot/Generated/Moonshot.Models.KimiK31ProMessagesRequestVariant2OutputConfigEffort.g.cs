
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Reasoning effort: low, high, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.<br/>
    /// Default Value: max
    /// </summary>
    public enum KimiK31ProMessagesRequestVariant2OutputConfigEffort
    {
        /// <summary>
        /// low, high, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.
        /// </summary>
        High,
        /// <summary>
        /// low, high, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.
        /// </summary>
        Low,
        /// <summary>
        /// low, high, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.
        /// </summary>
        Max,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KimiK31ProMessagesRequestVariant2OutputConfigEffortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KimiK31ProMessagesRequestVariant2OutputConfigEffort value)
        {
            return value switch
            {
                KimiK31ProMessagesRequestVariant2OutputConfigEffort.High => "high",
                KimiK31ProMessagesRequestVariant2OutputConfigEffort.Low => "low",
                KimiK31ProMessagesRequestVariant2OutputConfigEffort.Max => "max",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KimiK31ProMessagesRequestVariant2OutputConfigEffort? ToEnum(string value)
        {
            return value switch
            {
                "high" => KimiK31ProMessagesRequestVariant2OutputConfigEffort.High,
                "low" => KimiK31ProMessagesRequestVariant2OutputConfigEffort.Low,
                "max" => KimiK31ProMessagesRequestVariant2OutputConfigEffort.Max,
                _ => null,
            };
        }
    }
}