using MediatR;
using NotificationService.Domain.Entities;

namespace NotificationService.Application.Queries.GetNotificationLogs;

public record GetNotificationLogsQuery(
    Guid UserId
) : IRequest<List<NotificationLog>>;