using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace CATEGORY.SERVICE
{
    public interface ICategoryService
    {
        public Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllCategorysAsync();
        public Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int id);
        public Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CategoryDto category);
        public Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(CategoryDto category);
        public Task<ApiResponse<bool>> DeleteCategoryAsync(int id);
    }
}
