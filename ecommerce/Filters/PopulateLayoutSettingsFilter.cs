using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ecommerce.Models.ViewModels;
using ecommerce.Services;

namespace ecommerce.Filters;

public class PopulateLayoutSettingsFilter : IAsyncActionFilter, IAsyncPageFilter
{
    private readonly ISettingsService _settings;

    public PopulateLayoutSettingsFilter(ISettingsService settings)
    {
        _settings = settings;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executed = await next();
        if (executed.Result is not ViewResult viewResult)
            return;
        viewResult.ViewData["LayoutSettings"] = await BuildLayoutSettingsAsync();
    }

    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        var executed = await next();
        if (executed.Result is not PageResult pageResult)
            return;
        pageResult.ViewData["LayoutSettings"] = await BuildLayoutSettingsAsync();
    }

    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
    {
        return Task.CompletedTask;
    }

    private async Task<LayoutSettingsViewModel> BuildLayoutSettingsAsync()
    {
        var all = await _settings.GetAllAsync();

        var defaults = new LayoutSettingsViewModel();
        return new LayoutSettingsViewModel
        {
            BrandName = GetValue(all, "BrandName") ?? defaults.BrandName,
            BrandDescription = GetValue(all, "BrandDescription") ?? defaults.BrandDescription,
            FacebookUrl = GetValue(all, "FacebookUrl"),
            InstagramUrl = GetValue(all, "InstagramUrl"),
            PinterestUrl = GetValue(all, "PinterestUrl"),
            TwitterUrl = GetValue(all, "TwitterUrl"),
            ContactEmail = GetValue(all, "ContactEmail"),
            ContactPhone = GetValue(all, "ContactPhone"),
            CopyrightText = GetValue(all, "CopyrightText") ?? defaults.CopyrightText
        };
    }

    private static string? GetValue(Dictionary<string, string?> all, string key)
    {
        return all.TryGetValue(key, out var val) ? val : null;
    }
}
