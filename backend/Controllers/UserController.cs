using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Interface;
using backend.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userRepository.GetUsersAsync();
            if(users == null || users.Count == 0)
            {
                return NotFound("No Users Found");
            }

            return Ok(users);
        }

        [HttpPost("createUser")]
        public async Task<IActionResult> CreateUser([FromBody] UserDTO userDTO)
        {
            var isCreated = await _userRepository.CreateUserAsync(userDTO);
            if(!isCreated)
            {
                return BadRequest("Failed to create user");
            }

            return Ok("User created successfully");
        }

        [HttpPut("updateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDTO userDTO)
        {
            if(string.IsNullOrEmpty(userDTO.Username))
            {
                return BadRequest("Username is required for updating user");
            }

            if(string.IsNullOrEmpty(userDTO.Email) && string.IsNullOrEmpty(userDTO.Name) && string.IsNullOrEmpty(userDTO.MobileNumber))
            {
                return BadRequest("At least one field (Email or Name or MobileNumber) is required for updating user");
            }

            var isUpdated = await _userRepository.UpdateUserAsync(userDTO);
            if (!isUpdated)
            {
                return BadRequest("Failed to update user");
            }

            return Ok("User updated successfully");
        }

        [HttpDelete("deleteUser/{userName}")]
        public async Task<IActionResult> DeleteUser(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                return BadRequest("Username is required for deleting user");
            }

            var isDeleted = await _userRepository.DeleteUserAsync(userName);
            if (!isDeleted)
            {
                return BadRequest("Failed to delete user");
            }

            return Ok("User deleted successfully");
        }

        [HttpGet("GetUser/{userName}")]
        public async Task<IActionResult> GetUser(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                return BadRequest("Username is required for fetching user");
            }

            var user = await _userRepository.GetUserByUsernameAsync(userName);
            if(user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }

        [HttpGet("usersByActive/{isActive}")]
        public async Task<IActionResult> GetUsersByActive(bool isActive)
        {
            if(isActive.ToString() == null)
            {
                return BadRequest("isActive cannot be null");
            }

            var users = await _userRepository.GetUsersByActiveAsync(isActive);
            if(users == null || !users.Any())
            {
                return NotFound($"Users not found for isActive = {isActive}");
            }

            return Ok(users);
        }
    }
}