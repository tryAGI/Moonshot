
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.Message? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessageRole? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.OneOf<global::Moonshot.MessageContentVariant2ItemText, global::Moonshot.MessageContentVariant2ItemImageUrl, global::Moonshot.MessageContentVariant2ItemVideoUrl>>? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<global::Moonshot.MessageContentVariant2ItemText, global::Moonshot.MessageContentVariant2ItemImageUrl, global::Moonshot.MessageContentVariant2ItemVideoUrl>? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessageContentVariant2ItemText? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessageContentVariant2ItemTextType? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessageContentVariant2ItemImageUrl? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessageContentVariant2ItemImageUrlType? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<global::Moonshot.MessageContentVariant2ItemImageUrlImageUrl, string>? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessageContentVariant2ItemImageUrlImageUrl? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessageContentVariant2ItemVideoUrl? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessageContentVariant2ItemVideoUrlType? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<global::Moonshot.MessageContentVariant2ItemVideoUrlVideoUrl, string>? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessageContentVariant2ItemVideoUrlVideoUrl? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolDefinition? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolDefinitionType? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolDefinitionFunction? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3DynamicToolMessage? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3DynamicToolMessageRole? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ToolDefinition>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3Message? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommon? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonPrediction? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonPredictionType? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.IList<object>>? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonResponseFormat? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonResponseFormatType? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonResponseFormatJsonSchema? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.IList<string>>? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonStreamOptions? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonPromptCacheOptions? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonPromptCacheOptionsMode? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonPromptCacheOptionsTtl? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<global::Moonshot.ChatRequestCommonToolChoiceEnum?, global::Moonshot.ChatRequestCommonToolChoiceEnum2>? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonToolChoiceEnum? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonToolChoiceEnum2? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonToolChoiceEnumType? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestCommonToolChoiceEnumFunction? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBase? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBasePrediction? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBasePredictionType? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.Message>? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBaseResponseFormat? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBaseResponseFormatType? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBaseResponseFormatJsonSchema? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBaseStreamOptions? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBasePromptCacheOptions? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBasePromptCacheOptionsMode? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBasePromptCacheOptionsTtl? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<global::Moonshot.ChatRequestBaseToolChoiceEnum?, global::Moonshot.ChatRequestBaseToolChoiceEnum2>? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBaseToolChoiceEnum? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBaseToolChoiceEnum2? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBaseToolChoiceEnumType? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatRequestBaseToolChoiceEnumFunction? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ChatRequestBase? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ChatRequestBaseVariant2? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.KimiK3Message>? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashChatRequest? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashChatRequestVariant2? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashChatRequestVariant2Model? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashChatRequestVariant2ReasoningEffort? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProChatRequest? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProChatRequestVariant2? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProChatRequestVariant2Model? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProChatRequestVariant2ReasoningEffort? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ChatRequest? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ChatRequestVariant2? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ChatRequestVariant2Model? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ChatRequestVariant2ReasoningEffort? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK26ChatRequest? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK26ChatRequestVariant2? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK26ChatRequestVariant2Model? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK26ChatRequestVariant2Thinking? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK26ChatRequestVariant2ThinkingType? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK26ChatRequestVariant2ThinkingKeep? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK27CodeChatRequest? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK27CodeChatRequestVariant2? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK27CodeChatRequestVariant2Model? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK27CodeChatRequestVariant2Thinking? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK27CodeChatRequestVariant2ThinkingType? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK27CodeChatRequestVariant2ThinkingKeep? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponse? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTimeOffset? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ChatCompletionResponseChoice>? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponseChoice? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponseChoiceMessage? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponseChoiceMessageRole? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ChatCompletionResponseChoiceMessageToolCall>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponseChoiceMessageToolCall? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponseChoiceMessageToolCallType? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponseChoiceMessageToolCallFunction? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponseChoiceFinishReason? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponseUsage? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionResponseUsagePromptTokensDetails? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionChunk? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ChoiceDelta>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChoiceDelta? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionChunkUsage? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChatCompletionChunkUsagePromptTokensDetails? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChoiceDeltaDelta? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ChoiceDeltaDeltaToolCall>? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChoiceDeltaDeltaToolCall? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChoiceDeltaDeltaToolCallType? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChoiceDeltaDeltaToolCallFunction? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChoiceDeltaFinishReason? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ChoiceDeltaUsage? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesRequestBase? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.IList<global::Moonshot.ResponsesInputItem>>? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesInputItem>? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesInputItem? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesRequestBaseText? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesRequestBaseTextFormat? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesRequestBaseTextFormatType? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesTool>? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesTool? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesToolChoice? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesRequestBaseIncludeItem>? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesRequestBaseIncludeItem? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesRequestBasePromptCacheOptions? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesRequestBasePromptCacheOptionsMode? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesRequestBasePromptCacheOptionsTtl? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashResponsesRequest? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2Model? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2Reasoning? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2ReasoningEffort? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProResponsesRequest? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProResponsesRequestVariant2? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProResponsesRequestVariant2Model? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProResponsesRequestVariant2Reasoning? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProResponsesRequestVariant2ReasoningEffort? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ResponsesRequest? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ResponsesRequestVariant2? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ResponsesRequestVariant2Model? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ResponsesRequestVariant2Reasoning? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ResponsesRequestVariant2ReasoningEffort? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesMessageItem? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesReasoningItem? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesFunctionCallItem? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesFunctionCallOutputItem? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolCallItem? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolCallOutputItem? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchCallItem? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesAdditionalToolsItem? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesMessageItemType? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesMessageItemRole? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.IList<global::Moonshot.ResponsesInputContentPart>>? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesInputContentPart>? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesInputContentPart? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesMessageItemStatus? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesReasoningItemType? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesReasoningItemSummaryItem>? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesReasoningItemSummaryItem? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesReasoningItemSummaryItemType? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesReasoningItemContentItem>? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesReasoningItemContentItem? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesReasoningItemContentItemType? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesReasoningItemStatus? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesFunctionCallItemType? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesFunctionCallItemStatus? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesFunctionCallOutputItemType? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesFunctionCallOutputItemStatus? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolCallItemType? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolCallItemStatus? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolCallOutputItemType? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolCallOutputItemStatus? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchCallItemType? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchCallItemStatus? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchCallItemAction? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchCallItemActionType? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesAdditionalToolsItemType? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesAdditionalToolsItemRole? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesInputContentPartInputText? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesInputContentPartInputTextType? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesInputContentPartInputImage? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesInputContentPartInputImageType? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesInputContentPartInputImageDetail? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesInputContentPartOutputText? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesInputContentPartOutputTextType? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesFunctionTool? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomTool? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesNamespaceTool? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchTool? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesToolDiscriminator? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesToolDiscriminatorType? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesFunctionToolType? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolType? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolName? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolFormat? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolFormatType? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesCustomToolFormatSyntax? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesNamespaceToolType? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.OneOf<global::Moonshot.ResponsesFunctionTool, global::Moonshot.ResponsesCustomTool>>? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<global::Moonshot.ResponsesFunctionTool, global::Moonshot.ResponsesCustomTool>? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchToolType? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchToolFilters? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesWebSearchToolSearchContentType>? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchToolSearchContentType? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesWebSearchToolImageSettings? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesResponse? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesResponseObject? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesResponseStatus? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesOutputItem>? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputItem? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesUsage? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesResponseIncompleteDetails? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesResponseIncompleteDetailsReason? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesResponseError? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesResponsePromptCacheOptions? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesResponsePromptCacheOptionsMode? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesResponsePromptCacheOptionsTtl? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputReasoningItem? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputMessageItem? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputFunctionCallItem? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputCustomToolCallItem? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputWebSearchCallItem? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputItemDiscriminator? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputItemDiscriminatorType? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputReasoningItemType? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesOutputReasoningItemSummaryItem>? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputReasoningItemSummaryItem? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputReasoningItemSummaryItemType? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputReasoningItemStatus? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputMessageItemType? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputMessageItemRole? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesOutputMessageItemContentItem>? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputMessageItemContentItem? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputMessageItemContentItemType? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputMessageItemStatus? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputFunctionCallItemType? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputFunctionCallItemStatus? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputCustomToolCallItemType? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputCustomToolCallItemStatus? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputWebSearchCallItemType? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputWebSearchCallItemStatus? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputWebSearchCallItemAction? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputWebSearchCallItemActionType? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesOutputWebSearchCallItemActionSource>? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputWebSearchCallItemActionSource? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputWebSearchCallItemActionSourceType? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ResponsesOutputWebSearchCallItemResult>? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputWebSearchCallItemResult? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesOutputWebSearchCallItemResultType? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesUsageInputTokensDetails? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesUsageOutputTokensDetails? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesStreamEvent? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesStreamEventType? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.BalanceResponse? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.BalanceResponseData? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public float? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.EstimateTokenRequest? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.EstimateTokenRequestModel? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.EstimateTokenResponse? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.EstimateTokenResponseData? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.SignatureVerifyRequest? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.SignatureVerifyResponse? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.FileObject? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.FileObjectPurpose? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.FileListResponse? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.FileObject>? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.FileDeleteResponse? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.BatchCreateRequest? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.BatchCreateRequestEndpoint? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.BatchRequestCounts? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.BatchObject? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.BatchObjectStatus? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.BatchListResponse? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.BatchObject>? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsSearchRequest? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsSearchResponse? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ToolsSearchResult>? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsSearchResult? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsSearchProRequest? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsSearchTimeWindow? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsSearchProResponse? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ToolsSearchProResult>? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsSearchProResult? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.ToolsSearchProChunk>? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsSearchProChunk? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsFetchRequest? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ToolsFetchResponse? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ErrorResponse? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ErrorResponseError? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesTextBlockParam? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesTextBlockParamType? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParam? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamRole? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemText? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemTextType? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemImage? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemImageType? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemImageSource? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemImageSourceType? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemImageSourceMediaType? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemThinking? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemThinkingType? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolUse? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolUseType? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolResult? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolResultType? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolResultContentVariant2ItemText? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolResultContentVariant2ItemTextType? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolResultContentVariant2ItemImage? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolResultContentVariant2ItemImageType? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolResultContentVariant2ItemImageSource? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolResultContentVariant2ItemImageSourceType? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesMessageParamContentVariant2ItemToolResultContentVariant2ItemImageSourceMediaType? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesTool? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesToolType? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesToolChoice? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesToolChoiceType? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesOutputFormat? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesOutputFormatType? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesRequestBase? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.MessagesMessageParam>? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.IList<global::Moonshot.MessagesTextBlockParam>>? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.MessagesTextBlockParam>? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.MessagesTool>? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesRequestBaseMetadata? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesRequestBaseCacheControl? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesRequestBaseCacheControlType? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesRequestBaseCacheControlTtl? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashMessagesRequest? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashMessagesRequestVariant2? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashMessagesRequestVariant2Model? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashMessagesRequestVariant2OutputConfig? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashMessagesRequestVariant2OutputConfigEffort? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProMessagesRequest? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProMessagesRequestVariant2? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProMessagesRequestVariant2Model? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProMessagesRequestVariant2OutputConfig? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProMessagesRequestVariant2OutputConfigEffort? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3MessagesRequest? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3MessagesRequestVariant2? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3MessagesRequestVariant2Model? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3MessagesRequestVariant2OutputConfig? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3MessagesRequestVariant2OutputConfigEffort? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponse? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseType? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseRole? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.OneOf<global::Moonshot.MessagesResponseContentItemThinking, global::Moonshot.MessagesResponseContentItemText, global::Moonshot.MessagesResponseContentItemToolUse>>? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<global::Moonshot.MessagesResponseContentItemThinking, global::Moonshot.MessagesResponseContentItemText, global::Moonshot.MessagesResponseContentItemToolUse>? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseContentItemThinking? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseContentItemThinkingType? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseContentItemText? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseContentItemTextType? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseContentItemToolUse? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseContentItemToolUseType? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseStopReason? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseUsage? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseUsageCacheCreation? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesResponseUsageOutputTokensDetails? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEvent? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageStart? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageStartType? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStart? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStartType? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStartContentBlockThinking? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStartContentBlockThinkingType? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStartContentBlockText? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStartContentBlockTextType? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStartContentBlockToolUse? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStartContentBlockToolUseType? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockDelta? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockDeltaType? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockDeltaDelta? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockDeltaDeltaType? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStop? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventContentBlockStopType? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageDelta? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageDeltaType? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageDeltaDelta? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageDeltaDeltaStopReason? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageDeltaUsage? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageDeltaUsageCacheCreation? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageDeltaUsageOutputTokensDetails? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageStop? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesStreamEventMessageStopType? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesErrorResponse? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesErrorResponseType? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesErrorResponseError? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateFilesRequest? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateFilesRequestPurpose? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateChatCompletionsRequest? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateChatCompletionsRequestDiscriminator? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateChatCompletionsRequestDiscriminatorModel? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateResponsesRequest? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateResponsesRequestDiscriminator? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateResponsesRequestDiscriminatorModel? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateAnthropicV1MessagesRequest? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminator? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminatorModel? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.GetModelsResponse? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Moonshot.GetModelsResponseDataItem>? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.GetModelsResponseDataItem? Type404 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.OneOf<global::Moonshot.MessageContentVariant2ItemText, global::Moonshot.MessageContentVariant2ItemImageUrl, global::Moonshot.MessageContentVariant2ItemVideoUrl>>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ToolDefinition>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.List<object>>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.List<string>>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.Message>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.KimiK3Message>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ChatCompletionResponseChoice>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ChatCompletionResponseChoiceMessageToolCall>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ChoiceDelta>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ChoiceDeltaDeltaToolCall>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.List<global::Moonshot.ResponsesInputItem>>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesInputItem>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesTool>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesRequestBaseIncludeItem>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.List<global::Moonshot.ResponsesInputContentPart>>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesInputContentPart>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesReasoningItemSummaryItem>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesReasoningItemContentItem>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.OneOf<global::Moonshot.ResponsesFunctionTool, global::Moonshot.ResponsesCustomTool>>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesWebSearchToolSearchContentType>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesOutputItem>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesOutputReasoningItemSummaryItem>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesOutputMessageItemContentItem>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesOutputWebSearchCallItemActionSource>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ResponsesOutputWebSearchCallItemResult>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.FileObject>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.BatchObject>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ToolsSearchResult>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ToolsSearchProResult>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.ToolsSearchProChunk>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.MessagesMessageParam>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.OneOf<string, global::System.Collections.Generic.List<global::Moonshot.MessagesTextBlockParam>>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.MessagesTextBlockParam>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.MessagesTool>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.OneOf<global::Moonshot.MessagesResponseContentItemThinking, global::Moonshot.MessagesResponseContentItemText, global::Moonshot.MessagesResponseContentItemToolUse>>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Moonshot.GetModelsResponseDataItem>? ListType37 { get; set; }
    }
}