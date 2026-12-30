using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairWeb.Authorization;
using RepairWeb.Data.Models;
using RepairWeb.Data.Services;

namespace RepairWeb.Pages.Client
{
    [Authorize(Policies.IsClient)]
    public class ViewModel : PageModel
    {
        [BindProperty]
        public ClientRequestViewModel Request { get; set; }
        private readonly RequestService _requestService;

        public ViewModel(RequestService requestService)
        {
            _requestService = requestService;
        }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(clientId))
                return Challenge();

            Request = await _requestService.GetClientsRequestModel(id, clientId);

            if (Request == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostDelete(string id)
        {
            var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(clientId))
                return Challenge();

            await _requestService.DeleteRequest(id, clientId);

            return RedirectToPage("/Repair/Client");
        }

        public async Task<IActionResult> OnPost(string id)
        {
            var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(clientId))
                return Challenge();

            await _requestService.UpdateRequest(Request, id, clientId);

            return RedirectToPage("/Repair/Client");
        }
    }
}
