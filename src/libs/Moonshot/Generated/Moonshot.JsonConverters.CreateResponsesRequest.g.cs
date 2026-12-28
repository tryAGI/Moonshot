#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Moonshot.JsonConverters
{
    /// <inheritdoc />
    public class CreateResponsesRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Moonshot.CreateResponsesRequest>
    {
        /// <inheritdoc />
        public override global::Moonshot.CreateResponsesRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.CreateResponsesRequestDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.CreateResponsesRequestDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.CreateResponsesRequestDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Moonshot.KimiK32FlashResponsesRequest? kimiK32Flash = default;
            if (discriminator?.Model == global::Moonshot.CreateResponsesRequestDiscriminatorModel.KimiK32Flash)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK32FlashResponsesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK32FlashResponsesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK32FlashResponsesRequest)}");
                kimiK32Flash = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Moonshot.KimiK31ProResponsesRequest? kimiK31Pro = default;
            if (discriminator?.Model == global::Moonshot.CreateResponsesRequestDiscriminatorModel.KimiK31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK31ProResponsesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK31ProResponsesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK31ProResponsesRequest)}");
                kimiK31Pro = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Moonshot.KimiK3ResponsesRequest? kimiK3 = default;
            if (discriminator?.Model == global::Moonshot.CreateResponsesRequestDiscriminatorModel.KimiK3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK3ResponsesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK3ResponsesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Moonshot.KimiK3ResponsesRequest)}");
                kimiK3 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Moonshot.CreateResponsesRequest(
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
            global::Moonshot.CreateResponsesRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsKimiK32Flash)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK32FlashResponsesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK32FlashResponsesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK32FlashResponsesRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK32Flash(), typeInfo);
            }
            else if (value.IsKimiK31Pro)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK31ProResponsesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK31ProResponsesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK31ProResponsesRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK31Pro(), typeInfo);
            }
            else if (value.IsKimiK3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Moonshot.KimiK3ResponsesRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Moonshot.KimiK3ResponsesRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Moonshot.KimiK3ResponsesRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKimiK3(), typeInfo);
            }
        }
    }
}