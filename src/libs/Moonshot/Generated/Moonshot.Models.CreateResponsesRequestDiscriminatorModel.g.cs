
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateResponsesRequestDiscriminatorModel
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
    public static class CreateResponsesRequestDiscriminatorModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateResponsesRequestDiscriminatorModel value)
        {
            return value switch
            {
                CreateResponsesRequestDiscriminatorModel.KimiK3 => "kimi-k3",
                CreateResponsesRequestDiscriminatorModel.KimiK31Pro => "kimi-k3.1-pro",
                CreateResponsesRequestDiscriminatorModel.KimiK31ProHighspeed => "kimi-k3.1-pro-highspeed",
                CreateResponsesRequestDiscriminatorModel.KimiK32Flash => "kimi-k3.2-flash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateResponsesRequestDiscriminatorModel? ToEnum(string value)
        {
            return value switch
            {
                "kimi-k3" => CreateResponsesRequestDiscriminatorModel.KimiK3,
                "kimi-k3.1-pro" => CreateResponsesRequestDiscriminatorModel.KimiK31Pro,
                "kimi-k3.1-pro-highspeed" => CreateResponsesRequestDiscriminatorModel.KimiK31ProHighspeed,
                "kimi-k3.2-flash" => CreateResponsesRequestDiscriminatorModel.KimiK32Flash,
                _ => null,
            };
        }
    }
}