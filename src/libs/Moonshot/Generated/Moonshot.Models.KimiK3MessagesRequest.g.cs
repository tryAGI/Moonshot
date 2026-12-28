#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct KimiK3MessagesRequest : global::System.IEquatable<KimiK3MessagesRequest>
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
        public global::Moonshot.KimiK3MessagesRequestVariant2? KimiK3MessagesRequestVariant2 { get; init; }
#else
        public global::Moonshot.KimiK3MessagesRequestVariant2? KimiK3MessagesRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK3MessagesRequestVariant2))]
#endif
        public bool IsKimiK3MessagesRequestVariant2 => KimiK3MessagesRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK3MessagesRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK3MessagesRequestVariant2? value)
        {
            value = KimiK3MessagesRequestVariant2;
            return IsKimiK3MessagesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3MessagesRequestVariant2 PickKimiK3MessagesRequestVariant2() => KimiK3MessagesRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK3MessagesRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK3MessagesRequest(global::Moonshot.MessagesRequestBase value) => new KimiK3MessagesRequest((global::Moonshot.MessagesRequestBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.MessagesRequestBase?(KimiK3MessagesRequest @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public KimiK3MessagesRequest(global::Moonshot.MessagesRequestBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK3MessagesRequest FromBase(global::Moonshot.MessagesRequestBase? value) => new KimiK3MessagesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK3MessagesRequest(global::Moonshot.KimiK3MessagesRequestVariant2 value) => new KimiK3MessagesRequest((global::Moonshot.KimiK3MessagesRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK3MessagesRequestVariant2?(KimiK3MessagesRequest @this) => @this.KimiK3MessagesRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public KimiK3MessagesRequest(global::Moonshot.KimiK3MessagesRequestVariant2? value)
        {
            KimiK3MessagesRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK3MessagesRequest FromKimiK3MessagesRequestVariant2(global::Moonshot.KimiK3MessagesRequestVariant2? value) => new KimiK3MessagesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public KimiK3MessagesRequest(
            global::Moonshot.MessagesRequestBase? @base,
            global::Moonshot.KimiK3MessagesRequestVariant2? kimiK3MessagesRequestVariant2
            )
        {
            Base = @base;
            KimiK3MessagesRequestVariant2 = kimiK3MessagesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            KimiK3MessagesRequestVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            KimiK3MessagesRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsKimiK3MessagesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Moonshot.MessagesRequestBase, TResult>? @base = null,
            global::System.Func<global::Moonshot.KimiK3MessagesRequestVariant2, TResult>? kimiK3MessagesRequestVariant2 = null,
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
            else if (KimiK3MessagesRequestVariant2 is { } __value1 && kimiK3MessagesRequestVariant2 != null)
            {
                return kimiK3MessagesRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Moonshot.MessagesRequestBase>? @base = null,

            global::System.Action<global::Moonshot.KimiK3MessagesRequestVariant2>? kimiK3MessagesRequestVariant2 = null,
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
            else if (KimiK3MessagesRequestVariant2 is { } __value1)
            {
                kimiK3MessagesRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Moonshot.MessagesRequestBase>? @base = null,
            global::System.Action<global::Moonshot.KimiK3MessagesRequestVariant2>? kimiK3MessagesRequestVariant2 = null,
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
            else if (KimiK3MessagesRequestVariant2 is { } __value1)
            {
                kimiK3MessagesRequestVariant2?.Invoke(__value1);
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
                KimiK3MessagesRequestVariant2,
                typeof(global::Moonshot.KimiK3MessagesRequestVariant2),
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
        public bool Equals(KimiK3MessagesRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.MessagesRequestBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK3MessagesRequestVariant2?>.Default.Equals(KimiK3MessagesRequestVariant2, other.KimiK3MessagesRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(KimiK3MessagesRequest obj1, KimiK3MessagesRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<KimiK3MessagesRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(KimiK3MessagesRequest obj1, KimiK3MessagesRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is KimiK3MessagesRequest o && Equals(o);
        }
    }
}
