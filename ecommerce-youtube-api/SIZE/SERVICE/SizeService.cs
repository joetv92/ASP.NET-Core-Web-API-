using System.Drawing;
using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace SIZE.SERVICE
{
    public class SizeService : ISizeService
    {
        private readonly EcommerceYoutubeContext _context;

        public SizeService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<DAL.Size> FindSizeDb(int id)
        {
            DAL.Size size = await _context.Sizes.Where(x => x.SizeId == id).FirstOrDefaultAsync();
            return size;
        }
        private void Merge(SizeDto source, DAL.Size destination)
        {
            destination.Name = source.Name;
        }
        public async Task<ApiResponse<IEnumerable<SizeDto>>> GetAllSizesAsync()
        {
            try
            {
                var sizes = await _context.Sizes
                                    .AsNoTracking()
                                    .ToListAsync();
                if (!sizes.Any())
                    return new ApiResponse<IEnumerable<SizeDto>>(null, ResponseStatusCode.NoContent, "");
                var result = sizes.Select(x => new SizeDto(x)).ToList();
                return new ApiResponse<IEnumerable<SizeDto>>(result, ResponseStatusCode.Success, "Sizes retrieved successfully");
                //return new ApiResponse<IEnumerable<SizeDto>>(result , 200, 5, "Sizes retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<SizeDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<SizeDto>> GetSizeByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<SizeDto>(null, ResponseStatusCode.BadRequest, "Invalid Size ID");
            try
            {
                var size = await _context.Sizes
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(b => b.SizeId == id);
                if (size is null)
                    return new ApiResponse<SizeDto>(null, ResponseStatusCode.NoContent, "Size not found");
                return new ApiResponse<SizeDto>(new SizeDto(size), ResponseStatusCode.Success, "Size retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<SizeDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<SizeDto>> CreateSizeAsync(SizeDto sizeDto)
        {
            if (sizeDto is null)
                return new ApiResponse<SizeDto>(null, ResponseStatusCode.BadRequest, "Size data cannot be null");
            try
            {
                var sizeToAdd = sizeDto.ToSize();
                _context.Sizes.Add(sizeToAdd);
                await _context.SaveChangesAsync();
                return new ApiResponse<SizeDto>(new SizeDto(sizeToAdd), ResponseStatusCode.Success, "Size created successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<SizeDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<SizeDto>> UpdateSizeAsync(SizeDto sizeDto)
        {
            if (sizeDto.SizeId <= 0)
                return new ApiResponse<SizeDto>(null, ResponseStatusCode.BadRequest, "Invalid Size ID");
            try
            {
                var sizeToUpdate = await FindSizeDb(sizeDto.SizeId);
                if (sizeToUpdate is null)
                    return new ApiResponse<SizeDto>(null, ResponseStatusCode.BadRequest, "");

                Merge(sizeDto, sizeToUpdate);
                _context.Entry(sizeToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return new ApiResponse<SizeDto>(new SizeDto(sizeToUpdate), ResponseStatusCode.Success, "Size updated successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<SizeDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> DeleteSizeAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, "Invalid Size ID");
            try
            {
                var sizeToDelete = await FindSizeDb(id);
                if (sizeToDelete is null)
                    return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, $"Size with ID {id} not found");
                _context.Sizes.Remove(sizeToDelete);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Size deleted successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
