using System;
using System.Threading;
using System.Threading.Tasks;

// Replaces ITelemetrySimulator interface
namespace EquipmentDiagnostics.Core
{
    public interface ITelemetrySimulator
    {
        event EventHandler<TelemetryPoint>? TelemetryGenerated;
        void Start();
        void Stop();
    }

    public class TelemetrySimulator : ITelemetrySimulator
    {
        private CancellationTokenSource? _cts;
        private readonly Random _random = new();

        public event EventHandler<TelemetryPoint>? TelemetryGenerated;

        public void Start()
        {
            if (_cts != null) return;
            _cts = new CancellationTokenSource();
            _ = RunSimulationLoop(_cts.Token);
        }

        public void Stop()
        {
            _cts?.Cancel();
            _cts = null;
        }

        private async Task RunSimulationLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                GeneratePoint(TelemetryType.RPM, 1000, 9000);
                GeneratePoint(TelemetryType.Temperature, 60, 150);
                GeneratePoint(TelemetryType.Pressure, 10, 50);

                try
                {
                    await Task.Delay(100, token); // 100ms interval
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }

        private void GeneratePoint(TelemetryType type, double min, double max)
        {
            var value = min + (_random.NextDouble() * (max - min));
            // Add some noise or spikes occasionally
            if (_random.Next(0, 100) > 95) value *= 1.2; // Spike

            var point = new TelemetryPoint(type.ToString(), value, DateTime.UtcNow, type);
            TelemetryGenerated?.Invoke(this, point);
        }
    }
}
