using GymMangment.Models;
using GymMangment.dbContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymMangment.Controllers
{
    public class PlansController : Controller
    {
        private readonly GymDbContext dbContext;
        public PlansController()
        {
            dbContext=new GymDbContext();
        }






        public async Task<IActionResult> Index()
        {
            var plans = await dbContext.Plans.ToListAsync();
            return View(plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan= await dbContext.Plans.FindAsync(id);
            if(plan== null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

    }
}
