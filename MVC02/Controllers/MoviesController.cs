using Microsoft.AspNetCore.Mvc;

namespace ASPTest.Controllers
{
    public class MoviesController:Controller
    {
        public string Index()
        {
            return "Hello from MoviesController";
        }
        [HttpGet]// عشان تعرفنا ان اللي جاي بعدها ده action
        public IActionResult Getmove(int? id)
        {
            if (id == 0)
            {
                return BadRequest();
            } 
             else if(id>100)
            {
                return NotFound();
            } 
             else if (id > 0 && id < 100)
            {
                return Content($"hello with id:{id} is superman");
            }
             else
            {
                return Content("an error");
            }
        }

        [HttpGet]
        public IActionResult TestRedirect()
        {
            return Redirect("https://localhost:7154/Movies/GetMove/11");
        }
    }
}
