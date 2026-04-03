using EventMonitoringSystem.Models;
using EventMonitoringSystem.Observer;
using EventMonitoringSystem.Strategy;
using EventMonitoringSystem.TemplateMethod;

namespace EventMonitoringSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Лабораторная работа 6.\n");

            var monitor = new EventMonitor();

            var consoleTextHandler = new ConsoleHandler(new TextFormatStrategy());
            var consoleJsonHandler = new ConsoleHandler(new JsonFormatStrategy());
            var fileHtmlHandler = new FileHandler(new HtmlFormatStrategy(), "alerts.html");

            monitor.OnMetricExceeded += consoleTextHandler.ProcessEvent;
            monitor.OnMetricExceeded += consoleJsonHandler.ProcessEvent;
            monitor.OnMetricExceeded += fileHtmlHandler.ProcessEvent;

            Console.WriteLine("Симуляция событий мониторинга\n");

            monitor.CheckMetric("CPU_Load", 45.5, 80.0);
            monitor.CheckMetric("Memory_Usage", 92.3, 85.0);
            monitor.CheckMetric("Network_Traffic", 150.0, 100.0);
            monitor.CheckMetric("CPU_Load", 75.0, 80.0);

            Console.WriteLine("\nДемонстрация смены стратегии\n");

            consoleTextHandler.SetStrategy(new HtmlFormatStrategy());
            monitor.CheckMetric("Disk_Usage", 98.0, 90.0);
        }
    }
}