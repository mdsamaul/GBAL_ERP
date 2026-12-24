namespace GCTL.Core.Connections;

public sealed record ConnectionProfile
{
    public ConnectionProfile(
        Guid id,
        string name,
        DatabaseProvider provider,
        ConnectionEnvironment environment,
        string credentialReference,
        bool isEnabled = true)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Connection profile ID cannot be empty.", nameof(id));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(credentialReference);

        if (!Enum.IsDefined(provider))
        {
            throw new ArgumentOutOfRangeException(nameof(provider));
        }

        if (!Enum.IsDefined(environment))
        {
            throw new ArgumentOutOfRangeException(nameof(environment));
        }

        Id = id;
        Name = name.Trim();
        Provider = provider;
        Environment = environment;
        CredentialReference = credentialReference.Trim();
        IsEnabled = isEnabled;
    }

    public Guid Id { get; }
    public string Name { get; }
    public DatabaseProvider Provider { get; }
    public ConnectionEnvironment Environment { get; }
    public string CredentialReference { get; }
    public bool IsEnabled { get; }
}
