using System;

namespace ROV2AIS
{
    public static class MessageLogger
    {
        public static event Action<LogEntry>? MessageLogged;

        public static void Log(string direction, string source, string endpoint, string message)
        {
            MessageLogged?.Invoke(new LogEntry { Timestamp = DateTime.Now, Direction = direction, Source = source, Endpoint = endpoint, Message = message });
        }
    }
}