using MediatR;
using NotificationService.Domain.Entities;

namespace NotificationService.Application.Queries.GetAuditLogs;

public record GetAuditLogsQuery(
    Guid? UserId,
    string? EntityType
) : IRequest<List<AuditLog>>;