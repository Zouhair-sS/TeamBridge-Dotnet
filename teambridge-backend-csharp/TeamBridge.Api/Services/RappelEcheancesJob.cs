namespace TeamBridge.Api.Services;

public class RappelEcheancesJob(IServiceScopeFactory scopeFactory, ILogger<RappelEcheancesJob> logger) : BackgroundService
{
    private static readonly TimeSpan HeureExecution = TimeSpan.FromHours(9);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(DelaiAvantProchaineExecution(DateTime.Now), stoppingToken);

            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
                var nombre = await notifications.SendRappelEcheancesAsync();
                logger.LogInformation("{Nombre} rappel(s) d'échéance envoyé(s)", nombre);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Échec de l'envoi des rappels d'échéance");
            }
        }
    }

    private static TimeSpan DelaiAvantProchaineExecution(DateTime maintenant)
    {
        var prochaine = maintenant.Date.Add(HeureExecution);

        if (prochaine <= maintenant)
        {
            prochaine = prochaine.AddDays(1);
        }

        return prochaine - maintenant;
    }
}
