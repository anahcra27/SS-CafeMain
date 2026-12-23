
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

        public IEnumerable<MenuDto> GetAllMenus()
        {
            return _menu.GetAllMenus().Select(menu => new MenuDto
            {
                Id = menu.Id,
                MenuTitle = menu.MenuTitle,
                Description = menu.Description,
                Price = menu.Price,
                ImagePath = menu.ImagePath
            }).ToList();
        }

        public MenuDto GetMenuById(int menuId)
        {
            var menu = _menu.GetMenuById(menuId);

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

        public async Task AddMenu(MenuDto dto)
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

            _menu.AddMenu(menu);
        }

        public async Task UpdateMenu(int id, MenuDto dto)
        {
            var menu = _menu.GetMenuById(id);

            if (menu == null)
                throw new Exception("Menu not found");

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

                // Update database before deleting old image.
                _menu.UpdateMenu(menu);

                if (!string.IsNullOrWhiteSpace(oldImagePath))
                {
                    await _fileStorageService.DeleteFileAsync(
                        oldImagePath);
                }

                return;
            }

            // Preserve existing image if no new image is selected.
            _menu.UpdateMenu(menu);
        }

        public async Task DeleteMenu(int menuId)
        {
            var menu = _menu.GetMenuById(menuId);

            if (menu == null)
                throw new Exception("Menu not found");

            _menu.DeleteMenu(menuId);

            if (!string.IsNullOrWhiteSpace(menu.ImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    menu.ImagePath);
            }
        }
    }
}
