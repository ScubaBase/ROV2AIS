using System;
using System.Collections.Generic;
using System.Text;

namespace ROV2AIS
{
    internal class AisMessageConverter
    {
        private double? _previousRovLat;
        private double? _previousRovLon;
        private DateTime? _previousRovTime;

        internal string? ConvertToAivdm(
            string sentence,
            uint mmsi,
            bool hasTopsidePos,
            double topsideLat,
            double topsideLon,
            double externalBoatHeadingTrue)
        {
            int starIndex = sentence.IndexOf('*');

            string cleanBody = starIndex > 0 ? sentence.Substring(0, starIndex) : sentence;

            string[] parts = cleanBody.Split(',');

            double lat, lon, cog = 0, sog = 0;
            double heading = cog;

            DateTime now = DateTime.UtcNow;

            if (parts[0].Equals("$USTLC", StringComparison.OrdinalIgnoreCase))
            {
                if (!AisRelayCommon.TryParseUstlc(parts, out lat, out lon, out cog, out sog))
                    return null;
            }
            else if (parts[0].Equals("$USRTH", StringComparison.OrdinalIgnoreCase))
            {
                if (!hasTopsidePos)
                    return null;

                if (!AisRelayCommon.TryParseUsrth(parts, topsideLat, topsideLon, externalBoatHeadingTrue, out lat, out lon, out cog))
                    return null;
            }
            else if (parts[0].Equals("$GPRMC", StringComparison.OrdinalIgnoreCase))
            {
                if (!AisRelayCommon.TryParseGprmc(parts, out lat, out lon, out cog, out sog))
                    return null;
            }
            else
            {
                return null;
            }

            if (_previousRovLat.HasValue && _previousRovLon.HasValue)
            {
                double bearing = AisRelayCommon.CalculateBearing(_previousRovLat.Value, _previousRovLon.Value, lat, lon);

                cog = bearing;
                heading = bearing;
            }

            if (_previousRovLat.HasValue && _previousRovLon.HasValue && _previousRovTime.HasValue)
            {
                double distanceMeters = AisRelayCommon.CalculateDistanceMeters(_previousRovLat.Value, _previousRovLon.Value, lat, lon);

                double elapsedSeconds = (now - _previousRovTime.Value).TotalSeconds;

                if (elapsedSeconds > 0)
                {
                    double speedMetersPerSecond = distanceMeters / elapsedSeconds;

                    sog = speedMetersPerSecond * 1.943844;
                }
            }

            _previousRovLat = lat;
            _previousRovLon = lon;
            _previousRovTime = now;

            string sixBitPayload = AisRelayCommon.EncodeAisType1Payload( mmsi, lat, lon, sog, cog, heading);

            string aivdmBody = $"AIVDM,1,1,,A,{sixBitPayload},0";

            string checksum = AisRelayCommon.CalculateNmeaChecksum(aivdmBody);

            return $"!{aivdmBody}*{checksum}";
        }
    }
}
