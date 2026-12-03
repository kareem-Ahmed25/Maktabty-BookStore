using Maktabty.Business.Services.IServices;
using Maktabty.Models;
using Maktabty.Models.ViewModels;
using Maktabty.DataAccess.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.AspNetCore.Authorization;
using Maktabty.Utility;
using System.Security.Claims;

namespace MaktabtyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin)]

    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        [BindProperty]
        public OrderHeader OrderHeader { get; set; }

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
      
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {

            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int orderId)
        {
            OrderHeader= await _orderService.GetOrderByIdAsync(orderId,includeDetails:true,includeUser:true);

            return View(OrderHeader);
        }


        #region API CALLS
        [AllowAnonymous]

        public async Task<IActionResult> GetAll(string status)
        {
            string? userId = null;
            if (!User.IsInRole(SD.RoleAdmin) && !User.IsInRole(SD.RoleEmployee))
            {
                var claimIdentity = (ClaimsIdentity)User.Identity;
                userId = claimIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }
            
            }

            var orders = await _orderService.GetAllOrdersAsync(userId,status);
            return Json(new { data = orders });
        }


        #endregion

    }
}
