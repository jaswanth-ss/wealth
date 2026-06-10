using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using backend.Data;
using backend.Interface;
using backend.Models.Domain;
using backend.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace backend.Service
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public UserRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<UserDTO>> GetUsersAsync()
        {
            var users = await _context.Users.Where(x => x.isActive == true).ToListAsync();
            if(users == null || users.Count == 0)
            {
                return null;
            }
            var userDTOs = _mapper.Map<List<UserDTO>>(users);
            return userDTOs;
        }

        public async Task<bool> CreateUserAsync(UserDTO userDTO)
        {
            var user = _mapper.Map<UserModel>(userDTO);
            user.Username = userDTO.Username.ToLower();
            if(await _context.Users.AnyAsync(u => u.Username == user.Username))
            {
                return false;
            }
            user.UpdatedAt = DateTime.UtcNow;
            user.CreatedAt = DateTime.UtcNow;
            user.Id = Guid.NewGuid();
            await _context.Users.AddAsync(user);

            var expenseSummary = new ExpenseSummaryModel
            {
                Id = new Guid(),
                UserId = user.Id,
                TotalAmount = 0
            };
            await _context.ExpenseSummaries.AddAsync(expenseSummary);
            var created = await _context.SaveChangesAsync();
            return created > 0;
        }

        public async Task<bool> UpdateUserAsync(UpdateUserDTO userDTO)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == userDTO.Username);
            if(user == null)
            {
                return false;
            }

            user.UpdatedAt = DateTime.UtcNow;
            user.Email = userDTO.Email;
            user.Name = userDTO.Name;
            user.MobileNumber = userDTO.MobileNumber;
            _context.Users.Update(user);
            var isUpdated = await _context.SaveChangesAsync();
            return isUpdated > 0;
        }

        public async Task<bool> DeleteUserAsync(string userName)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == userName);
            if(user == null)
            {
                return false;
            }

            user.isActive = false;
            user.DeletedAt = DateTime.Now;
            //_context.Users.Remove(user);
            var isDeleted = await _context.SaveChangesAsync();
            return isDeleted > 0;
        }

        public async Task<UserDTO> GetUserByUsernameAsync(string userName)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == userName);
            if(user == null)
            {
                return null;
            }

            var userDTO = _mapper.Map<UserDTO>(user);
            return userDTO;
        }

        public async Task<List<UserDTO>> GetUsersByActiveAsync(bool isActive)
        {
            var users = await _context.Users.Where(x => x.isActive == isActive).ToListAsync();
            var usersDTO = _mapper.Map<List<UserDTO>>(users);
            return usersDTO;
        }
    }
}