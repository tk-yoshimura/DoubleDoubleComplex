using DoubleDouble;
using System;
using System.Numerics;

namespace DoubleDoubleComplex {
    public sealed partial class OctanionHP : IEquatable<OctanionHP>, IEqualityOperators<OctanionHP, OctanionHP, bool> {
        public static bool IsZero(OctanionHP o) =>
            qdouble.IsZero(o.R) && qdouble.IsZero(o.I) && qdouble.IsZero(o.J) && qdouble.IsZero(o.K) &&
            qdouble.IsZero(o.W) && qdouble.IsZero(o.X) && qdouble.IsZero(o.Y) && qdouble.IsZero(o.Z);

        public static bool IsFinite(OctanionHP o) =>
            qdouble.IsFinite(o.R) && qdouble.IsFinite(o.I) && qdouble.IsFinite(o.J) && qdouble.IsFinite(o.K) &&
            qdouble.IsFinite(o.W) && qdouble.IsFinite(o.X) && qdouble.IsFinite(o.Y) && qdouble.IsFinite(o.Z);

        public static bool IsNaN(OctanionHP o) =>
            qdouble.IsNaN(o.R) || qdouble.IsNaN(o.I) || qdouble.IsNaN(o.J) || qdouble.IsNaN(o.K) ||
            qdouble.IsNaN(o.W) || qdouble.IsNaN(o.X) || qdouble.IsNaN(o.Y) || qdouble.IsNaN(o.Z);

        public static bool IsInfinity(OctanionHP o) =>
            qdouble.IsInfinity(o.R) || qdouble.IsInfinity(o.I) || qdouble.IsInfinity(o.J) || qdouble.IsInfinity(o.K) ||
            qdouble.IsInfinity(o.W) || qdouble.IsInfinity(o.X) || qdouble.IsInfinity(o.Y) || qdouble.IsInfinity(o.Z);

        public static bool operator ==(OctanionHP a, OctanionHP b) =>
            a is null ? b is null : a.Equals(b);

        public static bool operator !=(OctanionHP a, OctanionHP b) => !(a == b);

        public bool Equals(OctanionHP other) =>
            ReferenceEquals(this, other) || (other is not null &&
                R == other.R && I == other.I && J == other.J && K == other.K &&
                W == other.W && X == other.X && Y == other.Y && Z == other.Z);

        public override bool Equals(object obj) => obj is OctanionHP other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(R, I, J, K, W, X, Y, Z);
    }
}
