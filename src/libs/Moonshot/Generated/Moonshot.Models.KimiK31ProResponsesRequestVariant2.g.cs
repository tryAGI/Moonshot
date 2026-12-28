
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class KimiK31ProResponsesRequestVariant2
    {
        /// <summary>
        /// Model ID<br/>
        /// Default Value: kimi-k3.1-pro
        /// </summary>
        /// <default>global::Moonshot.KimiK31ProResponsesRequestVariant2Model.KimiK31Pro</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.KimiK31ProResponsesRequestVariant2ModelJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Moonshot.KimiK31ProResponsesRequestVariant2Model Model { get; set; } = global::Moonshot.KimiK31ProResponsesRequestVariant2Model.KimiK31Pro;

        /// <summary>
        /// Reasoning configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning")]
        public global::Moonshot.KimiK31ProResponsesRequestVariant2Reasoning? Reasoning { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK31ProResponsesRequestVariant2" /> class.
        /// </summary>
        /// <param name="model">
        /// Model ID<br/>
        /// Default Value: kimi-k3.1-pro
        /// </param>
        /// <param name="reasoning">
        /// Reasoning configuration.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KimiK31ProResponsesRequestVariant2(
            global::Moonshot.KimiK31ProResponsesRequestVariant2Model model,
            global::Moonshot.KimiK31ProResponsesRequestVariant2Reasoning? reasoning)
        {
            this.Model = model;
            this.Reasoning = reasoning;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK31ProResponsesRequestVariant2" /> class.
        /// </summary>
        public KimiK31ProResponsesRequestVariant2()
        {
        }

    }
}