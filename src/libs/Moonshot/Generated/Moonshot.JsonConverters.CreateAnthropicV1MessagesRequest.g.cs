#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Moonshot.JsonConverters
{
    /// <inheritdoc />
    public class CreateAnthropicV1MessagesRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Moonshot.CreateAnthropicV1MessagesRequest>
    {
        /// <inheritdoc />
        public override global::Moonshot.CreateAnthropicV1MessagesRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Moonshot.KimiK32FlashMessagesRequest? kimiK32Flash = default;
            if (discriminator?.Model == global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK32Flash)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK32FlashMessagesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK32FlashMessagesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK32FlashMessagesRequest)}");
                kimiK32Flash = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Moonshot.KimiK31ProMessagesRequest? kimiK31Pro = default;
            if (discriminator?.Model == global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK31ProMessagesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK31ProMessagesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK31ProMessagesRequest)}");
                kimiK31Pro = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Moonshot.KimiK3MessagesRequest? kimiK3 = default;
            if (discriminator?.Model == global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminatorModel.KimiK3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK3MessagesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK3MessagesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK3MessagesRequest)}");
                kimiK3 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Moonshot.CreateAnthropicV1MessagesRequest(
                discriminator?.Model,
                kimiK32Flash,

                kimiK31Pro,

                kimiK3
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Moonshot.CreateAnthropicV1MessagesRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsKimiK32Flash)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK32FlashMessagesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK32FlashMessagesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK32FlashMessagesRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK32Flash(), typeInfo);
            }
            else if (value.IsKimiK31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK31ProMessagesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK31ProMessagesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK31ProMessagesRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK31Pro(), typeInfo);
            }
            else if (value.IsKimiK3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK3MessagesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK3MessagesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK3MessagesRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK3(), typeInfo);
            }
        }
    }
}