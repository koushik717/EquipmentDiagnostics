using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using EquipmentDiagnostics.Core;

namespace EquipmentDiagnostics.Desktop
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ITelemetryIngestionService _ingestionService;
        private readonly SnapshotManager _snapshotManager;
        private double _rpm;
        private double _temperature;
        private double _pressure;
        private string _statusMessage = "Ready";

        public ObservableCollection<Alert> Alerts { get; } = new();

        public double RPM
        {
            get => _rpm;
            set { _rpm = value; OnPropertyChanged(); }
        }

        public double Temperature
        {
            get => _temperature;
            set { _temperature = value; OnPropertyChanged(); }
        }

        public double Pressure
        {
            get => _pressure;
            set { _pressure = value; OnPropertyChanged(); }
        }
        
        public string StatusMessage
        {
             get => _statusMessage;
             set { _statusMessage = value; OnPropertyChanged(); }
        }

        public ICommand StartCommand { get; }
        public ICommand StopCommand { get; }
        public ICommand ExportCommand { get; }

        public MainViewModel()
        {
            // Dependency Injection would be better, but manual composition for simplicity here
            var simulator = new TelemetrySimulator();
            _ingestionService = new TelemetryIngestionService(simulator);
            _snapshotManager = new SnapshotManager();

            _ingestionService.PointProcessed += OnPointProcessed;
            _ingestionService.AlertRaised += OnAlertRaised;

            StartCommand = new RelayCommand(_ => _ingestionService.Start());
            StopCommand = new RelayCommand(_ => _ingestionService.Stop());
            ExportCommand = new RelayCommand(async _ => await ExportSnapshot());
        }

        private void OnPointProcessed(object? sender, TelemetryPoint point)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                switch (point.Type)
                {
                    case TelemetryType.RPM: RPM = point.Value; break;
                    case TelemetryType.Temperature: Temperature = point.Value; break;
                    case TelemetryType.Pressure: Pressure = point.Value; break;
                }
            });
        }

        private void OnAlertRaised(object? sender, Alert alert)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                Alerts.Insert(0, alert);
                if (Alerts.Count > 50) Alerts.RemoveAt(Alerts.Count - 1);
            });
        }

        private async System.Threading.Tasks.Task ExportSnapshot()
        {
            try
            {
                var filename = $"snapshot_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                var history = _ingestionService.GetSnapshot(100);
                await _snapshotManager.SaveSnapshotAsync(filename, history, Alerts);
                StatusMessage = $"Snapshot saved to {filename}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error saving snapshot: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
