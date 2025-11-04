using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Laptopspec.Data.Models;
using Laptopspec.Data.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace Laptopspec.Web.Controllers
{
    public class AdminController : Controller
    {
        private ILaptopDetailRepository laptopdetailrepository;
        private IWebHostEnvironment webhostenvironment;
        public AdminController(ILaptopDetailRepository laptopdetailrepository,IWebHostEnvironment webhostenvironment)
        {
            this.laptopdetailrepository = laptopdetailrepository;
            this.webhostenvironment = webhostenvironment;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult LoginAdmin(string txtPasskey)
        {
            if(txtPasskey=="jjjj1111####")
            {
                HttpContext.Session.SetString("user", "admin");
                return RedirectToAction("AdminMain");
            }
            else
            {
                TempData["error"] = "Incorrect Passkey";
                return RedirectToAction("Index");
            }
        }
        public IActionResult AdminMain()
        {
            var user = HttpContext.Session.GetString("user");
            if(user==null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View();
            }
        }
        public IActionResult InsertLaptop()
        {
            return View();
        }
        [HttpPost]
        public IActionResult InsertLaptopData(LaptopDetail laptop,IFormFile Image)
        {
            laptop.Image = Image.FileName;
            laptopdetailrepository.InsertData(laptop);
            laptopdetailrepository.SaveData();
            var filepath = Path.Combine(webhostenvironment.WebRootPath, "images", Image.FileName);
            Image.CopyTo(new FileStream(filepath, FileMode.Create));
            TempData["message"] = "New laptop saved successfully.";
            return RedirectToAction("AdminMain");
        }
        public IActionResult DeleteLaptop()
        {
            var a=laptopdetailrepository.GetData();
            return View(a);
        }
        public IActionResult DeleteLaptopData(int id)
        {
            laptopdetailrepository.DeleteData(id);
            laptopdetailrepository.SaveData();
            TempData["message"] = "Laptop deleted successfully.";
            return RedirectToAction("AdminMain");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("user");
            return RedirectToAction("Index", "Admin");
        }
    }
}
