using System;

namespace EquipmentDiagnostics.Core
{
    public enum AlertSeverity
    {
        Info,
        Warning,
        Critical
    }

    public record Alert(string Message, AlertSeverity Severity, DateTime Timestamp, TelemetryPoint SourcePoint);

    public class AlertEngine
    {
        // Hardcoded thresholds for this task, could be configurable
        public Alert? Evaluate(TelemetryPoint point)
        {
            return point.Type switch
            {
                TelemetryType.RPM => CheckThresholds(point, 8000, 8500),
                TelemetryType.Temperature => CheckThresholds(point, 120, 140),
                TelemetryType.Pressure => CheckThresholds(point, 40, 45),
                _ => null
            };
        }

        private Alert? CheckThresholds(TelemetryPoint point, double warningInfo, double criticalInfo)
        {
            if (point.Value >= criticalInfo)
            {
                return new Alert($"{point.Type} Critical: {point.Value:F2}", AlertSeverity.Critical, DateTime.UtcNow, point);
            }
            if (point.Value >= warningInfo)
            {
                return new Alert($"{point.Type} Warning: {point.Value:F2}", AlertSeverity.Warning, DateTime.UtcNow, point);
            }
            return null;
        }
    }
}
