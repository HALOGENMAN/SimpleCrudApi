using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SimpleCrudApi.Controllers
{   
    record Item(int Id, string Name, string Description);

    

    [Route("api/[controller]")]
    [ApiController]
    public class CrudData : ControllerBase
    {
        private IList<Item> items = new List<Item>
        {
            new Item(1, "Item1", "Description1"),
            new Item(2, "Item2", "Description2"),
            new Item(3, "Item3", "Description3"),
            new Item(4, "Item4", "Description4"),
            new Item(5, "Item5", "Description5")
        };

        [HttpGet]
        public IActionResult GetItems()
        {
            return Ok(new
            {
                Success = true,
                Data = items
            });
        }
    }
}
