using Serilog;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.File("logs/health-.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        var process = Process.GetCurrentProcess();
        var lastTotalProcessorTime = process.TotalProcessorTime;
        var lastTime = DateTime.UtcNow;
        var processorCount = Environment.ProcessorCount;

        Log.Information("Starting health logger. Press Ctrl+C to exit.");

        while (true)
        {
            var now = DateTime.UtcNow;
            process.Refresh();

            // Memory (in bytes)
            var memoryUsed = GC.GetTotalMemory(false); // managed heap
            var workingSet = process.WorkingSet64; // total RAM for process

            // CPU: compute percent used by process since last check
            var totalProcTime = process.TotalProcessorTime;
            var cpuUsedMs = (totalProcTime - lastTotalProcessorTime).TotalMilliseconds;
            var intervalMs = (now - lastTime).TotalMilliseconds;
            var cpuPercentage = 0.0;
            if (intervalMs > 0)
                cpuPercentage = (cpuUsedMs / intervalMs) / processorCount * 100.0;

            lastTotalProcessorTime = totalProcTime;
            lastTime = now;

            var logObj = new
            {
                Time = now.ToString("o"),
                CpuPercent = Math.Round(cpuPercentage, 2),
                ManagedMemoryBytes = memoryUsed,
                ProcessWorkingSetBytes = workingSet
            };

            Log.Information("{@LogObj}", logObj);

            Thread.Sleep(TimeSpan.FromSeconds(10));
        }
    }
}