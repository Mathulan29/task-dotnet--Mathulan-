using InventoryAPI.Models;
using InventoryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IDataService _dataService;

        public ProductsController(IDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet]
        public ActionResult<List<Product>> GetAll([FromQuery] string? category, [FromQuery] string? search)
        {
            var products = _dataService.GetAllProducts();

            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.CategoryId == category).ToList();
            }

            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => 
                    p.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.ProductCode.Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            return Ok(products);
        }

        [HttpGet("{id}")]
        public ActionResult<Product> GetById(string id)
        {
            var product = _dataService.GetProductById(id);
            
            if (product == null)
                return NotFound(new { message = "Product not found" });

            return Ok(product);
        }

        [HttpPost]
        public ActionResult<Product> Create([FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = _dataService.GetCategoryById(product.CategoryId);
            if (category == null)
                return BadRequest(new { message = "Invalid category" });

            var createdProduct = _dataService.AddProduct(product);
            return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
        }

        [HttpPut("{id}")]
        public ActionResult<Product> Update(string id, [FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = _dataService.GetCategoryById(product.CategoryId);
            if (category == null)
                return BadRequest(new { message = "Invalid category" });

            var updatedProduct = _dataService.UpdateProduct(id, product);
            
            if (updatedProduct == null)
                return NotFound(new { message = "Product not found" });

            return Ok(updatedProduct);
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(string id)
        {
            var result = _dataService.DeleteProduct(id);
            
            if (!result)
                return NotFound(new { message = "Product not found" });

            return Ok(new { message = "Product deleted successfully" });
        }
    }
}