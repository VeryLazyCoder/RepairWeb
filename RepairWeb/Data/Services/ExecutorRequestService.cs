using Microsoft.EntityFrameworkCore;
using RepairWeb.Data.Entities;
using RepairWeb.Data.Models;

namespace RepairWeb.Data.Services
{
    public class ExecutorRequestService
    {
        private readonly ApplicationDbContext _context;

        public ExecutorRequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ExecutorViewModel>> GetExecutors()
        {
            var executors = await _context.Executors
                .Select(e => new ExecutorViewModel
                {
                    Name = e.Name,
                    AverageRating = e.AverageRating,
                    Id = e.Id,
                })
                .ToListAsync();

            var executorIds = executors.Select(e => e.Id).ToList();
            var avatars = await _context.Users
                .Where(u => executorIds.Contains(u.Id))
                .Select(u => new { u.Id, u.ProfileImageURL })
                .ToDictionaryAsync(u => u.Id, u => u.ProfileImageURL);

            foreach (var executor in executors)
            {
                avatars.TryGetValue(executor.Id, out var imagePath);
                executor.AvatarPath = string.IsNullOrEmpty(imagePath) ? "/images/defaultUser.png" : imagePath;
            }

            return executors;
        }

        public async Task<List<AdminRequestModel>> GetRequests()
        {
            return await _context.Requests
                .Where(r => r.ExecutorId == null)
                .Select(r => new AdminRequestModel
                {
                    Equipment = r.Equipment,
                    ProblemDescription = r.ProblemDescription,
                    RequestDate = r.RequestDate,
                    RequestId = r.Id.ToString()
                })
                .ToListAsync();
        }

        public async Task UpdateRequestsExecutor(string requestId, string executorId)
        {
            if (!Guid.TryParse(requestId, out var reqGuid))
                return;

            var request = await _context.Requests.FirstOrDefaultAsync(r => r.Id == reqGuid);
            var executor = await _context.Executors.FindAsync(executorId);

            if (request == null || executor == null)
                return;

            executor.Requests.Add(request);
            request.Executor = executor;

            await _context.SaveChangesAsync();
        }

        public async Task<List<ExecutorRequestSummary>> GetRequestsSummary(string executorId)
        {
            return await _context.Requests
                .Where(r => r.ExecutorId == executorId && r.Report == null)
                .OrderBy(r => r.RequestDate)
                .Select(r => new ExecutorRequestSummary
                {
                    ProblemDescription = r.ProblemDescription,
                    SerialNumber = r.SerialNumber,
                    Equipment = r.Equipment,
                    RequestId = r.Id.ToString(),
                    Status = r.Status
                })
                .ToListAsync();
        }

        public async Task<ExecutorRequestViewModel?> GetRequest(string id, string executorId)
        {
            if (!Guid.TryParse(id, out var requestId))
                return null;

            return await _context.Requests
                .Where(r => r.Id == requestId && r.ExecutorId == executorId)
                .Select(r => new ExecutorRequestViewModel
                {
                    Equipment = r.Equipment,
                    ExecutorComment = r.ExecutorComment,
                    Id = r.Id.ToString(),
                    Status = r.Status,
                    ProblemDescription = r.ProblemDescription,
                    RequestDate = r.RequestDate,
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateRequestStatus(string id, string executorId, string comment, string status)
        {
            if (!Guid.TryParse(id, out var requestId))
                return false;

            var request = await _context.Requests
                .Where(r => r.Id == requestId && r.ExecutorId == executorId)
                .FirstOrDefaultAsync();

            if (request == null)
                return false;

            request.Status = status;
            request.ExecutorComment = comment;

            _context.Notifications.Add(new Notification
            {
                ClientId = request.ClientId,
                Comment = comment,
                Created = DateTime.Now,
                Equipment = request.Equipment,
                RequestId = id,
                Status = status
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string?> CreateReport(string id, string executorId)
        {
            if (!Guid.TryParse(id, out var requestId))
                return null;

            var request = await _context.Requests
                .Include(r => r.Report)
                .Where(r => r.Id == requestId && r.ExecutorId == executorId)
                .FirstOrDefaultAsync();

            if (request == null)
                return null;

            if (request.Report != null)
                return request.Report.Id.ToString();

            var fulfillDate = DateTime.Now;
            request.FulfillDate = fulfillDate;

            var report = new Report
            {
                Request = request,
                CreatingDate = fulfillDate,
                ExecutorId = request.ExecutorId,
                TimeSpent = fulfillDate - request.RequestDate
            };
            await _context.Reports.AddAsync(report);
            request.Report = report;

            await _context.SaveChangesAsync();

            return report.Id.ToString();
        }
    }
}
