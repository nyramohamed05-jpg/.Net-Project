using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Project.Models;
using System.Linq;

namespace Project.Controllers
{
    
    public class UserController : Controller
    {
        MyContext db = new MyContext();
        
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                if (db.Users.Any(u => u.Email == user.Email))
                {
                    ModelState.AddModelError("Email", "Email already registered");
                    return View(user);
                }
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(user);
        }


        //GET: User/Login
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.password == password);
                if (user != null)
                {
                    return RedirectToAction("Profile", new { id = user.UserId });
                }                       
                ModelState.AddModelError("", "Email or Password is not valid");
            return View();
        }

        public IActionResult Profile(int id)
        {
            var user = db.Users.FirstOrDefault(u => u.UserId == id);
            if (user != null)
            {
                return View(user);
            }
            return RedirectToAction("Login");
        }

       

    }
}
