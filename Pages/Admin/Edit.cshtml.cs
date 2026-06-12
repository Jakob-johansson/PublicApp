using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PublicApp.Core.Interfaces;

namespace PublicApp.Pages.Admin
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly IPageService _pageService;

        public EditModel(IPageService pageService)
        {
            _pageService = pageService;
        }
        [BindProperty]
        public PublicApp.Core.Models.Page Page { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var page = await _pageService.GetByIdAsync(id);
            if (page == null)
                return NotFound();

            Page = page;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _pageService.UpdateAsync(Page);
            return RedirectToPage("/Admin/Index");
        }
    }
}