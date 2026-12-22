using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace PROMOTION
{
    public interface IPromotionService
    {
        public Task<ApiResponse<IEnumerable<PromotionDto>>> GetAllPromotionsAsync();
        public Task<ApiResponse<PromotionDto>> GetPromotionByIdAsync(int id);
        public Task<ApiResponse<PromotionDto>> CreatePromotionAsync(PromotionDto promotion);
        public Task<ApiResponse<PromotionDto>> UpdatePromotionAsync(PromotionDto promotion);
        public Task<ApiResponse<bool>> DeletePromotionAsync(int id);
    }
}
