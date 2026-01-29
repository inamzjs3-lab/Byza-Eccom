using Microsoft.AspNetCore.Mvc;

namespace Byza.Controllers

{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        //Login Buyer View --------------------------------------------------------------------
        [HttpGet("login-buyer")]
        public IActionResult LoginViewBuyer()
        {
            return View();
        }
        //Login Seller View ---------------------------------------------------------------------
        [HttpGet("login-seller")]
        public IActionResult LoginViewSeller()
        {
            return View();
        }
        //Signup Buyer View --------------------------------------------------------------------------
        [Route("signup-buyer")]
        [HttpGet]
        public IActionResult SignupBuyer()
        {
            return View();
        }
        //Signup Seller View ---------------------------------------------------------------------------
        [Route("signup-seller")]
        [HttpGet]
        public IActionResult SignupSeller()
        {
            return View();
        }
        //Add Products View -------------------------------------------------------------------------------
        [HttpGet("AddProduct")]
        public IActionResult AddProducts()
        {
            return View();
        }
        //Delete Products View ------------------------------------------------------------------------------------
        [HttpDelete("deleteproducts")]
        public IActionResult DeleteById()
        {
            return View();
        }

    }
}
