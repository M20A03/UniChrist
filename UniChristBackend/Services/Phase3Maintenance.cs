using Microsoft.EntityFrameworkCore;
using UniChristBackend.Data;
namespace UniChristBackend.Services;

// Application-owned, bounded maintenance. Deduplication survives restarts and multiple instances.
public sealed class Phase3Maintenance(UniChristDbContext db)
{
    public Task<int> CreateDueRemindersAsync(DateOnly today,CancellationToken ct)
    {
        var day=today.ToDateTime(TimeOnly.MinValue);
        var end=day.AddDays(3);
        return db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO phase3_notifications (UserId,Kind,Message,Path,DedupKey,CreatedAt,ReadAt)
            SELECT l.StudentId,'LIBRARY_DUE',
                   CASE WHEN l.DueDate < {day} THEN 'A library loan is overdue.' ELSE 'A library loan is due within three days.' END,
                   '/student/library',
                   CONCAT('loan:',l.Id,':',DATE_FORMAT(l.DueDate,'%Y-%m-%d'),':',IF(l.DueDate < {day},'overdue','soon')),
                   UTC_TIMESTAMP(6),NULL
            FROM phase2_library_requests l
            INNER JOIN users u ON u.user_id=l.StudentId AND u.is_active=1
            LEFT JOIN phase3_notifications n ON n.UserId=l.StudentId
                AND n.DedupKey=CONCAT('loan:',l.Id,':',DATE_FORMAT(l.DueDate,'%Y-%m-%d'),':',IF(l.DueDate < {day},'overdue','soon'))
            WHERE l.Status='ISSUED' AND l.DueDate IS NOT NULL AND l.DueDate <= {end} AND n.Id IS NULL
            ORDER BY l.Id LIMIT 200
            ON DUPLICATE KEY UPDATE ReadAt=phase3_notifications.ReadAt
            """,ct);
    }
}
public sealed class Phase3MaintenanceWorker(IServiceScopeFactory scopes,ILogger<Phase3MaintenanceWorker> logger):BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer=new PeriodicTimer(TimeSpan.FromMinutes(15));
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(30),stoppingToken);
            do
            {
                try
                {
                    using var scope=scopes.CreateScope();
                    var maintenance=scope.ServiceProvider.GetRequiredService<Phase3Maintenance>();
                    await maintenance.CreateDueRemindersAsync(DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(330)),stoppingToken);
                }
                catch(Exception ex) when(!stoppingToken.IsCancellationRequested){logger.LogWarning("Library reminder maintenance failed: {ErrorType}",ex.GetType().Name);}
                try
                {
                    using var scope=scopes.CreateScope();
                    await scope.ServiceProvider.GetRequiredService<ProjectDocumentService>().CleanupAsync(stoppingToken);
                }
                catch(Exception ex) when(!stoppingToken.IsCancellationRequested){logger.LogWarning("Print cleanup maintenance failed: {ErrorType}",ex.GetType().Name);}
            }while(await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch(OperationCanceledException) when(stoppingToken.IsCancellationRequested){}
    }
}
