using Microsoft.EntityFrameworkCore;
using MySqlConnector;
namespace UniChristBackend.Data;

// Pomelo may wrap provider exceptions in InvalidOperationException. Do not
// retry connectivity or ambiguous commit failures: only explicit lock errors.
internal static class MySqlWriteConflict
{
    internal static bool IsLockConflict(Exception error)
    {
        for(Exception? e=error;e!=null;e=e.InnerException)
            if(e is MySqlException mysql && mysql.Number is 1205 or 1213)
                return true;
        return false;
    }

    // Each attempt owns and disposes its transaction before retrying.
    internal static async Task<T> RetryAsync<T>(UniChristDbContext db,Func<Task<T>> attempt,T failure,CancellationToken ct)
    {
        const int maxAttempts=4;
        for(int i=0;i<maxAttempts;i++)
        {
            ct.ThrowIfCancellationRequested();
            try { return await attempt(); }
            catch(Exception ex) when(IsLockConflict(ex))
            {
                db.ChangeTracker.Clear();
                if(i==maxAttempts-1)return failure;
                await Task.Delay(25*(1<<i)+Random.Shared.Next(10,40),ct);
            }
            catch(Exception ex) when(ex is DbUpdateException or MySqlException)
            {
                db.ChangeTracker.Clear();
                return failure;
            }
        }
        return failure;
    }
}
