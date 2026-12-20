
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
            var menus = _menuService.GetAllMenus();
            return Ok(menus);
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
        public IActionResult AddMenu([FromBody] MenuDto menuDto)
        {
            if (menuDto == null)
                return BadRequest("Menu details are required.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _menuService.AddMenu(menuDto);

            return Ok(new
            {
                message = "Menu added successfully."
            });
        }

        // PUT: api/Menu
        [HttpPut ("{id}")]
        public IActionResult UpdateMenu(int id, [FromBody] MenuDto menuDto)
        {
            var existingMenu = _menuService.GetMenuById(id);
            if (existingMenu == null)
                return NotFound(new { message = "Menu not found." });

            _menuService.UpdateMenu(id,menuDto);
            return Ok(new
            {
                message = "Menu updated successfully."
            });
        }

        // DELETE: api/Menu/1
        [HttpDelete("{id}")]
        public IActionResult DeleteMenu(int id)
        {
            try
            {
                _menuService.DeleteMenu(id);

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
