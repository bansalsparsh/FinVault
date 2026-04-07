using MediatR;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Application.Queries.GetAuditLogs;

public class GetAuditLogsQueryHandler(
    IAuditLogRepository auditLogRepository
) : IRequestHandler<GetAuditLogsQuery, List<AuditLog>>
{
    public async Task<List<AuditLog>> Handle(GetAuditLogsQuery query, CancellationToken ct)
    {
        if (query.EntityType is not null)
            return await auditLogRepository.GetByEntityTypeAsync(query.EntityType, ct);

        if (query.UserId is not null)
            return await auditLogRepository.GetByUserIdAsync(query.UserId.Value, ct);

        return [];
    }
}