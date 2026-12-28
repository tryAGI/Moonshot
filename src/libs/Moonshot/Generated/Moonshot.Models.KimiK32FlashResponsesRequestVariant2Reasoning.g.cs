
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Reasoning configuration.
    /// </summary>
    public sealed partial class KimiK32FlashResponsesRequestVariant2Reasoning
    {
        /// <summary>
        /// Reasoning effort: supports low, medium, high, xhigh, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.<br/>
        /// Default Value: max
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effort")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.KimiK32FlashResponsesRequestVariant2ReasoningEffortJsonConverter))]
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2ReasoningEffort? Effort { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK32FlashResponsesRequestVariant2Reasoning" /> class.
        /// </summary>
        /// <param name="effort">
        /// Reasoning effort: supports low, medium, high, xhigh, and max; default max. Higher levels reason more thoroughly, which usually also increases latency and reasoning token usage.<br/>
        /// Default Value: max
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KimiK32FlashResponsesRequestVariant2Reasoning(
            global::Moonshot.KimiK32FlashResponsesRequestVariant2ReasoningEffort? effort)
        {
            this.Effort = effort;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK32FlashResponsesRequestVariant2Reasoning" /> class.
        /// </summary>
        public KimiK32FlashResponsesRequestVariant2Reasoning()
        {
        }

    }
}