
using Microsoft.AspNetCore.Mvc;
using Services;
namespace GesEmpAspNet.Controllers;

    public class DepartementController: Controller
    {
        private readonly IDepartementService _departementServive;
        public DepartementController(IDepartementService departementService)
        {
            _departementServive = departementService;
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
