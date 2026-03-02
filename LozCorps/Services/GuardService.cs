using LozCorps.Models;

namespace LozCorps.Services
{
    public class GuardService : IGuardService
    {
        private readonly List<Guard> _guards = new();

        public List<Guard> GetAllGuards() => _guards;

        public Guard? GetById(int id) => 
            _guards.FirstOrDefault(g => g.Id == id);

        public Guard Create(Guard guard)
        {
            var nextId = _guards.Count == 0 ? 1 : _guards.Max(g => g.Id) + 1;

            guard.Id = nextId;

            _guards.Add(guard);

            return guard;
        }

        public bool Update (int id, Guard guard)
        {
            var g = _guards.FirstOrDefault(g => g.Id == id);

            if (g == null) return false;

            g.Name = guard.Name;
            g.Shift = guard.Shift;

            return true;
        }

        public bool Delete (int id)
        {
            var g = _guards.FirstOrDefault(g => g.Id == id);

            if (g == null) return false;

            _guards.Remove(g);

            return true;
        }
    }
}
