namespace GCTL.Core.Connections;

public interface IConnectionProfileStore
{
    Task<ConnectionProfile?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ConnectionProfile>> ListAsync(
        ConnectionEnvironment environment,
        CancellationToken cancellationToken = default);
}
