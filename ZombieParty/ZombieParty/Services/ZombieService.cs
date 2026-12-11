using Microsoft.EntityFrameworkCore;
using ZombieParty.Models;
using ZombieParty.Models.Data;

namespace ZombieParty.Services
{
    public class ZombieService
        : ServiceBaseAsync<Zombie>, IZombieService
    {
        public ZombieService(ZombiePartyDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<IReadOnlyList<Zombie>>
            GetAllByZombieTypeAsync(int zombieTypeId) //GetAllByZombieTypeAsync Parce que cette méthode est spécifique aux Zombies. Elle retourne tous les Zombies associés à un type précis.
        {
            return await _dbContext.Set<Zombie>()
                .Where(z => z.ZombieTypeId == zombieTypeId)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Zombie>> GetAllIndexAsync()
        {
            return await _dbContext.Set<Zombie>()
                .OrderBy(z => z.Name)
                .Include(z => z.ZombieType)
                .ToListAsync();
        }
        public bool ZombieNameExist(string name)
        {
            return _dbContext.Zombies
                .Any(x => x.Name == name);
        }
    }
}