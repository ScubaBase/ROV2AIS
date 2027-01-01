using System;
using System.Collections.Generic;
using System.Text;

namespace ROV2AIS
{
    internal abstract class AisRelayBase
    {
        protected CancellationTokenSource? _cts;
        protected Task? _workerTask;
        protected string? _latestRawMessage;
        protected readonly object _lock = new();

        public bool IsRunning => _workerTask != null && !_workerTask.IsCompleted;

        public async Task StopAsync()
        {
            if (_cts == null) return;

            _cts.Cancel();

            if (_workerTask != null)
            {
                try { await _workerTask; }
                catch (OperationCanceledException) { }
            }

            lock (_lock)
            {
                _latestRawMessage = null;
            }

            _cts.Dispose();
            _cts = null;
            _workerTask = null;
        }
    }
}
