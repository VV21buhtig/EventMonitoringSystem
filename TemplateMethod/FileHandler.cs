using EventMonitoringSystem.Models;
using EventMonitoringSystem.Strategy;

namespace EventMonitoringSystem.TemplateMethod
{
    public class FileHandler : EventHandlerBase
    {
        private string _filePath;

        public FileHandler(IFormatStrategy strategy, string filePath) : base(strategy)
        {
            _filePath = filePath;
        }

        protected override string FormatMessage(string type, MetricData data)
        {
            return _formatStrategy.Format($"[{type}] {data.MetricName}: {data.Value} превышено (порог: {data.Threshold})", data.Timestamp);
        }

        protected override void SendMessage(string message)
        {
            try
            {
                File.AppendAllText(_filePath, message + Environment.NewLine);
                Console.WriteLine($"[File] Записано в {_filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[File] Ошибка записи: {ex.Message}");
            }
        }

        protected override void LogResult()
        {
            Console.WriteLine("[File] Уведомление сохранено в файл");
        }
    }
}