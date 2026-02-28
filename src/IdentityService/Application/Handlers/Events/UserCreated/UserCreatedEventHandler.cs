using System.Text.Json;
using WalletPlatform.IdentityService.Contracts.Events;
using WalletPlatform.Shared.Handlers.Events;
using WalletPlatform.Shared.Infrastructures.Outbox;

namespace WalletPlatform.IdentityService.Application.Handlers.Events.UserCreated;

/// <summary>
/// Маппит доменное событие в контрактное IntegrationEvent и пишет в Outbox (Type = TopicName контракта).
/// </summary>
public sealed class UserCreatedEventHandler : IEventHandler<UserCreatedEvent>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly Lazy<IOutboxRepository> _outboxRepository;

    public UserCreatedEventHandler(Lazy<IOutboxRepository> outboxRepository)
    {
        _outboxRepository = outboxRepository;
    }

    /// <inheritdoc />
    public async Task Handle(UserCreatedEvent notification, CancellationToken cancellationToken)
    {
        var integrationEvent = new UserCreatedIntegrationEvent
        {
            EventId = notification.EventId,
            OccurredAtUtc = notification.OccurredAtUtc,
            CorrelationId = notification.CorrelationId,
            UserId = notification.UserId,
            Email = notification.Email,
            RoleId = notification.RoleId,
            FirstName = notification.FirstName,
            LastName = notification.LastName,
            Nickname = notification.Nickname,
            DateOfBirth = notification.DateOfBirth,
            Sex = notification.Sex,
            Subscribe = notification.Subscribe,
            Patronymic = notification.Patronymic,
            HasPatronymic = notification.HasPatronymic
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
