using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConventionalRouting.Controllers
{
  
   
    public class ValuesController : ControllerBase
    {
        public IActionResult Index()
        {
            return Ok("Conventional Routing");
        }

        public IActionResult Details(int id)
        {
            return Ok(id);
        }

    }
}
