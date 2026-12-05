using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static bool IsZero(ComplexHP z) => qdouble.IsZero(z.R) && qdouble.IsZero(z.I);
        public static bool IsFinite(ComplexHP z) => qdouble.IsFinite(z.R) && qdouble.IsFinite(z.I);
        public static bool IsNaN(ComplexHP z) => qdouble.IsNaN(z.R) || qdouble.IsNaN(z.I);
    }
}
