using GCTL.Core.Connections;
using GCTL.Core.Metadata;

namespace GCTL.Core.Tests;

public sealed class PlatformMetadataTests
{
    [Fact]
    public void Entity_StoresUtcCreationAndUpdateMetadata()
    {
        var createdAtUtc = new DateTimeOffset(2026, 12, 20, 10, 0, 0, TimeSpan.Zero);
        var entity = new TestEntity(Guid.NewGuid(), createdAtUtc, "  operator  ");

        entity.RecordUpdate(createdAtUtc.AddMinutes(5), " reviewer ");

        Assert.Equal(createdAtUtc, entity.CreatedAtUtc);
        Assert.Equal("operator", entity.CreatedBy);
        Assert.Equal(createdAtUtc.AddMinutes(5), entity.UpdatedAtUtc);
        Assert.Equal("reviewer", entity.UpdatedBy);
    }

    [Fact]
    public void Entity_RejectsNonUtcOrEarlierUpdateTimestamps()
    {
        var createdAtUtc = new DateTimeOffset(2026, 12, 20, 10, 0, 0, TimeSpan.Zero);
        var entity = new TestEntity(Guid.NewGuid(), createdAtUtc);

        Assert.Throws<ArgumentException>(
            () => new TestEntity(
                Guid.NewGuid(),
                new DateTimeOffset(2026, 12, 20, 10, 0, 0, TimeSpan.FromHours(6))));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => entity.RecordUpdate(createdAtUtc.AddSeconds(-1)));
    }

    [Fact]
    public void ConnectionProfile_ContainsEnvironmentAndCredentialReferenceOnly()
    {
        var profile = new ConnectionProfile(
            Guid.NewGuid(),
            "Production SQL",
            DatabaseProvider.SqlServer,
            ConnectionEnvironment.Production,
            "vault://gbal/production/sql");

        Assert.Equal(ConnectionEnvironment.Production, profile.Environment);
        Assert.Equal(DatabaseProvider.SqlServer, profile.Provider);
        Assert.Equal("vault://gbal/production/sql", profile.CredentialReference);
        Assert.DoesNotContain(
            typeof(ConnectionProfile).GetProperties(),
            property => property.Name.Contains("ConnectionString", StringComparison.OrdinalIgnoreCase));
    }

    private sealed class TestEntity(Guid id, DateTimeOffset createdAtUtc, string? createdBy = null)
        : Entity(id, createdAtUtc, createdBy);
}
