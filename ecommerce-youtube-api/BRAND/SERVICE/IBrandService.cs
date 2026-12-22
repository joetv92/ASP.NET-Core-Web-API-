using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace BRAND.SERVICE
{
    public interface IBrandService
    {
        public Task<ApiResponse<IEnumerable<BrandDto>>> GetAllBrandsAsync();
        public Task<ApiResponse<BrandDto>> GetBrandByIdAsync(int id);
        public Task<ApiResponse<BrandDto>> CreateBrandAsync(BrandDto brand);
        public Task<ApiResponse<BrandDto>> UpdateBrandAsync(BrandDto brand);
        public Task<ApiResponse<bool>> DeleteBrandAsync(int id);
    }
}
