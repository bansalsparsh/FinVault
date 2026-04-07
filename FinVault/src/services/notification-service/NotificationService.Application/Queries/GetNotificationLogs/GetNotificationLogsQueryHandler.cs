using MediatR;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Application.Queries.GetNotificationLogs;

public class GetNotificationLogsQueryHandler(
    INotificationLogRepository notificationLogRepository
) : IRequestHandler<GetNotificationLogsQuery, List<NotificationLog>>
{
    public async Task<List<NotificationLog>> Handle(GetNotificationLogsQuery query, CancellationToken ct)
        => await notificationLogRepository.GetByUserIdAsync(query.UserId, ct);
}