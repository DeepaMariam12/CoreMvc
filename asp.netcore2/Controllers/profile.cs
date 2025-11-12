using asp.netcore2.Models;
using Microsoft.AspNetCore.Mvc;

namespace asp.netcore2.Controllers
{
    public class profile : Controller
    {
        Empdb obj = new Empdb();
        public IActionResult Profile_load(int id)
        {
            Empcls getlist = obj.profileview(id);
            return View(getlist);
        }
        public IActionResult profile_update_click(Empcls dbobj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string resp = obj.updatedb(dbobj);
                    TempData["msg"] = resp;
                }
                
            }
            catch(Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return View("Profile_load");
        }
    }
}
