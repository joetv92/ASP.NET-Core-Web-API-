using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using COMMON.HELPERS;
using DTO;

namespace USER.SERVICE
{
    public interface IUserService
    {
        public Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync(int page, int take);
        public Task<ApiResponse<UserDto>> GetUserByIdAsync(int id);
        public Task<ApiResponse<UserDto>> CreateUserAsync(UserDto size);
        public Task<ApiResponse<UserDto>> UpdateUserAsync(UserDto size);
        public Task<ApiResponse<UserDto>> DeleteUserAsync(int id);
    }
}
