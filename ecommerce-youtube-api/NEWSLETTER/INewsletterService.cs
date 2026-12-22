using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace NEWSLETTER
{
    public interface INewsletterService
    {
        public Task<ApiResponse<IEnumerable<NewsletterDto>>> GetAllNewslettersAsync(int page, int take);
        public Task<ApiResponse<NewsletterDto>> GetNewsletterByIdAsync(int id);
        public Task<ApiResponse<NewsletterDto>> CreateNewsletterAsync(NewsletterDto size);
        public Task<ApiResponse<NewsletterDto>> UpdateNewsletterAsync(NewsletterDto size);
        public Task<ApiResponse<NewsletterDto>> DeleteNewsletterAsync(int id);
    }
}
