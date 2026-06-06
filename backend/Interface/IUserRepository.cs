using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Threading.Tasks;
using backend.Models.DTO;

namespace backend.Interface
{
    public interface IUserRepository
    {
        public Task<List<UserDTO>> GetUsersAsync();
        public Task<bool> CreateUserAsync(UserDTO userDTO);
        public Task<bool> UpdateUserAsync(UpdateUserDTO userDTO);
        public Task<bool> DeleteUserAsync(string userName);
        public Task<UserDTO> GetUserByUsernameAsync(string userName);
        public Task<List<UserDTO>> GetUsersByActiveAsync(bool isActive);
    }
}