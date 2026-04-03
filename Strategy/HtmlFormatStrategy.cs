namespace EventMonitoringSystem.Strategy
{
    public class HtmlFormatStrategy : IFormatStrategy
    {
        public string Format(string message, DateTime timestamp)
        {
            return $"<div class=\"alert\"><span class=\"time\">{timestamp:yyyy-MM-dd HH:mm:ss}</span><p>{message}</p></div>";
        }
    }
}