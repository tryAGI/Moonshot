#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Moonshot.JsonConverters
{
    /// <inheritdoc />
    public class CreateChatCompletionsRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Moonshot.CreateChatCompletionsRequest>
    {
        /// <inheritdoc />
        public override global::Moonshot.CreateChatCompletionsRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.CreateChatCompletionsRequestDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.CreateChatCompletionsRequestDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.CreateChatCompletionsRequestDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Moonshot.KimiK32FlashChatRequest? kimiK32Flash = default;
            if (discriminator?.Model == global::Moonshot.CreateChatCompletionsRequestDiscriminatorModel.KimiK32Flash)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK32FlashChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK32FlashChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK32FlashChatRequest)}");
                kimiK32Flash = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Moonshot.KimiK31ProChatRequest? kimiK31Pro = default;
            if (discriminator?.Model == global::Moonshot.CreateChatCompletionsRequestDiscriminatorModel.KimiK31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK31ProChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK31ProChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK31ProChatRequest)}");
                kimiK31Pro = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Moonshot.KimiK3ChatRequest? kimiK3 = default;
            if (discriminator?.Model == global::Moonshot.CreateChatCompletionsRequestDiscriminatorModel.KimiK3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK3ChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK3ChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK3ChatRequest)}");
                kimiK3 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Moonshot.KimiK27CodeChatRequest? kimiK27Code = default;
            if (discriminator?.Model == global::Moonshot.CreateChatCompletionsRequestDiscriminatorModel.KimiK27Code)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK27CodeChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK27CodeChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK27CodeChatRequest)}");
                kimiK27Code = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Moonshot.KimiK26ChatRequest? kimiK26 = default;
            if (discriminator?.Model == global::Moonshot.CreateChatCompletionsRequestDiscriminatorModel.KimiK26)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK26ChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK26ChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK26ChatRequest)}");
                kimiK26 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Moonshot.CreateChatCompletionsRequest(
                discriminator?.Model,
                kimiK32Flash,

                kimiK31Pro,

                kimiK3,

                kimiK27Code,

                kimiK26
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Moonshot.CreateChatCompletionsRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsKimiK32Flash)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK32FlashChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK32FlashChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK32FlashChatRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK32Flash(), typeInfo);
            }
            else if (value.IsKimiK31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK31ProChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK31ProChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK31ProChatRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK31Pro(), typeInfo);
            }
            else if (value.IsKimiK3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK3ChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK3ChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK3ChatRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK3(), typeInfo);
            }
            else if (value.IsKimiK27Code)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK27CodeChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK27CodeChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK27CodeChatRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK27Code(), typeInfo);
            }
            else if (value.IsKimiK26)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK26ChatRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK26ChatRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK26ChatRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK26(), typeInfo);
            }
        }
    }
}