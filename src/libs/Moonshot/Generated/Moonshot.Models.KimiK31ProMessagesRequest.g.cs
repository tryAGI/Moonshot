#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct KimiK31ProMessagesRequest : global::System.IEquatable<KimiK31ProMessagesRequest>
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
        public global::Moonshot.KimiK31ProMessagesRequestVariant2? KimiK31ProMessagesRequestVariant2 { get; init; }
#else
        public global::Moonshot.KimiK31ProMessagesRequestVariant2? KimiK31ProMessagesRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK31ProMessagesRequestVariant2))]
#endif
        public bool IsKimiK31ProMessagesRequestVariant2 => KimiK31ProMessagesRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK31ProMessagesRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK31ProMessagesRequestVariant2? value)
        {
            value = KimiK31ProMessagesRequestVariant2;
            return IsKimiK31ProMessagesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProMessagesRequestVariant2 PickKimiK31ProMessagesRequestVariant2() => KimiK31ProMessagesRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK31ProMessagesRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK31ProMessagesRequest(global::Moonshot.MessagesRequestBase value) => new KimiK31ProMessagesRequest((global::Moonshot.MessagesRequestBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.MessagesRequestBase?(KimiK31ProMessagesRequest @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public KimiK31ProMessagesRequest(global::Moonshot.MessagesRequestBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK31ProMessagesRequest FromBase(global::Moonshot.MessagesRequestBase? value) => new KimiK31ProMessagesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK31ProMessagesRequest(global::Moonshot.KimiK31ProMessagesRequestVariant2 value) => new KimiK31ProMessagesRequest((global::Moonshot.KimiK31ProMessagesRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK31ProMessagesRequestVariant2?(KimiK31ProMessagesRequest @this) => @this.KimiK31ProMessagesRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public KimiK31ProMessagesRequest(global::Moonshot.KimiK31ProMessagesRequestVariant2? value)
        {
            KimiK31ProMessagesRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK31ProMessagesRequest FromKimiK31ProMessagesRequestVariant2(global::Moonshot.KimiK31ProMessagesRequestVariant2? value) => new KimiK31ProMessagesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public KimiK31ProMessagesRequest(
            global::Moonshot.MessagesRequestBase? @base,
            global::Moonshot.KimiK31ProMessagesRequestVariant2? kimiK31ProMessagesRequestVariant2
            )
        {
            Base = @base;
            KimiK31ProMessagesRequestVariant2 = kimiK31ProMessagesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            KimiK31ProMessagesRequestVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            KimiK31ProMessagesRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsKimiK31ProMessagesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Moonshot.MessagesRequestBase, TResult>? @base = null,
            global::System.Func<global::Moonshot.KimiK31ProMessagesRequestVariant2, TResult>? kimiK31ProMessagesRequestVariant2 = null,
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
            else if (KimiK31ProMessagesRequestVariant2 is { } __value1 && kimiK31ProMessagesRequestVariant2 != null)
            {
                return kimiK31ProMessagesRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Moonshot.MessagesRequestBase>? @base = null,

            global::System.Action<global::Moonshot.KimiK31ProMessagesRequestVariant2>? kimiK31ProMessagesRequestVariant2 = null,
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
            else if (KimiK31ProMessagesRequestVariant2 is { } __value1)
            {
                kimiK31ProMessagesRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Moonshot.MessagesRequestBase>? @base = null,
            global::System.Action<global::Moonshot.KimiK31ProMessagesRequestVariant2>? kimiK31ProMessagesRequestVariant2 = null,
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
            else if (KimiK31ProMessagesRequestVariant2 is { } __value1)
            {
                kimiK31ProMessagesRequestVariant2?.Invoke(__value1);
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
                KimiK31ProMessagesRequestVariant2,
                typeof(global::Moonshot.KimiK31ProMessagesRequestVariant2),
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
        public bool Equals(KimiK31ProMessagesRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.MessagesRequestBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK31ProMessagesRequestVariant2?>.Default.Equals(KimiK31ProMessagesRequestVariant2, other.KimiK31ProMessagesRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(KimiK31ProMessagesRequest obj1, KimiK31ProMessagesRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<KimiK31ProMessagesRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(KimiK31ProMessagesRequest obj1, KimiK31ProMessagesRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is KimiK31ProMessagesRequest o && Equals(o);
        }
    }
}
