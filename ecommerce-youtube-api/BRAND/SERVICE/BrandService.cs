using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace BRAND.SERVICE
{
    public class BrandService : IBrandService
    {
        private readonly EcommerceYoutubeContext _context;

        public BrandService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<Brand> FindBrandDb(int id)
        {
            Brand brand = await _context.Brands.Where(x => x.BrandId == id).FirstOrDefaultAsync();
            return brand;
        }
        private void Merge(BrandDto source, Brand destination)
        {
            destination.Name = source.Name;
        }
        public async Task<ApiResponse<IEnumerable<BrandDto>>> GetAllBrandsAsync()
        {
            try
            {
                var brands = await _context.Brands
                                    .AsNoTracking()
                                    .ToListAsync();
                if (!brands.Any())
                    return new ApiResponse<IEnumerable<BrandDto>>(null, ResponseStatusCode.NoContent, "");
                var result = brands.Select(x => new BrandDto(x)).ToList();
                return new ApiResponse<IEnumerable<BrandDto>>(result, ResponseStatusCode.Success, "Brands retrieved successfully");

            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<BrandDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<BrandDto>> GetBrandByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<BrandDto>(null, ResponseStatusCode.BadRequest, "Invalid Brand ID");

            try
            {
                var brand = await _context.Brands
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(b => b.BrandId == id);
                if (brand is null)
                    return new ApiResponse<BrandDto>(null, ResponseStatusCode.NoContent, "Brand not found");
                return new ApiResponse<BrandDto>(new BrandDto(brand), ResponseStatusCode.Success, "Brand retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<BrandDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<BrandDto>> CreateBrandAsync(BrandDto brandDto)
        {
            if (brandDto is null)
                return new ApiResponse<BrandDto>(null, ResponseStatusCode.BadRequest, "Brand data cannot be null");
            try
            {
                var brandToAdd = brandDto.ToBrand();
                _context.Brands.Add(brandToAdd);
                await _context.SaveChangesAsync();
                return new ApiResponse<BrandDto>(new BrandDto(brandToAdd), ResponseStatusCode.Success, "Brand created successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<BrandDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<BrandDto>> UpdateBrandAsync(BrandDto brandDto)
        {
            if (brandDto.BrandId <= 0)
                return new ApiResponse<BrandDto>(null, ResponseStatusCode.BadRequest, "Invalid Brand ID");
            try
            {
                var brandToUpdate = await FindBrandDb(brandDto.BrandId);
                if (brandToUpdate is null)
                    return new ApiResponse<BrandDto>(null, ResponseStatusCode.BadRequest, "");

                Merge(brandDto, brandToUpdate);
                _context.Entry(brandToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return new ApiResponse<BrandDto>(new BrandDto(brandToUpdate), ResponseStatusCode.Success, "Brand updated successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<BrandDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> DeleteBrandAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, "Invalid Brand ID");
            try
            {
                var brandToDelete = await FindBrandDb(id);
                if (brandToDelete is null)
                    return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, $"Brand with ID {id} not found");
                _context.Brands.Remove(brandToDelete);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Brand deleted successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
