using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly IDataService _dataService;

        public CategoriesController(IDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet]
        public ActionResult<List<Category>> GetAll()
        {
            var categories = _dataService.GetAllCategories();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public ActionResult<Category> GetById(string id)
        {
            var category = _dataService.GetCategoryById(id);
            
            if (category == null)
                return NotFound(new { message = "Category not found" });

            return Ok(category);
        }

        [HttpPost]
        public ActionResult<Category> Create([FromBody] Category category)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdCategory = _dataService.AddCategory(category);
            return CreatedAtAction(nameof(GetById), new { id = createdCategory.Id }, createdCategory);
        }

        [HttpPut("{id}")]
        public ActionResult<Category> Update(string id, [FromBody] Category category)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedCategory = _dataService.UpdateCategory(id, category);
            
            if (updatedCategory == null)
                return NotFound(new { message = "Category not found" });

            return Ok(updatedCategory);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(string id)
        {
            var result = _dataService.DeleteCategory(id);
            
            if (!result)
                return BadRequest(new { message = "Cannot delete category. It may be in use by products." });

            return Ok(new { message = "Category deleted successfully" });
        }
    }
}