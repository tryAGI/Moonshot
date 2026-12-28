#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct KimiK31ProResponsesRequest : global::System.IEquatable<KimiK31ProResponsesRequest>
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
        public global::Moonshot.KimiK31ProResponsesRequestVariant2? KimiK31ProResponsesRequestVariant2 { get; init; }
#else
        public global::Moonshot.KimiK31ProResponsesRequestVariant2? KimiK31ProResponsesRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK31ProResponsesRequestVariant2))]
#endif
        public bool IsKimiK31ProResponsesRequestVariant2 => KimiK31ProResponsesRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK31ProResponsesRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK31ProResponsesRequestVariant2? value)
        {
            value = KimiK31ProResponsesRequestVariant2;
            return IsKimiK31ProResponsesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK31ProResponsesRequestVariant2 PickKimiK31ProResponsesRequestVariant2() => KimiK31ProResponsesRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK31ProResponsesRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK31ProResponsesRequest(global::Moonshot.ResponsesRequestBase value) => new KimiK31ProResponsesRequest((global::Moonshot.ResponsesRequestBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.ResponsesRequestBase?(KimiK31ProResponsesRequest @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public KimiK31ProResponsesRequest(global::Moonshot.ResponsesRequestBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK31ProResponsesRequest FromBase(global::Moonshot.ResponsesRequestBase? value) => new KimiK31ProResponsesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK31ProResponsesRequest(global::Moonshot.KimiK31ProResponsesRequestVariant2 value) => new KimiK31ProResponsesRequest((global::Moonshot.KimiK31ProResponsesRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK31ProResponsesRequestVariant2?(KimiK31ProResponsesRequest @this) => @this.KimiK31ProResponsesRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public KimiK31ProResponsesRequest(global::Moonshot.KimiK31ProResponsesRequestVariant2? value)
        {
            KimiK31ProResponsesRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK31ProResponsesRequest FromKimiK31ProResponsesRequestVariant2(global::Moonshot.KimiK31ProResponsesRequestVariant2? value) => new KimiK31ProResponsesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public KimiK31ProResponsesRequest(
            global::Moonshot.ResponsesRequestBase? @base,
            global::Moonshot.KimiK31ProResponsesRequestVariant2? kimiK31ProResponsesRequestVariant2
            )
        {
            Base = @base;
            KimiK31ProResponsesRequestVariant2 = kimiK31ProResponsesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            KimiK31ProResponsesRequestVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            KimiK31ProResponsesRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsKimiK31ProResponsesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Moonshot.ResponsesRequestBase, TResult>? @base = null,
            global::System.Func<global::Moonshot.KimiK31ProResponsesRequestVariant2, TResult>? kimiK31ProResponsesRequestVariant2 = null,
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
            else if (KimiK31ProResponsesRequestVariant2 is { } __value1 && kimiK31ProResponsesRequestVariant2 != null)
            {
                return kimiK31ProResponsesRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Moonshot.ResponsesRequestBase>? @base = null,

            global::System.Action<global::Moonshot.KimiK31ProResponsesRequestVariant2>? kimiK31ProResponsesRequestVariant2 = null,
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
            else if (KimiK31ProResponsesRequestVariant2 is { } __value1)
            {
                kimiK31ProResponsesRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Moonshot.ResponsesRequestBase>? @base = null,
            global::System.Action<global::Moonshot.KimiK31ProResponsesRequestVariant2>? kimiK31ProResponsesRequestVariant2 = null,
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
            else if (KimiK31ProResponsesRequestVariant2 is { } __value1)
            {
                kimiK31ProResponsesRequestVariant2?.Invoke(__value1);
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
                KimiK31ProResponsesRequestVariant2,
                typeof(global::Moonshot.KimiK31ProResponsesRequestVariant2),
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
        public bool Equals(KimiK31ProResponsesRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.ResponsesRequestBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK31ProResponsesRequestVariant2?>.Default.Equals(KimiK31ProResponsesRequestVariant2, other.KimiK31ProResponsesRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(KimiK31ProResponsesRequest obj1, KimiK31ProResponsesRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<KimiK31ProResponsesRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(KimiK31ProResponsesRequest obj1, KimiK31ProResponsesRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is KimiK31ProResponsesRequest o && Equals(o);
        }
    }
}
