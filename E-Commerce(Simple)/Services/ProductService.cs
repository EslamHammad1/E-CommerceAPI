using E_Commerce_Simple_.Data;
using E_Commerce_Simple_.DTOs;
using E_Commerce_Simple_.Interfaces;
using E_Commerce_Simple_.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Simple_.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        public ProductService(ApplicationDbContext _context)
        {
          this._context = _context;
        }
        /// <summary>
        /// Create a new product
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ProductDTO> CreateProduct(CreateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                OldPrice = request.OldPrice,
                ImageUrl = request.ImageUrl,
                Category = request.Category,
                Stock = request.Stock,
                Badge = request.Badge,
                Rating = request.Rating,
                CreatedAt = DateTime.Now
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return MapToDTO(product);
        }
        /// <summary>
        /// Get all products with optional filtering by category and search term
        /// </summary>
        /// <param name="category"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<List<ProductDTO>> GetAllProducts(string category = null, string search = null)
        {
            var query = _context.Products.AsQueryable();
            if (!String.IsNullOrEmpty(category) && category != "all")
            {
                query = query.Where(p => p.Category == category);
            }
            if (!String.IsNullOrEmpty(search))
            {
                query = query.Where(p =>
                p.Name.Contains(search) ||
                p.Description.Contains(search));
            }

            var products = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();

            return products.Select(p => MapToDTO(p)).ToList();
        }
        /// <summary>
        /// Get product by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<ProductDTO> GetProductById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new Exception("Product not found");
            }
            return MapToDTO(product);
        }
        /// <summary>
        ///  update product by ID
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ProductDTO> UpdateProduct(int id, UpdateProductRequest request)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new Exception("Product not found");
            }
            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.OldPrice = request.OldPrice;
            product.ImageUrl = request.ImageUrl;
            product.Category = request.Category;
            product.Stock = request.Stock;
            product.Badge = request.Badge;
            product.Rating = request.Rating;
            await _context.SaveChangesAsync();
            return MapToDTO(product);
        }

        /// <summary>
        /// Delete product by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return false;
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
        /// <summary>
        /// Map Product to ProductDTO
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        private ProductDTO MapToDTO(Product product)
        {
            return new ProductDTO
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                OldPrice = product.OldPrice,
                ImageUrl = product.ImageUrl,
                Category = product.Category,
                Stock = product.Stock,
                Badge = product.Badge,
                Rating = product.Rating,
            };
        }
    }
}
