using InventoryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDataService _dataService;

        public DashboardController(IDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet("summary")]
        public ActionResult GetSummary()
        {
            var products = _dataService.GetAllProducts();
            var categories = _dataService.GetAllCategories();

            var summary = new
            {
                totalProducts = products.Count,
                totalCategories = categories.Count,
                lowStockProducts = products.Count(p => p.StockQuantity < 5),
                activeProducts = products.Count(p => p.Status == "Active"),
                totalInventoryValue = products.Sum(p => p.Price * p.StockQuantity)
            };

            return Ok(summary);
        }
    }
}