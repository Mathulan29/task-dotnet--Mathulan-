using InventoryAPI.Models;
using System.Text.Json;

namespace InventoryAPI.Services
{
    public class JsonDataService : IDataService
    {
        private readonly string _dataFilePath;
        private readonly object _lock = new object();

        public JsonDataService(IWebHostEnvironment env)
        {
            _dataFilePath = Path.Combine(env.ContentRootPath, "data.json");
            InitializeDataFile();
        }

        private void InitializeDataFile()
        {
            if (!File.Exists(_dataFilePath))
            {
                var initialData = new DataStore
                {
                    Categories = new List<Category>
                    {
                        new Category { Id = "1", Name = "Electronics", Description = "Electronic devices and accessories" },
                        new Category { Id = "2", Name = "Clothing", Description = "Apparel and fashion items" },
                        new Category { Id = "3", Name = "Food & Beverages", Description = "Food items and drinks" }
                    },
                    Products = new List<Product>
                    {
                        new Product 
                        { 
                            Id = "1", 
                            ProductName = "Laptop", 
                            ProductCode = "ELEC-001", 
                            CategoryId = "1", 
                            Price = 1000.00m, 
                            StockQuantity = 15, 
                            Status = "Active" 
                        },
                        new Product 
                        { 
                            Id = "2", 
                            ProductName = "T-Shirt", 
                            ProductCode = "CLO-001", 
                            CategoryId = "2", 
                            Price = 19.99m, 
                            StockQuantity = 3, 
                            Status = "Active" 
                        }
                    }
                };
                SaveData(initialData);
            }
        }

        public DataStore GetData()
        {
            lock (_lock)
            {
                try
                {
                    var jsonString = File.ReadAllText(_dataFilePath);
                    return JsonSerializer.Deserialize<DataStore>(jsonString) ?? new DataStore();
                }
                catch
                {
                    return new DataStore();
                }
            }
        }

        public void SaveData(DataStore data)
        {
            lock (_lock)
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var jsonString = JsonSerializer.Serialize(data, options);
                File.WriteAllText(_dataFilePath, jsonString);
            }
        }

        // Product Operations
        public List<Product> GetAllProducts()
        {
            return GetData().Products;
        }

        public Product? GetProductById(string id)
        {
            return GetData().Products.FirstOrDefault(p => p.Id == id);
        }

        public Product AddProduct(Product product)
        {
            var data = GetData();
            product.Id = Guid.NewGuid().ToString();
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;
            data.Products.Add(product);
            SaveData(data);
            return product;
        }

        public Product? UpdateProduct(string id, Product product)
        {
            var data = GetData();
            var existingProduct = data.Products.FirstOrDefault(p => p.Id == id);
            
            if (existingProduct == null)
                return null;

            existingProduct.ProductName = product.ProductName;
            existingProduct.ProductCode = product.ProductCode;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.Price = product.Price;
            existingProduct.StockQuantity = product.StockQuantity;
            existingProduct.Status = product.Status;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            SaveData(data);
            return existingProduct;
        }

        public bool DeleteProduct(string id)
        {
            var data = GetData();
            var product = data.Products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
                return false;

            data.Products.Remove(product);
            SaveData(data);
            return true;
        }

        // Category Operations
        public List<Category> GetAllCategories()
        {
            return GetData().Categories;
        }

        public Category? GetCategoryById(string id)
        {
            return GetData().Categories.FirstOrDefault(c => c.Id == id);
        }

        public Category AddCategory(Category category)
        {
            var data = GetData();
            category.Id = Guid.NewGuid().ToString();
            category.CreatedAt = DateTime.UtcNow;
            category.UpdatedAt = DateTime.UtcNow;
            data.Categories.Add(category);
            SaveData(data);
            return category;
        }

        public Category? UpdateCategory(string id, Category category)
        {
            var data = GetData();
            var existingCategory = data.Categories.FirstOrDefault(c => c.Id == id);
            
            if (existingCategory == null)
                return null;

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;
            existingCategory.UpdatedAt = DateTime.UtcNow;

            SaveData(data);
            return existingCategory;
        }

        public bool DeleteCategory(string id)
        {
            var data = GetData();
            var category = data.Categories.FirstOrDefault(c => c.Id == id);
            
            if (category == null)
                return false;

            // Check if any products are using this category
            if (data.Products.Any(p => p.CategoryId == id))
                return false;

            data.Categories.Remove(category);
            SaveData(data);
            return true;
        }
    }
}