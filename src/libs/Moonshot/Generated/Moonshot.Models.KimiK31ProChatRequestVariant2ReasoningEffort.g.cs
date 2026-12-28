
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Kimi K3.1 Pro-series models always enable thinking with Preserved Thinking. Reasoning effort supports low, high, and max, with max as the default.<br/>
    /// Default Value: max
    /// </summary>
    public enum KimiK31ProChatRequestVariant2ReasoningEffort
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
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KimiK31ProChatRequestVariant2ReasoningEffortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KimiK31ProChatRequestVariant2ReasoningEffort value)
        {
            return value switch
            {
                KimiK31ProChatRequestVariant2ReasoningEffort.High => "high",
                KimiK31ProChatRequestVariant2ReasoningEffort.Low => "low",
                KimiK31ProChatRequestVariant2ReasoningEffort.Max => "max",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KimiK31ProChatRequestVariant2ReasoningEffort? ToEnum(string value)
        {
            return value switch
            {
                "high" => KimiK31ProChatRequestVariant2ReasoningEffort.High,
                "low" => KimiK31ProChatRequestVariant2ReasoningEffort.Low,
                "max" => KimiK31ProChatRequestVariant2ReasoningEffort.Max,
                _ => null,
            };
        }
    }
}