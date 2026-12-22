using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace CATEGORY.SERVICE
{
    public class CategoryService : ICategoryService
    {
        private readonly EcommerceYoutubeContext _context;

        public CategoryService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<Category> FindCategoryDb(int id)
        {
            Category category = await _context.Categories.Where(x => x.CategoryId == id).FirstOrDefaultAsync();
            return category;
        }
        private void Merge(CategoryDto source, Category destination)
        {
            destination.Name = source.Name;
        }
        public async Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllCategorysAsync()
        {
            try
            {

                var categorys = await _context.Categories
                                    .AsNoTracking()
                                    .ToListAsync();
                if (!categorys.Any())
                    return new ApiResponse<IEnumerable<CategoryDto>>(null, ResponseStatusCode.NoContent, "");
                var result = categorys.Select(x => new CategoryDto(x)).ToList();
                return new ApiResponse<IEnumerable<CategoryDto>>(result, ResponseStatusCode.Success, "Categories retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<CategoryDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<CategoryDto>(null, ResponseStatusCode.BadRequest, "Invalid banner ID");

            try
            {
                var category = await _context.Categories
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(b => b.CategoryId == id);
                if (category is null)
                    return new ApiResponse<CategoryDto>(null, ResponseStatusCode.NoContent, "Category not found");
                return new ApiResponse<CategoryDto>(new CategoryDto(category), ResponseStatusCode.Success, "Category retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CategoryDto categoryDto)
        {
            if (categoryDto is null)
                return new ApiResponse<CategoryDto>(null, ResponseStatusCode.BadRequest, "Category data cannot be null");
            try
            {
                var categoryToAdd = categoryDto.ToCategory();
                _context.Categories.Add(categoryToAdd);
                await _context.SaveChangesAsync();
                return new ApiResponse<CategoryDto>(new CategoryDto(categoryToAdd), ResponseStatusCode.Success, "Category created successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(CategoryDto categoryDto)
        {
            if (categoryDto.CategoryId <= 0)
                return new ApiResponse<CategoryDto>(null, ResponseStatusCode.BadRequest, "Invalid banner ID");
            try
            {
                var categoryToUpdate = await FindCategoryDb(categoryDto.CategoryId);
                if (categoryToUpdate is null)
                    return new ApiResponse<CategoryDto>(null, ResponseStatusCode.BadRequest, "");

                Merge(categoryDto, categoryToUpdate);
                _context.Entry(categoryToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return new ApiResponse<CategoryDto>(new CategoryDto(categoryToUpdate), ResponseStatusCode.Success, "Category updated successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, "Invalid Category ID");
            try
            {
                var categoryToDelete = await FindCategoryDb(id);
                if (categoryToDelete is null)
                    return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, $"Category with ID {id} not found");
                _context.Categories.Remove(categoryToDelete);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Category deleted successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
