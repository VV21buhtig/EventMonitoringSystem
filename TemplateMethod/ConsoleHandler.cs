using EventMonitoringSystem.Models;
using EventMonitoringSystem.Strategy;

namespace EventMonitoringSystem.TemplateMethod
{
    public class ConsoleHandler : EventHandlerBase
    {
        public ConsoleHandler(IFormatStrategy strategy) : base(strategy) { }

        protected override string FormatMessage(string type, MetricData data)
        {
            return _formatStrategy.Format($"[{type}] {data.MetricName}: {data.Value} превышено (порог: {data.Threshold})", data.Timestamp);
        }

        protected override void SendMessage(string message)
        {
            Console.WriteLine($"[Console] {message}");
        }

        protected override void LogResult()
        {
            Console.WriteLine("[Console] Уведомление отправлено в консоль");
        }
    }
}