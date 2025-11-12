using asp.netcore2.Models;
using Microsoft.AspNetCore.Mvc;

namespace asp.netcore2.Controllers
{
    public class allemployee : Controller
    {
        Empdb obj = new Empdb();
        public IActionResult allprofile()
        {
            List<Empcls> employee = null;
            using(var client=new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5079/Emp/");
                var responetask = client.GetAsync("GetAlltab");
                responetask.Wait();
                var result = responetask.Result;
                if(result.IsSuccessStatusCode)
                {
                    var readtask = result.Content.ReadAsAsync<List<Empcls>>();
                    readtask.Wait();
                    employee = readtask.Result;
                }
            }
            return View(employee);
            //List<Empcls> list = obj.selectdb();
            //return View(list);
        }
    }
}
