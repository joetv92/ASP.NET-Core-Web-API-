using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace TAG.SERVICE
{
    public interface ITagService
    {
        public Task<ApiResponse<IEnumerable<TagDto>>> GetAllTagsAsync();
        public Task<ApiResponse<TagDto>> GetTagByIdAsync(int id);
        public Task<ApiResponse<TagDto>> CreateTagAsync(TagDto tag);
        public Task<ApiResponse<TagDto>> UpdateTagAsync(TagDto tag);
        public Task<ApiResponse<bool>> DeleteTagAsync(int id);
    }
}
