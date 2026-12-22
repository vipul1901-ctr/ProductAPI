using Microsoft.EntityFrameworkCore;

namespace ProductAPI
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<(Product? Product, string? Error, int StatusCode)> CreateAsync(ProductDto dto);
        Task<bool> UpdateAsync(int id, ProductDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Product>> GetLowStockAsync(int threshold);
    }

    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Product>> GetAllAsync() => await _context.Products.ToListAsync();

        public async Task<Product?> GetByIdAsync(int id) => await _context.Products.FindAsync(id);

        public async Task<(Product? Product, string? Error, int StatusCode)> CreateAsync(ProductDto dto)
        {
            if (await _context.Products.AnyAsync(p => p.Name.ToLower() == dto.Name.ToLower()))
                return (null, $"Duplicate name: {dto.Name}", 409);

            var product = new Product
            {
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                Stock = dto.Stock,
                CreatedOn = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return (product, null, 201);
        }

        public async Task<bool> UpdateAsync(int id, ProductDto dto)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null) return false;
            existing.Name = dto.Name;
            existing.Category = dto.Category;
            existing.Price = dto.Price;
            existing.Stock = dto.Stock;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Product>> GetLowStockAsync(int threshold) =>
            await _context.Products.Where(p => p.Stock < threshold).OrderBy(p => p.Stock).ToListAsync();
    }
}