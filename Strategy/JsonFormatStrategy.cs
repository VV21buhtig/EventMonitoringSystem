using System.Text.Json;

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