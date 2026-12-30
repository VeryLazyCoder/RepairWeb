using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepairWeb.Authorization;
using RepairWeb.Data.Models;
using RepairWeb.Data.Services;
using RequestEntity = RepairWeb.Data.Entities.Request;

namespace RepairWeb.Pages.Client
{
    [Authorize(Policies.IsClient)]
    public class ReviewModel : PageModel
    {
        [BindProperty]
        public InputModel Input { get; set; }
        public RequestEntity Request { get; private set; }

        private readonly ReviewService _reviewService;
        private readonly RequestService _requestService;

        public ReviewModel(ReviewService reviewService, RequestService requestService)
        {
            _reviewService = reviewService;
            _requestService = requestService;
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Напишите отзыв")]
            public string Comment { get; set; }

            [Required]
            [Range(1, 10, ErrorMessage = "Поставьте оценку от 1 до 10")]
            public int Rating { get; set; }
        }

        public async Task<IActionResult> OnGet(string id)
        {
            var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(clientId))
                return Challenge();

            Input = new InputModel();

            Request = await _requestService.GetRequest(id, clientId);
            if (Request == null)
                return NotFound();
            if (Request.Review != null || Request.Executor == null || Request.Status != RequestStatus.Fulfill)
                return Forbid();

            return Page();
        }

        public async Task<IActionResult> OnPost(string requestId)
        {
            var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(clientId))
                return Challenge();

            var request = await _requestService.GetRequest(requestId, clientId);
            if (request == null)
                return NotFound();
            if (request.Review != null || request.Executor == null || request.Status != RequestStatus.Fulfill)
                return Forbid();

            if (!ModelState.IsValid)
            {
                Request = request;
                return Page();
            }

            await _reviewService.CreateReview(request, Input.Rating, Input.Comment);
            return RedirectToPage("/Repair/Client");
        }
    }
}
