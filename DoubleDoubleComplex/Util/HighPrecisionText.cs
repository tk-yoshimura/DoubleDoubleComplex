using DoubleDouble;
using System;
using System.Text;

namespace DoubleDoubleComplex.Util {
    internal static class HighPrecisionText {
        internal static qdouble[] Parse(string text, string units) {
            if (string.IsNullOrEmpty(text)) {
                throw new FormatException($"Invalid numeric string. : {text}");
            }

            qdouble[] values = new qdouble[units.Length + 1];
            for (int start = 0; start < text.Length;) {
                int end = ParseUtil.IndexOfElem(text, start + 1);
                if (end < 0) {
                    end = text.Length;
                }

                string term = text[start..end];
                int index = term.EndsWith("Infinity", StringComparison.OrdinalIgnoreCase)
                    ? 0
                    : units.IndexOf(char.ToLowerInvariant(term[^1])) + 1;
                if (values[index] is not null) {
                    throw new FormatException($"Invalid numeric string. : {text}");
                }

                values[index] = index == 0 ? ParseScalar(term) : ParseCoefficient(term[..^1]);
                start = end;
            }

            for (int i = 0; i < values.Length; i++) {
                values[i] ??= qdouble.Zero;
            }
            return values;
        }

        private static qdouble ParseScalar(string value) {
            if (string.Equals(value, "-Infinity", StringComparison.OrdinalIgnoreCase)) {
                return qdouble.NegativeInfinity;
            }
            if (string.Equals(value, "Infinity", StringComparison.OrdinalIgnoreCase)
                || string.Equals(value, "+Infinity", StringComparison.OrdinalIgnoreCase)) {
                return qdouble.PositiveInfinity;
            }
            return qdouble.Parse(value.StartsWith('+') ? value[1..] : value);
        }

        private static qdouble ParseCoefficient(string coefficient) => coefficient switch {
            "" or "+" => qdouble.One,
            "-" => -qdouble.One,
            _ => ParseScalar(coefficient)
        };

        internal static string Format(ReadOnlySpan<qdouble> values, string units, string format, IFormatProvider provider) {
            StringBuilder text = new();
            for (int i = 0; i < values.Length; i++) {
                qdouble value = values[i];
                if (qdouble.IsNaN(value)) {
                    return qdouble.NaN.ToString(format, provider);
                }
                if (qdouble.IsZero(value)) {
                    continue;
                }
                if (text.Length > 0 && !qdouble.IsNegative(value)) {
                    text.Append('+');
                }

                text.Append(value.ToString(format, provider));
                if (i > 0) {
                    text.Append(units[i - 1]);
                }
            }
            return text.Length > 0 ? text.ToString() : qdouble.Zero.ToString(format, provider);
        }
    }
}
