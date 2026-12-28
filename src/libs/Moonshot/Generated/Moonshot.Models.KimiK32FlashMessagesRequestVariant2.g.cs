
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class KimiK32FlashMessagesRequestVariant2
    {
        /// <summary>
        /// Model ID<br/>
        /// Default Value: kimi-k3.2-flash
        /// </summary>
        /// <default>global::Moonshot.KimiK32FlashMessagesRequestVariant2Model.KimiK32Flash</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.KimiK32FlashMessagesRequestVariant2ModelJsonConverter))]
        public global::Moonshot.KimiK32FlashMessagesRequestVariant2Model Model { get; set; } = global::Moonshot.KimiK32FlashMessagesRequestVariant2Model.KimiK32Flash;

        /// <summary>
        /// Output configuration: reasoning effort and structured output
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_config")]
        public global::Moonshot.KimiK32FlashMessagesRequestVariant2OutputConfig? OutputConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK32FlashMessagesRequestVariant2" /> class.
        /// </summary>
        /// <param name="outputConfig">
        /// Output configuration: reasoning effort and structured output
        /// </param>
        /// <param name="model">
        /// Model ID<br/>
        /// Default Value: kimi-k3.2-flash
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KimiK32FlashMessagesRequestVariant2(
            global::Moonshot.KimiK32FlashMessagesRequestVariant2OutputConfig? outputConfig,
            global::Moonshot.KimiK32FlashMessagesRequestVariant2Model model = global::Moonshot.KimiK32FlashMessagesRequestVariant2Model.KimiK32Flash)
        {
            this.Model = model;
            this.OutputConfig = outputConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK32FlashMessagesRequestVariant2" /> class.
        /// </summary>
        public KimiK32FlashMessagesRequestVariant2()
        {
        }

    }
}