
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class KimiK32FlashResponsesRequestVariant2
    {
        /// <summary>
        /// Model ID<br/>
        /// Default Value: kimi-k3.2-flash
        /// </summary>
        /// <default>global::Moonshot.KimiK32FlashResponsesRequestVariant2Model.KimiK32Flash</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.KimiK32FlashResponsesRequestVariant2ModelJsonConverter))]
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2Model Model { get; set; } = global::Moonshot.KimiK32FlashResponsesRequestVariant2Model.KimiK32Flash;

        /// <summary>
        /// Reasoning configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning")]
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2Reasoning? Reasoning { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK32FlashResponsesRequestVariant2" /> class.
        /// </summary>
        /// <param name="reasoning">
        /// Reasoning configuration.
        /// </param>
        /// <param name="model">
        /// Model ID<br/>
        /// Default Value: kimi-k3.2-flash
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KimiK32FlashResponsesRequestVariant2(
            global::Moonshot.KimiK32FlashResponsesRequestVariant2Reasoning? reasoning,
            global::Moonshot.KimiK32FlashResponsesRequestVariant2Model model = global::Moonshot.KimiK32FlashResponsesRequestVariant2Model.KimiK32Flash)
        {
            this.Model = model;
            this.Reasoning = reasoning;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK32FlashResponsesRequestVariant2" /> class.
        /// </summary>
        public KimiK32FlashResponsesRequestVariant2()
        {
        }

    }
}