using EventMonitoringSystem.Models;

namespace EventMonitoringSystem.Observer
{
    public delegate void MetricEventHandler(MetricEventArgs e);

    public class EventMonitor
    {
        public event MetricEventHandler? OnMetricExceeded;

        public void CheckMetric(string metricName, double value, double threshold)
        {
            Console.WriteLine($"[Monitor]: Checking {metricName} ({value} vs {threshold})");

            if (value > threshold)
            {
                var eventData = new MetricData(metricName, value, threshold, DateTime.Now);
                OnMetricExceeded?.Invoke(new MetricEventArgs(metricName + "_Exceeded", eventData));
            }
        }
    }
}