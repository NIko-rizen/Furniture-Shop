using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ecommerce.Models.Entities;
using ecommerce.Models.ViewModels;
using ecommerce.Services;

namespace ecommerce.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class FaqController : Controller
{
    private readonly IFaqService _faq;

    public FaqController(IFaqService faq)
    {
        _faq = faq;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _faq.GetAllAsync();
        return View(categories);
    }

    public IActionResult AddCategory()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCategory(FaqCategory model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _faq.CreateCategoryAsync(model);
        TempData["Success"] = "カテゴリを作成しました。";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> EditCategory(int id)
    {
        var category = await _faq.GetCategoryByIdAsync(id);
        if (category is null) return NotFound();

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(int id, FaqCategory model)
    {
        if (id != model.Id) return NotFound();

        if (!ModelState.IsValid)
            return View(model);

        await _faq.UpdateCategoryAsync(model);
        TempData["Success"] = "カテゴリを更新しました。";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        await _faq.DeleteCategoryAsync(id);
        TempData["Success"] = "カテゴリを削除しました。";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> AddItem(int categoryId)
    {
        var category = await _faq.GetCategoryByIdAsync(categoryId);
        if (category is null) return NotFound();

        ViewBag.CategoryName = category.Name;
        return View(new FaqItemViewModel { CategoryId = categoryId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(FaqItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var category = await _faq.GetCategoryByIdAsync(model.CategoryId);
            ViewBag.CategoryName = category?.Name;
            return View(model);
        }

        var item = new FaqItem
        {
            CategoryId = model.CategoryId,
            Question = model.Question,
            Answer = model.Answer
        };
        await _faq.CreateItemAsync(item);
        TempData["Success"] = "質問を追加しました。";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> EditItem(int id)
    {
        var item = await _faq.GetItemByIdAsync(id);
        if (item is null) return NotFound();

        var model = new FaqItemViewModel
        {
            Id = item.Id,
            CategoryId = item.CategoryId,
            Question = item.Question,
            Answer = item.Answer
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditItem(int id, FaqItemViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (!ModelState.IsValid)
            return View(model);

        var item = await _faq.GetItemByIdAsync(id);
        if (item is null) return NotFound();

        item.Question = model.Question;
        item.Answer = model.Answer;
        await _faq.UpdateItemAsync(item);
        TempData["Success"] = "質問を更新しました。";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteItem(int id)
    {
        await _faq.DeleteItemAsync(id);
        TempData["Success"] = "質問を削除しました。";
        return RedirectToAction(nameof(Index));
    }
}
