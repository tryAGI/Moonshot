
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Reasoning effort: supports low, high, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.<br/>
    /// Default Value: max
    /// </summary>
    public enum KimiK3ResponsesRequestVariant2ReasoningEffort
    {
        /// <summary>
        /// supports low, high, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.
        /// </summary>
        High,
        /// <summary>
        /// supports low, high, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.
        /// </summary>
        Low,
        /// <summary>
        /// supports low, high, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.
        /// </summary>
        Max,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KimiK3ResponsesRequestVariant2ReasoningEffortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KimiK3ResponsesRequestVariant2ReasoningEffort value)
        {
            return value switch
            {
                KimiK3ResponsesRequestVariant2ReasoningEffort.High => "high",
                KimiK3ResponsesRequestVariant2ReasoningEffort.Low => "low",
                KimiK3ResponsesRequestVariant2ReasoningEffort.Max => "max",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KimiK3ResponsesRequestVariant2ReasoningEffort? ToEnum(string value)
        {
            return value switch
            {
                "high" => KimiK3ResponsesRequestVariant2ReasoningEffort.High,
                "low" => KimiK3ResponsesRequestVariant2ReasoningEffort.Low,
                "max" => KimiK3ResponsesRequestVariant2ReasoningEffort.Max,
                _ => null,
            };
        }
    }
}