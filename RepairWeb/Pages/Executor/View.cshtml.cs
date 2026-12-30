using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairWeb.Authorization;
using RepairWeb.Data.Models;
using RepairWeb.Data.Services;

namespace RepairWeb.Pages.Executor
{
    [Authorize(Policies.IsExecutor)]
    public class ViewModel : PageModel
    {
        private static readonly string[] StatusValues =
        [
            RequestStatus.Init,
            RequestStatus.Processing,
            RequestStatus.AwaitingSpareParts,
            RequestStatus.AwaitingPayment,
            RequestStatus.Fulfill
        ];

        [BindProperty]
        public ExecutorRequestViewModel Request { get; set; }
        private readonly ExecutorRequestService _service;

        public ViewModel(ExecutorRequestService service)
        {
            _service = service;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            var executorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(executorId))
                return Challenge();

            Request = await _service.GetRequest(id, executorId);

            if (Request == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostReportAsync(string id)
        {
            var executorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(executorId))
                return Challenge();

            var updated = await _service.UpdateRequestStatus(id, executorId, Request.ExecutorComment, RequestStatus.Fulfill);
            if (!updated)
                return NotFound();

            var reportId = await _service.CreateReport(id, executorId);
            if (reportId == null)
                return NotFound();

            return RedirectToPage("/Executor/Report", new { id = reportId });
        }

        public async Task<IActionResult> OnPost(string id)
        {
            var executorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(executorId))
                return Challenge();

            var updated = await _service.UpdateRequestStatus(id, executorId, Request.ExecutorComment, Request.Status);
            if (!updated)
                return NotFound();

            return RedirectToPage("/Repair/Executor");
        }

        public IReadOnlyList<string> GetStatusValues() => StatusValues;
    }
}
