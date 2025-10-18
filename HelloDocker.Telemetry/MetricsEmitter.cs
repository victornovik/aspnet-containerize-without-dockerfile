namespace HelloDocker.Telemetry;

public static class MetricsEmitter
{
    public static void Count(string metricName)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Counting metric: {metricName}");
        Console.ResetColor();
    }
}