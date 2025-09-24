using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using sample.Data;
using sample.Models;

namespace sample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public CategoryController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]
        public ActionResult Get()
        {
            var category = dbContext.Categoryies.ToList();
     
            return Ok(category);

        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [HttpGet]
        [Route("Details")]
        public ActionResult Get(string id)
        {
            var category = dbContext.Categoryies.FirstOrDefault(x=>x.Id==id);
            if (category == null)
            {
                return NotFound($"category notfound for id-{id}");
            }

            return Ok(category);
        }

        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost]
        public ActionResult Create([FromBody] Category category)
        {
            dbContext.Categoryies.Add(category);
            
            dbContext.SaveChanges();
            return Ok();
        }
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut]
        public ActionResult Update([FromBody] Category category)
        {
            dbContext.Categoryies.Update(category);
            dbContext.SaveChanges();
            return NoContent();
        }
        [ProducesResponseType(StatusCodes.Status204NoContent)]
       
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        [HttpDelete]
 
        public ActionResult Delete(string id)
        {
            if (id == "0")
            {
                return BadRequest();
            }
            var category = dbContext.Categoryies.FirstOrDefault(x => x.Id == id);

            if (category == null)
            {
                return NotFound();
            }
            dbContext.Categoryies.Remove(category);
            dbContext.SaveChanges();
            return NoContent();
}
    }
}
