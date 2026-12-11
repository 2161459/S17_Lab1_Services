using ZombieParty.Models;
using ZombieParty.Models.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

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
            var associatedZombies = _dbContext.Zombies
                .Where(x => x.ZombieTypeId == id) //filtre les Zombies qui possèdent le ZombieTypeId recherché.
                .Any(); //retourne true s'il existe au moins un résultat.
            return associatedZombies;

        }



        public override async Task DeleteAsync(int id) //Override pour remplacer le comportement original de DeleteAsync uniquement pour ZombieType.
        {
            var zombieType = await GetByIdAsync(id);

            if (zombieType == null)
            {
                return;
            }

            if (HasAssociatedZombies(id))
            {
                zombieType.IsDisponible = false;

                await EditAsync(zombieType);
            }
            else
            {
                await base.DeleteAsync(id); //Pour appeler la méthode originale dans la classe parente sans réécrire le code de suppression.
            }
        }
        public IEnumerable<SelectListItem> ListZombieTypeDisponible()
        {
            var zombieTypeDisponibleList = _dbContext.ZombieTypes
                .Where(zt => zt.IsDisponible == true)
                .Select(t => new SelectListItem
                {
                    Text = t.TypeName,
                    Value = t.Id.ToString()
                })
                .OrderBy(t => t.Text);

            return zombieTypeDisponibleList;
        }
    }
  }

