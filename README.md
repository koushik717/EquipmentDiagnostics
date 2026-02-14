# Equipment Diagnostics Dashboard

A high-performance Windows desktop diagnostics dashboard built with C#/.NET 8 and WPF.

## Features
- **Real-time Monitoring**: Simulates and displays RPM, Temperature, and Pressure data.
- **Alerting System**: Visual logs for critical/warning thresholds.
- **High-Performance Ingestion**: Uses `System.Threading.Channels` for producer-consumer telemetry processing.
- **Snapshots**: Export incident data (last 100 readings + alerts) to JSON.

## Prerequisites
- .NET 8.0 SDK (or later)
- Windows OS (for WPF support)

## Getting Started

1. **Install .NET SDK**:
   Download and install from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download).

2. **Build the Solution**:
   ```bash
   dotnet build
   ```

3. **Run the Application**:
   ```bash
   dotnet run --project EquipmentDiagnostics.Desktop
   ```

## Architecture
- **EquipmentDiagnostics.Core**:
  - `TelemetrySimulator`: Generates random data with noise/spikes.
  - `AlertEngine`: Evaluates thresholds.
  - `TelemetryIngestionService`: Buffered producer-consumer service.
- **EquipmentDiagnostics.Desktop**:
  - MVVM Architecture.
  - `MainViewModel`: Binds UI to the Core services.

## Troubleshooting Playbook
### Application crashes on startup
- Ensure you are running on Windows. WPF is not supported on macOS/Linux.
- Verify .NET 8 Runtime is installed.

### No data appearing
- Click "Start Simulation" button.
- Check logs for any exceptions.

### High CPU usage
- The simulator runs every 100ms. If CPU is high, check if `TelemetryIngestionService` buffer is overflowing (it allows unbounded channel but limits history to 1000 items).
