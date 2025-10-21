using Demo_Assingment.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo_Assingment.Controllers
{
    public class MoviesController : Controller
    {
        public string  Index()
        {
            return $"Hello From Index";
        }

        //Get BaseUrl/Movies/GetMovies? id?=10&name=Filmname
        [HttpGet]
        #region Example 1
        //public ContentResult GetMovie(int? id , string name)
        //{
        //    //ContentResult result = new ContentResult();
        //    //result.Content = $"Movie :: {id} </br> {name}";
        //    //result.ContentType = "text/html";
        //    //result.StatusCode = 700 ;

        //    //return result;

        //    return Content($"Movie :: {id} </br> {name}" , "text/html");
        //} 
        #endregion
        public IActionResult GetMovie(int? id , string name)
        {
            //if id = 0 -> bad request
            //id < 10 -> not found
            //id >= 10 -> return data

            if (id == 0) return BadRequest();
            else if (id < 10) return  NotFound();
            else return Content($"Movie With Name : {name} ,, Id : {id}");
        }


        //Get BaseUrl/Movies/TestRedirectToAction
        [HttpGet]
        public IActionResult TestRedirectToAction()
        {
            return RedirectToRoute("Default", new { Controller = "Movies", Action = "GetMovie" , id = 16 , name = "test"});
            //return RedirectToAction("GetMovie");//In Same Controller
            //return RedirectToAction(nameof(GetMovie),"Movies", new {id = 15 , name = "test"});//Different Controller
            //return Redirect("https://localhost:7117/Movies/GetMovie?id=15&name=test");
            //return Redirect("https://www.amazon.eg/s?k=amazon&language=ar_AE&adgrpid=148220656974&hvadid=672482619332&hvdev=c&hvlocphy=9198119&hvnetw=g&hvqmt=e&hvrand=12899841535400416267&hvtargid=kwd-10573980&hydadcr=1513_2304419&tag=txtgostddear-21&ref=pd_sl_7opjby8y4h_e");
        }

        [HttpPost]
        public IActionResult TestModelBindeing([FromRoute]int id , [FromQuery]string name)
        {

            return Content($"Hello {name} your id is {id}");
        }

        [HttpGet]
        public IActionResult AddMovie(string Title, Movie movie, int Id, int[] arr)
        {
            //if (movie is null) return BadRequest();
            //else
            return Content($"Hello {arr[0]} your id is {arr[1]}");
        }


        //[HttpPost]
        //public IActionResult AddMovie([FromHeader] int Id , [FromHeader] string Title)
        //{
        //     return Content($"Hello {Title} your id is {Id}");
        //}
    }
}
