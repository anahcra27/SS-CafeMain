using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class MenuRepository : IMenu
    {
        private readonly AppDbContext _context;
        public MenuRepository(AppDbContext context)
        {
            _context = context;
        }
        public void AddMenu(Menu menu)
        {
            _context.Menus.Add(menu);
            _context.SaveChanges();
        }
        public IEnumerable<Menu> GetAllMenus()
        {
            return _context.Menus.ToList();
        }
        public Menu GetMenuById(int menuId)
        {
            return _context.Menus.Find(menuId);
        }
        public void UpdateMenu(Menu menu)
        {
            _context.Menus.Update(menu);
            _context.SaveChanges();
        }
        public void DeleteMenu(int menuId)
        {
            var menu = _context.Menus.Find(menuId);
            if (menu != null)
            {
                _context.Menus.Remove(menu);
                _context.SaveChanges();
            }
        }
    }
}
