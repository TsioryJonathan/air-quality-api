using AirQuality.Domain;

namespace AirQuality.Application.Abstractions;

public interface IAlertRuleStore
{
    Task<IReadOnlyList<AlertRule>> ListAsync(CancellationToken ct);
    Task<bool> ExistsAsync(int cityId, Pollutant pollutant, double threshold, CancellationToken ct);
    /// <summary>Throws <see cref="ConflictException"/> if an identical rule already exists.</summary>
    Task AddAsync(AlertRule rule, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
