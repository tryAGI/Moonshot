#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct KimiK3ResponsesRequest : global::System.IEquatable<KimiK3ResponsesRequest>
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
        public global::Moonshot.KimiK3ResponsesRequestVariant2? KimiK3ResponsesRequestVariant2 { get; init; }
#else
        public global::Moonshot.KimiK3ResponsesRequestVariant2? KimiK3ResponsesRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK3ResponsesRequestVariant2))]
#endif
        public bool IsKimiK3ResponsesRequestVariant2 => KimiK3ResponsesRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK3ResponsesRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK3ResponsesRequestVariant2? value)
        {
            value = KimiK3ResponsesRequestVariant2;
            return IsKimiK3ResponsesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ResponsesRequestVariant2 PickKimiK3ResponsesRequestVariant2() => KimiK3ResponsesRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK3ResponsesRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK3ResponsesRequest(global::Moonshot.ResponsesRequestBase value) => new KimiK3ResponsesRequest((global::Moonshot.ResponsesRequestBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.ResponsesRequestBase?(KimiK3ResponsesRequest @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public KimiK3ResponsesRequest(global::Moonshot.ResponsesRequestBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK3ResponsesRequest FromBase(global::Moonshot.ResponsesRequestBase? value) => new KimiK3ResponsesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK3ResponsesRequest(global::Moonshot.KimiK3ResponsesRequestVariant2 value) => new KimiK3ResponsesRequest((global::Moonshot.KimiK3ResponsesRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK3ResponsesRequestVariant2?(KimiK3ResponsesRequest @this) => @this.KimiK3ResponsesRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public KimiK3ResponsesRequest(global::Moonshot.KimiK3ResponsesRequestVariant2? value)
        {
            KimiK3ResponsesRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK3ResponsesRequest FromKimiK3ResponsesRequestVariant2(global::Moonshot.KimiK3ResponsesRequestVariant2? value) => new KimiK3ResponsesRequest(value);

        /// <summary>
        ///
        /// </summary>
        public KimiK3ResponsesRequest(
            global::Moonshot.ResponsesRequestBase? @base,
            global::Moonshot.KimiK3ResponsesRequestVariant2? kimiK3ResponsesRequestVariant2
            )
        {
            Base = @base;
            KimiK3ResponsesRequestVariant2 = kimiK3ResponsesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            KimiK3ResponsesRequestVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            KimiK3ResponsesRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsKimiK3ResponsesRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Moonshot.ResponsesRequestBase, TResult>? @base = null,
            global::System.Func<global::Moonshot.KimiK3ResponsesRequestVariant2, TResult>? kimiK3ResponsesRequestVariant2 = null,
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
            else if (KimiK3ResponsesRequestVariant2 is { } __value1 && kimiK3ResponsesRequestVariant2 != null)
            {
                return kimiK3ResponsesRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Moonshot.ResponsesRequestBase>? @base = null,

            global::System.Action<global::Moonshot.KimiK3ResponsesRequestVariant2>? kimiK3ResponsesRequestVariant2 = null,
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
            else if (KimiK3ResponsesRequestVariant2 is { } __value1)
            {
                kimiK3ResponsesRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Moonshot.ResponsesRequestBase>? @base = null,
            global::System.Action<global::Moonshot.KimiK3ResponsesRequestVariant2>? kimiK3ResponsesRequestVariant2 = null,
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
            else if (KimiK3ResponsesRequestVariant2 is { } __value1)
            {
                kimiK3ResponsesRequestVariant2?.Invoke(__value1);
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
                KimiK3ResponsesRequestVariant2,
                typeof(global::Moonshot.KimiK3ResponsesRequestVariant2),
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
        public bool Equals(KimiK3ResponsesRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.ResponsesRequestBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK3ResponsesRequestVariant2?>.Default.Equals(KimiK3ResponsesRequestVariant2, other.KimiK3ResponsesRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(KimiK3ResponsesRequest obj1, KimiK3ResponsesRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<KimiK3ResponsesRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(KimiK3ResponsesRequest obj1, KimiK3ResponsesRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is KimiK3ResponsesRequest o && Equals(o);
        }
    }
}
