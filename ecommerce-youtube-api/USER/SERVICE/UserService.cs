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

namespace USER.SERVICE
{
    public class UserService : IUserService
    {
        private readonly EcommerceYoutubeContext _context;

        public UserService(EcommerceYoutubeContext context)
        {
            _context = context;
        }
        private async Task<DAL.User> FindUserDb(int id)
        {
            DAL.User user = await _context.Users.Where(x => x.UserId == id).FirstOrDefaultAsync();
            return user;
        }
        private void Merge(UserDto source, DAL.User destination)
        {
            destination.Email = source.Email;
        }
        public async Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync(int page, int take)
        {
            try
            {
                int from = (page - 1) * take;
                var query = _context.Users
                    .AsQueryable();
                int count = await query.CountAsync();
                var users = await query
                    .Skip(from).Take(take)
                    .AsNoTracking()
                    .ToListAsync();
                if (!users.Any())
                    return new ApiResponse<IEnumerable<UserDto>>(null, ResponseStatusCode.NoContent, "");
                var result = users.Select(x => new UserDto(x)).ToList();
                return new ApiResponse<IEnumerable<UserDto>>(result, ResponseStatusCode.Success, count, "Users retrieved successfully");
                //return new ApiResponse<IEnumerable<UserDto>>(result , 200, 5, "Users retrieved successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<UserDto>>(null, ResponseStatusCode.InternalServerError, ex.Message);
            }
        }
        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<UserDto>(null, ResponseStatusCode.BadRequest, "");
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return new ApiResponse<UserDto>(null, ResponseStatusCode.NoContent, "User not found");
            return new ApiResponse<UserDto>(new UserDto(user), ResponseStatusCode.Success, "User retrieved successfully");
        }

        public async Task<ApiResponse<UserDto>> CreateUserAsync(UserDto user)
        {
            if (user == null)
                return new ApiResponse<UserDto>(null, ResponseStatusCode.BadRequest, "");

            var userToAdd = user.ToUser();
            _context.Users.Add(userToAdd);
            await _context.SaveChangesAsync();
            return new ApiResponse<UserDto>(new UserDto(userToAdd), ResponseStatusCode.Success, "User created successfully");
        }

        public async Task<ApiResponse<UserDto>> UpdateUserAsync(UserDto user)
        {
            if (user.UserId <= 0)
                return new ApiResponse<UserDto>(null, ResponseStatusCode.BadRequest, "");
            var userToUpdate = await FindUserDb(user.UserId);
            if (userToUpdate == null)
                return new ApiResponse<UserDto>(null, ResponseStatusCode.BadRequest, "");

            Merge(user, userToUpdate);
            _context.Entry(userToUpdate).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return new ApiResponse<UserDto>(new UserDto(userToUpdate), ResponseStatusCode.Success, "User updated successfully");
        }

        public async Task<ApiResponse<UserDto>> DeleteUserAsync(int id)
        {
            if (id <= 0)
                return new ApiResponse<UserDto>(null, ResponseStatusCode.BadRequest, "");
            var userToDelete = await FindUserDb(id);
            if (userToDelete == null)
                return new ApiResponse<UserDto>(null, ResponseStatusCode.BadRequest, "");
            _context.Entry(userToDelete).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
            return new ApiResponse<UserDto>(null, ResponseStatusCode.Success, "User deleted successfully");
        }
    }
}
