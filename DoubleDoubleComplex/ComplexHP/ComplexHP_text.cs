using DoubleDouble;
using DoubleDoubleComplex.Util;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP : IFormattable, IParsable<ComplexHP> {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        private const string units = "i";

        public static ComplexHP Parse(string s) {
            qdouble[] values = HighPrecisionText.Parse(s, units);
            return new(values[0], values[1]);
        }

        public static ComplexHP Parse(string s, IFormatProvider provider) => Parse(s);

        public static bool TryParse([NotNullWhen(true)] string s, out ComplexHP result) => TryParse(s, null, out result);

        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, out ComplexHP result) {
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
            HighPrecisionText.Format([R, I], units, format, formatProvider);
    }
}
