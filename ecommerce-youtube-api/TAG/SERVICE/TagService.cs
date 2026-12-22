using COMMON.ENUMS;
using COMMON.HELPERS;
using DAL;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace TAG.SERVICE
{
    public class TagService : ITagService
    {
        private readonly EcommerceYoutubeContext _context;

        public TagService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<Tag> FindTagDb(int id)
        {
            Tag tag = await _context.Tags.Where(x => x.TagId == id).FirstOrDefaultAsync();
            return tag;
        }
        private void Merge(TagDto source, Tag destination)
        {
            destination.Name = source.Name;
            destination.Description = source.Description;
            destination.CssClass = source.CssClass;
            destination.IsActive = source.IsActive;
        }
        public async Task<ApiResponse<IEnumerable<TagDto>>> GetAllTagsAsync()
        {
            try
            {
                var tags = await _context.Tags
                                .AsNoTracking()
                                .ToListAsync();
                if (!tags.Any())
                    return new ApiResponse<IEnumerable<TagDto>>(null, ResponseStatusCode.NoContent, "");
                var result = tags.Select(x => new TagDto(x)).ToList();
                return new ApiResponse<IEnumerable<TagDto>>(result, ResponseStatusCode.Success, "Tags retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<TagDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<TagDto>> GetTagByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<TagDto>(null, ResponseStatusCode.BadRequest, "Invalid Tag ID");
            try
            {
                var tag = await _context.Tags
                                     .AsNoTracking()
                                     .FirstOrDefaultAsync(b => b.TagId == id);
                if (tag is null)
                    return new ApiResponse<TagDto>(null, ResponseStatusCode.NoContent, "Tag not found");
                return new ApiResponse<TagDto>(new TagDto(tag), ResponseStatusCode.Success, "Tag retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<TagDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<TagDto>> CreateTagAsync(TagDto tagDto)
        {
            if (tagDto is null)
                return new ApiResponse<TagDto>(null, ResponseStatusCode.BadRequest, "Tag data cannot be null");
            try
            {
                var tagToAdd = tagDto.ToTag();
                _context.Tags.Add(tagToAdd);
                await _context.SaveChangesAsync();
                return new ApiResponse<TagDto>(new TagDto(tagToAdd), ResponseStatusCode.Success, "Tag created successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<TagDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<TagDto>> UpdateTagAsync(TagDto tagDto)
        {
            if (tagDto.TagId <= 0)
                return new ApiResponse<TagDto>(null, ResponseStatusCode.BadRequest, "Invalid Tag ID");
            try
            {
                var tagToUpdate = await FindTagDb(tagDto.TagId);
                if (tagToUpdate is null)
                    return new ApiResponse<TagDto>(null, ResponseStatusCode.BadRequest, "");

                Merge(tagDto, tagToUpdate);
                _context.Entry(tagToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return new ApiResponse<TagDto>(new TagDto(tagToUpdate), ResponseStatusCode.Success, "Tag updated successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<TagDto>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }

        public async Task<ApiResponse<bool>> DeleteTagAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, "Invalid Tag ID");
            try
            {
                var tagToDelete = await FindTagDb(id);
                if (tagToDelete is null)
                    return new ApiResponse<bool>(false, ResponseStatusCode.BadRequest, $"Tag with ID {id} not found");
                _context.Tags.Remove(tagToDelete);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(true, ResponseStatusCode.Success, "Tag deleted successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
