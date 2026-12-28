
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class KimiK3MessagesRequestVariant2
    {
        /// <summary>
        /// Model ID<br/>
        /// Default Value: kimi-k3
        /// </summary>
        /// <default>global::Moonshot.KimiK3MessagesRequestVariant2Model.KimiK3</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.KimiK3MessagesRequestVariant2ModelJsonConverter))]
        public global::Moonshot.KimiK3MessagesRequestVariant2Model Model { get; set; } = global::Moonshot.KimiK3MessagesRequestVariant2Model.KimiK3;

        /// <summary>
        /// Output configuration: reasoning effort and structured output
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_config")]
        public global::Moonshot.KimiK3MessagesRequestVariant2OutputConfig? OutputConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK3MessagesRequestVariant2" /> class.
        /// </summary>
        /// <param name="outputConfig">
        /// Output configuration: reasoning effort and structured output
        /// </param>
        /// <param name="model">
        /// Model ID<br/>
        /// Default Value: kimi-k3
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KimiK3MessagesRequestVariant2(
            global::Moonshot.KimiK3MessagesRequestVariant2OutputConfig? outputConfig,
            global::Moonshot.KimiK3MessagesRequestVariant2Model model = global::Moonshot.KimiK3MessagesRequestVariant2Model.KimiK3)
        {
            this.Model = model;
            this.OutputConfig = outputConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK3MessagesRequestVariant2" /> class.
        /// </summary>
        public KimiK3MessagesRequestVariant2()
        {
        }

    }
}