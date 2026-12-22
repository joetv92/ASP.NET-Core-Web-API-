using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace NEWSLETTER
{
    public class NewsletterService : INewsletterService
    {
        private readonly EcommerceYoutubeContext _context;

        public NewsletterService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<DAL.NewsletterSubscriber> FindNewsletterDb(int id)
        {
            DAL.NewsletterSubscriber newsletter = await _context.NewsletterSubscribers.FirstOrDefaultAsync();
            return newsletter;
        }
        private void Merge(NewsletterDto source, DAL.NewsletterSubscriber destination)
        {
            destination.Email = source.Email;
        }
        public async Task<ApiResponse<IEnumerable<NewsletterDto>>> GetAllNewslettersAsync(int page, int take)
        {
            try
            {
                int from = (page - 1) * take;
                var query = _context.NewsletterSubscribers
                    .AsQueryable();
                int count = await query.CountAsync();
                var newsletters = await query
                    .Skip(from).Take(take)
                    .AsNoTracking()
                    .ToListAsync();
                if (!newsletters.Any())
                    return new ApiResponse<IEnumerable<NewsletterDto>>(null, ResponseStatusCode.NoContent, "");
                var result = newsletters.Select(x => new NewsletterDto(x)).ToList();
                return new ApiResponse<IEnumerable<NewsletterDto>>(result, ResponseStatusCode.Success, count, "Newsletters retrieved successfully");
                //return new ApiResponse<IEnumerable<NewsletterDto>>(result , 200, 5, "Newsletters retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<NewsletterDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<NewsletterDto>> GetNewsletterByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<NewsletterDto>(null, ResponseStatusCode.BadRequest, "");
            var newsletter = await _context.NewsletterSubscribers.FindAsync(id);
            if (newsletter == null)
                return new ApiResponse<NewsletterDto>(null, ResponseStatusCode.NoContent, "Newsletter not found");
            return new ApiResponse<NewsletterDto>(new NewsletterDto(newsletter), ResponseStatusCode.Success, "Newsletter retrieved successfully");
        }

        public async Task<ApiResponse<NewsletterDto>> CreateNewsletterAsync(NewsletterDto newsletter)
        {
            if (newsletter == null)
                return new ApiResponse<NewsletterDto>(null, ResponseStatusCode.BadRequest, "");

            var newsletterToAdd = newsletter.ToNewsletter();
            _context.NewsletterSubscribers.Add(newsletterToAdd);
            await _context.SaveChangesAsync();
            return new ApiResponse<NewsletterDto>(new NewsletterDto(newsletterToAdd), ResponseStatusCode.Success, "Newsletter created successfully");
        }

        public async Task<ApiResponse<NewsletterDto>> UpdateNewsletterAsync(NewsletterDto newsletter)
        {
            if (newsletter.SubscriberId <= 0)
                return new ApiResponse<NewsletterDto>(null, ResponseStatusCode.BadRequest, "");
            var newsletterToUpdate = await FindNewsletterDb(newsletter.SubscriberId);
            if (newsletterToUpdate == null)
                return new ApiResponse<NewsletterDto>(null, ResponseStatusCode.BadRequest, "");

            Merge(newsletter, newsletterToUpdate);
            _context.Entry(newsletterToUpdate).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return new ApiResponse<NewsletterDto>(new NewsletterDto(newsletterToUpdate), ResponseStatusCode.Success, "Newsletter updated successfully");
        }

        public async Task<ApiResponse<NewsletterDto>> DeleteNewsletterAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<NewsletterDto>(null, ResponseStatusCode.BadRequest, "");
            var newsletterToDelete = await FindNewsletterDb(id);
            if (newsletterToDelete == null)
                return new ApiResponse<NewsletterDto>(null, ResponseStatusCode.BadRequest, "");
            _context.Entry(newsletterToDelete).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
            return new ApiResponse<NewsletterDto>(null, ResponseStatusCode.Success, "Newsletter deleted successfully");
        }
    }
}
