using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace BANNER
{
    public interface IBannerService
    {
        public Task<ApiResponse<IEnumerable<BannerDto>>> GetAllBannersAsync();
        public Task<ApiResponse<BannerDto>> GetBannerByIdAsync(int id);
        public Task<ApiResponse<BannerDto>> CreateBannerAsync(BannerDto size);
        public Task<ApiResponse<BannerDto>> UpdateBannerAsync(BannerDto size);
        public Task<ApiResponse<bool>> DeleteBannerAsync(int id);
    }
}
