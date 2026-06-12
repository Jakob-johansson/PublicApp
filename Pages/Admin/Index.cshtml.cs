using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PublicApp.Core.Interfaces;
using PublicApp.Infrastructure.Repositories;

namespace PublicApp.Pages.Admin
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IPageService _pageService;

        public IndexModel(IPageService pageService)
        {
            _pageService = pageService;
        }

        public IEnumerable<PublicApp.Core.Models.Page> Pages { get; set; } = new List<PublicApp.Core.Models.Page>();

        public async Task OnGetAsync()
        {
            Pages = await _pageService.GetAllAsync();
        }
    }
}