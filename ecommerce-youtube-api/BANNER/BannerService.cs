using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace BANNER
{
    public class BannerService : IBannerService
    {
        private readonly EcommerceYoutubeContext _context;

        public BannerService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<Banner> FindBannerDb(int id)
        {
            Banner banner = await _context.Banners.Where(x => x.BannerId == id).FirstOrDefaultAsync();
            return banner;
        }
        private void Merge(BannerDto source, Banner destination)
        {
            destination.Title = source.Title;
            destination.Subtitle = source.Subtitle;
            destination.ButtonText = source.ButtonText;
            destination.ButtonUrl = source.ButtonUrl;
            destination.IsActive = source.IsActive;
            destination.DisplayOrder = source.DisplayOrder;
        }
        public async Task<ApiResponse<IEnumerable<BannerDto>>> GetAllBannersAsync()
        {
            try
            {
                var banners = await _context.Banners
                                    .AsNoTracking() // Optimisation : évite le suivi des entités si non nécessaire
                                    .ToListAsync();

                if (!banners.Any())
                {
                    return new ApiResponse<IEnumerable<BannerDto>>(null, ResponseStatusCode.NoContent, "");
                }

                var result = banners.Select(x => new BannerDto(x)).ToList();
                return new ApiResponse<IEnumerable<BannerDto>>(result, ResponseStatusCode.Success, "Banners retrieved successfully");

            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<BannerDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<BannerDto>> GetBannerByIdAsync(int id)
        {

            if (id <= 0)
                return new ApiResponse<BannerDto>(null, ResponseStatusCode.BadRequest, "Invalid banner ID");

            try
            {

                var banner = await _context.Banners
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(b => b.BannerId == id);
                if (banner is null)
                    return new ApiResponse<BannerDto>(null, ResponseStatusCode.NoContent, "Banner not found");

                return new ApiResponse<BannerDto>(new BannerDto(banner), ResponseStatusCode.Success, "Banner retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<BannerDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<BannerDto>> CreateBannerAsync(BannerDto banner)
        {
            if (banner is null)
            {
                return new ApiResponse<BannerDto>(null, ResponseStatusCode.BadRequest, "Banner data cannot be null");
            }
            try
            {
                var bannerToAdd = banner.ToBanner();
                _context.Banners.Add(bannerToAdd);
                await _context.SaveChangesAsync();
                return new ApiResponse<BannerDto>(new BannerDto(bannerToAdd), ResponseStatusCode.Success, "Banner created successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<BannerDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<BannerDto>> UpdateBannerAsync(BannerDto bannerDto)
        {
            if (bannerDto.BannerId <= 0)
                return new ApiResponse<BannerDto>(null, ResponseStatusCode.BadRequest, "Invalid banner ID");
            try
            {
                var bannerToUpdate = await FindBannerDb(bannerDto.BannerId);
                if (bannerToUpdate is null)
                    return new ApiResponse<BannerDto>(null, ResponseStatusCode.BadRequest, "");

                Merge(bannerDto, bannerToUpdate);
                _context.Entry(bannerToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return new ApiResponse<BannerDto>(new BannerDto(bannerToUpdate), ResponseStatusCode.Success, "Banner updated successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<BannerDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> DeleteBannerAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<bool>(true, ResponseStatusCode.BadRequest, "Invalid banner ID");

            try
            {
                var bannerToDelete = await _context.Banners
                    .FirstOrDefaultAsync(b => b.BannerId == id);
                if (bannerToDelete is null)
                    return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, $"Banner with ID {id} not found");
                _context.Banners.Remove(bannerToDelete);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Banner deleted successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
