using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductManagement.Models.Abstract.Interface;
using ProductManagement.Models.Concrete;

namespace ProductManagement.Controllers
{
    public class ProductController : Controller
    {
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<Category> _categoryRepo;

        public ProductController(IRepository<Product> productRepo, IRepository<Category> categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }
        
        public IActionResult Index()
        {
            var products = _productRepo.GetAll();
            return View(products);
        }
        //CRUD -->Create(GET)
        [HttpGet]//Kullanıcı ürün oluşturma isteği attığında burdaki metot tetiklenir.
        public IActionResult Create()
        {
            //eklenecek ürün hangi kategoriye ait olacak. bunun için dropdown
            var categories = _categoryRepo.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }
        //CRUD -->Create(POST)
        [HttpPost]//Kullanıcı formu doldurduktan sonra ve submit et dedikten sonra burdaki metot tetiklenir.
        public IActionResult Create(Product product)
        {
            //Bütün zorunlu alanlar dolduruldu mu kontrol et.
            if (!ModelState.IsValid)
            {
                _productRepo.Add(product);
                _productRepo.Save();
                return RedirectToAction("Index");//ürün ekleme eğer başarılı olursa Product/Index sayfasına yönlendir.
            }
            // ModelState geçersizse tekrar dropdown doldur
            var categories = _categoryRepo.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }
    }
}
