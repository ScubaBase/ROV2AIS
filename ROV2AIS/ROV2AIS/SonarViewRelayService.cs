using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ROV2AIS
{
    internal class SonarViewRelayService
    {
        private CancellationTokenSource? _cts;
        private Task? _workerTask;
        private string? _latestRawMessage;
        private readonly object _lock = new();

        // Live topside boat state (updated from GPS / COM6 $GPHDT listener)
        private double _topsideLat;
        private double _topsideLon;
        private double _externalBoatHeadingTrue;
        private bool _hasTopsidePosition;
        private double? _previousRovLat;
        private double? _previousRovLon;
        private DateTime? _previousRovTime;
        private long _messagesSent = 0;
        public long MessagesSent => _messagesSent;
        public event Action<long>? MessageSent;

        public bool IsRunning => _workerTask != null && !_workerTask.IsCompleted;

        /// <summary>
        /// Call this whenever your topside GPS or COM6 $GPHDT sentence updates.
        /// </summary>
        public void UpdateTopsideNavigation(double? lat = null, double? lon = null, double? headingTrue = null)
        {
            lock (_lock)
            {
                if (lat.HasValue && lon.HasValue)
                {
                    _topsideLat = lat.Value;
                    _topsideLon = lon.Value;
                    _hasTopsidePosition = true;
                }
                if (headingTrue.HasValue)
                {
                    _externalBoatHeadingTrue = headingTrue.Value;
                }
            }
        }

        //public void Start(int listenPortX, string targetIp, int targetPortY, uint rovMmsi = 990000001, int intervalSeconds = 5)
        //public void Start(int listenPortX, string targetIp, int targetPortY, uint rovMmsi, RelaySettings settings)
        public void Start(string listenIp, int listenPortX, string targetIp, int targetPortY, uint rovMmsi, RelaySettings settings)
        {
            // PVG
            //if (IsRunning) return;

            //lock (_lock) { _latestRawMessage = null; }

            //_cts = new CancellationTokenSource();
            //var token = _cts.Token;

            ////_workerTask = Task.Run(() => RunRelayAsync(listenPortX, targetIp, targetPortY, rovMmsi, intervalSeconds, token), token);
            //_workerTask = Task.Run(() => RunRelayAsync(listenPortX, targetIp, targetPortY, rovMmsi, settings, token), token);

            // PVG
            //if (IsRunning)
            //    return;

            if (IsRunning)
            {
                MessageLogger.Log( "SYSTEM", "APP", "-", "SonarView Start skipped: previous worker still running");

                return;
            }

            MessageLogger.Log( "SYSTEM", "APP", "-", "SonarView Start: creating new UDP listener");

            // Create and bind the receiver before reporting success.
            var receiver = new UdpClient();

            try
            {
                receiver.Client.SetSocketOption(
                    SocketOptionLevel.Socket,
                    SocketOptionName.ReuseAddress,
                    true);

                // PVG
                //receiver.Client.Bind(
                //    new IPEndPoint(IPAddress.Any, listenPortX));

                //// Bind to the specific IP (e.g., 127.0.0.1) instead of IPAddress.Any
                //IPAddress bindAddress = IPAddress.TryParse(listenIp, out var parsedIp)
                //    ? parsedIp
                //    : IPAddress.Any;

                //receiver.Client.Bind(new IPEndPoint(bindAddress, listenPortX));

                // Bind specifically to 127.0.0.1 (from txt_IPAddressIn) so Windows routes
                // loopback unicast packets here instead of SonarView's 0.0.0.0:27002 socket.
                IPAddress bindIp = IPAddress.TryParse(listenIp, out var parsed) ? parsed : IPAddress.Loopback;

                receiver.Client.Bind(new IPEndPoint(bindIp, listenPortX));

            }
            catch
            {
                receiver.Dispose();
                throw;
            }

            lock (_lock)
            {
                _latestRawMessage = null;
            }

            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            _workerTask = Task.Run(
                () => RunRelayAsync(receiver, targetIp, targetPortY, rovMmsi, settings, token));
        }

        public async Task StopAsync()
        {
            if (_cts == null) return;

            _cts.Cancel();

            if (_workerTask != null)
            {
                try { await _workerTask; }
                catch (OperationCanceledException) { }
            }

            lock (_lock) { _latestRawMessage = null; }
            _cts.Dispose();
            _cts = null;
            _workerTask = null;
        }

        private async Task RunRelayAsync(UdpClient receiver, string targetIp, int targetPortY, uint rovMmsi, RelaySettings settings, CancellationToken token)
        {
            using (receiver)
            {
                //MessageLogger.Log("SYSTEM", "APP", "-", $"SonarView UDP receiver running on {receiver.Client.LocalEndPoint}");

                using var sender = new UdpClient();
                var targetEndpoint = new IPEndPoint(IPAddress.Parse(targetIp), targetPortY);

                // 1. Listener Loop: Buffer latest valid $USTLC or $USRTH sentence
                var receiveTask = Task.Run(async () =>
                {
                    while (!token.IsCancellationRequested)
                    {
                        try
                        {
                            var result = await receiver.ReceiveAsync(token);
                            string incoming = Encoding.ASCII.GetString(result.Buffer);

                            var lines = incoming.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var rawLine in lines)
                            {
                                string line = rawLine.Trim();
                                if ((line.StartsWith("$USTLC", StringComparison.OrdinalIgnoreCase) ||
                                     line.StartsWith("$GPRMC", StringComparison.OrdinalIgnoreCase) ||
                                     line.StartsWith("$USRTH", StringComparison.OrdinalIgnoreCase)) &&
                                    VerifyNmeaChecksum(line))
                                {
                                    //string endPoint = MessageMonitorForm.CreateEndpoint(source: "ROVL", ip: targetIp, port: listenPortX);
                                    string endPoint = MessageMonitorForm.CreateEndpoint(source: "ROVL", ip: targetIp, port: ((IPEndPoint)receiver.Client.LocalEndPoint!).Port);
                                    MessageLogger.Log("RX", "ROVL", endPoint, line);
                                    lock (_lock)
                                    {
                                        _latestRawMessage = line;
                                    }
                                }
                            }
                        }
                        catch (OperationCanceledException) { break; }
                        catch (SocketException) when (token.IsCancellationRequested) { break; }
                    }
                }, token);

                // 2. Transmitter Loop: Send latest message every X seconds
                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        int delaySeconds =
                            settings.TransmissionDelaySeconds;

                        if (delaySeconds == 0)
                        {
                            await Task.Delay(250, token);
                            continue;
                        }

                        string? messageToProcess;
                        double boatLat, boatLon, boatHeading;
                        bool hasBoatPos;

                        lock (_lock)
                        {
                            messageToProcess = _latestRawMessage;
                            _latestRawMessage = null;

                            boatLat = _topsideLat;
                            boatLon = _topsideLon;
                            boatHeading = _externalBoatHeadingTrue;
                            hasBoatPos = _hasTopsidePosition;
                        }

                        if (!string.IsNullOrEmpty(messageToProcess))
                        {
                            string? aivdmSentence = ConvertToAivdm(messageToProcess, rovMmsi, hasBoatPos, boatLat, boatLon, boatHeading);

                            if (!string.IsNullOrEmpty(aivdmSentence))
                            {
                                byte[] payload = Encoding.ASCII.GetBytes(aivdmSentence + "\r\n");

                                await sender.SendAsync(payload, targetEndpoint, token);
                                string endPoint = MessageMonitorForm.CreateEndpoint(source: "ROVL", ip: targetIp, port: targetPortY);
                                MessageLogger.Log("TX", "AIS", endPoint, aivdmSentence);

                                long count = Interlocked.Increment(ref _messagesSent);

                                MessageSent?.Invoke(count);
                            }
                        }

                        await Task.Delay(
                            delaySeconds * 1000,
                            token);
                    }
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    // Normal shutdown.
                }
                finally
                {
                    // Ensure the receiver has finished before
                    // disposing of the UDP socket.
                    await receiveTask;
                }
            }
        }


        private string? ConvertToAivdm(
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
                if (!TryParseUstlc(parts, out lat, out lon, out cog, out sog))
                    return null;
            }
            else if (parts[0].Equals("$USRTH", StringComparison.OrdinalIgnoreCase))
            {
                if (!hasTopsidePos)
                    return null; // Cannot project relative $USRTH without topside GPS coordinates

                if (!TryParseUsrth(parts, topsideLat, topsideLon, externalBoatHeadingTrue, out lat, out lon, out cog))
                    return null;
            }
            else if (parts[0].Equals("$GPRMC", StringComparison.OrdinalIgnoreCase))
            {
                if (!TryParseGprmc(parts, out lat, out lon, out cog, out sog))
                    return null;
            }
            else
            {
                return null;
            }

            if (_previousRovLat.HasValue && _previousRovLon.HasValue)
            {
                double bearing = CalculateBearing(_previousRovLat.Value, _previousRovLon.Value, lat, lon);

                cog = bearing;
                heading = bearing;
            }

            if (_previousRovLat.HasValue && _previousRovLon.HasValue && _previousRovTime.HasValue)
            {
                double distanceMeters = CalculateDistanceMeters(_previousRovLat.Value, _previousRovLon.Value, lat, lon);

                double elapsedSeconds = (now - _previousRovTime.Value).TotalSeconds;

                if (elapsedSeconds > 0)
                {
                    double speedMetersPerSecond = distanceMeters / elapsedSeconds;

                    sog = speedMetersPerSecond * 1.943844; // knots
                }
            }

            _previousRovLat = lat;
            _previousRovLon = lon;
            _previousRovTime = now;

            string sixBitPayload = EncodeAisType1Payload(mmsi, lat, lon, sog, cog, heading);
            string aivdmBody = $"AIVDM,1,1,,A,{sixBitPayload},0";
            string checksum = CalculateNmeaChecksum(aivdmBody);

            return $"!{aivdmBody}*{checksum}";
        }

        /// <summary>
        /// Handles both 9-field test $USRTH lines and 21-field Cerulean firmware $USRTH lines.
        /// </summary>
        private static bool TryParseUsrth(
            string[] parts,
            double topsideLat,
            double topsideLon,
            double externalBoatHeadingTrue,
            out double rovLat,
            out double rovLon,
            out double trueBearingDeg)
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

                if (!TryParseDouble(parts[4], out slantRange) ||
                    !TryParseDouble(parts[5], out trueBearingDeg) ||
                    !TryParseDouble(parts[7], out elevationDeg))
                {
                    return false;
                }
            }
            // CASE 2: 9-field test line (parts.Length between 5 and 17)
            // Example: $USRTH,123515.00,47.5,12.5,18.4,...
            else if (parts.Length >= 5 && parts.Length <= 17)
            {
                if (!TryParseDouble(parts[2], out double relativeBearingDeg) ||
                    !TryParseDouble(parts[3], out elevationDeg) ||
                    !TryParseDouble(parts[4], out slantRange))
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

            (rovLat, rovLon) = ProjectPosition(topsideLat, topsideLon, horizontalRangeMeters, trueBearingDeg);
            return true;
        }

        private static bool TryParseUstlc(string[] parts, out double lat, out double lon, out double cog, out double sog)
        {
            lat = 0; lon = 0; cog = 0; sog = 0;
            if (parts.Length < 3) return false;

            if (TryParseDouble(parts[1], out lat) && TryParseDouble(parts[2], out lon))
            {
                if (parts.Length > 4) TryParseDouble(parts[4], out cog);
                if (parts.Length > 5) TryParseDouble(parts[5], out sog);
                return lat != 0 || lon != 0;
            }
            return false;
        }

        private static bool TryParseGprmc(string[] parts, out double lat, out double lon, out double cog, out double sog)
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
            if (!TryParseDouble(parts[3], out double rawLat))
                return false;

            double latDegrees = Math.Floor(rawLat / 100.0);
            double latMinutes = rawLat - (latDegrees * 100.0);

            lat = latDegrees + (latMinutes / 60.0);

            if (parts[4].Equals("S", StringComparison.OrdinalIgnoreCase))
                lat = -lat;

            // Longitude
            if (!TryParseDouble(parts[5], out double rawLon))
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
                TryParseDouble(parts[7], out sog);
            }

            // COG (degrees true) - optional
            if (parts.Length > 8 &&
                !string.IsNullOrWhiteSpace(parts[8]))
            {
                TryParseDouble(parts[8], out cog);
            }

            return true;
        }

        private static (double lat, double lon) ProjectPosition(double startLat, double startLon, double distanceMeters, double bearingDeg)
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

        private static string EncodeAisType1Payload(uint mmsi, double lat, double lon, double sogKnots, double cogDeg, double headingDeg)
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

        private static bool TryParseDouble(string s, out double result) =>
            double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result);

        private static bool VerifyNmeaChecksum(string sentence)
        {
            int starIndex = sentence.IndexOf('*');
            if (starIndex < 1 || starIndex + 3 > sentence.Length) return false;
            string body = sentence.Substring(1, starIndex - 1);
            string expectedHex = sentence.Substring(starIndex + 1, 2);
            return CalculateNmeaChecksum(body).Equals(expectedHex, StringComparison.OrdinalIgnoreCase);
        }

        private static string CalculateNmeaChecksum(string bodyWithoutDelimiters)
        {
            byte xor = 0;
            foreach (char c in bodyWithoutDelimiters)
                xor ^= (byte)c;
            return xor.ToString("X2");
        }

        private static double CalculateBearing(double lat1, double lon1, double lat2, double lon2)
        {
            double lat1Rad = DegreesToRadians(lat1);
            double lon1Rad = DegreesToRadians(lon1);
            double lat2Rad = DegreesToRadians(lat2);
            double lon2Rad = DegreesToRadians(lon2);

            double deltaLon = lon2Rad - lon1Rad;

            double x = Math.Sin(deltaLon) * Math.Cos(lat2Rad);

            double y =
                Math.Cos(lat1Rad) * Math.Sin(lat2Rad)
                - Math.Sin(lat1Rad) * Math.Cos(lat2Rad) * Math.Cos(deltaLon);

            double bearing = Math.Atan2(x, y);

            bearing = bearing * 180.0 / Math.PI;

            return (bearing + 360.0) % 360.0;
        }

        private static double CalculateDistanceMeters(double lat1, double lon1, double lat2, double lon2)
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

            double c = 2 * Math.Atan2(
                Math.Sqrt(a),
                Math.Sqrt(1 - a));

            return EarthRadius * c;
        }

        private static double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }


    }
}