using Laptopspec.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Laptopspec.Data.Models;
using Laptopspec.Data.Repository;

namespace Laptopspec.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ILaptopDetailRepository laptopdetailrepository;

        public HomeController(ILogger<HomeController> logger,ILaptopDetailRepository laptopdetailrepository)
        {
            _logger = logger;
            this.laptopdetailrepository = laptopdetailrepository;
        }

        public IActionResult Index()
        {
            var d = laptopdetailrepository.GetData().Take(4);
            int total = laptopdetailrepository.GetData().Count();
            int max = total / 4;
            int rem = total % 4;
            if (rem > 0)
            {
                ViewBag.max = max + 1;
            }
            else
            {
                ViewBag.max = max;
            }
            return View(d);
        }
        public IActionResult IndexPage(int pagenumber)
        {
            int record = 4;
            var d = laptopdetailrepository.GetData().Skip((pagenumber - 1)*record).Take(record);
            return Json(d);
        }

        public IActionResult Laptopspecification(int id)
        {
            var d = laptopdetailrepository.GetDataById(id);
            return View(d);
        }
        public IActionResult Showlaptop(string brand)
        {
            var d = laptopdetailrepository.GetDataByBrand(brand);
            return View(d);
        }
        [HttpPost]
        public IActionResult Searchlaptop(string search)
        {
            var d = laptopdetailrepository.GetDataByLaptopName(search);
            if(d.Count()==0)
            {
                ViewBag.info = "No Result Found."; 
            }
            return View(d);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
