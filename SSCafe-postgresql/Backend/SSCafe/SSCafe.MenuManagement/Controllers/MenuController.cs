
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly MenuService _menuService;

        public MenuController(MenuService menuService)
        {
            _menuService = menuService;
        }

        // GET: api/Menu
        [HttpGet]
        public IActionResult GetAllMenus()
        {
            return Ok(_menuService.GetAllMenus());
        }

        // GET: api/Menu/1
        [HttpGet("{id}")]
        public IActionResult GetMenuById(int id)
        {
            var menu = _menuService.GetMenuById(id);

            if (menu == null)
                return NotFound(new { message = "Menu not found." });

            return Ok(menu);
        }

        // POST: api/Menu
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddMenu(
            [FromForm] MenuDto menuDto)
        {
            if (menuDto == null)
                return BadRequest("Menu details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _menuService.AddMenu(menuDto);

            return Ok(new
            {
                message = "Menu added successfully."
            });
        }

        // PUT: api/Menu/1
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateMenu(
            int id,
            [FromForm] MenuDto menuDto)
        {
            var existingMenu = _menuService.GetMenuById(id);

            if (existingMenu == null)
                return NotFound(new { message = "Menu not found." });

            await _menuService.UpdateMenu(id, menuDto);

            return Ok(new
            {
                message = "Menu updated successfully."
            });
        }

        // DELETE: api/Menu/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            try
            {
                await _menuService.DeleteMenu(id);

                return Ok(new
                {
                    message = "Menu deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
