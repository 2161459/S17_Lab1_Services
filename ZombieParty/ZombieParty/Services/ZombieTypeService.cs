using ZombieParty.Models;
using ZombieParty.Models.Data;

namespace ZombieParty.Services
{
    public class ZombieTypeService
        : ServiceBaseAsync<ZombieType>, IZombieTypeService
    {
        public ZombieTypeService(ZombiePartyDbContext dbContext)
            : base(dbContext)
        {
        }

        public bool HasAssociatedZombies(int id)
        {
            return _dbContext.Zombies
                .Where(x => x.ZombieTypeId == id)
                .Any();
        }
    }
}
