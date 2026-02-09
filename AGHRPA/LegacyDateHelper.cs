using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
namespace AGHRPA
{
    public static class LegacyDateHelper
    {
        private static readonly string[] AllowedFormats =
        {
        "dd/MM/yyyy",
        "d/M/yyyy",
        "MM/dd/yyyy",
        "M/d/yyyy"
        };

        public static bool TryParse(
                                        string input,
                                        out DateTime result
                                    )
        {
            result = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            return DateTime.TryParseExact(
                input.Trim(),
                AllowedFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result
            );
        }
    }
}