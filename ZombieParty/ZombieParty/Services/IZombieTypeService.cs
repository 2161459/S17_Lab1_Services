using ZombieParty.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ZombieParty.Services
{
    public interface IZombieTypeService : IServiceBaseAsync<ZombieType>
    {
        bool HasAssociatedZombies(int id);

        public IEnumerable<SelectListItem> ListZombieTypeDisponible();
    }

}
//Pourquoi l'interface est vide ?

//Parce qu'elle hérite déjà des cinq méthodes CRUD de IServiceBaseAsync.

//Plus tard, nous allons ajouter des méthodes spécifiques aux ZombieTypes.