using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PublicApp.Application.Services;
using PublicApp.Core.Interfaces;
using PublicApp.Services;

namespace PublicApp.Pages
{
    public class PageViewModel : PageModel
    {
        //Dependency injetcion.
        private readonly IPageService _pageService;

        private readonly PluginService _pluginService;

        public PageViewModel(IPageService pageService, PluginService pluginService)
        {
            _pageService = pageService;
            _pluginService = pluginService;
        }
        //När vi hämtar sidan som ska visas är den null tills den är hämtad
        public PublicApp.Core.Models.Page? CurrentPage { get; set; }
        //Visar innehållet från plugins efter att de byts ut mot html
        public string ProcessedContent { get; set; } = string.Empty;
        //Körs när någon besöker en sida.
        public async Task<IActionResult> OnGetAsync(string slug)
        {
            CurrentPage = await _pageService.GetBySlugAsync(slug);
            if (CurrentPage == null) return NotFound();

            await _pageService.IncrementOrderCountAsync(CurrentPage.Id);

            ProcessedContent = await _pluginService.ProcessPluginsAsync(
                CurrentPage.Content ?? string.Empty,
                CurrentPage.OrderCount);

            return Page();
        }
    }
}