
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class KimiK3ChatRequestBaseVariant2
    {
        /// <summary>
        /// A list of conversation messages.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Moonshot.KimiK3Message> Messages { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK3ChatRequestBaseVariant2" /> class.
        /// </summary>
        /// <param name="messages">
        /// A list of conversation messages.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KimiK3ChatRequestBaseVariant2(
            global::System.Collections.Generic.IList<global::Moonshot.KimiK3Message> messages)
        {
            this.Messages = messages ?? throw new global::System.ArgumentNullException(nameof(messages));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KimiK3ChatRequestBaseVariant2" /> class.
        /// </summary>
        public KimiK3ChatRequestBaseVariant2()
        {
        }

    }
}