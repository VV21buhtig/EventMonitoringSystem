# EventMonitoringSystem - Документация по проекту

## Содержание
1. [EventMonitoringSystem.csproj](#eventmonitoringsystemcsproj)
2. [Program.cs](#programcs)
3. [Models](#models)
   1. [MetricData.cs](#metricdatacs)
   2. [MetricEventArgs.cs](#metriceventargscs)
4. [Observer](#observer)
   1. [EventMonitor.cs](#eventmonitorcs)
5. [Strategy](#strategy)
   1. [HtmlFormatStrategy.cs](#htmlformatstrategycs)
   2. [IFormatStrategy.cs](#iformatstrategycs)
   3. [JsonFormatStrategy.cs](#jsonformatstrategycs)
   4. [TextFormatStrategy.cs](#textformatstrategycs)
6. [Templatemethod](#templatemethod)
   1. [ConsoleHandler.cs](#consolehandlercs)
   2. [EventHandlerBase.cs](#eventhandlerbasecs)
   3. [FileHandler.cs](#filehandlercs)

## FILE 1: EventMonitoringSystem.csproj

<a id='eventmonitoringsystemcsproj'></a>

```xml
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

---

## FILE 2: MetricData.cs

<a id='metricdatacs'></a>

```csharp
﻿namespace EventMonitoringSystem.Models
{
    public class MetricData
    {
        public string MetricName { get; }
        public double Value { get; }
        public double Threshold { get; }
        public DateTime Timestamp { get; }

        public MetricData(string metricName, double value, double threshold, DateTime timestamp)
        {
            MetricName = metricName ?? throw new ArgumentNullException(nameof(metricName));
            Value = value;
            Threshold = threshold;
            Timestamp = timestamp;
        }

        public override string ToString()
        {
            return $"Metric: {MetricName}, Value: {Value} (Threshold: {Threshold})";
        }
    }
}
```

---

## FILE 3: MetricEventArgs.cs

<a id='metriceventargscs'></a>

```csharp
﻿using EventMonitoringSystem.Models;

namespace EventMonitoringSystem.Models
{
    public class MetricEventArgs : EventArgs
    {
        public string EventType { get; }
        public MetricData Data { get; }

        public MetricEventArgs(string eventType, MetricData data)
        {
            EventType = eventType ?? throw new ArgumentNullException(nameof(eventType));
            Data = data ?? throw new ArgumentNullException(nameof(data));
        }
    }
}
```

---

## FILE 4: EventMonitor.cs

<a id='eventmonitorcs'></a>

```csharp
﻿using EventMonitoringSystem.Models;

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
```

---

## FILE 5: Program.cs

<a id='programcs'></a>

```csharp
﻿using EventMonitoringSystem.Models;
using EventMonitoringSystem.Observer;
using EventMonitoringSystem.Strategy;
using EventMonitoringSystem.TemplateMethod;

namespace EventMonitoringSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Лабораторная работа №7. Поведенческие паттерны ===\n");

            var monitor = new EventMonitor();

            var consoleTextHandler = new ConsoleHandler(new TextFormatStrategy());
            var consoleJsonHandler = new ConsoleHandler(new JsonFormatStrategy());
            var fileHtmlHandler = new FileHandler(new HtmlFormatStrategy(), "alerts.html");

            monitor.OnMetricExceeded += consoleTextHandler.ProcessEvent;
            monitor.OnMetricExceeded += consoleJsonHandler.ProcessEvent;
            monitor.OnMetricExceeded += fileHtmlHandler.ProcessEvent;

            Console.WriteLine("--- Симуляция событий мониторинга ---\n");

            monitor.CheckMetric("CPU_Load", 45.5, 80.0);
            monitor.CheckMetric("Memory_Usage", 92.3, 85.0);
            monitor.CheckMetric("Network_Traffic", 150.0, 100.0);
            monitor.CheckMetric("CPU_Load", 75.0, 80.0);

            Console.WriteLine("\n--- Демонстрация смены стратегии ---\n");

            consoleTextHandler.SetStrategy(new HtmlFormatStrategy());
            monitor.CheckMetric("Disk_Usage", 98.0, 90.0);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
```

---

## FILE 6: HtmlFormatStrategy.cs

<a id='htmlformatstrategycs'></a>

```csharp
﻿namespace EventMonitoringSystem.Strategy
{
    public class HtmlFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime timestamp)
        {
            return $"<div class=\"alert\"><span class=\"time\">{timestamp:yyyy-MM-dd HH:mm:ss}</span><p>{message}</p></div>";
        }
    }
}
```

---

## FILE 7: IFormatStrategy.cs

<a id='iformatstrategycs'></a>

```csharp
﻿namespace EventMonitoringSystem.Strategy
{
    public interface IFormatStrategy
    {
        string Format(string message, DateTime timestamp);
    }
}
```

---

## FILE 8: JsonFormatStrategy.cs

<a id='jsonformatstrategycs'></a>

```csharp
﻿using System.Text.Json;

namespace EventMonitoringSystem.Strategy
{
    public class JsonFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime timestamp)
        {
            var obj = new
            {
                timestamp = timestamp.ToString("O"),
                message = message
            };
            return JsonSerializer.Serialize(obj);
        }
    }
}
```

---

## FILE 9: TextFormatStrategy.cs

<a id='textformatstrategycs'></a>

```csharp
﻿namespace EventMonitoringSystem.Strategy
{
    public class TextFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime timestamp)
        {
            return $"[{timestamp:yyyy-MM-dd HH:mm:ss}] {message}";
        }
    }
}
```

---

## FILE 10: ConsoleHandler.cs

<a id='consolehandlercs'></a>

```csharp
﻿using EventMonitoringSystem.Models;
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
```

---

## FILE 11: EventHandlerBase.cs

<a id='eventhandlerbasecs'></a>

```csharp
﻿using EventMonitoringSystem.Models;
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
```

---

## FILE 12: FileHandler.cs

<a id='filehandlercs'></a>

```csharp
﻿using EventMonitoringSystem.Models;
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
```

---

