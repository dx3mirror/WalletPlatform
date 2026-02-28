using System.Text.Json;
using WalletPlatform.IdentityService.Contracts.Events;
using WalletPlatform.Shared.Handlers.Events;
using WalletPlatform.Shared.Infrastructures.Outbox;

namespace WalletPlatform.IdentityService.Application.Handlers.Events.UserLoggedIn;

/// <summary>
/// Маппит доменное событие в контрактное IntegrationEvent и пишет в Outbox (Type = TopicName контракта).
/// </summary>
public sealed class UserLoggedInEventHandler : IEventHandler<UserLoggedInEvent>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly Lazy<IOutboxRepository> _outboxRepository;

    public UserLoggedInEventHandler(Lazy<IOutboxRepository> outboxRepository)
    {
        _outboxRepository = outboxRepository;
    }

    /// <inheritdoc />
    public async Task Handle(UserLoggedInEvent notification, CancellationToken cancellationToken)
    {
        var integrationEvent = new UserLoggedInIntegrationEvent
        {
            EventId = notification.EventId,
            OccurredAtUtc = notification.OccurredAtUtc,
            CorrelationId = notification.CorrelationId,
            UserId = notification.UserId,
            Email = notification.Email
        };

        var message = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = integrationEvent.TopicName,
            AggregateId = notification.UserId,
            AggregateType = "User",
            Payload = JsonSerializer.Serialize(integrationEvent, JsonOptions),
            CorrelationId = integrationEvent.CorrelationId,
            OccurredAtUtc = notification.OccurredAtUtc,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        await _outboxRepository.Value.Add(message, cancellationToken);
    }
}
