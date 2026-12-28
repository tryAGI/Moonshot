#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Moonshot
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct KimiK32FlashChatRequest : global::System.IEquatable<KimiK32FlashChatRequest>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Moonshot.KimiK3ChatRequestBase? K3Base { get; init; }
#else
        public global::Moonshot.KimiK3ChatRequestBase? K3Base { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(K3Base))]
#endif
        public bool IsK3Base => K3Base != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickK3Base(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK3ChatRequestBase? value)
        {
            value = K3Base;
            return IsK3Base;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK3ChatRequestBase PickK3Base() => K3Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'K3Base' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Moonshot.KimiK32FlashChatRequestVariant2? KimiK32FlashChatRequestVariant2 { get; init; }
#else
        public global::Moonshot.KimiK32FlashChatRequestVariant2? KimiK32FlashChatRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(KimiK32FlashChatRequestVariant2))]
#endif
        public bool IsKimiK32FlashChatRequestVariant2 => KimiK32FlashChatRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKimiK32FlashChatRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Moonshot.KimiK32FlashChatRequestVariant2? value)
        {
            value = KimiK32FlashChatRequestVariant2;
            return IsKimiK32FlashChatRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Moonshot.KimiK32FlashChatRequestVariant2 PickKimiK32FlashChatRequestVariant2() => KimiK32FlashChatRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'KimiK32FlashChatRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK32FlashChatRequest(global::Moonshot.KimiK3ChatRequestBase value) => new KimiK32FlashChatRequest((global::Moonshot.KimiK3ChatRequestBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK3ChatRequestBase?(KimiK32FlashChatRequest @this) => @this.K3Base;

        /// <summary>
        ///
        /// </summary>
        public KimiK32FlashChatRequest(global::Moonshot.KimiK3ChatRequestBase? value)
        {
            K3Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK32FlashChatRequest FromK3Base(global::Moonshot.KimiK3ChatRequestBase? value) => new KimiK32FlashChatRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator KimiK32FlashChatRequest(global::Moonshot.KimiK32FlashChatRequestVariant2 value) => new KimiK32FlashChatRequest((global::Moonshot.KimiK32FlashChatRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Moonshot.KimiK32FlashChatRequestVariant2?(KimiK32FlashChatRequest @this) => @this.KimiK32FlashChatRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public KimiK32FlashChatRequest(global::Moonshot.KimiK32FlashChatRequestVariant2? value)
        {
            KimiK32FlashChatRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static KimiK32FlashChatRequest FromKimiK32FlashChatRequestVariant2(global::Moonshot.KimiK32FlashChatRequestVariant2? value) => new KimiK32FlashChatRequest(value);

        /// <summary>
        ///
        /// </summary>
        public KimiK32FlashChatRequest(
            global::Moonshot.KimiK3ChatRequestBase? k3Base,
            global::Moonshot.KimiK32FlashChatRequestVariant2? kimiK32FlashChatRequestVariant2
            )
        {
            K3Base = k3Base;
            KimiK32FlashChatRequestVariant2 = kimiK32FlashChatRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            KimiK32FlashChatRequestVariant2 as object ??
            K3Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            K3Base?.ToString() ??
            KimiK32FlashChatRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsK3Base && IsKimiK32FlashChatRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Moonshot.KimiK3ChatRequestBase?, TResult>? k3Base = null,
            global::System.Func<global::Moonshot.KimiK32FlashChatRequestVariant2, TResult>? kimiK32FlashChatRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (K3Base is { } __value0 && k3Base != null)
            {
                return k3Base(__value0);
            }
            else if (KimiK32FlashChatRequestVariant2 is { } __value1 && kimiK32FlashChatRequestVariant2 != null)
            {
                return kimiK32FlashChatRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Moonshot.KimiK3ChatRequestBase?>? k3Base = null,

            global::System.Action<global::Moonshot.KimiK32FlashChatRequestVariant2>? kimiK32FlashChatRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (K3Base is { } __value0)
            {
                k3Base?.Invoke(__value0);
            }
            else if (KimiK32FlashChatRequestVariant2 is { } __value1)
            {
                kimiK32FlashChatRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Moonshot.KimiK3ChatRequestBase?>? k3Base = null,
            global::System.Action<global::Moonshot.KimiK32FlashChatRequestVariant2>? kimiK32FlashChatRequestVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (K3Base is { } __value0)
            {
                k3Base?.Invoke(__value0);
            }
            else if (KimiK32FlashChatRequestVariant2 is { } __value1)
            {
                kimiK32FlashChatRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                K3Base,
                typeof(global::Moonshot.KimiK3ChatRequestBase),
                KimiK32FlashChatRequestVariant2,
                typeof(global::Moonshot.KimiK32FlashChatRequestVariant2),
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
        public bool Equals(KimiK32FlashChatRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK3ChatRequestBase?>.Default.Equals(K3Base, other.K3Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Moonshot.KimiK32FlashChatRequestVariant2?>.Default.Equals(KimiK32FlashChatRequestVariant2, other.KimiK32FlashChatRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(KimiK32FlashChatRequest obj1, KimiK32FlashChatRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<KimiK32FlashChatRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(KimiK32FlashChatRequest obj1, KimiK32FlashChatRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is KimiK32FlashChatRequest o && Equals(o);
        }
    }
}
