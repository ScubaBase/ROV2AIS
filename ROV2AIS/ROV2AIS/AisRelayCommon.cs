using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace ROV2AIS
{
    internal static class AisRelayCommon
    {
        internal static double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }

        internal static double CalculateDistanceMeters( double lat1, double lon1, double lat2, double lon2)
        {
            const double EarthRadius = 6371000.0; // metres

            double dLat = DegreesToRadians(lat2 - lat1);
            double dLon = DegreesToRadians(lon2 - lon1);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) *
                Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) *
                Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2( Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadius * c;
        }

        internal static double CalculateBearing(double lat1, double lon1, double lat2, double lon2)
        {
            double lat1Rad = AisRelayCommon.DegreesToRadians(lat1);
            double lon1Rad = AisRelayCommon.DegreesToRadians(lon1);
            double lat2Rad = AisRelayCommon.DegreesToRadians(lat2);
            double lon2Rad = AisRelayCommon.DegreesToRadians(lon2);

            double deltaLon = lon2Rad - lon1Rad;

            double x = Math.Sin(deltaLon) * Math.Cos(lat2Rad);

            double y =
                Math.Cos(lat1Rad) * Math.Sin(lat2Rad)
                - Math.Sin(lat1Rad) * Math.Cos(lat2Rad) * Math.Cos(deltaLon);

            double bearing = Math.Atan2(x, y);

            bearing = bearing * 180.0 / Math.PI;

            return (bearing + 360.0) % 360.0;
        }

        internal static (double lat, double lon) ProjectPosition(double startLat, double startLon, double distanceMeters, double bearingDeg)
        {
            const double EarthRadius = 6378137.0;
            double lat1 = startLat * Math.PI / 180.0;
            double lon1 = startLon * Math.PI / 180.0;
            double brng = bearingDeg * Math.PI / 180.0;
            double angularDist = distanceMeters / EarthRadius;

            double lat2 = Math.Asin(Math.Sin(lat1) * Math.Cos(angularDist) + Math.Cos(lat1) * Math.Sin(angularDist) * Math.Cos(brng));
            double lon2 = lon1 + Math.Atan2(Math.Sin(brng) * Math.Sin(angularDist) * Math.Cos(lat1), Math.Cos(angularDist) - Math.Sin(lat1) * Math.Sin(lat2));
            return (lat2 * 180.0 / Math.PI, lon2 * 180.0 / Math.PI);
        }

        internal static bool TryParseDouble(string s, out double result)
        {
            return double.TryParse( s, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }

        internal static string CalculateNmeaChecksum(string bodyWithoutDelimiters)
        {
            byte xor = 0;

            foreach (char c in bodyWithoutDelimiters)
                xor ^= (byte)c;

            return xor.ToString("X2");
        }

        internal static bool VerifyNmeaChecksum(string sentence)
        {
            int starIndex = sentence.IndexOf('*');
            if (starIndex < 1 || starIndex + 3 > sentence.Length) return false;
            string body = sentence.Substring(1, starIndex - 1);
            string expectedHex = sentence.Substring(starIndex + 1, 2);
            return AisRelayCommon.CalculateNmeaChecksum(body).Equals(expectedHex, StringComparison.OrdinalIgnoreCase);
        }

        internal static bool TryParseUstlc(string[] parts, out double lat, out double lon, out double cog, out double sog)
        {
            lat = 0; lon = 0; cog = 0; sog = 0;
            if (parts.Length < 3) return false;

            if (AisRelayCommon.TryParseDouble(parts[1], out lat) && AisRelayCommon.TryParseDouble(parts[2], out lon))
            {
                if (parts.Length > 4) AisRelayCommon.TryParseDouble(parts[4], out cog);
                if (parts.Length > 5) AisRelayCommon.TryParseDouble(parts[5], out sog);
                return lat != 0 || lon != 0;
            }
            return false;
        }

        internal static bool TryParseGprmc(string[] parts, out double lat, out double lon, out double cog, out double sog)
        {
            lat = 0;
            lon = 0;
            cog = 0;
            sog = 0;

            // Minimum GPRMC fields
            if (parts.Length < 7)
                return false;

            // Status field must be A (valid)
            // $GPRMC,time,status,lat,N,lon,E,...
            if (!string.Equals(parts[2], "A", StringComparison.OrdinalIgnoreCase))
                return false;

            // Latitude
            if (!AisRelayCommon.TryParseDouble(parts[3], out double rawLat))
                return false;

            double latDegrees = Math.Floor(rawLat / 100.0);
            double latMinutes = rawLat - (latDegrees * 100.0);

            lat = latDegrees + (latMinutes / 60.0);

            if (parts[4].Equals("S", StringComparison.OrdinalIgnoreCase))
                lat = -lat;

            // Longitude
            if (!AisRelayCommon.TryParseDouble(parts[5], out double rawLon))
                return false;

            double lonDegrees = Math.Floor(rawLon / 100.0);
            double lonMinutes = rawLon - (lonDegrees * 100.0);

            lon = lonDegrees + (lonMinutes / 60.0);

            if (parts[6].Equals("W", StringComparison.OrdinalIgnoreCase))
                lon = -lon;

            // SOG (knots) - optional
            if (parts.Length > 7 &&
                !string.IsNullOrWhiteSpace(parts[7]))
            {
                AisRelayCommon.TryParseDouble(parts[7], out sog);
            }

            // COG (degrees true) - optional
            if (parts.Length > 8 &&
                !string.IsNullOrWhiteSpace(parts[8]))
            {
                AisRelayCommon.TryParseDouble(parts[8], out cog);
            }

            return true;
        }

        internal static bool TryParseUsrth(string[] parts, double topsideLat, double topsideLon, double externalBoatHeadingTrue, out double rovLat, out double rovLon, out double trueBearingDeg)
        {
            rovLat = 0;
            rovLon = 0;
            trueBearingDeg = 0;

            double slantRange;
            double elevationDeg;

            // CASE 1: 21-field Cerulean firmware line (parts.Length >= 18)
            // Example: $USRTH,20.0,340.0,-5.0,10.0,353.5,...
            if (parts.Length >= 18)
            {
                // Ignore invalid acoustic fixes (parts == "F")
                if (!parts[13].Equals("T", StringComparison.OrdinalIgnoreCase))
                    return false;

                if (!AisRelayCommon.TryParseDouble(parts[4], out slantRange) ||
                    !AisRelayCommon.TryParseDouble(parts[5], out trueBearingDeg) ||
                    !AisRelayCommon.TryParseDouble(parts[7], out elevationDeg))
                {
                    return false;
                }
            }
            // CASE 2: 9-field test line (parts.Length between 5 and 17)
            // Example: $USRTH,123515.00,47.5,12.5,18.4,...
            else if (parts.Length >= 5 && parts.Length <= 17)
            {
                if (!AisRelayCommon.TryParseDouble(parts[2], out double relativeBearingDeg) ||
                    !AisRelayCommon.TryParseDouble(parts[3], out elevationDeg) ||
                    !AisRelayCommon.TryParseDouble(parts[4], out slantRange))
                {
                    return false;
                }

                // Combine relative bearing with ExternalBoatHeadingTrue from $GPHDT (defaults to 0 if none)
                trueBearingDeg = (relativeBearingDeg + externalBoatHeadingTrue) % 360.0;
                if (trueBearingDeg < 0) trueBearingDeg += 360.0;
            }
            else
            {
                return false;
            }

            // Convert slant range to horizontal ground distance using elevation angle
            double horizontalRangeMeters = slantRange * Math.Cos(elevationDeg * Math.PI / 180.0);

            (rovLat, rovLon) = AisRelayCommon.ProjectPosition(topsideLat, topsideLon, horizontalRangeMeters, trueBearingDeg);
            return true;
        }

        internal static string EncodeAisType1Payload(uint mmsi, double lat, double lon, double sogKnots, double cogDeg, double headingDeg)
        {
            //bool[] bits = new bool;
            bool[] bits = new bool[28 * 6];

            void PutUInt(int startBit, int length, uint value)
            {
                for (int i = 0; i < length; i++)
                    bits[startBit + i] = ((value >> (length - 1 - i)) & 1) == 1;
            }
            void PutInt(int startBit, int length, int value) => PutUInt(startBit, length, unchecked((uint)value));
            // ITU-R M.1371 AIS Message Type 1 specification
            PutUInt(0, 6, 1); // Message Type 1
            PutUInt(6, 2, 3); // Repeat Indicator
            PutUInt(8, 30, mmsi); // MMSI
            PutUInt(38, 4, 1); // Nav Status
            PutInt(42, 8, -128); // ROT: Not available
            PutUInt(50, 10, (uint)Math.Clamp(Math.Round(sogKnots * 10), 0, 1022));
            PutUInt(60, 1, 1); // High accuracy
            PutInt(61, 28, (int)Math.Round(lon * 600000.0));
            PutInt(89, 27, (int)Math.Round(lat * 600000.0));
            double normalizedCog = ((cogDeg % 360.0) + 360.0) % 360.0;
            PutUInt(116, 12, (uint)Math.Clamp(Math.Round((normalizedCog % 360) * 10), 0, 3599));
            //PutUInt(128, 9, 511); // True Heading: Not available
            PutUInt(128, 9, (uint)Math.Clamp(Math.Round(headingDeg), 0, 359));
            PutUInt(137, 6, (uint)DateTime.UtcNow.Second);
            PutUInt(143, 2, 0);
            PutUInt(145, 3, 0);
            PutUInt(148, 1, 0);
            PutUInt(149, 19, 0);
            var sb = new StringBuilder(28);
            // 28 characters × 6 bits = 168 bits
            for (int i = 0; i < 168; i += 6)
            {
                int val = 0;
                for (int b = 0; b < 6; b++)
                    if (bits[i + b]) val |= (1 << (5 - b));
                val += 48;
                if (val > 87) val += 8;
                sb.Append((char)val);
            }
            return sb.ToString();
        }
    }
}
