using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZombieParty.Models;
using ZombieParty.Models.Data;
using ZombieParty.Utility;
using ZombieParty.ViewModels;
using ZombieParty.Services;

namespace ZombieParty.Controllers
{
    public class ZombieTypeController : Controller
    {
        //private ZombiePartyDbContext _baseDonnees { get; set; }

        //public ZombieTypeController(ZombiePartyDbContext baseDonnees)
        //{
        //    _baseDonnees = baseDonnees;
        //}
        private IZombieTypeService _serviceZT { get; set; }

        public ZombieTypeController(IZombieTypeService serviceZT)
        {
            _serviceZT = serviceZT;
        }

        public async Task<IActionResult> Index()
        {
            //Maintenant, ton contrôleur communique avec le service plutôt que directement avec la BD.
            //List<ZombieType> zombieTypesList = await _baseDonnees.ZombieTypes.ToListAsync();

            //return View(zombieTypesList);
            return View(await _serviceZT.GetAllAsync());
        }

        //    public async Task<IActionResult> Details(int id)
        //    {
        //        var zombies = await _baseDonnees.Zombies.Where(z => z.ZombieTypeId == id).ToListAsync();

        //        ZombieTypeVM zombieTypeVM = new()
        //        {
        //            ZombieType = new(),
        //            ZombiesList = zombies,
        //            ZombiesCount = zombies.Count(),
        //            PointsAverage = zombies.Average(p => p.Point)
        //        };

        //        zombieTypeVM.ZombieType = await _baseDonnees.ZombieTypes.FirstOrDefaultAsync(zt => zt.Id == id);
        //        return View(zombieTypeVM);
        //    }


        //GET CREATE
        public IActionResult Create()
        {
            //ici pas grand intérêt à la mettre async
            return View();
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ZombieType zombieType)
        {
            if (ModelState.IsValid)
            {
                // Ajouter à la BD
                await _serviceZT.CreateAsync(zombieType);
                TempData[AppConstants.Success] = $"{zombieType.TypeName} zombie type added";
                return RedirectToAction(nameof(Index));
            }

            return View(zombieType);
        }

        public async Task<IActionResult> Edit(int id)
        {
            ZombieType? zombieType = await _serviceZT.GetByIdAsync(id);
            if (zombieType == null)
            {
                return NotFound();
            }

            return View(zombieType);
        }

        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public async Task<IActionResult> Edit(ZombieType zombieType)
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            _baseDonnees.ZombieTypes.Update(zombieType);
        //           await _baseDonnees.SaveChangesAsync();
        //            TempData[AppConstants.Success] = $"ZombieType {zombieType.TypeName} has been modified";
        //            return this.RedirectToAction("Index");
        //        }

        //        return View(zombieType);
        //    }

        //    public async Task<IActionResult> Delete(int id)
        //    {
        //        ZombieType? zombieType = await _baseDonnees.ZombieTypes.FindAsync(id);
        //        if (zombieType == null)
        //        {
        //            return NotFound();
        //        }

        //        return View(zombieType);
        //    }

        //    [HttpPost]
        //    [ValidateAntiForgeryToken]
        //    public async Task<IActionResult> DeletePost(int id)
        //    {
        //        ZombieType? zombieType = await _baseDonnees.ZombieTypes.FindAsync(id);
        //        if (zombieType == null)
        //        {
        //            return NotFound();
        //        }

        //        _baseDonnees.ZombieTypes.Remove(zombieType);
        //         await _baseDonnees.SaveChangesAsync();
        //        TempData[AppConstants.Success] = $"ZombieType {zombieType.TypeName} has been removed";
        //        return RedirectToAction("Index");
        //    }
    }
}
