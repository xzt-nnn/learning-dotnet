using BookDemo.Models.DTO;
using BookDemo.Models.VO;
using BookDemo.Services;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookDemo.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Detail()
        {
            string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdValue))
            {
                return Challenge();
            }
            int userId;
            if(!int.TryParse(userIdValue,out userId))
            {
                return Challenge();
            }
            UserDetailVO result = await _userService.getUserDetail(userId);
            return View("Detail", result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdValue))
            {
                return Challenge();
            }
            int userId;
            if (!int.TryParse(userIdValue, out userId))
            {
                return Challenge();
            }
            UserDetailVO result = await _userService.getUserDetail(userId);
            UserEditDTO userEditDTO = result.Adapt<UserEditDTO>();
            return View(userEditDTO);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditDTO userEditDTO)
        {
            string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdValue))
            {
                return Challenge();
            }
            int userId;
            if (!int.TryParse(userIdValue, out userId))
            {
                return Challenge();
            }
            await _userService.EditUser(userId,userEditDTO);
            UserDetailVO result = await _userService.getUserDetail(userId);
            return View("Detail", result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadAvatar(IFormFile? avatarFile)
        {
            string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdValue))
            {
                return Challenge();
            }

            int userId;
            if (!int.TryParse(userIdValue, out userId))
            {
                return Challenge();
            }

            string message = await _userService.UploadAvatar(userId, avatarFile);
            TempData["Message"] = message;

            return RedirectToAction("Detail");
        }
    }
}
