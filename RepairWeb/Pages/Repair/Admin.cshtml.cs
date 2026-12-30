using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairWeb.Authorization;
using RepairWeb.Data;
using RepairWeb.Data.Models;
using RepairWeb.Data.Services;
using System.Security.Claims;

namespace RepairWeb.Pages.Repair
{
    [Authorize(Policies.IsAdmin)]
    public class AdminModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ExecutorRequestService _service;

        public List<ApplicationUser> Candidates { get; private set; } = new();
        public List<ExecutorViewModel> Executors { get; set; } = new();
        public List<AdminRequestModel> Requests { get; set; } = new();

        public AdminModel(UserManager<ApplicationUser> userManager, ExecutorRequestService service)
        {
            _userManager = userManager;
            _service = service;
        }

        public async Task OnGet()
        {
            Candidates = (await _userManager.GetUsersForClaimAsync(new Claim(Claims.AdminCandidate, ""))).ToList();
            Requests = await _service.GetRequests();
            Executors = await _service.GetExecutors();
        }

        public async Task<IActionResult> OnPostAssign(string requestId, string executorId)
        {
            if (string.IsNullOrEmpty(executorId) || string.IsNullOrEmpty(requestId))
                return RedirectToPage();

            await _service.UpdateRequestsExecutor(requestId, executorId);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostPromote(string candidateId)
        {
            var user = await _userManager.FindByIdAsync(candidateId);
            if (user == null)
                return NotFound();

            await _userManager.AddClaimAsync(user, new Claim(Claims.UserRole, "admin"));
            await RemoveCandidateClaim(user);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostReject(string candidateId)
        {
            var user = await _userManager.FindByIdAsync(candidateId);
            if (user == null)
                return NotFound();

            await _userManager.AddClaimAsync(user, new Claim(Claims.UserRole, "клиент"));
            await RemoveCandidateClaim(user);
            return RedirectToPage();
        }

        private async Task RemoveCandidateClaim(ApplicationUser user)
        {
            var claims = await _userManager.GetClaimsAsync(user);
            var candidateClaim = claims.FirstOrDefault(c => c.Type == Claims.AdminCandidate);
            if (candidateClaim != null)
            {
                await _userManager.RemoveClaimAsync(user, candidateClaim);
            }
        }
    }
}
