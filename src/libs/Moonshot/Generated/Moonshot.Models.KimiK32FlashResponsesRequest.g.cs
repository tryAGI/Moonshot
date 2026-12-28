#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct KimiK32FlashResponsesRequest : global::System.IEquatable<KimiK32FlashResponsesRequest>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Moonshot.ResponsesRequestBase? Base { get; init; }
#else
        public global::Moonshot.ResponsesRequestBase? Base { get; }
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
            out global::Moonshot.ResponsesRequestBase? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.ResponsesRequestBase PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2? KimiK32FlashResponsesRequestVariant2 { get; init; }
#else
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2? KimiK32FlashResponsesRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK32FlashResponsesRequestVariant2))]
#endif
        public bool IsKimiK32FlashResponsesRequestVariant2 => KimiK32FlashResponsesRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK32FlashResponsesRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK32FlashResponsesRequestVariant2? value)
        {
            value = KimiK32FlashResponsesRequestVariant2;
            return IsKimiK32FlashResponsesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashResponsesRequestVariant2 PickKimiK32FlashResponsesRequestVariant2() => KimiK32FlashResponsesRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK32FlashResponsesRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK32FlashResponsesRequest(global::Moonshot.ResponsesRequestBase value) => new KimiK32FlashResponsesRequest((global::Moonshot.ResponsesRequestBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.ResponsesRequestBase?(KimiK32FlashResponsesRequest @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public KimiK32FlashResponsesRequest(global::Moonshot.ResponsesRequestBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK32FlashResponsesRequest FromBase(global::Moonshot.ResponsesRequestBase? value) => new KimiK32FlashResponsesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK32FlashResponsesRequest(global::Moonshot.KimiK32FlashResponsesRequestVariant2 value) => new KimiK32FlashResponsesRequest((global::Moonshot.KimiK32FlashResponsesRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK32FlashResponsesRequestVariant2?(KimiK32FlashResponsesRequest @this) => @this.KimiK32FlashResponsesRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public KimiK32FlashResponsesRequest(global::Moonshot.KimiK32FlashResponsesRequestVariant2? value)
        {
            KimiK32FlashResponsesRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK32FlashResponsesRequest FromKimiK32FlashResponsesRequestVariant2(global::Moonshot.KimiK32FlashResponsesRequestVariant2? value) => new KimiK32FlashResponsesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public KimiK32FlashResponsesRequest(
            global::Moonshot.ResponsesRequestBase? @base,
            global::Moonshot.KimiK32FlashResponsesRequestVariant2? kimiK32FlashResponsesRequestVariant2
            )
        {
            Base = @base;
            KimiK32FlashResponsesRequestVariant2 = kimiK32FlashResponsesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            KimiK32FlashResponsesRequestVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            KimiK32FlashResponsesRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsKimiK32FlashResponsesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Moonshot.ResponsesRequestBase, TResult>? @base = null,
            global::System.Func<global::Moonshot.KimiK32FlashResponsesRequestVariant2, TResult>? kimiK32FlashResponsesRequestVariant2 = null,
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
            else if (KimiK32FlashResponsesRequestVariant2 is { } __value1 && kimiK32FlashResponsesRequestVariant2 != null)
            {
                return kimiK32FlashResponsesRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Moonshot.ResponsesRequestBase>? @base = null,

            global::System.Action<global::Moonshot.KimiK32FlashResponsesRequestVariant2>? kimiK32FlashResponsesRequestVariant2 = null,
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
            else if (KimiK32FlashResponsesRequestVariant2 is { } __value1)
            {
                kimiK32FlashResponsesRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Moonshot.ResponsesRequestBase>? @base = null,
            global::System.Action<global::Moonshot.KimiK32FlashResponsesRequestVariant2>? kimiK32FlashResponsesRequestVariant2 = null,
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
            else if (KimiK32FlashResponsesRequestVariant2 is { } __value1)
            {
                kimiK32FlashResponsesRequestVariant2?.Invoke(__value1);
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
                typeof(global::Moonshot.ResponsesRequestBase),
                KimiK32FlashResponsesRequestVariant2,
                typeof(global::Moonshot.KimiK32FlashResponsesRequestVariant2),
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
        public bool Equals(KimiK32FlashResponsesRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.ResponsesRequestBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK32FlashResponsesRequestVariant2?>.Default.Equals(KimiK32FlashResponsesRequestVariant2, other.KimiK32FlashResponsesRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(KimiK32FlashResponsesRequest obj1, KimiK32FlashResponsesRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<KimiK32FlashResponsesRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(KimiK32FlashResponsesRequest obj1, KimiK32FlashResponsesRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is KimiK32FlashResponsesRequest o && Equals(o);
        }
    }
}
