namespace DoubleDoubleComplex {
    internal static class DivisionScaling {
        public static (int dividend, int divisor) ScaleShifts(int dividendExponent, int divisorExponent, bool scalarDividend = false) {
            if (divisorExponent is int.MinValue or int.MaxValue) {
                return (0, 0);
            }

            int divisorShift = -divisorExponent;
            if (dividendExponent is int.MinValue or int.MaxValue) {
                return (divisorShift, divisorShift);
            }

            // The normalized divisor's components are below 2 in magnitude, and each sum has at most eight products.
            const int maxDividendExponent = 1023 - 4;
            int dividendShift = int.Min(divisorShift, maxDividendExponent - dividendExponent);

            if (scalarDividend) {
                // The scalar is divided by the square norm before multiplication by the conjugate.
                // Keep that intermediate quotient away from underflow, then apply the remaining shift.
                const int minScalarExponent = -800;
                dividendShift = int.Max(dividendShift, minScalarExponent - dividendExponent);
            }

            return (dividendShift, divisorShift);
        }
    }
}
