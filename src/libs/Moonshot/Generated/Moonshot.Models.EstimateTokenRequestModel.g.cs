
#nullable enable

namespace Moonshot
{
    /// <summary>
    /// Model ID<br/>
    /// Default Value: kimi-k3.2-flash
    /// </summary>
    public enum EstimateTokenRequestModel
    {
        /// <summary>
        ///
        /// </summary>
        KimiK26,
        /// <summary>
        ///
        /// </summary>
        KimiK27Code,
        /// <summary>
        ///
        /// </summary>
        KimiK27CodeHighspeed,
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
    public static class EstimateTokenRequestModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EstimateTokenRequestModel value)
        {
            return value switch
            {
                EstimateTokenRequestModel.KimiK26 => "kimi-k2.6",
                EstimateTokenRequestModel.KimiK27Code => "kimi-k2.7-code",
                EstimateTokenRequestModel.KimiK27CodeHighspeed => "kimi-k2.7-code-highspeed",
                EstimateTokenRequestModel.KimiK3 => "kimi-k3",
                EstimateTokenRequestModel.KimiK31Pro => "kimi-k3.1-pro",
                EstimateTokenRequestModel.KimiK31ProHighspeed => "kimi-k3.1-pro-highspeed",
                EstimateTokenRequestModel.KimiK32Flash => "kimi-k3.2-flash",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EstimateTokenRequestModel? ToEnum(string value)
        {
            return value switch
            {
                "kimi-k2.6" => EstimateTokenRequestModel.KimiK26,
                "kimi-k2.7-code" => EstimateTokenRequestModel.KimiK27Code,
                "kimi-k2.7-code-highspeed" => EstimateTokenRequestModel.KimiK27CodeHighspeed,
                "kimi-k3" => EstimateTokenRequestModel.KimiK3,
                "kimi-k3.1-pro" => EstimateTokenRequestModel.KimiK31Pro,
                "kimi-k3.1-pro-highspeed" => EstimateTokenRequestModel.KimiK31ProHighspeed,
                "kimi-k3.2-flash" => EstimateTokenRequestModel.KimiK32Flash,
                _ => null,
            };
        }
    }
}