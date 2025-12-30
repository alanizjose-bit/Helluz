using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Helluz.Controllers
{
    [Authorize(Roles = "instructor")]

    public class VistaInstructorController : Controller
    {
        // GET: VistaAdminController
        public ActionResult Index()
        {
            return View();
        }

        
    }
}
