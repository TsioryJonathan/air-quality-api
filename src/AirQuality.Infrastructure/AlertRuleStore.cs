using AirQuality.Application;
using AirQuality.Application.Abstractions;
using AirQuality.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AirQuality.Infrastructure;

internal sealed class AlertRuleStore(AirQualityDbContext db) : IAlertRuleStore
{
    public async Task<IReadOnlyList<AlertRule>> ListAsync(CancellationToken ct) =>
        await db.AlertRules.AsNoTracking().OrderBy(r => r.Id).ToListAsync(ct);

    public Task<bool> ExistsAsync(int cityId, Pollutant pollutant, double threshold, CancellationToken ct) =>
        db.AlertRules.AnyAsync(r => r.CityId == cityId && r.Pollutant == pollutant && r.Threshold == threshold, ct);

    public async Task AddAsync(AlertRule rule, CancellationToken ct)
    {
        db.AlertRules.Add(rule);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Lost a race with a concurrent identical insert.
            db.Entry(rule).State = EntityState.Detached;
            throw new ConflictException($"An identical {rule.Pollutant} rule already exists for city {rule.CityId}.");
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct) =>
        await db.AlertRules.Where(r => r.Id == id).ExecuteDeleteAsync(ct) > 0;
}
