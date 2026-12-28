
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class KimiK32FlashChatRequestVariant2
    {
        /// <summary>
        /// Model ID<br/>
        /// Default Value: kimi-k3.2-flash
        /// </summary>
        /// <default>global::Moonshot.KimiK32FlashChatRequestVariant2Model.KimiK32Flash</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.KimiK32FlashChatRequestVariant2ModelJsonConverter))]
        public global::Moonshot.KimiK32FlashChatRequestVariant2Model Model { get; set; } = global::Moonshot.KimiK32FlashChatRequestVariant2Model.KimiK32Flash;

        /// <summary>
        /// kimi-k3.2-flash always enables thinking with Preserved Thinking. Reasoning effort supports low, medium, high, xhigh, and max, with max as the default.<br/>
        /// Default Value: max
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning_effort")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.KimiK32FlashChatRequestVariant2ReasoningEffortJsonConverter))]
        public global::Moonshot.KimiK32FlashChatRequestVariant2ReasoningEffort? ReasoningEffort { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK32FlashChatRequestVariant2" /> class.
        /// </summary>
        /// <param name="reasoningEffort">
        /// kimi-k3.2-flash always enables thinking with Preserved Thinking. Reasoning effort supports low, medium, high, xhigh, and max, with max as the default.<br/>
        /// Default Value: max
        /// </param>
        /// <param name="model">
        /// Model ID<br/>
        /// Default Value: kimi-k3.2-flash
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KimiK32FlashChatRequestVariant2(
            global::Moonshot.KimiK32FlashChatRequestVariant2ReasoningEffort? reasoningEffort,
            global::Moonshot.KimiK32FlashChatRequestVariant2Model model = global::Moonshot.KimiK32FlashChatRequestVariant2Model.KimiK32Flash)
        {
            this.Model = model;
            this.ReasoningEffort = reasoningEffort;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK32FlashChatRequestVariant2" /> class.
        /// </summary>
        public KimiK32FlashChatRequestVariant2()
        {
        }

    }
}