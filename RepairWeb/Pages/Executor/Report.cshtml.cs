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
    public class ReportModel : PageModel
    {
        [BindProperty]
        public ExecutorReportViewModel Report { get; set; }

        private readonly ReportService _service;

        public ReportModel(ReportService service)
        {
            _service = service;
        }

        public async Task<IActionResult> OnGet(string id)
        {
            var executorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(executorId))
                return Challenge();

            var report = await _service.GetReport(id, executorId);

            if (report == null)
                return NotFound();

            Report = report;
            return Page();
        }

        public async Task<IActionResult> OnPost(string id)
        {
            var executorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(executorId))
                return Challenge();

            Report.Id = id;

            await _service.UpdateReport(Report, executorId);

            return RedirectToPage("/Repair/Executor");
        }
    }
}
