using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Controllers
{
    public class CategoryController : Controller
    {
        MyContext db = new MyContext();

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.cate = db.Categories.ToList();
            return View();
        }

        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Details(int id)
        {
            var cate = db.Categories.Find(id);
            if (cate == null)
            {
                return RedirectToAction("Index");
            }
            return View(cate);
        }

        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category Newcate)
        {
            db.Add(Newcate);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var cate = db.Categories.Find(id);
            return View(cate);
        }

        [HttpPost]
        public IActionResult Edit(Category cate)
        {
            db.Update(cate);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var cate = db.Categories.Find(id);
            db.Categories.Remove(cate);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
