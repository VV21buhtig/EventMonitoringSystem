namespace EventMonitoringSystem.Strategy
{
    public interface IFormatStrategy
    {
        string Format(string message, DateTime timestamp);
    }
}