namespace WalletPlatform.Shared.Infrastructures.Elk.Clients;

public interface IElkClient
{
    Task IndexAsync<TDocument>(
        string index,
        TDocument document,
        CancellationToken cancellationToken = default);

    Task BulkIndexAsync<TDocument>(
        string index,
        IReadOnlyCollection<TDocument> documents,
        CancellationToken cancellationToken = default);
}
