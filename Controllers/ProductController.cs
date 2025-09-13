using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Controllers
{
    public class ProductController : Controller
    {
        MyContext db = new MyContext();
        
        [HttpGet]
        public IActionResult Index()
        {
            var pro= db.Products.Include(p => p.Category);
            return View(pro);
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Details(int id)
        {
            var pro = db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);
            return View(pro);
        }
        /*------------------------------------------------------------------*/
        [HttpGet]        
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product Newpro)
        {
            // Ignore Validation Department
            ModelState.Remove("Category");
            if (Newpro != null && ModelState.IsValid)
            {
                db.Products.Add(Newpro);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "All Field Required");
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name");
            return View(Newpro);
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var pro = db.Products.Find(id);

            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name");
            return View(pro);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit( Product pro)
        {
            ModelState.Remove("Category");
            if (pro != null && ModelState.IsValid)
            {
                db.Products.Update(pro);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", pro.CategoryId);
            return View(pro);
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var pro = db.Products.Find(id);
            db.Products.Remove(pro);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
