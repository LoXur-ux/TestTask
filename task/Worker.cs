using TestTask.Application.Interfaces;

namespace task;

public class Worker : BackgroundService
{
    private readonly int _hour;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<Worker> _logger;
    private readonly TimeZoneInfo _timeZone;

    public Worker(IServiceScopeFactory scopeFactory, IConfiguration configuration, ILogger<Worker> logger)
    {
        _scopeFactory = scopeFactory;
        _hour = configuration.GetValue<int>("WorkerStartHour");
        _timeZone = TimeZoneInfo.TryFindSystemTimeZoneById("Russian Standard Time", out var timeZone)
            ? timeZone
            : TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");

        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Worker запущен");
        try
        {
            // Так как сервис создается синглтоном, необходимо внутри него создавать скоуп.
            using var scope = _scopeFactory.CreateScope();
            var officeService = scope.ServiceProvider.GetRequiredService<IOfficeService>();

            while (!cancellationToken.IsCancellationRequested)
            {
                await WaitToNextRun(cancellationToken);
                await officeService.UpdateOffices(cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Worker остановлен");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при выполнении работы Worker");
        }
    }

    private async Task WaitToNextRun(CancellationToken cancellationToken)
    {
        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _timeZone);
        var nextRun = now.Date.AddHours(_hour);
        if (now > nextRun)
        {
            // Перенос на день.
            nextRun = nextRun.AddDays(1);
        }

        var delay = nextRun - now;

        await Task.Delay(delay, cancellationToken);
    }
}
