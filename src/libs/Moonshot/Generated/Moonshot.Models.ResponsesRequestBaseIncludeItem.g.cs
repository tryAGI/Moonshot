
#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesRequestBaseIncludeItem
    {
        /// <summary>
        ///
        /// </summary>
        WebSearchCallActionSources,
        /// <summary>
        ///
        /// </summary>
        WebSearchCallResults,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesRequestBaseIncludeItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesRequestBaseIncludeItem value)
        {
            return value switch
            {
                ResponsesRequestBaseIncludeItem.WebSearchCallActionSources => "web_search_call.action.sources",
                ResponsesRequestBaseIncludeItem.WebSearchCallResults => "web_search_call.results",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesRequestBaseIncludeItem? ToEnum(string value)
        {
            return value switch
            {
                "web_search_call.action.sources" => ResponsesRequestBaseIncludeItem.WebSearchCallActionSources,
                "web_search_call.results" => ResponsesRequestBaseIncludeItem.WebSearchCallResults,
                _ => null,
            };
        }
    }
}