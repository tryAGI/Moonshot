#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct KimiK32FlashMessagesRequest : global::System.IEquatable<KimiK32FlashMessagesRequest>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Moonshot.MessagesRequestBase? Base { get; init; }
#else
        public global::Moonshot.MessagesRequestBase? Base { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Base))]
#endif
        public bool IsBase => Base != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBase(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.MessagesRequestBase? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.MessagesRequestBase PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Moonshot.KimiK32FlashMessagesRequestVariant2? KimiK32FlashMessagesRequestVariant2 { get; init; }
#else
        public global::Moonshot.KimiK32FlashMessagesRequestVariant2? KimiK32FlashMessagesRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK32FlashMessagesRequestVariant2))]
#endif
        public bool IsKimiK32FlashMessagesRequestVariant2 => KimiK32FlashMessagesRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK32FlashMessagesRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK32FlashMessagesRequestVariant2? value)
        {
            value = KimiK32FlashMessagesRequestVariant2;
            return IsKimiK32FlashMessagesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashMessagesRequestVariant2 PickKimiK32FlashMessagesRequestVariant2() => KimiK32FlashMessagesRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK32FlashMessagesRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK32FlashMessagesRequest(global::Moonshot.MessagesRequestBase value) => new KimiK32FlashMessagesRequest((global::Moonshot.MessagesRequestBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.MessagesRequestBase?(KimiK32FlashMessagesRequest @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public KimiK32FlashMessagesRequest(global::Moonshot.MessagesRequestBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK32FlashMessagesRequest FromBase(global::Moonshot.MessagesRequestBase? value) => new KimiK32FlashMessagesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK32FlashMessagesRequest(global::Moonshot.KimiK32FlashMessagesRequestVariant2 value) => new KimiK32FlashMessagesRequest((global::Moonshot.KimiK32FlashMessagesRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK32FlashMessagesRequestVariant2?(KimiK32FlashMessagesRequest @this) => @this.KimiK32FlashMessagesRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public KimiK32FlashMessagesRequest(global::Moonshot.KimiK32FlashMessagesRequestVariant2? value)
        {
            KimiK32FlashMessagesRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK32FlashMessagesRequest FromKimiK32FlashMessagesRequestVariant2(global::Moonshot.KimiK32FlashMessagesRequestVariant2? value) => new KimiK32FlashMessagesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public KimiK32FlashMessagesRequest(
            global::Moonshot.MessagesRequestBase? @base,
            global::Moonshot.KimiK32FlashMessagesRequestVariant2? kimiK32FlashMessagesRequestVariant2
            )
        {
            Base = @base;
            KimiK32FlashMessagesRequestVariant2 = kimiK32FlashMessagesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            KimiK32FlashMessagesRequestVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            KimiK32FlashMessagesRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsKimiK32FlashMessagesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Moonshot.MessagesRequestBase, TResult>? @base = null,
            global::System.Func<global::Moonshot.KimiK32FlashMessagesRequestVariant2, TResult>? kimiK32FlashMessagesRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base is { } __value0 && @base != null)
            {
                return @base(__value0);
            }
            else if (KimiK32FlashMessagesRequestVariant2 is { } __value1 && kimiK32FlashMessagesRequestVariant2 != null)
            {
                return kimiK32FlashMessagesRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Moonshot.MessagesRequestBase>? @base = null,

            global::System.Action<global::Moonshot.KimiK32FlashMessagesRequestVariant2>? kimiK32FlashMessagesRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base is { } __value0)
            {
                @base?.Invoke(__value0);
            }
            else if (KimiK32FlashMessagesRequestVariant2 is { } __value1)
            {
                kimiK32FlashMessagesRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Moonshot.MessagesRequestBase>? @base = null,
            global::System.Action<global::Moonshot.KimiK32FlashMessagesRequestVariant2>? kimiK32FlashMessagesRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base is { } __value0)
            {
                @base?.Invoke(__value0);
            }
            else if (KimiK32FlashMessagesRequestVariant2 is { } __value1)
            {
                kimiK32FlashMessagesRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Base,
                typeof(global::Moonshot.MessagesRequestBase),
                KimiK32FlashMessagesRequestVariant2,
                typeof(global::Moonshot.KimiK32FlashMessagesRequestVariant2),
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
        public bool Equals(KimiK32FlashMessagesRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.MessagesRequestBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK32FlashMessagesRequestVariant2?>.Default.Equals(KimiK32FlashMessagesRequestVariant2, other.KimiK32FlashMessagesRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(KimiK32FlashMessagesRequest obj1, KimiK32FlashMessagesRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<KimiK32FlashMessagesRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(KimiK32FlashMessagesRequest obj1, KimiK32FlashMessagesRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is KimiK32FlashMessagesRequest o && Equals(o);
        }
    }
}
