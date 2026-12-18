using DoubleDouble;
using DoubleDoubleComplex.Util;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace DoubleDoubleComplex {
    public sealed partial class OctanionHP : IFormattable, IParsable<OctanionHP> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const string units = "ijkwxyz";

        public static OctanionHP Parse(string s) {
            qdouble[] values = HighPrecisionText.Parse(s, units);
            return new(values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7]);
        }

        public static OctanionHP Parse(string s, IFormatProvider provider) => Parse(s);

        public static bool TryParse([NotNullWhen(true)] string s, out OctanionHP result) => TryParse(s, null, out result);

        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, out OctanionHP result) {
            try {
                result = Parse(s, provider);
                return true;
            }
            catch (FormatException) {
                result = Zero;
                return false;
            }
        }

        public override string ToString() => ToString(null, null);

        public string ToString(string format) => ToString(format, null);

        public string ToString(string format, IFormatProvider formatProvider) =>
            HighPrecisionText.Format([R, I, J, K, W, X, Y, Z], units, format, formatProvider);
    }
}
