using Microsoft.AspNetCore.Mvc;
using PublicApp.Core.Interfaces;
using PublicApp.Services;

using PublicApp.Core.Interfaces;

public class NavigationViewComponent : ViewComponent
{
    private readonly IPageService _pageService;

    public NavigationViewComponent(IPageService pageService)
    {
        _pageService = pageService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var pages = await _pageService.GetAllAsync();
        return View(pages);
    }
}