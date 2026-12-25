
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class MenuService
    {
        private readonly IMenu _menu;
        private readonly IFileStorageService _fileStorageService;

        public MenuService(
            IMenu menu,
            IFileStorageService fileStorageService)
        {
            _menu = menu;
            _fileStorageService = fileStorageService;
        }

        public async Task<List<MenuDto>> GetAllMenusAsync()
        {
            var menus = await _menu.GetAllMenusAsync();

            return menus.Select(menu => new MenuDto
            {
                Id = menu.Id,
                MenuTitle = menu.MenuTitle,
                Description = menu.Description,
                Price = menu.Price,
                ImagePath = menu.ImagePath
            }).ToList();
        }

        public async Task<MenuDto?> GetMenuByIdAsync(int menuId)
        {
            var menu = await _menu.GetMenuByIdAsync(menuId);

            if (menu == null)
                return null;

            return new MenuDto
            {
                Id = menu.Id,
                MenuTitle = menu.MenuTitle,
                Description = menu.Description,
                Price = menu.Price,
                ImagePath = menu.ImagePath
            };
        }

        public async Task AddMenuAsync(MenuDto dto)
        {
            string imagePath = null;

            if (dto.Image != null && dto.Image.Length > 0)
            {
                imagePath = await _fileStorageService.UploadFileAsync(
                    dto.Image, "menu");
            }

            var menu = new Menu
            {
                MenuTitle = dto.MenuTitle,
                Description = dto.Description,
                Price = dto.Price,
                ImagePath = imagePath
            };

            await _menu.AddMenuAsync(menu);
        }

        public async Task UpdateMenuAsync(int id, MenuDto dto)
        {
            var menu = await _menu.GetMenuByIdAsync(id);

            if (menu == null)
                throw new KeyNotFoundException("Menu not found");

            menu.MenuTitle = dto.MenuTitle;
            menu.Description = dto.Description;
            menu.Price = dto.Price;

            if (dto.Image != null && dto.Image.Length > 0)
            {
                string oldImagePath = menu.ImagePath;

                string newImagePath =
                    await _fileStorageService.UploadFileAsync(
                        dto.Image, "menu");

                menu.ImagePath = newImagePath;

                await _menu.UpdateMenuAsync(menu);

                if (!string.IsNullOrWhiteSpace(oldImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(
                        oldImagePath);
                }

                return;
            }

            await _menu.UpdateMenuAsync(menu);
        }

        public async Task DeleteMenuAsync(int menuId)
        {
            var menu = await _menu.GetMenuByIdAsync(menuId);

            if (menu == null)
                throw new KeyNotFoundException("Menu not found");

            await _menu.DeleteMenuAsync(menuId);

            if (!string.IsNullOrWhiteSpace(menu.ImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    menu.ImagePath);
            }
        }
    }
}
