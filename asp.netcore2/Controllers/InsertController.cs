using Microsoft.AspNetCore.Mvc;
using asp.netcore2.Models;

namespace asp.netcore2.Controllers
{
    public class InsertController : Controller
    {
        Empdb dbobj = new Empdb();
        public IActionResult Index_pageload()
        {
            return View();
        }
        public IActionResult Index_click(Empcls emp)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5079/Emp/");
                var PostTask = client.PostAsJsonAsync<Empcls>("posttab", emp);
                PostTask.Wait();
                var result = PostTask.Result;
                if(result.IsSuccessStatusCode)
                {
                    return RedirectToAction("allprofile", "allemployee");
                }
            }
            return RedirectToAction("allprofile", "allemployee");
            //try
            //{
            //    if(ModelState.IsValid)
            //    {
            //        string resp = dbobj.insertdb(emp);
            //        TempData["msg"] = resp;
            //    }
            //}
            //catch(Exception ex)
            //{
            //    TempData["msg"] = ex.Message;
            //}
            //return View("Index_pageload");
        }
    }
}
