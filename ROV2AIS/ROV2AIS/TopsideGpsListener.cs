using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.LinkLabel;

namespace ROV2AIS
{
    public record GpsTelemetry(
        double Latitude,
        double Longitude,
        double CurrentHeadingTrue,
        string HeadingSource,
        int SatellitesInUse,
        double Hdop,
        bool HasValidFix,
        DateTime LastUpdateUtc);


    internal class TopsideGpsListener : Control
    {
        private static readonly int[] CommonGpsBaudRates = { 9600, 4800, 38400, 115200, 19200, 57600 };
        private readonly AisUpdRelayService _relayService;
        private CancellationTokenSource? _cts;
        private Task? _readTask;
        private string _currentPortName = string.Empty;
        private int _currentBaudRate = 0;
        private double _lastValidHeadingTrue = 0.0;
        private int _satellitesInUse = 0;
        public event Action<string>? ConnectionStatusChanged;
        public event Action<GpsTelemetry>? TelemetryUpdated;

        public string CurrentStatus { get; private set; } = "Disconnected";
        public GpsTelemetry? LatestTelemetry { get; private set; }
        private double _hdop = 99.9;
        private readonly UdpClient _gpsUdpClient = new UdpClient();
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ForwardGpsToOpenCpn { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] 
        public string OpenCpnIp { get; set; } = "127.0.0.1";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] 
        public int OpenCpnPort { get; set; } = 25000;
        private double? _previousLat;
        private double? _previousLon;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int GpsForwardIntervalMsec { get; set; } = 1000;
        private DateTime _lastGpsForwardUtc = DateTime.MinValue;

        public TopsideGpsListener(AisUpdRelayService relayService)
        {
            _relayService = relayService;
        }

        public void Start(string portName, int baudRate = 9600)
        {
            //if (_readTask != null && !_readTask.IsCompleted) return;

            //_cts = new CancellationTokenSource();
            //var token = _cts.Token;

            //_readTask = Task.Run(() => ReadSerialLoopAsync(portName, baudRate, token), token);




            if (_readTask != null && !_readTask.IsCompleted)
                return;

            _currentPortName = portName;
            _currentBaudRate = baudRate;

            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            _readTask = Task.Run(() =>
                ReadSerialLoopAsync(portName, baudRate, token), token);
        }

        public async Task StopAsync()
        {
            if (_cts == null) return;
            _cts.Cancel();

            if (_readTask != null)
            {
                try { await _readTask; }
                catch (OperationCanceledException) { }
            }

            var disconnectedTelemetry = new GpsTelemetry(0, 0, _lastValidHeadingTrue, "Disconnected", 0, 99.9, false, DateTime.UtcNow);
            
            LatestTelemetry = disconnectedTelemetry;
            TelemetryUpdated?.Invoke(disconnectedTelemetry);

            _cts.Dispose();
            _cts = null;
            _readTask = null;
            UpdateStatus("Disconnected");
        }

        private void UpdateStatus(string status)
        {
            CurrentStatus = status;
            ConnectionStatusChanged?.Invoke(status);
        }

        private async Task ReadSerialLoopAsync(string portName, int baudRate, CancellationToken token)
        {
            // Go to Project > Manage NuGet Packages..., search for System.IO.Ports, and click Install. 
            using var port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
            {
                NewLine = "\r\n",
                ReadTimeout = 1000
            };

            try
            {
                UpdateStatus($"Connecting to {portName}...");
                port.Open();
                UpdateStatus($"Connected ({portName}) - Waiting for fix...");

                var buffer = new byte[256];
                string leftover = string.Empty;

                while (!token.IsCancellationRequested)
                {
                    int bytesRead = await port.BaseStream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (bytesRead == 0) continue;

                    leftover += Encoding.ASCII.GetString(buffer, 0, bytesRead);

                    int lineEnd;
                    while ((lineEnd = leftover.IndexOf('\n')) >= 0)
                    {
                        string line = leftover.Substring(0, lineEnd).Trim();
                        leftover = leftover.Substring(lineEnd + 1);

                        if (!string.IsNullOrEmpty(line))
                        {
                            ProcessNmeaLine(line, portName);
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                UpdateStatus("Disconnected");
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error ({portName}): {ex.Message}");
            }
        }

        private void ProcessNmeaLine(string line, string portName)
        {
            if (!line.StartsWith("$")) return;

            int starIndex = line.IndexOf('*');
            if (starIndex < 1 || starIndex + 3 > line.Length) return;

            string body = line.Substring(1, starIndex - 1);
            string expectedHex = line.Substring(starIndex + 1, 2);
            if (!CalculateChecksum(body).Equals(expectedHex, StringComparison.OrdinalIgnoreCase)) return;

            string endPoint = MessageMonitorForm.CreateEndpoint(source: "GPS", portName: _currentPortName, baudRate: _currentBaudRate);
            MessageLogger.Log("RX", "GPS", endPoint, line);

            string[] parts = body.Split(',');


            if (parts[0].Equals("GNGGA", StringComparison.OrdinalIgnoreCase) || parts[0].Equals("GPGGA", StringComparison.OrdinalIgnoreCase))
            {
                ForwardNmeaToCpn(line);

                if (parts.Length > 7 && int.TryParse(parts[7], out int sats))
                {
                    _satellitesInUse = sats;
                }
                if (parts.Length > 8 && double.TryParse(parts[8], NumberStyles.Float, CultureInfo.InvariantCulture, out double hdop))
                {
                    _hdop = hdop;
                }
            }
            else if (parts[0].Equals("GNRMC", StringComparison.OrdinalIgnoreCase) ||
                     parts[0].Equals("GPRMC", StringComparison.OrdinalIgnoreCase))
            {
                if (TryParseRmc(parts, out double lat, out double lon, out double? cog, out double sog))
                {
                    string headingSource;

                    ForwardNmeaToCpn(line);

                    if (cog.HasValue && sog > 0.5)
                    {
                        _lastValidHeadingTrue = cog.Value;
                        headingSource = $"GPS COG ({sog:F1} kn)";

                        _relayService.UpdateTopsideNavigation(lat: lat, lon: lon, headingTrue: cog.Value);
                    }
                    else
                    {
                        headingSource = "GPS COG (Held < 0.5 kn)";

                        _relayService.UpdateTopsideNavigation(lat: lat, lon: lon);
                    }

                    if (!CurrentStatus.StartsWith("GPS Fix OK"))
                    {
                        UpdateStatus($"GPS Fix OK ({portName})");
                    }

                    var telemetry = new GpsTelemetry(lat, lon, _lastValidHeadingTrue, headingSource, _satellitesInUse, _hdop, true, DateTime.UtcNow);
                    LatestTelemetry = telemetry;
                    TelemetryUpdated?.Invoke(telemetry);
                }
                else
                {
                    UpdateStatus($"Connected ({portName}) - No Satellite Fix");
                    var emptyTelemetry = new GpsTelemetry(0, 0, _lastValidHeadingTrue, "No Fix", _satellitesInUse, 99.9, false, DateTime.UtcNow);
                    LatestTelemetry = emptyTelemetry;
                    TelemetryUpdated?.Invoke(emptyTelemetry);
                }
            }
        }

        private static bool TryParseRmc(string[] parts, out double lat, out double lon, out double? cog, out double sog)
        {
            lat = 0;
            lon = 0;
            cog = null;
            sog = 0;

            if (parts.Length < 7 || !parts[2].Equals("A", StringComparison.OrdinalIgnoreCase))
                return false;

            if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double rawLat) ||
                !double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double rawLon))
                return false;

            double latDeg = Math.Floor(rawLat / 100.0);
            lat = latDeg + ((rawLat - (latDeg * 100.0)) / 60.0);
            if (parts[4].Equals("S", StringComparison.OrdinalIgnoreCase)) lat = -lat;

            double lonDeg = Math.Floor(rawLon / 100.0);
            lon = lonDeg + ((rawLon - (lonDeg * 100.0)) / 60.0);
            if (parts[6].Equals("W", StringComparison.OrdinalIgnoreCase)) lon = -lon;

            if (parts.Length > 7)
            {
                double.TryParse(parts[7], NumberStyles.Float, CultureInfo.InvariantCulture, out sog);
            }

            if (parts.Length > 8 &&
                double.TryParse(parts[8], NumberStyles.Float, CultureInfo.InvariantCulture, out double parsedCog))
            {
                cog = parsedCog;
            }

            return true;
        }
        private static string CalculateChecksum(string body)
        {
            byte xor = 0;
            foreach (char c in body) xor ^= (byte)c;
            return xor.ToString("X2");
        }
        public void Dispose()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }
        public static string[] GetAvailablePorts()
        {
            return SerialPort.GetPortNames()
                .OrderBy(p => p.Length)
                .ThenBy(p => p, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        public static async Task<string?> AutoDetectGpsPortAsync(int baudRate = 9600, int timeoutMs = 1500)
        {
            string[] ports = GetAvailablePorts();
            if (ports.Length == 0) return null;

            using var cts = new CancellationTokenSource(timeoutMs);

            var probeTasks = ports.Select(portName => Task.Run(async () =>
            {
                try
                {
                    using var port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
                    {
                        ReadTimeout = 500
                    };
                    port.Open();

                    var buffer = new byte[256];
                    string accumulated = string.Empty;

                    while (!cts.Token.IsCancellationRequested)
                    {
                        int bytesRead = await port.BaseStream.ReadAsync(buffer, 0, buffer.Length, cts.Token);
                        if (bytesRead == 0) continue;

                        accumulated += Encoding.ASCII.GetString(buffer, 0, bytesRead);

                        // Look for standard NMEA GPS headers from your dongle
                        if (accumulated.Contains("$GNRMC") ||
                            accumulated.Contains("$GPRMC") ||
                            accumulated.Contains("GPRMC") ||
                            accumulated.Contains("\"GPRMC"))
                        {
                            return portName;
                        }

                        // Prevent unbounded string growth on noisy non-GPS serial devices
                        if (accumulated.Length > 1024)
                        {
                            accumulated = accumulated.Substring(accumulated.Length - 512);
                        }
                    }
                }
                catch
                {
                    // Ignore ports that are busy, access-denied, or non-responsive
                }
                return null;
            }, cts.Token)).ToList();

            while (probeTasks.Count > 0)
            {
                var completed = await Task.WhenAny(probeTasks);
                probeTasks.Remove(completed);

                string? detectedPort = await completed;
                if (!string.IsNullOrEmpty(detectedPort))
                {
                    cts.Cancel(); // Stop probing remaining ports immediately
                    return detectedPort;
                }
            }

            return null;
        }

        public static async Task<(string PortName, int BaudRate)?> AutoDetectGpsPortAndBaudAsync(int timeoutMsPerBaud = 1300, IProgress<int>? baudProgress = null)
        {
            foreach (int baud in CommonGpsBaudRates)
            {
                baudProgress?.Report(baud);

                string? detectedPort = await TopsideGpsListener.AutoDetectGpsPortAsync(baudRate: baud, timeoutMs: timeoutMsPerBaud);
                if (!string.IsNullOrEmpty(detectedPort))
                {
                    return (detectedPort, baud);
                }
            }

            return null;
        }

        private void ForwardNmeaToCpn(string sentence)
        {
            if (!ForwardGpsToOpenCpn)
                return;

            if ((DateTime.UtcNow - _lastGpsForwardUtc).TotalMilliseconds < GpsForwardIntervalMsec)
                return;

            _lastGpsForwardUtc = DateTime.UtcNow;

            try
            {
                byte[] bytes = Encoding.ASCII.GetBytes(sentence + "\r\n");
                _gpsUdpClient.Send(bytes, bytes.Length, OpenCpnIp, OpenCpnPort);
                string endPoint = MessageMonitorForm.CreateEndpoint(source: "", ip: OpenCpnIp, port: OpenCpnPort);
                MessageLogger.Log("TX", "GPS", endPoint, sentence);
            }
            catch
            {
                // ignore UDP errors
            }
        }
    }
}
