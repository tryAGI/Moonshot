
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Context cache write options. Only effective when passed at the top level; cache_control markers inside the messages array are ignored. When omitted, cache reads and writes use the 5m TTL by default
    /// </summary>
    public sealed partial class MessagesRequestBaseCacheControl
    {
        /// <summary>
        /// Cache type, fixed as ephemeral
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.MessagesRequestBaseCacheControlTypeJsonConverter))]
        public global::Moonshot.MessagesRequestBaseCacheControlType Type { get; set; }

        /// <summary>
        /// Lifetime of the written cache. The 5m and 1h tiers are independent of each other. When a request with the same prefix hits the cache within its lifetime, the cache entry is refreshed with its original TTL<br/>
        /// Default Value: 5m
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttl")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Moonshot.JsonConverters.MessagesRequestBaseCacheControlTtlJsonConverter))]
        public global::Moonshot.MessagesRequestBaseCacheControlTtl? Ttl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MessagesRequestBaseCacheControl" /> class.
        /// </summary>
        /// <param name="type">
        /// Cache type, fixed as ephemeral
        /// </param>
        /// <param name="ttl">
        /// Lifetime of the written cache. The 5m and 1h tiers are independent of each other. When a request with the same prefix hits the cache within its lifetime, the cache entry is refreshed with its original TTL<br/>
        /// Default Value: 5m
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MessagesRequestBaseCacheControl(
            global::Moonshot.MessagesRequestBaseCacheControlType type,
            global::Moonshot.MessagesRequestBaseCacheControlTtl? ttl)
        {
            this.Type = type;
            this.Ttl = ttl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MessagesRequestBaseCacheControl" /> class.
        /// </summary>
        public MessagesRequestBaseCacheControl()
        {
        }

    }
}