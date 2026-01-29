using E_Commerce_Simple_.DTOs;

namespace E_Commerce_Simple_.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDTO>> GetAllProducts(string category = null, string search = null);
        Task<ProductDTO> GetProductById(int id);
        Task<ProductDTO> CreateProduct(CreateProductRequest request);
        Task<ProductDTO> UpdateProduct(int id, UpdateProductRequest request);
        Task<bool> DeleteProduct(int id);
    }
}// ممكن نبقي نشيل الديليت والابديت والكريت ويبقي ليهم امترفيس لوحدهم 
