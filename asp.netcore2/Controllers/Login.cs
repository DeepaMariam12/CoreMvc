using asp.netcore2.Models;
using Microsoft.AspNetCore.Mvc;

namespace asp.netcore2.Controllers
{
    public class Login : Controller
    {
        Empdb ob = new Empdb();
        public IActionResult Login_pageload()
        {
            return View();
        }
        public IActionResult Login_click(Empcls emp)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    int count = ob.Login(emp);
                    if(count==1)
                    {
                        return RedirectToAction("Profile_load", "profile", new { id = emp.empid });
                    }
                    else
                    {
                        TempData["msg"] = "Invalid id or name";
                    }
                }    
            }
            catch(Exception ex)
            {
                TempData["msg"] = ex.Message;
            }
            return View("Login_pageload");
        }
    }
}
