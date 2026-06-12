using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PublicApp.Core.Interfaces;

namespace PublicApp.Pages.Admin
{
    [Authorize]
    public class MoveUpModel : PageModel
    {
        private readonly IPageService _pageService;

        public MoveUpModel(IPageService pageService)
        {
            _pageService = pageService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            await _pageService.MoveUpAsync(id);
            return RedirectToPage("/Admin/Index");
        }
    }
}