using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication4.Controllers
{
    public class CalController : Controller
    {
        public IActionResult Index()
        {
          
            return View();
        }
        [HttpPost]
        public IActionResult Add(double height,double weight)
        {
            double heightInMeters = height / 100.0;
            double bmi = weight / (heightInMeters * heightInMeters);
            ViewBag.firstNum = height;
            ViewBag.secondNum = weight;
            ViewBag.Result = Math.Round(bmi, 2);
            return View();
        }
    }
}