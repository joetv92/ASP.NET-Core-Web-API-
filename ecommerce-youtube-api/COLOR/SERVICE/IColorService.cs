using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace COLOR.SERVICE
{
    public interface IColorService
    {
        public Task<ApiResponse<IEnumerable<ColorDto>>> GetAllColorsAsync();
        public Task<ApiResponse<ColorDto>> GetColorByIdAsync(int id);
        public Task<ApiResponse<ColorDto>> CreateColorAsync(ColorDto color);
        public Task<ApiResponse<ColorDto>> UpdateColorAsync(ColorDto color);
        public Task<ApiResponse<bool>> DeleteColorAsync(int id);
    }
}
