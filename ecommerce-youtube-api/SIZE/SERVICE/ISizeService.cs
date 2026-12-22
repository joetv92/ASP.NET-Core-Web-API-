using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace SIZE.SERVICE
{
    public interface ISizeService
    {
        public Task<ApiResponse<IEnumerable<SizeDto>>> GetAllSizesAsync();
        public Task<ApiResponse<SizeDto>> GetSizeByIdAsync(int id);
        public Task<ApiResponse<SizeDto>> CreateSizeAsync(SizeDto size);
        public Task<ApiResponse<SizeDto>> UpdateSizeAsync(SizeDto size);
        public Task<ApiResponse<bool>> DeleteSizeAsync(int id);
    }
}
