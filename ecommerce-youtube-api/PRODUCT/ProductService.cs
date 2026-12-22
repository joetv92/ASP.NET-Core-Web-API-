using System.Linq;
using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace PRODUCT
{
    public class ProductService : IProductService
    {
        private readonly EcommerceYoutubeContext _context;

        public ProductService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<Product> FindProductDb(int id)
        {
            Product product = await _context.Products
                                    .Include(p => p.ProductColors)
                                    .Include(p => p.ProductSizes)
                                    .Where(x => x.ProductId == id).FirstOrDefaultAsync();
            return product;
        }
        private void Merge(ProductDto source, Product destination)
        {
            destination.Name = source.Name;
            destination.Description = source.Description;
            destination.Sku = source.Sku;
            destination.Price = source.Price;
            destination.StockQuantity = source.StockQuantity;
            destination.CategoryId = source.CategoryId;
            destination.BrandId = source.BrandId;
            destination.IsFeatured = source.IsFeatured;
            destination.IsSale = source.IsSale;
            destination.IsNew = source.IsNew;
        }
        public async Task<ApiResponse<IEnumerable<ProductDto>>> GetAllProductsAsync(
            int page,
            int take,
            List<int> colorIds = null,
            List<int> sizeIds = null,
            List<int> categoryIds = null,
            List<int> brandIds = null)
        {
            try
            {
                int from = (page - 1) * take;
                var query = _context.Products
                    .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                    .Include(p => p.ProductSizes).ThenInclude(ps => ps.Size)
                    .Include(p => p.PromotionProducts).ThenInclude(pp => pp.Promotion)
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .AsQueryable();
                // Appliquer les filtres
                if (colorIds != null && colorIds.Any())
                {
                    query = query.Where(p => p.ProductColors.Any(pc => colorIds.Contains(pc.ColorId)));
                }

                if (sizeIds != null && sizeIds.Any())
                {
                    query = query.Where(p => p.ProductSizes.Any(ps => sizeIds.Contains(ps.SizeId)));
                }

                if (categoryIds != null && categoryIds.Any())
                {
                    query = query.Where(p => categoryIds.Contains(p.CategoryId));
                }

                if (brandIds != null && brandIds.Any())
                {
                    query = query.Where(p => brandIds.Contains(p.BrandId));
                }
                int count = await query.CountAsync();
                var products = await query
                    .Skip(from).Take(take)
                    .AsNoTracking()
                    .ToListAsync();
                if (!products.Any())
                    return new ApiResponse<IEnumerable<ProductDto>>([], ResponseStatusCode.NoContent, "");
                var result = products.Select(x => new ProductDto(x)).ToList();
                return new ApiResponse<IEnumerable<ProductDto>>(result, ResponseStatusCode.Success, count, "Products retrieved successfully");
                //return new ApiResponse<IEnumerable<ProductDto>>(result , 200, 5, "Products retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<ProductDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<ProductDto>(null, ResponseStatusCode.BadRequest, "Invalid Product ID");
            try
            {
                var product = await _context.Products
                .Include(p => p.ProductColors).ThenInclude(pc => pc.Color)
                .Include(p => p.ProductSizes).ThenInclude(ps => ps.Size)
                .Include(p => p.PromotionProducts).ThenInclude(pp => pp.Promotion)
                .Where(s => s.ProductId == id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
                if (product is null)
                    return new ApiResponse<ProductDto>(null, ResponseStatusCode.NoContent, "Product not found");
                return new ApiResponse<ProductDto>(new ProductDto(product), ResponseStatusCode.Success, "Product retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<ProductDto>> CreateProductAsync(ProductDto productDto)
        {
            if (productDto is null)
                return new ApiResponse<ProductDto>(null, ResponseStatusCode.BadRequest, "Product data cannot be null");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var productToAdd = productDto.ToProduct();
                await _context.Products.AddAsync(productToAdd);
                await _context.SaveChangesAsync();

                // Ajout des couleurs associées
                if (productDto.ProductColors != null)
                {
                    foreach (var color in productDto.ProductColors)
                    {
                        var productColor = new ProductColor
                        {
                            ProductId = productToAdd.ProductId,
                            ColorId = color.ColorId
                        };
                        await _context.ProductColors.AddAsync(productColor);
                    }
                }
                if (productDto.ProductSizes != null)
                {
                    foreach (var size in productDto.ProductSizes)
                    {
                        var productSize = new ProductSize
                        {
                            ProductId = productToAdd.ProductId,
                            SizeId = size.SizeId
                        };
                        await _context.ProductSizes.AddAsync(productSize);
                    }
                }
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return new ApiResponse<ProductDto>(new ProductDto(productToAdd), ResponseStatusCode.Success, "Product created successfully");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

        }

        public async Task<ApiResponse<ProductDto>> UpdateProductAsync(ProductDto productDto)
        {
            if (productDto.ProductId <= 0)
                return new ApiResponse<ProductDto>(null, ResponseStatusCode.BadRequest, "Invalid Product ID");
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var productToUpdate = await FindProductDb(productDto.ProductId);
                if (productToUpdate is null)
                    return new ApiResponse<ProductDto>(null, ResponseStatusCode.BadRequest, "");

                
                // Supprimer tous les ProductColors existants
                if (productToUpdate.ProductColors.Count > 0)
                {
                    _context.ProductColors.RemoveRange(productToUpdate.ProductColors);
                }
                // Supprimer tous les ProductSizes existants
                if (productToUpdate.ProductSizes.Count > 0)
                {
                    _context.ProductSizes.RemoveRange(productToUpdate.ProductSizes);
                }
                // Ajouter les nouveaux ProductColors
                if (productDto.ProductColors != null)
                {
                    foreach (var color in productDto.ProductColors)
                    {
                        var productColor = new ProductColor
                        {
                            ProductId = productToUpdate.ProductId,
                            ColorId = color.ColorId
                        };
                        await _context.ProductColors.AddAsync(productColor);
                    }
                }
                if (productDto.ProductSizes != null)
                {
                    foreach (var size in productDto.ProductSizes)
                    {
                        var productSize = new ProductSize
                        {
                            ProductId = productToUpdate.ProductId,
                            SizeId = size.SizeId
                        };
                        await _context.ProductSizes.AddAsync(productSize);
                    }
                }
                Merge(productDto, productToUpdate);
                _context.Entry(productToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return new ApiResponse<ProductDto>(new ProductDto(productToUpdate), ResponseStatusCode.Success, "Product updated successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<ProductDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
        {

            if (id <= 0)
                return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, "Invalid Product ID");
            try
            {

                
                var productToDelete = await FindProductDb(id);
                if (productToDelete is null)
                    return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, $"Product with ID {id} not found");
                _context.Products.Remove(productToDelete);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Product deleted successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
