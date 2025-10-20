using Microsoft.AspNetCore.Mvc;
using hospital1.Data;

namespace hospital1.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly hospital1Context _context;

        public DoctorsController(hospital1Context context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var doctors = _context.Doctors.ToList();
            return View(doctors);
        }
    }
}
