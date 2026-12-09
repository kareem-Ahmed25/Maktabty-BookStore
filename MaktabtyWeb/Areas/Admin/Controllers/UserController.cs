using Maktabty.Business.Services;
using Maktabty.Business.Services.IServices;
using Maktabty.Models;
using Maktabty.Models.ViewModels;
using Maktabty.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MaktabtyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =SD.RoleAdmin+","+SD.RoleEmployee)]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IApplicationUserService _userService;

        public UserController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IApplicationUserService userService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userService = userService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> RoleManagement(string userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user is null)
            {
                return Json(new { success = false, message = "User not found" });
            }
            RoleManagementVM RoleVM = new()
            {
                ApplicationUser = user,
                RoleList = _roleManager.Roles.Select(r => new SelectListItem
                {
                    Text = r.Name,
                    Value = r.Name
                })
            };
            RoleVM.ApplicationUser.Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault();

            return View(RoleVM);
        }

        [HttpPost]
        public async Task<IActionResult> RoleManagement(RoleManagementVM roleManagementVM)
        {
            var user = await _userService.GetUserByIdAsync(roleManagementVM.ApplicationUser.Id);
            if (user is null)
            {
                return Json(new { success = false, message = "User not found" });
            }

           string oldRole = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
           
            if (!(roleManagementVM.ApplicationUser.Role == oldRole))
            {
                //update Role 
                await _userManager.RemoveFromRoleAsync(user, oldRole);
                await _userManager.AddToRoleAsync(user, roleManagementVM.ApplicationUser.Role);

            }

            TempData["success"] = "Role has been Updated";
            return RedirectToAction(nameof(Index));
        }




        public async Task<IActionResult> ChangePassword(string userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user is null)
            {
                return Json(new { success = false, message = "User not found" });
            }
            AdminChangePasswordVM adminChangePasswordVM = new()
            {
               UserEmail=user.Email,
               UserId=user.Id
            };
            return View(adminChangePasswordVM);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(AdminChangePasswordVM adminChangePasswordVM)
        {

            if (!ModelState.IsValid)
            {
                return View(adminChangePasswordVM);
            }

            var user = await _userService.GetUserByIdAsync(adminChangePasswordVM.UserId);
            if (user is null)
            {
                return NotFound();
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, adminChangePasswordVM.NewPassword);
          
            if (result.Succeeded)
            {
                TempData["success"] = "Password has been Changed Successfully";
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            adminChangePasswordVM.UserEmail = user.Email;
            return View(adminChangePasswordVM);
         
        }



        #region API CALLS
        [AllowAnonymous]

        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();

            foreach (var user in users)
            {
               user.Role=(await _userManager.GetRolesAsync(user)).FirstOrDefault();
            }

            return Json(new { data = users });
        }


        [HttpPost]
        public async Task<IActionResult> LockUnlock([FromBody] string userId)
        {
            var user = await _userService.GetUserByIdAsync(userId);

            if (user is null)
            {
                return Json(new { success = false, message = "User not found" });
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow);
                return Json(new { success = true, message = "User Unlocked Successfully" });
            }
            else {
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(1000));
                return Json(new { success = true, message = "User locked Successfully" });
            }
        }




        #endregion
    }
}
