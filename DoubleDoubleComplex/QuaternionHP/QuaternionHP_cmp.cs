using DoubleDouble;
using System;
using System.Numerics;

namespace DoubleDoubleComplex {
    public sealed partial class QuaternionHP : IEquatable<QuaternionHP>, IEqualityOperators<QuaternionHP, QuaternionHP, bool> {
        public static bool IsZero(QuaternionHP q) =>
            qdouble.IsZero(q.R) && qdouble.IsZero(q.I) && qdouble.IsZero(q.J) && qdouble.IsZero(q.K);

        public static bool IsFinite(QuaternionHP q) =>
            qdouble.IsFinite(q.R) && qdouble.IsFinite(q.I) && qdouble.IsFinite(q.J) && qdouble.IsFinite(q.K);

        public static bool IsNaN(QuaternionHP q) =>
            qdouble.IsNaN(q.R) || qdouble.IsNaN(q.I) || qdouble.IsNaN(q.J) || qdouble.IsNaN(q.K);

        public static bool IsInfinity(QuaternionHP q) =>
            qdouble.IsInfinity(q.R) || qdouble.IsInfinity(q.I) || qdouble.IsInfinity(q.J) || qdouble.IsInfinity(q.K);

        public static bool operator ==(QuaternionHP a, QuaternionHP b) =>
            a is null ? b is null : a.Equals(b);

        public static bool operator !=(QuaternionHP a, QuaternionHP b) => !(a == b);

        public bool Equals(QuaternionHP other) =>
            ReferenceEquals(this, other) || (other is not null && R == other.R && I == other.I && J == other.J && K == other.K);

        public override bool Equals(object obj) => obj is QuaternionHP other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(R, I, J, K);
    }
}
