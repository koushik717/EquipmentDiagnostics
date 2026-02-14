using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace EquipmentDiagnostics.Core
{
    public interface ITelemetryIngestionService
    {
        event EventHandler<TelemetryPoint>? PointProcessed;
        event EventHandler<Alert>? AlertRaised;
        void Start();
        void Stop();
        IEnumerable<TelemetryPoint> GetSnapshot(int count);
    }

    public class TelemetryIngestionService : ITelemetryIngestionService
    {
        private readonly ITelemetrySimulator _simulator;
        private readonly AlertEngine _alertEngine;
        private readonly Channel<TelemetryPoint> _channel;
        private readonly ConcurrentQueue<TelemetryPoint> _historyBuffer;
        private const int MaxHistory = 1000;
        private CancellationTokenSource? _cts;

        public event EventHandler<TelemetryPoint>? PointProcessed;
        public event EventHandler<Alert>? AlertRaised;

        public TelemetryIngestionService(ITelemetrySimulator simulator)
        {
            _simulator = simulator;
            _alertEngine = new AlertEngine();
            _channel = Channel.CreateUnbounded<TelemetryPoint>();
            _historyBuffer = new ConcurrentQueue<TelemetryPoint>();
        }

        public void Start()
        {
            if (_cts != null) return;
            _cts = new CancellationTokenSource();
            
            _simulator.TelemetryGenerated += OnTelemetryGenerated;
            _simulator.Start();
            
            _ = ProcessChannelLoop(_cts.Token);
        }

        public void Stop()
        {
            _simulator.Stop();
            _simulator.TelemetryGenerated -= OnTelemetryGenerated;
            _cts?.Cancel();
            _cts = null;
        }

        private void OnTelemetryGenerated(object? sender, TelemetryPoint point)
        {
            _channel.Writer.TryWrite(point);
        }

        private async Task ProcessChannelLoop(CancellationToken token)
        {
            try
            {
                while (await _channel.Reader.WaitToReadAsync(token))
                {
                    while (_channel.Reader.TryRead(out var point))
                    {
                        // 1. Buffer for history
                        _historyBuffer.Enqueue(point);
                        while (_historyBuffer.Count > MaxHistory) _historyBuffer.TryDequeue(out _);

                        // 2. Alert Analysis
                        var alert = _alertEngine.Evaluate(point);
                        if (alert != null)
                        {
                            AlertRaised?.Invoke(this, alert);
                        }

                        // 3. Notify UI
                        PointProcessed?.Invoke(this, point);
                    }
                }
            }
            catch (OperationCanceledException) { }
        }

        public IEnumerable<TelemetryPoint> GetSnapshot(int count)
        {
            return _historyBuffer.ToArray().TakeLast(count);
        }
    }
}
