// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using RepairWeb.Authorization;
using RepairWeb.Data;
using RepairWeb.Data.Entities;

namespace RepairWeb.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private static readonly string[] AllowedRoles = ["клиент", "исполнитель", "подать заявку в администраторы"];

        public IReadOnlyList<string> Roles => AllowedRoles;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly ApplicationDbContext _context;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }
        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [Required]
            [Display(Name = "Your Login")]
            public string Login { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }

            [Required]
            [Display(Name = "Your Name")]
            public string Name { get; set; }

            [Required]
            [Display(Name = "Role")]
            public string Role { get; set; }
        }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (ModelState.IsValid && !AllowedRoles.Contains(Input.Role))
            {
                ModelState.AddModelError("Input.Role", "Выбрана недопустимая роль.");
            }

            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = Input.Login, FullName = Input.Name };
                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    await AddClaimsAsync(user);
                    _logger.LogInformation("User created a new account with password.");

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return LocalRedirect(returnUrl);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private async Task AddClaimsAsync(ApplicationUser user)
        {
            if (Input.Role == AllowedRoles[2])
            {
                await _userManager.AddClaimAsync(user, new Claim(Claims.AdminCandidate, ""));
                return;
            }

            var roleClaim = new Claim(Claims.UserRole, Input.Role);
            await _userManager.AddClaimAsync(user, roleClaim);

            if (Input.Role == AllowedRoles[1])
            {
                await _context.Executors.AddAsync(new Executor
                {
                    Id = user.Id,
                    Name = user.FullName
                });
                await _context.SaveChangesAsync();
            }
        }
    }
}
