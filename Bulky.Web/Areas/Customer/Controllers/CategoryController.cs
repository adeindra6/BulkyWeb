using Bulky.Business.Services.IServices;
using Bulky.DataAccess.Data;
using Bulky.Models;
using Microsoft.AspNetCore.Mvc;

namespace BulkyWeb.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public async Task<IActionResult> CreatePOST(Category obj)
        {
            if (!String.IsNullOrEmpty(obj.Name) && !await _categoryService.IsCategoryNameUniqueAsync(obj.Name))
            {
                ModelState.AddModelError("", "Category name already exists.");
            }

            if (ModelState.IsValid)
            {
                await _categoryService.CreateCategoryAsync(obj);
                TempData["success"] = "Category created successfully";
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var categoryFromDb = await _categoryService.GetCategoryByIdAsync(id.Value);
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Edit")]
        public async Task<IActionResult> EditPOST(Category obj)
        {
            if (!String.IsNullOrEmpty(obj.Name) && !await  _categoryService.IsCategoryNameUniqueAsync(obj.Name, obj.Id))
            {
                ModelState.AddModelError("", "Category name already exists.");
            }

            if (ModelState.IsValid)
            {
                await _categoryService.UpdateCategoryAsync(obj);
                TempData["success"] = "Category updated successfully";
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var categoryFromDb = await _categoryService.GetCategoryByIdAsync(id.Value);
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeletePOST(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await _categoryService.DeleteCategoryAsync(id.Value);
            TempData["success"] = "Category deleted successfully";

            return RedirectToAction("Index");
        }
    }
}