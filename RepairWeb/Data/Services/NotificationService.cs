using Microsoft.EntityFrameworkCore;
using RepairWeb.Data.Entities;

namespace RepairWeb.Data.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Notification>> GetNotifications(string clientId)
        {
            return await _context.Notifications
                .Where(n => n.ClientId == clientId && !n.IsRead)
                .ToListAsync();
        }

        public async Task MarkNotificationAsRead(string id, string clientId)
        {
            if (!Guid.TryParse(id, out var notificationId))
                return;

            await _context.Notifications
                .Where(n => n.Id == notificationId && n.ClientId == clientId)
                .ExecuteUpdateAsync(n =>
                    n.SetProperty(p => p.IsRead, true));
        }
    }
}
