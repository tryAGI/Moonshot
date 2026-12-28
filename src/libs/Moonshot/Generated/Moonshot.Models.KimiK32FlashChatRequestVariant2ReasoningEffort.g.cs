
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// kimi-k3.2-flash always enables thinking with Preserved Thinking. Reasoning effort supports low, medium, high, xhigh, and max, with max as the default.<br/>
    /// Default Value: max
    /// </summary>
    public enum KimiK32FlashChatRequestVariant2ReasoningEffort
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Max,
        /// <summary>
        ///
        /// </summary>
        Medium,
        /// <summary>
        ///
        /// </summary>
        Xhigh,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KimiK32FlashChatRequestVariant2ReasoningEffortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KimiK32FlashChatRequestVariant2ReasoningEffort value)
        {
            return value switch
            {
                KimiK32FlashChatRequestVariant2ReasoningEffort.High => "high",
                KimiK32FlashChatRequestVariant2ReasoningEffort.Low => "low",
                KimiK32FlashChatRequestVariant2ReasoningEffort.Max => "max",
                KimiK32FlashChatRequestVariant2ReasoningEffort.Medium => "medium",
                KimiK32FlashChatRequestVariant2ReasoningEffort.Xhigh => "xhigh",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KimiK32FlashChatRequestVariant2ReasoningEffort? ToEnum(string value)
        {
            return value switch
            {
                "high" => KimiK32FlashChatRequestVariant2ReasoningEffort.High,
                "low" => KimiK32FlashChatRequestVariant2ReasoningEffort.Low,
                "max" => KimiK32FlashChatRequestVariant2ReasoningEffort.Max,
                "medium" => KimiK32FlashChatRequestVariant2ReasoningEffort.Medium,
                "xhigh" => KimiK32FlashChatRequestVariant2ReasoningEffort.Xhigh,
                _ => null,
            };
        }
    }
}