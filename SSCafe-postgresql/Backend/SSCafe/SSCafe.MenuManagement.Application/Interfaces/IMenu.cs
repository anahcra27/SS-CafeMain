
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IMenu
    {
        Task<List<Menu>> GetAllMenusAsync();

        Task<Menu?> GetMenuByIdAsync(int menuId);

        Task AddMenuAsync(Menu menu);

        Task UpdateMenuAsync(Menu menu);

        Task DeleteMenuAsync(int menuId);
    }
}
