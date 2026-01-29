using Byza.Models.RequestModel;
using EntityLayer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ServiceLayer.Contracts;
using ServiceLayer.ServiceModels;
using System.Security.Claims;



namespace Byza.Controllers
{
    public class AuthController : Controller
    {
        private readonly IBuyerService _buyerService;
        private readonly IUserService _userService;
        private readonly ISellerService _sellerService;

        public AuthController(IBuyerService buyerService, IUserService userService, ISellerService _sellerService)
        {
            _buyerService = buyerService;
            _userService = userService;
            this._sellerService = _sellerService;
        }
        //Buyer Login ---------------------------------------------------------------
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestModel model)
        {
            var user = await _userService.GetUserByEmailOrMobileAndRole(model.EmailOrMobile, model.UserRole);
            if (user is null)
            {
                return BadRequest("User not found");
            }
            if (user?.Password == model.Password)
            {

                return Redirect("/Buyer/BuyerDashboard");

            }
            ModelState.AddModelError("loginError", "Login failed!");
            return RedirectToAction($"login-{user?.UserRole}");
        }
        //Seller Login ------------------------------------------------------------------
        [HttpPost("seller-login")]
        public async Task<IActionResult> LoginSeller(LoginRequestModel model)
        {
            var user = await _userService.GetUserByEmailOrMobileAndRole(model.EmailOrMobile, model.UserRole);

            if (user == null)
                return BadRequest("User not found");
            if (user.Password == model.Password)
            {
               if(model.UserRole=="Seller")
                {
                    int sellerId = user.SellerId;
                }
                var claims = new List<Claim>
                    {
                    new Claim(ClaimTypes.Name, user.Email),
                    new Claim(ClaimTypes.Role,"Seller"),
                    new Claim("SellerId", user.SellerId.ToString())
                     };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                if (model.UserRole == "Seller")
                    return RedirectToAction("SellerDashboard", "Product");

                return RedirectToAction("BuyerDashboard", "Buyer");
            }

            return BadRequest("Invalid password");
        }

        // Buyer SignUp -------------------------------------------------------------------
        [HttpPost("signedup")]
        public async Task<IActionResult> SignUpBuyer(SignupRequestModel model)
        {
            if (ModelState.IsValid)
            {
                var buyerModel = new SignupRequestServiceModel
                {
                    Email = model.Email,
                    Password = model.Password,
                    Firstname = model.Firstname,
                    Lastname = model.Lastname,
                    Mobile = model.Mobile
                };
                var isAdded = await _buyerService.SignupBuyer(buyerModel);
                if (isAdded)
                {
                    return Redirect("login-buyer");
                }
            }

            return RedirectToAction("signup-buyer");
        }
        //Signup Seller ----------------------------------------------------------------------------
        [HttpPost("SignUpSeller")]
        public async Task<IActionResult> SignUpSeller(SignupRequestModel model)
        {
            if (ModelState.IsValid)
            {
                var seller = new SignupRequestServiceModel
                {
                    Email = model.Email,
                    Password = model.Password,
                    Firstname = model.Firstname,
                    Lastname = model.Lastname,
                    Mobile = model.Mobile

                };
                var isRegistered = await _sellerService.SignupSeller(seller);
                if (isRegistered)
                {
                    return Redirect("/login-seller");
                }

            }
            return RedirectToAction("signup-seller");

        }
    }
}
