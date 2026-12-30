using Microsoft.EntityFrameworkCore;
using RepairWeb.Data.Models;

namespace RepairWeb.Data.Services
{
    public class ReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ExecutorReportViewModel?> GetReport(string id, string executorId)
        {
            if (!Guid.TryParse(id, out var reportId))
                return null;

            var data = await _context.Reports
                .Where(r => r.Id == reportId && r.ExecutorId == executorId)
                .Select(r => new
                {
                    r.Id,
                    r.DurationDays,
                    r.DurationTime,
                    r.Request.Equipment,
                    r.Request.SerialNumber
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return null;

            return new ExecutorReportViewModel
            {
                Id = data.Id.ToString(),
                TimeSpent = new TimeSpan(data.DurationDays, data.DurationTime.Hours, data.DurationTime.Minutes, data.DurationTime.Seconds),
                Equipment = data.Equipment,
                SerialNumber = data.SerialNumber,
            };
        }

        public async Task UpdateReport(ExecutorReportViewModel report, string executorId)
        {
            if (!Guid.TryParse(report.Id, out var reportId))
                return;

            await _context.Reports
                .Where(r => r.Id == reportId && r.ExecutorId == executorId)
                .ExecuteUpdateAsync(r =>
                    r.SetProperty(p => p.Comments, report.Comment)
                        .SetProperty(p => p.Cost, report.Cost));
        }

        public async Task<List<AdminReportModel>> GetReports()
        {
            var reports = await _context.Reports
                .Select(r => new
                {
                    r.Request.FulfillDate,
                    r.Request.Equipment,
                    r.Comments,
                    r.Cost,
                    r.DurationDays,
                    r.DurationTime,
                    r.Request.ProblemDescription,
                    ExecutorName = r.Request.Executor.Name,
                    r.Request.ClientId
                })
                .ToListAsync();

            var clientIds = reports.Select(r => r.ClientId).Distinct().ToList();
            var clientNames = await _context.Users
                .Where(u => clientIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FullName })
                .ToDictionaryAsync(u => u.Id, u => u.FullName);

            return reports.Select(r => new AdminReportModel
            {
                FulfillDate = r.FulfillDate,
                Equipment = r.Equipment,
                ExecutorComment = r.Comments,
                Cost = r.Cost,
                TimeSpent = new TimeSpan(r.DurationDays, r.DurationTime.Hours, r.DurationTime.Minutes, r.DurationTime.Seconds),
                ClientsDescription = r.ProblemDescription,
                ExecutorName = r.ExecutorName,
                ClientName = clientNames.GetValueOrDefault(r.ClientId) ?? "Неизвестный клиент"
            }).ToList();
        }
    }
}
