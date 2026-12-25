
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly MenuService _menuService;

        public MenuController(MenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMenus()
        {
            var menus = await _menuService.GetAllMenusAsync();
            return Ok(menus);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMenuById(int id)
        {
            var menu = await _menuService.GetMenuByIdAsync(id);

            if (menu == null)
                return NotFound(new { message = "Menu not found." });

            return Ok(menu);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddMenu(
            [FromForm] MenuDto menuDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _menuService.AddMenuAsync(menuDto);

            return Ok(new
            {
                message = "Menu added successfully."
            });
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateMenu(
            int id,
            [FromForm] MenuDto menuDto)
        {
            var existingMenu = await _menuService.GetMenuByIdAsync(id);

            if (existingMenu == null)
                return NotFound(new { message = "Menu not found." });

            await _menuService.UpdateMenuAsync(id, menuDto);

            return Ok(new
            {
                message = "Menu updated successfully."
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var existingMenu = await _menuService.GetMenuByIdAsync(id);

            if (existingMenu == null)
                return NotFound(new { message = "Menu not found." });

            await _menuService.DeleteMenuAsync(id);

            return Ok(new
            {
                message = "Menu deleted successfully."
            });
        }
    }
}
