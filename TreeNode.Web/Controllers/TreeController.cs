using Microsoft.AspNetCore.Mvc;
using TreeNode.Web.Service;

namespace TreeNode.Web.Controllers;

public class TreeController(ITreeService treeService) : Controller
{
    // 📌 نمایش سطح اول درخت
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var tree = await treeService.GetTreeAsync();
        return View(tree);
    }

    // 📌 Lazy Load فرزندان
    [HttpGet]
    public async Task<IActionResult> GetChildren(long parentId, int level)
    {
        var children = await treeService.GetTreeAsync(parentId);
        ViewData["Level"] = level;
        return PartialView("_TreeRowsPartial", children);
    }

    // 📌 نمایش فرم ایجاد
    [HttpGet]
    public IActionResult Create(long? parentId)
    {
        ViewBag.ParentId = parentId;
        return View();
    }

    // 📌 ثبت نود جدید
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string title, long? parentId)
    {
        if (!string.IsNullOrWhiteSpace(title))
            await treeService.CreateAsync(title, parentId);

        return RedirectToAction(nameof(Index));
    }

    // 📌 نمایش فرم ویرایش
    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var node = await treeService.GetNodeByIdAsync(id);
        if (node == null)
            return NotFound();

        return View(node);
    }

    // 📌 ثبت تغییرات ویرایش
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, string title, long? parentId)
    {
        if (!string.IsNullOrWhiteSpace(title))
            await treeService.UpdateAsync(id, title, parentId);

        return RedirectToAction(nameof(Index));
    }

    // 📌 نمایش فرم تأیید حذف
    [HttpGet]
    public async Task<IActionResult> Delete(long id)
    {
        var node = await treeService.GetNodeByIdAsync(id);
        if (node == null)
            return NotFound();

        return View(node);
    }

    // 📌 انجام حذف بعد از تأیید
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        await treeService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
