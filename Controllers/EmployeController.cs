using Microsoft.AspNetCore.Mvc;
namespace GesEmpAspNet.Controllers;

    public class EmployeController: Controller
    {
        public  EmployeController()
        {
            
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
    }