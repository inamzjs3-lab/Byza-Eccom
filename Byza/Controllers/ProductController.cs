using EntityLayer;
using Microsoft.AspNetCore.Mvc;
using ServiceLayer.Contracts;
using ServiceLayer.ServiceModels;
using ServiceLayer.Services;
using System.Net.Http;

namespace Byza.Controllers
   
{
    public class ProductController : Controller
    {
        private readonly IProductService productService;
        private readonly ISellerService sellerService;
        public ProductController(IProductService productService, ISellerService sellerService)
        {
            this.productService = productService;
            this.sellerService = sellerService;
        }
              //Add Products --------------------------------------------------------------------------------
        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct(ProductRequestModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); //why model coz whatever user has given the data is ll not b lost it ll b  displayed only the wrong info ll be blank
            }
            var claim = User.FindFirst("SellerId");
            if (claim == null)
            {
                return Unauthorized("Seller Not Logged In Properly");
            }
            int sellerId = int.Parse(claim.Value);
            if (!string.IsNullOrEmpty(model.ProductImage))
            {
                // remove: data:image/png;base64,
                if (model.ProductImage.Contains(","))
                {
                    model.ProductImage = model.ProductImage.Split(',')[1];
                }
            }
            await productService.AddProductAsync(model,sellerId);
            return RedirectToAction("SellerDashboard");
        }
            //Seller DashBoard ------------------------------------------------------------------------------------
        [HttpGet("sellerdashboard")]
        public async Task<IActionResult> SellerDashboard()
        {
            var claim = User.FindFirst("SellerId");  

            //int seller=0;
            if (claim == null)
            {
                return Unauthorized("Seller Not Logged In Properly");
            }
            int sellerId=int.Parse(claim.Value);

            var products = await sellerService.GetProductSellerResponce(sellerId);
            return View(products);

        }
          //Edit Products -------------------------------------------------------------------------------------------
        [HttpGet("editproduct/{id}")]
        public async Task<IActionResult> EditProduct([FromRoute]int id)
        {
            var product = await productService.GetById(id);

            if (product == null)
                return NotFound();

            return View(product);
        }
          //Update Products -----------------------------------------------------------------------------------------
        [HttpPost("UpdateProducts")]
        public async Task<IActionResult> UpdateProducts(int id, ProductRequestModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("EditProduct",model);
            }
            var result = await productService.UpdateProductAsync(id,model);
            if (result)
            {
                return RedirectToAction("SellerDashboard");
            }
            return View("EditProduct",model);
        }
          //Delete Products ----------------------------------------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> DeleteProducts(int id)
        {
            await productService.DeleteAsync(id);
            return RedirectToAction("SellerDashboard");
        }
    
    }
}
