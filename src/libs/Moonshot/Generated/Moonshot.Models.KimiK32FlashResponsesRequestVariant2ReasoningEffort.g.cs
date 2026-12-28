
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Reasoning effort: supports low, medium, high, xhigh, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.<br/>
    /// Default Value: max
    /// </summary>
    public enum KimiK32FlashResponsesRequestVariant2ReasoningEffort
    {
        /// <summary>
        /// supports low, medium, high, xhigh, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.
        /// </summary>
        High,
        /// <summary>
        /// supports low, medium, high, xhigh, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.
        /// </summary>
        Low,
        /// <summary>
        /// supports low, medium, high, xhigh, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.
        /// </summary>
        Max,
        /// <summary>
        /// supports low, medium, high, xhigh, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.
        /// </summary>
        Medium,
        /// <summary>
        /// supports low, medium, high, xhigh, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.
        /// </summary>
        Xhigh,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KimiK32FlashResponsesRequestVariant2ReasoningEffortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KimiK32FlashResponsesRequestVariant2ReasoningEffort value)
        {
            return value switch
            {
                KimiK32FlashResponsesRequestVariant2ReasoningEffort.High => "high",
                KimiK32FlashResponsesRequestVariant2ReasoningEffort.Low => "low",
                KimiK32FlashResponsesRequestVariant2ReasoningEffort.Max => "max",
                KimiK32FlashResponsesRequestVariant2ReasoningEffort.Medium => "medium",
                KimiK32FlashResponsesRequestVariant2ReasoningEffort.Xhigh => "xhigh",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KimiK32FlashResponsesRequestVariant2ReasoningEffort? ToEnum(string value)
        {
            return value switch
            {
                "high" => KimiK32FlashResponsesRequestVariant2ReasoningEffort.High,
                "low" => KimiK32FlashResponsesRequestVariant2ReasoningEffort.Low,
                "max" => KimiK32FlashResponsesRequestVariant2ReasoningEffort.Max,
                "medium" => KimiK32FlashResponsesRequestVariant2ReasoningEffort.Medium,
                "xhigh" => KimiK32FlashResponsesRequestVariant2ReasoningEffort.Xhigh,
                _ => null,
            };
        }
    }
}