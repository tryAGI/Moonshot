
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class KimiK31ProMessagesRequestVariant2
    {
        /// <summary>
        /// Model ID<br/>
        /// Default Value: kimi-k3.1-pro
        /// </summary>
        /// <default>global::Moonshot.KimiK31ProMessagesRequestVariant2Model.KimiK31Pro</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.KimiK31ProMessagesRequestVariant2ModelJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Moonshot.KimiK31ProMessagesRequestVariant2Model Model { get; set; } = global::Moonshot.KimiK31ProMessagesRequestVariant2Model.KimiK31Pro;

        /// <summary>
        /// Output configuration: reasoning effort and structured output
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_config")]
        public global::Moonshot.KimiK31ProMessagesRequestVariant2OutputConfig? OutputConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK31ProMessagesRequestVariant2" /> class.
        /// </summary>
        /// <param name="model">
        /// Model ID<br/>
        /// Default Value: kimi-k3.1-pro
        /// </param>
        /// <param name="outputConfig">
        /// Output configuration: reasoning effort and structured output
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KimiK31ProMessagesRequestVariant2(
            global::Moonshot.KimiK31ProMessagesRequestVariant2Model model,
            global::Moonshot.KimiK31ProMessagesRequestVariant2OutputConfig? outputConfig)
        {
            this.Model = model;
            this.OutputConfig = outputConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK31ProMessagesRequestVariant2" /> class.
        /// </summary>
        public KimiK31ProMessagesRequestVariant2()
        {
        }

    }
}