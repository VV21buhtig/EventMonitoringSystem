using EventMonitoringSystem.Models;
using EventMonitoringSystem.Strategy;

namespace EventMonitoringSystem.TemplateMethod
{
    public abstract class EventHandlerBase
    {
        protected IFormatStrategy _formatStrategy;

        protected EventHandlerBase(IFormatStrategy strategy)
        {
            _formatStrategy = strategy;
        }

        public void SetStrategy(IFormatStrategy strategy)
        {
            _formatStrategy = strategy;
        }

        public void ProcessEvent(MetricEventArgs e)
        {
            var message = FormatMessage(e.EventType, e.Data);
            SendMessage(message);
            LogResult();
        }

        protected abstract string FormatMessage(string type, MetricData data);
        protected abstract void SendMessage(string message);
        protected virtual void LogResult()
        {
            Console.WriteLine("[Log] Обработка завершена");
        }
    }
}