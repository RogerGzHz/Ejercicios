using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Semana4_mvc.Services;

namespace Semana4_mvc.Controllers
{
    public class CategoryController : Controller
    {
        ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public JsonResult getAll()
        {
            var categories = _categoryService.GetCategories();

            return Json(categories);
        }
    }
}
