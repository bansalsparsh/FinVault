using MediatR;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Application.Commands.RecordAuditEvent;

public class RecordAuditEventCommandHandler(
    IAuditLogRepository auditLogRepository
) : IRequestHandler<RecordAuditEventCommand, Unit>
{
    public async Task<Unit> Handle(RecordAuditEventCommand command, CancellationToken ct)
    {
        var log = AuditLog.Create(
            command.EventName,
            command.SourceService,
            command.UserId,
            command.EntityType,
            command.EntityId,
            command.Action,
            command.IsSuccess,
            command.CorrelationId);

        await auditLogRepository.AddAsync(log, ct);
        await auditLogRepository.SaveChangesAsync(ct);

        return Unit.Value;
    }
}