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
using Stripe;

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
            OrderHeader = await _orderService.GetOrderByIdAsync(orderId, includeDetails: true, includeUser: true);

            return View(OrderHeader);
        }

        [HttpPost]
        [Authorize(Roles = SD.RoleAdmin + "," + SD.RoleEmployee)]
        public async Task<IActionResult> UpdateOrderDetails()
        {
            var orderHeaderFromDb = await _orderService.GetOrderByIdAsync(OrderHeader.Id);
            orderHeaderFromDb.Name = OrderHeader.Name;
            orderHeaderFromDb.PhoneNumber = OrderHeader.PhoneNumber;
            orderHeaderFromDb.StreetAddress = OrderHeader.StreetAddress;
            orderHeaderFromDb.City = OrderHeader.City;
            orderHeaderFromDb.State = OrderHeader.State;
            orderHeaderFromDb.PostalCode = OrderHeader.PostalCode;
            if (!string.IsNullOrEmpty(OrderHeader.Carrier)&& orderHeaderFromDb.OrderStatus==SD.StatusShipped)
            {
                orderHeaderFromDb.Carrier = OrderHeader.Carrier;
            }
            if(!string.IsNullOrEmpty(OrderHeader.TrackingNumber)&& orderHeaderFromDb.OrderStatus==SD.StatusShipped)
            {
                orderHeaderFromDb.TrackingNumber = OrderHeader.TrackingNumber;
            }
            await _orderService.UpdateOrderAsync(orderHeaderFromDb);

            TempData["success"] = "Order details updated successfully!";
           
            return RedirectToAction(nameof(Details), new { orderId = orderHeaderFromDb.Id });

        }


        [HttpPost]
        [Authorize(Roles = SD.RoleAdmin + "," + SD.RoleEmployee)]
        public async Task<IActionResult> UpdateOrderStatus(string status)
        {
            var orderHeader = await _orderService.GetOrderByIdAsync(OrderHeader.Id);
          if(orderHeader == null)
            {
                TempData["error"] = "Order not found!";
                return RedirectToAction(nameof(Index));
            }

            string successMessage;

            switch (status) {
                case SD.StatusInProcess:
                    await _orderService.UpdateOrderStatusAsync(OrderHeader.Id,status);
                    successMessage = "Order status updated to In Process.";
                    break;

                case SD.StatusCancelled:
                case SD.StatusRefunded:
                    try
                    {
                        bool refundIssued = await _orderService.CancelOrderWithRefundAsync(OrderHeader.Id);
                        if (refundIssued)
                        {
                            successMessage = "Order Cancelled with Refund Successfully.";
                        }
                        else
                        {
                            successMessage = "Order Cancelled without Refund (No Payment Intent).";
                        }
                    }
                    catch (InvalidOperationException ex)
                    {
                        TempData["error"] =ex.Message;
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }
                    catch (Stripe.StripeException ex)
                    {
                        TempData["error"] =$"Error cancelling order: {ex.Message}";
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }
                    break;

                case SD.StatusShipped:
                    if (string.IsNullOrEmpty(OrderHeader.Carrier) || string.IsNullOrEmpty(OrderHeader.TrackingNumber))
                    {
                        TempData["error"] = "Carrier and Tracking Number are required to mark the order as Shipped.";
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }
                    await _orderService.UpdateOrderStatusAsync(OrderHeader.Id, SD.StatusShipped, OrderHeader.Carrier, OrderHeader.TrackingNumber);
                    successMessage = "Order status updated to Shipped.";
                    break;

                default:
                    TempData["error"] = "Invalid order status.";
                    return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
            }

            TempData["success"] = successMessage;

            return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });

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

            var orders = await _orderService.GetAllOrdersAsync(userId, status);
            return Json(new { data = orders });
        }


        #endregion

    }
}
