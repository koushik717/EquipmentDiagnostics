using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace EquipmentDiagnostics.Core
{
    public class SnapshotManager
    {
        public async Task SaveSnapshotAsync(string filePath, IEnumerable<TelemetryPoint> history, IEnumerable<Alert> recentAlerts)
        {
            var snapshot = new
            {
                Timestamp = DateTime.UtcNow,
                Alerts = recentAlerts,
                TelemetryHistory = history
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(snapshot, options);
            
            await File.WriteAllTextAsync(filePath, json);
        }
    }
}
