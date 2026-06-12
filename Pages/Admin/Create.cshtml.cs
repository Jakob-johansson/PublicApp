using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PublicApp.Core.Interfaces;

namespace PublicApp.Pages.Admin
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly IPageService _pageService;

        public CreateModel(IPageService pageService)
        {
            _pageService = pageService;
        }

        [BindProperty]
        public PublicApp.Core.Models.Page Page { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            Page.CreatedAt = DateTime.Now;
            await _pageService.AddAsync(Page);
            return RedirectToPage("/Admin/Index");
        }
    }
}