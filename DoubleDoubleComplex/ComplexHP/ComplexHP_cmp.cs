using DoubleDouble;
using System;
using System.Numerics;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP : IEquatable<ComplexHP>, IEqualityOperators<ComplexHP, ComplexHP, bool> {
        public static bool IsZero(ComplexHP z) => qdouble.IsZero(z.R) && qdouble.IsZero(z.I);
        public static bool IsFinite(ComplexHP z) => qdouble.IsFinite(z.R) && qdouble.IsFinite(z.I);
        public static bool IsNaN(ComplexHP z) => qdouble.IsNaN(z.R) || qdouble.IsNaN(z.I);
        public static bool IsInfinity(ComplexHP z) => qdouble.IsInfinity(z.R) || qdouble.IsInfinity(z.I);

        public static bool operator ==(ComplexHP a, ComplexHP b) =>
            a is null ? b is null : a.Equals(b);

        public static bool operator !=(ComplexHP a, ComplexHP b) => !(a == b);

        public bool Equals(ComplexHP other) =>
            ReferenceEquals(this, other) || (other is not null && R == other.R && I == other.I);

        public override bool Equals(object obj) => obj is ComplexHP other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(R, I);
    }
}
