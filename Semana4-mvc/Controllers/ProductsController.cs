using Microsoft.AspNetCore.Mvc;
using Semana4_mvc.Models;
using Semana4_mvc.Services;

namespace Semana4_mvc.Controllers
{
    public class ProductsController : Controller
    {
        IProductService _productServices;
        ICategoryService _categoryService;

        public ProductsController(IProductService productServices, ICategoryService categoryService)
        {
            _productServices = productServices;
            _categoryService = categoryService;
        }

        public ActionResult Index()
        {          
            return View();
        }

        public JsonResult GetAll()
        {
            var products = _productServices.getProducts();

            return Json(products);
        }

        public ActionResult Create()
        {
            var categories = _categoryService.GetCategories();         

            return View(categories);
        }

        [HttpPost]
        public JsonResult Store([FromBody] Product product)
        {
            _productServices.AddProduct(product);

            return Json(new
            {
                success = true
            });
            
        }

        public ActionResult Edit(int id)
        {
            var product = _productServices.GetById(id);

            return View(product);
        }

        [HttpPost]
        public ActionResult Edit(Product product)
        {
            _productServices.UpdateProduct(product);

            return RedirectToAction("Index");
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            _productServices.DeleteProduct(id);
            
            return RedirectToAction("Index");
        }
    }
}
