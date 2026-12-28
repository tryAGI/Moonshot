
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Reasoning effort: low, medium, high, xhigh, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.<br/>
    /// Default Value: max
    /// </summary>
    public enum KimiK32FlashMessagesRequestVariant2OutputConfigEffort
    {
        /// <summary>
        /// low, medium, high, xhigh, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.
        /// </summary>
        High,
        /// <summary>
        /// low, medium, high, xhigh, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.
        /// </summary>
        Low,
        /// <summary>
        /// low, medium, high, xhigh, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.
        /// </summary>
        Max,
        /// <summary>
        /// low, medium, high, xhigh, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.
        /// </summary>
        Medium,
        /// <summary>
        /// low, medium, high, xhigh, or max; default max. Changing the level breaks prefix-cache hits, so decide it before the session starts.
        /// </summary>
        Xhigh,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KimiK32FlashMessagesRequestVariant2OutputConfigEffortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KimiK32FlashMessagesRequestVariant2OutputConfigEffort value)
        {
            return value switch
            {
                KimiK32FlashMessagesRequestVariant2OutputConfigEffort.High => "high",
                KimiK32FlashMessagesRequestVariant2OutputConfigEffort.Low => "low",
                KimiK32FlashMessagesRequestVariant2OutputConfigEffort.Max => "max",
                KimiK32FlashMessagesRequestVariant2OutputConfigEffort.Medium => "medium",
                KimiK32FlashMessagesRequestVariant2OutputConfigEffort.Xhigh => "xhigh",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KimiK32FlashMessagesRequestVariant2OutputConfigEffort? ToEnum(string value)
        {
            return value switch
            {
                "high" => KimiK32FlashMessagesRequestVariant2OutputConfigEffort.High,
                "low" => KimiK32FlashMessagesRequestVariant2OutputConfigEffort.Low,
                "max" => KimiK32FlashMessagesRequestVariant2OutputConfigEffort.Max,
                "medium" => KimiK32FlashMessagesRequestVariant2OutputConfigEffort.Medium,
                "xhigh" => KimiK32FlashMessagesRequestVariant2OutputConfigEffort.Xhigh,
                _ => null,
            };
        }
    }
}