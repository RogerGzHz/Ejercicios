using Microsoft.AspNetCore.Mvc;
using Semana4_mvc.Models;
using Semana4_mvc.Services;

namespace Semana4_mvc.Controllers
{
    public class ProductsController : Controller
    {
        IProductService _productServices;

        public ProductsController(IProductService productServices)
        {
            _productServices = productServices;
        }

        public ActionResult Index()
        {
            var products = _productServices.getProducts();

            return View(products);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Product product)
        {
            _productServices.AddProduct(product);

            return RedirectToAction("Index");
            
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
