using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace PRODUCT
{ 
    public interface IProductService
    {
        public Task<ApiResponse<IEnumerable<ProductDto>>> GetAllProductsAsync(
            int page,
            int take,
            List<int> colorIds = null,
            List<int> sizeIds = null,
            List<int> categoryIds = null,
            List<int> brandIds = null);
        public Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id);
        public Task<ApiResponse<ProductDto>> CreateProductAsync(ProductDto product);
        public Task<ApiResponse<ProductDto>> UpdateProductAsync(ProductDto product);
        public Task<ApiResponse<bool>> DeleteProductAsync(int id);
    }
}
