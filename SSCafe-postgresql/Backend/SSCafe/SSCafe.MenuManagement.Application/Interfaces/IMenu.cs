using SSCafe.MenuManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IMenu
    {
        IEnumerable<Menu> GetAllMenus();
        Menu GetMenuById(int menuId);
        void AddMenu(Menu menu);
        void UpdateMenu(Menu menu);
        void DeleteMenu(int menuId);
    }
}
