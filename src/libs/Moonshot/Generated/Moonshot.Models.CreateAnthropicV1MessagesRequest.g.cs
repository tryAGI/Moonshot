#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreateAnthropicV1MessagesRequest : global::System.IEquatable<CreateAnthropicV1MessagesRequest>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminatorModel? Model { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Moonshot.KimiK32FlashMessagesRequest? KimiK32Flash { get; init; }
#else
        public global::Moonshot.KimiK32FlashMessagesRequest? KimiK32Flash { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK32Flash))]
#endif
        public bool IsKimiK32Flash => KimiK32Flash != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK32Flash(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK32FlashMessagesRequest? value)
        {
            value = KimiK32Flash;
            return IsKimiK32Flash;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashMessagesRequest PickKimiK32Flash() => KimiK32Flash is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK32Flash' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Moonshot.KimiK31ProMessagesRequest? KimiK31Pro { get; init; }
#else
        public global::Moonshot.KimiK31ProMessagesRequest? KimiK31Pro { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK31Pro))]
#endif
        public bool IsKimiK31Pro => KimiK31Pro != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK31Pro(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK31ProMessagesRequest? value)
        {
            value = KimiK31Pro;
            return IsKimiK31Pro;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProMessagesRequest PickKimiK31Pro() => KimiK31Pro is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK31Pro' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Moonshot.KimiK3MessagesRequest? KimiK3 { get; init; }
#else
        public global::Moonshot.KimiK3MessagesRequest? KimiK3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK3))]
#endif
        public bool IsKimiK3 => KimiK3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK3MessagesRequest? value)
        {
            value = KimiK3;
            return IsKimiK3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3MessagesRequest PickKimiK3() => KimiK3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK3' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateAnthropicV1MessagesRequest(global::Moonshot.KimiK32FlashMessagesRequest value) => new CreateAnthropicV1MessagesRequest((global::Moonshot.KimiK32FlashMessagesRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK32FlashMessagesRequest?(CreateAnthropicV1MessagesRequest @this) => @this.KimiK32Flash;

        /// <summary>
        ///
        /// </summary>
        public CreateAnthropicV1MessagesRequest(global::Moonshot.KimiK32FlashMessagesRequest? value)
        {
            KimiK32Flash = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateAnthropicV1MessagesRequest FromKimiK32Flash(global::Moonshot.KimiK32FlashMessagesRequest? value) => new CreateAnthropicV1MessagesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateAnthropicV1MessagesRequest(global::Moonshot.KimiK31ProMessagesRequest value) => new CreateAnthropicV1MessagesRequest((global::Moonshot.KimiK31ProMessagesRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK31ProMessagesRequest?(CreateAnthropicV1MessagesRequest @this) => @this.KimiK31Pro;

        /// <summary>
        ///
        /// </summary>
        public CreateAnthropicV1MessagesRequest(global::Moonshot.KimiK31ProMessagesRequest? value)
        {
            KimiK31Pro = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateAnthropicV1MessagesRequest FromKimiK31Pro(global::Moonshot.KimiK31ProMessagesRequest? value) => new CreateAnthropicV1MessagesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateAnthropicV1MessagesRequest(global::Moonshot.KimiK3MessagesRequest value) => new CreateAnthropicV1MessagesRequest((global::Moonshot.KimiK3MessagesRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK3MessagesRequest?(CreateAnthropicV1MessagesRequest @this) => @this.KimiK3;

        /// <summary>
        ///
        /// </summary>
        public CreateAnthropicV1MessagesRequest(global::Moonshot.KimiK3MessagesRequest? value)
        {
            KimiK3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateAnthropicV1MessagesRequest FromKimiK3(global::Moonshot.KimiK3MessagesRequest? value) => new CreateAnthropicV1MessagesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public CreateAnthropicV1MessagesRequest(
            global::Moonshot.CreateAnthropicV1MessagesRequestDiscriminatorModel? model,
            global::Moonshot.KimiK32FlashMessagesRequest? kimiK32Flash,
            global::Moonshot.KimiK31ProMessagesRequest? kimiK31Pro,
            global::Moonshot.KimiK3MessagesRequest? kimiK3
            )
        {
            Model = model;

            KimiK32Flash = kimiK32Flash;
            KimiK31Pro = kimiK31Pro;
            KimiK3 = kimiK3;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            KimiK3 as object ??
            KimiK31Pro as object ??
            KimiK32Flash as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            KimiK32Flash?.ToString() ??
            KimiK31Pro?.ToString() ??
            KimiK3?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsKimiK32Flash && !IsKimiK31Pro && !IsKimiK3 || !IsKimiK32Flash && IsKimiK31Pro && !IsKimiK3 || !IsKimiK32Flash && !IsKimiK31Pro && IsKimiK3;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Moonshot.KimiK32FlashMessagesRequest?, TResult>? kimiK32Flash = null,
            global::System.Func<global::Moonshot.KimiK31ProMessagesRequest?, TResult>? kimiK31Pro = null,
            global::System.Func<global::Moonshot.KimiK3MessagesRequest?, TResult>? kimiK3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (KimiK32Flash is { } __value0 && kimiK32Flash != null)
            {
                return kimiK32Flash(__value0);
            }
            else if (KimiK31Pro is { } __value1 && kimiK31Pro != null)
            {
                return kimiK31Pro(__value1);
            }
            else if (KimiK3 is { } __value2 && kimiK3 != null)
            {
                return kimiK3(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Moonshot.KimiK32FlashMessagesRequest?>? kimiK32Flash = null,

            global::System.Action<global::Moonshot.KimiK31ProMessagesRequest?>? kimiK31Pro = null,

            global::System.Action<global::Moonshot.KimiK3MessagesRequest?>? kimiK3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (KimiK32Flash is { } __value0)
            {
                kimiK32Flash?.Invoke(__value0);
            }
            else if (KimiK31Pro is { } __value1)
            {
                kimiK31Pro?.Invoke(__value1);
            }
            else if (KimiK3 is { } __value2)
            {
                kimiK3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Moonshot.KimiK32FlashMessagesRequest?>? kimiK32Flash = null,
            global::System.Action<global::Moonshot.KimiK31ProMessagesRequest?>? kimiK31Pro = null,
            global::System.Action<global::Moonshot.KimiK3MessagesRequest?>? kimiK3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (KimiK32Flash is { } __value0)
            {
                kimiK32Flash?.Invoke(__value0);
            }
            else if (KimiK31Pro is { } __value1)
            {
                kimiK31Pro?.Invoke(__value1);
            }
            else if (KimiK3 is { } __value2)
            {
                kimiK3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                KimiK32Flash,
                typeof(global::Moonshot.KimiK32FlashMessagesRequest),
                KimiK31Pro,
                typeof(global::Moonshot.KimiK31ProMessagesRequest),
                KimiK3,
                typeof(global::Moonshot.KimiK3MessagesRequest),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(CreateAnthropicV1MessagesRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK32FlashMessagesRequest?>.Default.Equals(KimiK32Flash, other.KimiK32Flash) &&
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK31ProMessagesRequest?>.Default.Equals(KimiK31Pro, other.KimiK31Pro) &&
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK3MessagesRequest?>.Default.Equals(KimiK3, other.KimiK3)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateAnthropicV1MessagesRequest obj1, CreateAnthropicV1MessagesRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateAnthropicV1MessagesRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateAnthropicV1MessagesRequest obj1, CreateAnthropicV1MessagesRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateAnthropicV1MessagesRequest o && Equals(o);
        }
    }
}
