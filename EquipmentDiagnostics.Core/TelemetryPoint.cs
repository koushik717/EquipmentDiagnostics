using System;

namespace EquipmentDiagnostics.Core
{
    public enum TelemetryType
    {
        Temperature,
        Pressure,
        RPM
    }

    public record TelemetryPoint(string SensorId, double Value, DateTime Timestamp, TelemetryType Type);
}
