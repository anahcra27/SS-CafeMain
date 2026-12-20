using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SSCafe.MenuManagement.Application.Services
{
    public class MenuService
    {
        private readonly IMenu _menu;
        public MenuService(IMenu menu)
        {
            _menu = menu;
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
            {
                return null;
            }
            return new MenuDto
            {
                Id = menu.Id,
                MenuTitle = menu.MenuTitle,
                Description = menu.Description,
                Price = menu.Price,
                ImagePath = menu.ImagePath
            };
        }

        public void AddMenu(MenuDto menuDto)
        {
            var menu = new Menu
            {
                MenuTitle = menuDto.MenuTitle,
                Description = menuDto.Description,
                Price = menuDto.Price,
                ImagePath = menuDto.ImagePath
            };
            _menu.AddMenu(menu);
        }

        public void UpdateMenu(int id, MenuDto menuDto)
        {
            var menu = _menu.GetMenuById(id);

            if (menu == null)
            {
                throw new Exception("Menu not found");
            }

            menu.MenuTitle = menuDto.MenuTitle;
            menu.Description = menuDto.Description;
            menu.Price = menuDto.Price;
            menu.ImagePath = menuDto.ImagePath;

            _menu.UpdateMenu(menu);
        }

        public void DeleteMenu(int menuId)
        {
            var menu = _menu.GetMenuById(menuId);
            if (menu == null)
            {
                throw new Exception("Menu not found");
            }
            _menu.DeleteMenu(menuId);
        }
    }
}