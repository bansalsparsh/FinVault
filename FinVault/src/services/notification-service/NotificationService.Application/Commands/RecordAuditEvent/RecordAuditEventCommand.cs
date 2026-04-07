using MediatR;

namespace NotificationService.Application.Commands.RecordAuditEvent;

public record RecordAuditEventCommand(
    string EventName,
    string SourceService,
    Guid? UserId,
    string? EntityType,
    Guid? EntityId,
    string Action,
    bool IsSuccess,
    Guid? CorrelationId
) : IRequest<Unit>;