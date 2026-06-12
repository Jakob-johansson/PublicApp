using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PublicApp.Core.Interfaces;

namespace PublicApp.Pages.Admin
{
    [Authorize]
    public class MoveDownModel : PageModel
    {
        private readonly IPageService _pageService;

        public MoveDownModel(IPageService pageService)
        {
            _pageService = pageService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            await _pageService.MoveDownAsync(id);
            return RedirectToPage("/Admin/Index");
        }
    }
}