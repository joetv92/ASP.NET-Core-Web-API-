using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace COLOR.SERVICE
{
    public class ColorService : IColorService
    {
        private readonly EcommerceYoutubeContext _context;

        public ColorService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<DAL.Color> FindColorDb(int id)
        {
            DAL.Color color = await _context.Colors.Where(x => x.ColorId == id).FirstOrDefaultAsync();
            return color;
        }
        private void Merge(ColorDto source, DAL.Color destination)
        {
            destination.Name = source.Name;
            destination.CssClass = source.CssClass;
            destination.HexCode = source.HexCode;
        }
        public async Task<ApiResponse<IEnumerable<ColorDto>>> GetAllColorsAsync()
        {
            try
            {
                var colors = await _context.Colors
                                    .AsNoTracking()
                                    .ToListAsync();
                if (!colors.Any())
                    return new ApiResponse<IEnumerable<ColorDto>>(null, ResponseStatusCode.NoContent, "");
                var result = colors.Select(x => new ColorDto(x)).ToList();
                return new ApiResponse<IEnumerable<ColorDto>>(result, ResponseStatusCode.Success, "Colors retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<ColorDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<ColorDto>> GetColorByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<ColorDto>(null, ResponseStatusCode.BadRequest, "Invalid Color ID");
            try
            {
                var color = await _context.Colors
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(b => b.ColorId == id);
                if (color is null)
                    return new ApiResponse<ColorDto>(null, ResponseStatusCode.NoContent, "Color not found");
                return new ApiResponse<ColorDto>(new ColorDto(color), ResponseStatusCode.Success, "Color retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ColorDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<ColorDto>> CreateColorAsync(ColorDto colorDto)
        {
            if (colorDto is null)
                return new ApiResponse<ColorDto>(null, ResponseStatusCode.BadRequest, "Color data cannot be null");
            try
            {
                var colorToAdd = colorDto.ToColor();
                _context.Colors.Add(colorToAdd);
                await _context.SaveChangesAsync();
                return new ApiResponse<ColorDto>(new ColorDto(colorToAdd), ResponseStatusCode.Success, "Color created successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ColorDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<ColorDto>> UpdateColorAsync(ColorDto colorDto)
        {
            if (colorDto.ColorId <= 0)
                return new ApiResponse<ColorDto>(null, ResponseStatusCode.BadRequest, "Color banner ID");
            try
            {
                var colorToUpdate = await FindColorDb(colorDto.ColorId);
                if (colorToUpdate is null)
                    return new ApiResponse<ColorDto>(null, ResponseStatusCode.BadRequest, "");

                Merge(colorDto, colorToUpdate);
                _context.Entry(colorToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return new ApiResponse<ColorDto>(new ColorDto(colorToUpdate), ResponseStatusCode.Success, "Color updated successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ColorDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> DeleteColorAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, "Invalid Brand ID");
            try
            {
                var colorToDelete = await FindColorDb(id);
                if (colorToDelete is null)
                    return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, $"Color with ID {id} not found");
                _context.Colors.Remove(colorToDelete);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Color deleted successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
