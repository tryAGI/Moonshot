
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Model ID<br/>
    /// Default Value: kimi-k3.2-flash
    /// </summary>
    public enum KimiK32FlashMessagesRequestVariant2Model
    {
        /// <summary>
        ///
        /// </summary>
        KimiK32Flash,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KimiK32FlashMessagesRequestVariant2ModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KimiK32FlashMessagesRequestVariant2Model value)
        {
            return value switch
            {
                KimiK32FlashMessagesRequestVariant2Model.KimiK32Flash => "kimi-k3.2-flash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KimiK32FlashMessagesRequestVariant2Model? ToEnum(string value)
        {
            return value switch
            {
                "kimi-k3.2-flash" => KimiK32FlashMessagesRequestVariant2Model.KimiK32Flash,
                _ => null,
            };
        }
    }
}