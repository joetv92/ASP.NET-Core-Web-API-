using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace PROMOTION
{
    public class PromotionService : IPromotionService
    {
        private readonly EcommerceYoutubeContext _context;

        public PromotionService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<Promotion> FindPromotionDb(int id)
        {
            Promotion promotion = await _context.Promotions
                                            .Include(p => p.PromotionProducts)
                                            .FirstOrDefaultAsync(p => p.PromotionId == id);
            return promotion;
        }
        private void Merge(PromotionDto source, Promotion destination)
        {
            destination.Name = source.Name;
            destination.DiscountValue = source.DiscountValue;
            destination.IsActive = source.IsActive;
        }
        public async Task<ApiResponse<IEnumerable<PromotionDto>>> GetAllPromotionsAsync()
        {
            try
            {

                var promotions = await _context.Promotions
                                    .Include(s => s.PromotionProducts)
                                    .AsNoTracking()
                                    .ToListAsync();
                if (!promotions.Any())
                    return new ApiResponse<IEnumerable<PromotionDto>>(null, ResponseStatusCode.NoContent, "");
                var result = promotions.Select(x => new PromotionDto(x)).ToList();
                return new ApiResponse<IEnumerable<PromotionDto>>(result, ResponseStatusCode.Success, "Promotions retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<PromotionDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<PromotionDto>> GetPromotionByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<PromotionDto>(null, ResponseStatusCode.BadRequest, "Invalid Promotion ID");
            try
            {
                var promotion = await _context.Promotions.Include(s => s.PromotionProducts)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PromotionId == id);
                if (promotion is null)
                    return new ApiResponse<PromotionDto>(null, ResponseStatusCode.NoContent, "Promotion not found");
                return new ApiResponse<PromotionDto>(new PromotionDto(promotion), ResponseStatusCode.Success, "Promotion retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<PromotionDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<PromotionDto>> CreatePromotionAsync(PromotionDto promotionDto)
        {
            if (promotionDto is null)
                return new ApiResponse<PromotionDto>(null, ResponseStatusCode.BadRequest, "Promotion data cannot be null");
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var promotionToAdd = promotionDto.ToPromotion();
                await _context.Promotions.AddAsync(promotionToAdd);
                await _context.SaveChangesAsync();

                if (promotionDto.PromotionProducts != null)
                {
                    foreach (var product in promotionDto.PromotionProducts)
                    {
                        var promotionProduct = new PromotionProduct
                        {
                            PromotionId = promotionToAdd.PromotionId,
                            ProductId = product.ProductId
                        };
                        await _context.PromotionProducts.AddAsync(promotionProduct);
                    }
                }


                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return new ApiResponse<PromotionDto>(new PromotionDto(promotionToAdd), ResponseStatusCode.Success, "Promotion created successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<PromotionDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<PromotionDto>> UpdatePromotionAsync(PromotionDto promotionDto)
        {
            if (promotionDto.PromotionId <= 0)
                return new ApiResponse<PromotionDto>(null, ResponseStatusCode.BadRequest, "Invalid Promotion ID");
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var promotionToUpdate = await FindPromotionDb(promotionDto.PromotionId);
                if (promotionToUpdate == null)
                    return new ApiResponse<PromotionDto>(null, ResponseStatusCode.BadRequest, "");

                

                // Supprimer tous les PromotionProducts existants
                if (promotionToUpdate.PromotionProducts.Count > 0)
                {
                    _context.PromotionProducts.RemoveRange(promotionToUpdate.PromotionProducts);
                }
                // Ajouter les nouveaux PromotionProducts
                if (promotionDto.PromotionProducts != null)
                {
                    foreach (var product in promotionDto.PromotionProducts)
                    {
                        var promotionProduct = new PromotionProduct
                        {
                            PromotionId = promotionToUpdate.PromotionId,
                            ProductId = product.ProductId
                        };
                        await _context.PromotionProducts.AddAsync(promotionProduct);
                    }
                }
                Merge(promotionDto, promotionToUpdate);
                _context.Entry(promotionToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return new ApiResponse<PromotionDto>(new PromotionDto(promotionToUpdate), ResponseStatusCode.Success, "Promotion updated successfully");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<PromotionDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> DeletePromotionAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, "Invalid Promotion ID");
            try
            {
                var promotionToDelete = await FindPromotionDb(id);
                if (promotionToDelete is null)
                    return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, $"Promotion with ID {id} not found");
                _context.Promotions.Remove(promotionToDelete);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Promotion deleted successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
