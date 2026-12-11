using ZombieParty.Models;

namespace ZombieParty.Services
{
    public interface IZombieTypeService : IServiceBaseAsync<ZombieType>
    {
    }

}
//Pourquoi l'interface est vide ?

//Parce qu'elle hérite déjà des cinq méthodes CRUD de IServiceBaseAsync.

//Plus tard, nous allons ajouter des méthodes spécifiques aux ZombieTypes.