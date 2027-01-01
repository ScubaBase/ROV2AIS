using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ROV2AIS
{
    internal class SonarViewRelayService : AisRelayBase
    {
        private readonly AisMessageConverter _converter = new();
        //private CancellationTokenSource? _cts;
        //private Task? _workerTask;
        //private string? _latestRawMessage;
        //private readonly object _lock = new();

        // Live topside boat state (updated from GPS / COM6 $GPHDT listener)
        private double _topsideLat;
        private double _topsideLon;
        private double _externalBoatHeadingTrue;
        private bool _hasTopsidePosition;
        private long _messagesSent = 0;
        public long MessagesSent => _messagesSent;
        public event Action<long>? MessageSent;

        //public bool IsRunning => _workerTask != null && !_workerTask.IsCompleted;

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

        public void Start(string listenIp, int listenPortX, string targetIp, int targetPortY, uint rovMmsi, RelaySettings settings)
        {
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

        //public async Task StopAsync()
        //{
        //    if (_cts == null) return;

        //    _cts.Cancel();

        //    if (_workerTask != null)
        //    {
        //        try { await _workerTask; }
        //        catch (OperationCanceledException) { }
        //    }

        //    lock (_lock) { _latestRawMessage = null; }
        //    _cts.Dispose();
        //    _cts = null;
        //    _workerTask = null;
        //}

        private async Task RunRelayAsync(UdpClient receiver, string targetIp, int targetPortY, uint rovMmsi, RelaySettings settings, CancellationToken token)
        {
            using (receiver)
            {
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
                                    AisRelayCommon.VerifyNmeaChecksum(line))
                                {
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
                           string? aivdmSentence = _converter.ConvertToAivdm(messageToProcess, rovMmsi, hasBoatPos, boatLat, boatLon, boatHeading);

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
                    // Ensure the receiver has finished before disposing of the UDP socket.
                    await receiveTask;
                }
            }
        }
    }
}