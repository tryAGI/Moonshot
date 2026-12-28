
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Model ID<br/>
    /// Default Value: kimi-k3.2-flash
    /// </summary>
    public enum KimiK32FlashChatRequestVariant2Model
    {
        /// <summary>
        ///
        /// </summary>
        KimiK32Flash,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class KimiK32FlashChatRequestVariant2ModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this KimiK32FlashChatRequestVariant2Model value)
        {
            return value switch
            {
                KimiK32FlashChatRequestVariant2Model.KimiK32Flash => "kimi-k3.2-flash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static KimiK32FlashChatRequestVariant2Model? ToEnum(string value)
        {
            return value switch
            {
                "kimi-k3.2-flash" => KimiK32FlashChatRequestVariant2Model.KimiK32Flash,
                _ => null,
            };
        }
    }
}