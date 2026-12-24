using System;
using System.Collections.Generic;
using System.Text;

namespace ROV2AIS
{
    internal class CoordinateFormatter
    {
        public static string FormatLatitude(double latitude, CoordinateFormat format)
        {
            return format switch
            {
                CoordinateFormat.Nmea => ToNmea(latitude, true),
                CoordinateFormat.Dd => ToDd(latitude, true),
                CoordinateFormat.Ddm => ToDdm(latitude, true),
                CoordinateFormat.Dms => ToDms(latitude, true),
                _ => ToDd(latitude, true)
            };
        }

        public static string FormatLongitude(double longitude, CoordinateFormat format)
        {
            return format switch
            {
                CoordinateFormat.Nmea => ToNmea(longitude, false),
                CoordinateFormat.Dd => ToDd(longitude, false),
                CoordinateFormat.Ddm => ToDdm(longitude, false),
                CoordinateFormat.Dms => ToDms(longitude, false),
                _ => ToDd(longitude, false)
            };
        }

        private static string ToDd(double value, bool isLatitude)
        {
            string hemi = GetHemisphere(value, isLatitude);
            return $"{Math.Abs(value):F6}° {hemi}";
        }

        private static string ToDdm(double value, bool isLatitude)
        {
            double abs = Math.Abs(value);

            int degrees = (int)abs;
            double minutes = (abs - degrees) * 60.0;

            string hemi = GetHemisphere(value, isLatitude);

            return $"{degrees}° {minutes:F4}' {hemi}";
        }

        private static string ToDms(double value, bool isLatitude)
        {
            double abs = Math.Abs(value);

            int degrees = (int)abs;
            double totalMinutes = (abs - degrees) * 60.0;

            int minutes = (int)totalMinutes;
            double seconds = (totalMinutes - minutes) * 60.0;

            string hemi = GetHemisphere(value, isLatitude);

            return $"{degrees}° {minutes}' {seconds:F2}\" {hemi}";
        }

        private static string ToNmea(double value, bool isLatitude)
        {
            double abs = Math.Abs(value);

            int degrees = (int)abs;
            double minutes = (abs - degrees) * 60.0;

            string hemi = GetHemisphere(value, isLatitude);

            if (isLatitude)
            {
                // DDMM.MMMM,N
                return $"{degrees:00}{minutes:00.0000} {hemi}";
            }
            else
            {
                // DDDMM.MMMM,E
                return $"{degrees:000}{minutes:00.0000} {hemi}";
            }
        }

        private static string GetHemisphere(double value, bool isLatitude)
        {
            if (isLatitude)
                return value >= 0 ? "N" : "S";

            return value >= 0 ? "E" : "W";
        }

    }
}
