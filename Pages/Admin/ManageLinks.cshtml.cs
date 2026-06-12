using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PublicApp.Core.Interfaces;
using PublicApp.Core.Models;

namespace PublicApp.Pages.Admin
{
    [Authorize]
    public class ManageLinksModel : PageModel
    {
        private readonly IPageService _pageService;

        public ManageLinksModel(IPageService pageService)
        {
            _pageService = pageService;
        }

        public PublicApp.Core.Models.Page? CurrentPage { get; set; }

        [BindProperty]
        public Link NewLink { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int pageId)
        {
            CurrentPage = await _pageService.GetByIdAsync(pageId);
            if (CurrentPage is null)
                return NotFound();

            NewLink.PageId = pageId;
            return Page();
        }

        public async Task<IActionResult> OnPostAddAsync(int pageId)
        {
            NewLink.PageId = pageId;
            await _pageService.AddLinkAsync(NewLink);
            return RedirectToPage(new { pageId });
        }

        public async Task<IActionResult> OnPostDeleteAsync(int linkId, int pageId)
        {
            await _pageService.DeleteLinkAsync(linkId);
            return RedirectToPage(new { pageId });
        }
    }
}