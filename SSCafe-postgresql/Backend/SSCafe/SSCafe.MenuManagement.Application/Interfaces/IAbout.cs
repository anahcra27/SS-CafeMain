using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IAbout
    {
        IEnumerable<About> GetAllAbouts();
        About GetAboutById(int aboutId);
        void AddAbout(About about);
        void UpdateAbout(About about);
        void DeleteAbout(int aboutId);
    }
}
