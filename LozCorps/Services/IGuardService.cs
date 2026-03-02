using LozCorps.Models;

namespace LozCorps.Services
{
    public interface IGuardService
    {
        List<Guard> GetAllGuards();
        Guard? GetById(int id);
        Guard Create(Guard guard);
        bool Update(int id, Guard guard);
        bool Delete(int id);
    }
}
