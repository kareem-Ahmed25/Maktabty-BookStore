using Maktabty.Business.Services.IServices;
using Maktabty.Models;
using Maktabty.Models.ViewModels;
using Maktabty.DataAccess.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.AspNetCore.Authorization;
using Maktabty.Utility;

namespace MaktabtyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin)]

    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
      
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {

            return View();
        }


        #region API CALLS
        [AllowAnonymous]

        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Json(new { data = orders });
        }


        #endregion

    }
}
