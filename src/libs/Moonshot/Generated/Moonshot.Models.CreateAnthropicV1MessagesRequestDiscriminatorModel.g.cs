
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAnthropicV1MessagesRequestDiscriminatorModel
    {
        /// <summary>
        ///
        /// </summary>
        KimiK3,
        /// <summary>
        ///
        /// </summary>
        KimiK31Pro,
        /// <summary>
        ///
        /// </summary>
        KimiK31ProHighspeed,
        /// <summary>
        ///
        /// </summary>
        KimiK32Flash,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateAnthropicV1MessagesRequestDiscriminatorModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAnthropicV1MessagesRequestDiscriminatorModel value)
        {
            return value switch
            {
                CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK3 => "kimi-k3",
                CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK31Pro => "kimi-k3.1-pro",
                CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK31ProHighspeed => "kimi-k3.1-pro-highspeed",
                CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK32Flash => "kimi-k3.2-flash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAnthropicV1MessagesRequestDiscriminatorModel? ToEnum(string value)
        {
            return value switch
            {
                "kimi-k3" => CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK3,
                "kimi-k3.1-pro" => CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK31Pro,
                "kimi-k3.1-pro-highspeed" => CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK31ProHighspeed,
                "kimi-k3.2-flash" => CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK32Flash,
                _ => null,
            };
        }
    }
}