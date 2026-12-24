using System;

namespace ROV2AIS
{
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }

        public string Direction { get; set; } = "";

        public string Source { get; set; } = "";

        public string Endpoint { get; set; } = "";

        public string Message { get; set; } = "";
    }
}