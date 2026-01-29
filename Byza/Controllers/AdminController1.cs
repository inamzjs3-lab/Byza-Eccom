using Microsoft.AspNetCore.Mvc;
using ServiceLayer.Contracts;
using System.Threading.Tasks;

namespace Byza.Controllers
{
    public class AdminController1 : Controller
    {
        private readonly IProductService _productService;
        public AdminController1(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet("admindashboard")]
        public async Task<IActionResult> AdminDashBoard()
        {
            var result = await _productService.GetProductsAsync();
            return View(result);
        }

    }
}
