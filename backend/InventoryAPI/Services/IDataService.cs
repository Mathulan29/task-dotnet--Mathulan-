using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public interface IDataService
    {
        DataStore GetData();
        void SaveData(DataStore data);
        
        // Product operations
        List<Product> GetAllProducts();
        Product? GetProductById(string id);
        Product AddProduct(Product product);
        Product? UpdateProduct(string id, Product product);
        bool DeleteProduct(string id);
        
        // Category operations
        List<Category> GetAllCategories();
        Category? GetCategoryById(string id);
        Category AddCategory(Category category);
        Category? UpdateCategory(string id, Category category);
        bool DeleteCategory(string id);
    }
}